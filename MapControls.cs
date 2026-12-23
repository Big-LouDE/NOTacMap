using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using BepInEx.Configuration;
using Rewired;
using UnityEngine;

namespace NOTacMap
{
	// The map's own controls: Combat or All, zoom, the map look, center, north up. Each can be a keyboard key or a button on any
	// controller the game knows (HOTAS, gamepad), read through the game's own input library (Rewired), so no tool like JoyToKey is needed.
	// The map page sets them: MENU > Keys > Set, then you press the key or button you want. Presses are counted, and the
	// counts go out with every snapshot (see Plugin).
	internal sealed class MapControls
	{
		internal static readonly string[] Actions = { "combat", "zoomIn", "zoomOut", "look", "center", "north" };
		private static readonly string[] ActionNames = { "Switch Combat / All", "Zoom in", "Zoom out", "Change the map look", "Center on you", "North up / heading up" };
		private const float LearnSeconds = 15f;

		private readonly ConfigEntry<KeyboardShortcut>[] keys = new ConfigEntry<KeyboardShortcut>[Actions.Length];
		private readonly ConfigEntry<string>[] buttons = new ConfigEntry<string>[Actions.Length];
		private readonly int[] presses = new int[Actions.Length];
		private readonly ConfigFile config;

		// Written by the web server thread, picked up in Update on the main thread.
		private volatile string pendingCommand, pendingAction;
		private int learning = -1;
		private float learnUntil;
		private string lastResult;
		private volatile string stateJson = "{}";

		private static KeyCode[] keyboardKeys;

		internal MapControls(ConfigFile config)
		{
			this.config = config;
			const string keyNote = " Set it here with F1 > NOTacMap > Keys > Set, or on the map with MENU > Keys > Set. Pick one the game does not use. Nothing happens while you type in the chat. Every map that has MENU > Keys > This device follows the keys on reacts.";
			// The keyboard keys stay in the file (and can be typed there), but F1 shows one row per action instead, drawn below.
			var hidden = new ConfigurationManagerAttributes { Browsable = false };
			keys[0] = config.Bind("Keys", "CombatOrAll", KeyboardShortcut.Empty, new ConfigDescription("Keyboard key that switches the map between your Combat view and All. From any other preset it goes to the Combat view you used last." + keyNote, null, hidden));
			keys[1] = config.Bind("Keys", "ZoomIn", KeyboardShortcut.Empty, new ConfigDescription("Keyboard key that zooms the map in one step." + keyNote, null, hidden));
			keys[2] = config.Bind("Keys", "ZoomOut", KeyboardShortcut.Empty, new ConfigDescription("Keyboard key that zooms the map out one step." + keyNote, null, hidden));
			keys[3] = config.Bind("Keys", "MapLook", KeyboardShortcut.Empty, new ConfigDescription("Keyboard key that changes the map look: Normal, Night, Low flying." + keyNote, null, hidden));
			keys[4] = config.Bind("Keys", "Center", KeyboardShortcut.Empty, new ConfigDescription("Keyboard key that centers the map on you again." + keyNote, null, hidden));
			keys[5] = config.Bind("Keys", "NorthUp", KeyboardShortcut.Empty, new ConfigDescription("Keyboard key that switches between north up and your heading up." + keyNote, null, hidden));
			const string buttonNote = " A key, or a button on a joystick, HOTAS or gamepad. Press Set, then the key or button. Esc cancels.";
			for (int a = 0; a < Actions.Length; a++)
			{
				int i = a;
				var row = new ConfigurationManagerAttributes { DispName = ActionNames[i], Order = Actions.Length - i, HideDefaultButton = true, CustomDrawer = _ => DrawRow(i) };
				string[] entry = { "CombatOrAllButton", "ZoomInButton", "ZoomOutButton", "MapLookButton", "CenterButton", "NorthUpButton" };
				buttons[i] = config.Bind("Keys", entry[i], "", new ConfigDescription(ActionNames[i] + "." + buttonNote + " The controller button is stored here; empty means none.", null, row));
			}
			BuildState();
		}

		internal KeyPresses Presses()
		{
			if (Array.TrueForAll(presses, n => n == 0))
			{
				return null;
			}
			return new KeyPresses { combat = presses[0], zoomIn = presses[1], zoomOut = presses[2], look = presses[3], center = presses[4], north = presses[5] };
		}

		// Web server thread.
		internal string StateJson() => stateJson;

		internal string Command(string command, string action)
		{
			if (command != "cancel" && Array.IndexOf(Actions, action) < 0)
			{
				return "Unknown map control.";
			}
			pendingAction = action;
			pendingCommand = command;
			return null;
		}

		// Main thread, every frame.
		internal void Update(bool typing)
		{
			string command = pendingCommand;
			if (command != null)
			{
				pendingCommand = null;
				int i = Array.IndexOf(Actions, pendingAction);
				if (command == "learn" && i >= 0)
				{
					learning = i;
					learnUntil = Time.unscaledTime + LearnSeconds;
					lastResult = null;
					LogControllers();
				}
				else if (command == "clear" && i >= 0)
				{
					keys[i].Value = KeyboardShortcut.Empty;
					buttons[i].Value = "";
					config.Save();
					lastResult = ActionNames[i] + ": cleared.";
					if (learning == i) learning = -1;
				}
				else if (command == "cancel")
				{
					learning = -1;
					lastResult = null;
				}
				BuildState();
			}

			if (learning >= 0)
			{
				Learn();
				return; // the press that sets a control doesn't also count as a press
			}
			if (typing)
			{
				return;
			}
			for (int i = 0; i < Actions.Length; i++)
			{
				if (KeyDown(i) || ButtonDown(i))
				{
					presses[i]++;
				}
			}
		}

		// Not KeyboardShortcut.IsDown: that one ignores the key while any other key or controller button is held, and in a cockpit
		// something nearly always is.
		private bool KeyDown(int i)
		{
			KeyboardShortcut shortcut = keys[i].Value;
			if (shortcut.MainKey == KeyCode.None || !Input.GetKeyDown(shortcut.MainKey))
			{
				return false;
			}
			int held = ModifiersHeld(shortcut);
			if (held < 0)
			{
				return false;
			}
			// M and Ctrl + M can be two different map keys: with Ctrl held only the second one counts
			for (int other = 0; other < Actions.Length; other++)
			{
				if (other != i && keys[other].Value.MainKey == shortcut.MainKey && ModifiersHeld(keys[other].Value) > held)
				{
					return false;
				}
			}
			return true;
		}

		// How many modifiers the shortcut has, or -1 when one of them is not held.
		private static int ModifiersHeld(KeyboardShortcut shortcut)
		{
			int n = 0;
			foreach (KeyCode m in shortcut.Modifiers)
			{
				if (!Input.GetKey(m)) return -1;
				n++;
			}
			return n;
		}

		private void Learn()
		{
			if (Time.unscaledTime > learnUntil || Input.GetKeyDown(KeyCode.Escape))
			{
				lastResult = Time.unscaledTime > learnUntil ? "Nothing was pressed, nothing changed." : "Cancelled.";
				learning = -1;
				BuildState();
				return;
			}
			int i = learning;
			// a touchpad swipe or a left/right press (PlayStation controllers), before plain buttons, so a press on the pad is
			// stored as left or right press
			if (Touchpad.Any(out Joystick pj, out string gesture))
			{
				buttons[i].Value = string.Join("|", "touch", pj.hardwareTypeGuid.ToString(), gesture, Clean(pj.name), Touchpad.Name(gesture));
				keys[i].Value = KeyboardShortcut.Empty;
				Done(i, Clean(pj.name) + ", " + Touchpad.Name(gesture));
				return;
			}
			// a controller button
			if (ReInput.isReady)
			{
				foreach (Joystick j in ReInput.controllers.Joysticks)
				{
					if (j == null || !j.isConnected) continue;
					for (int b = 0; b < j.buttonCount; b++)
					{
						if (!j.GetButtonDown(b)) continue;
						string buttonName = ButtonName(j, b);
						buttons[i].Value = string.Join("|", j.hardwareTypeGuid.ToString(), b.ToString(CultureInfo.InvariantCulture), Clean(j.name), Clean(buttonName));
						keys[i].Value = KeyboardShortcut.Empty;
						Done(i, Clean(j.name) + ", " + buttonName);
						return;
					}
				}
			}
			// a keyboard key, with Ctrl, Alt or Shift if held
			foreach (KeyCode k in KeyboardKeys())
			{
				if (!Input.GetKeyDown(k)) continue;
				var mods = new List<KeyCode>();
				foreach (KeyCode m in new[] { KeyCode.LeftControl, KeyCode.RightControl, KeyCode.LeftAlt, KeyCode.RightAlt, KeyCode.LeftShift, KeyCode.RightShift })
				{
					if (Input.GetKey(m)) mods.Add(m);
				}
				var shortcut = new KeyboardShortcut(k, mods.ToArray());
				keys[i].Value = shortcut;
				buttons[i].Value = "";
				Done(i, shortcut.ToString());
				return;
			}
		}

		// One row in F1 > NOTacMap > Keys: what it is set to, and Set / Clear. F1 is inside the game, so the game has the focus
		// and the next press is caught straight away. Runs in OnGUI, on the main thread like Update.
		private void DrawRow(int i)
		{
			GUILayout.BeginHorizontal();
			string now;
			if (learning == i)
			{
				now = "Press a key or button, or swipe or press the touchpad, now... (Esc cancels)";
			}
			else
			{
				KeyboardShortcut k = keys[i].Value;
				now = Describe(buttons[i].Value) ?? (k.MainKey != KeyCode.None ? k.ToString() : "not set");
			}
			GUILayout.Label(now, GUILayout.ExpandWidth(true));
			if (learning == i)
			{
				if (GUILayout.Button("Cancel", GUILayout.ExpandWidth(false)))
				{
					learning = -1;
					BuildState();
				}
			}
			else
			{
				if (GUILayout.Button("Set", GUILayout.ExpandWidth(false)))
				{
					learning = i;
					learnUntil = Time.unscaledTime + LearnSeconds;
					lastResult = null;
					LogControllers();
					BuildState();
				}
				if ((buttons[i].Value ?? "") != "" || keys[i].Value.MainKey != KeyCode.None)
				{
					if (GUILayout.Button("Clear", GUILayout.ExpandWidth(false)))
					{
						keys[i].Value = KeyboardShortcut.Empty;
						buttons[i].Value = "";
						config.Save();
						lastResult = ActionNames[i] + ": cleared.";
						BuildState();
					}
				}
			}
			GUILayout.EndHorizontal();
		}

		// Which controllers the game's input library sees right now, so a controller that is not found shows in the log.
		private static void LogControllers()
		{
			try
			{
				if (!ReInput.isReady)
				{
					Plugin.Log.LogInfo("NOTacMap keys: waiting for a key or button. The game's controller support is not ready yet.");
					return;
				}
				var names = new List<string>();
				foreach (Joystick j in ReInput.controllers.Joysticks)
				{
					if (j != null) names.Add(j.name + " (" + j.buttonCount + " buttons" + (j.isConnected ? "" : ", not connected") + ")");
				}
				string seen = names.Count == 0 ? "none" : string.Join("; ", names.ToArray());
				Plugin.Log.LogInfo("NOTacMap keys: waiting for a key or button. Controllers the game sees: " + seen + ".");
				FlightLog.Controls("Setting a map key. Controllers the game sees: " + seen + ".");
			}
			catch (Exception ex)
			{
				Plugin.Log.LogInfo("NOTacMap keys: could not list the controllers: " + ex.Message);
			}
		}

		private void Done(int i, string what)
		{
			Plugin.Log.LogInfo("NOTacMap keys: " + ActionNames[i] + " is now " + what + ".");
			FlightLog.Controls("Map key set: " + ActionNames[i] + " is now " + what + ".");
			config.Save();
			lastResult = ActionNames[i] + " is now " + what + ".";
			learning = -1;
			BuildState();
		}

		// "guid|button|controller name|button name". Matched by the controller model, so it survives replugging.
		// This is asked every frame, so the text is only taken apart when it has changed.
		private sealed class Binding
		{
			internal string text, pad, gesture;
			internal Guid controller;
			internal int button = -1;
		}
		private readonly Binding[] bindings = new Binding[Actions.Length];

		private static Binding ParseBinding(string text)
		{
			var b = new Binding { text = text };
			string[] parts = text.Split('|');
			if (parts[0] == "touch")
			{
				if (parts.Length >= 3) { b.pad = parts[1]; b.gesture = parts[2]; }
			}
			else if (parts.Length >= 2 && Guid.TryParse(parts[0], out b.controller)
				&& int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int button))
			{
				b.button = button;
			}
			return b;
		}

		private bool ButtonDown(int i)
		{
			string text = buttons[i].Value;
			if (string.IsNullOrEmpty(text) || !ReInput.isReady)
			{
				return false;
			}
			Binding b = bindings[i];
			if (b == null || b.text != text)
			{
				bindings[i] = b = ParseBinding(text);
			}
			if (b.gesture != null)
			{
				return Touchpad.Happened(b.pad, b.gesture);
			}
			if (b.button < 0)
			{
				return false;
			}
			foreach (Joystick j in ReInput.controllers.Joysticks)
			{
				if (j != null && j.isConnected && j.hardwareTypeGuid == b.controller && b.button < j.buttonCount && j.GetButtonDown(b.button))
				{
					return true;
				}
			}
			return false;
		}

		private static string ButtonName(Joystick j, int b)
		{
			try
			{
				string n = j.ButtonElementIdentifiers[b].name;
				if (!string.IsNullOrEmpty(n)) return n;
			}
			catch (Exception)
			{
				// some controllers have no names for their buttons
			}
			return "button " + (b + 1).ToString(CultureInfo.InvariantCulture);
		}

		// "Sony DualSense, Square" or "Sony DualSense, Swipe up", or null when no button is stored.
		private static string Describe(string binding)
		{
			string[] parts = (binding ?? "").Split('|');
			if (parts[0] == "touch") return parts.Length >= 5 ? parts[3] + ", " + parts[4] : null;
			return parts.Length >= 4 ? parts[2] + ", " + parts[3] : null;
		}

		private static string Clean(string s) => (s ?? "").Replace("|", "/").Trim();

		private static KeyCode[] KeyboardKeys()
		{
			if (keyboardKeys == null)
			{
				var list = new List<KeyCode>();
				foreach (KeyCode k in (KeyCode[])Enum.GetValues(typeof(KeyCode)))
				{
					string n = k.ToString();
					if (k == KeyCode.None || k == KeyCode.Escape || n.StartsWith("Mouse", StringComparison.Ordinal) || n.StartsWith("Joystick", StringComparison.Ordinal)
						|| n.EndsWith("Control", StringComparison.Ordinal) || n.EndsWith("Alt", StringComparison.Ordinal) || n.EndsWith("Shift", StringComparison.Ordinal)
						|| n.EndsWith("Command", StringComparison.Ordinal) || n.EndsWith("Windows", StringComparison.Ordinal) || n.EndsWith("Apple", StringComparison.Ordinal))
					{
						continue;
					}
					list.Add(k);
				}
				keyboardKeys = list.ToArray();
			}
			return keyboardKeys;
		}

		// {"learning": "combat" | null, "secondsLeft": 12, "result": "...", "controls": [{"action", "name", "key", "button"}]}
		private void BuildState()
		{
			var sb = new StringBuilder("{\"learning\":");
			sb.Append(learning >= 0 ? Newtonsoft.Json.JsonConvert.ToString(Actions[learning]) : "null");
			sb.Append(",\"seconds\":").Append(((int)LearnSeconds).ToString(CultureInfo.InvariantCulture));
			if (lastResult != null) sb.Append(",\"result\":").Append(Newtonsoft.Json.JsonConvert.ToString(lastResult));
			sb.Append(",\"controls\":[");
			for (int i = 0; i < Actions.Length; i++)
			{
				if (i > 0) sb.Append(',');
				KeyboardShortcut k = keys[i].Value;
				string key = k.MainKey == KeyCode.None ? "" : k.ToString();
				string button = Describe(buttons[i].Value) ?? "";
				sb.Append("{\"action\":").Append(Newtonsoft.Json.JsonConvert.ToString(Actions[i]))
					.Append(",\"name\":").Append(Newtonsoft.Json.JsonConvert.ToString(ActionNames[i]))
					.Append(",\"key\":").Append(Newtonsoft.Json.JsonConvert.ToString(key))
					.Append(",\"button\":").Append(Newtonsoft.Json.JsonConvert.ToString(button)).Append('}');
			}
			sb.Append("]}");
			stateJson = sb.ToString();
		}
	}
}
