# NOTacMap features

This is the long version of the feature list. The README has the short one. It describes version 1.6.0.

NOTacMap puts a live map of your game on a second monitor, a phone or a tablet. A plugin inside Nuclear Option reads what your own side already knows, and a small web server inside the game hands it to a page in your browser. You don't set anything up per map.

---

## What it shows, and what it leaves out

Everything on the map comes from your faction's tracking data, the same source the game's own map uses. If your side hasn't spotted a unit, it isn't there. A unit you spotted and then lost stays where it was last seen, and it stops turning too, the same as on the game's own map.

The mod never asks the game server for anything and never sends commands over the network. It also can't see your teammates' marked targets, because the game keeps your target selection on your own machine.

The incoming-missile warning on the map (the blinking needle and its box) only appears after your cockpit warning has picked the missile up. The map can't know about a launch earlier than your RWR does.

Some things on the map go further than your cockpit does, like the speed and ETA of an incoming missile or who fired it. If you want only what the cockpit shows, switch on Fair play under MENU > Units. It hides the speed and ETA in the missile warning, enemy missiles your warning hasn't picked up yet, the ATTACKER mark, the shadows of lost units, the RADAR DESTROYED tag and the rings of enemy nuclear missiles, in the air and where they went off. Everything else you switched on stays as it is.

---

## Starting and stopping

When the game starts, the map opens in your default browser at `http://127.0.0.1:8123/`. If you'd rather open it yourself, set `Server > AutoOpenBrowser` to false in the BepInEx config. I use `127.0.0.1` and not `localhost` on purpose. Some browsers, Firefox most often, reach `localhost` by a route the game's web server doesn't answer, and you get "Bad Request (Invalid host)".

When the game closes, the page notices after three failed tries and closes its own tab. That also works while the page is still showing the first question or the phone link, where nothing is connected: it asks the game every three seconds instead. Browsers only allow that for a tab that was opened from a link or a launcher. If yours says no, the status line tells you the game is closed and you can close the tab yourself. You can turn this off under MENU > Device.

If the game is still loading, or a mission is changing, the page says "disconnected, retrying..." and picks up again on its own.

Double-click the map for fullscreen. F11 and Esc work as usual. There's also a fullscreen button, but only where the browser supports it, so not on iPhone Safari.

Fullscreen and Rotate are under MENU > Device. Rotate is for a phone or tablet. It turns the page sideways while the phone stays upright.

---

## Looking around the map

North is up by default. NORTH UP at the bottom right (or MENU > Map, Top of the map) turns it so that your heading is up, and the map then turns so that you always fly up the screen. A small compass shows where north is, and the button says which of the two is on. Drag to pan, scroll the mouse wheel to zoom. The wheel zooms in smooth steps, about 10 percent for a normal notch. While the view follows you, you stay in the center. Once you have panned, the zoom goes toward the cursor and the point under it stays put. On a touch screen one finger pans and two fingers pinch to zoom, around the point between your fingers, and while the map follows you the pinch keeps you in the center. If you lift one finger of a pinch, you carry on panning with the other. Zoom goes from 0.5 to 200 meters per pixel and starts at 35.

The view follows your aircraft until you drag it. After that it stays where you put it, and CENTER (or its key) puts it back on you.

The background is the game's own terrain picture, taken once per map on your machine and never saved. On Inverno Highlands that picture has empty parts, so there the map is painted from the picture of the game's own map screen instead, as a relief with light and shadow, and snow on the highest peaks. The shading is only roughly the height: good for seeing where the mountains are, not for judging whether you clear one. The sea is painted in the Water color, a deep blue unless you pick another one under MENU > Style. Where the sea is comes from the game's own ocean depth map, so it follows the coast even on maps where the sea has a different color in different places. A map without a depth map falls back to the color of its four corners. Past the edge of the map the water carries on and gets darker the further out you go, so zooming all the way out shows a map in the middle of the sea. This works on any map, modded ones too, because it only needs the map size from the game.

Zoom out far enough and the whole map fits on the screen, on a phone too. An island map lies in open sea. On a map whose land runs into the edge, like Inverno Highlands, the ground fades out past the edge instead of ending in a square. That part is only color, there's nothing to see out there.

The grid has a heavy line every 10 km and a thin line every 1 km once you're zoomed in far enough. Columns have numbers and rows have letters along the edge. You can switch the grid off under MENU > Map. Past the edge of the map the lines fade out.

MENU > Map also has distance rings and a scale bar. The rings are off by default. They are circles around you at 5, 10, 20 and 40 km (2, 5, 10 and 20 nautical miles in feet mode), and Distance rings can also show just one of them. "Show scale" draws a scale bar in the bottom left that follows the zoom.

In the top right corner there's a grid reference like the one in the cockpit, for example `Hg95`. It's always for your own position, even when you've panned somewhere else. The numbers count from an offset that every map sets for itself, and the mod reads it from the game, so the reference matches the cockpit's.

You are a white arrow pointing along your heading. In a helicopter you're the helicopter symbol with a short line for the heading, since a rotor cross has no nose. Under you there's a small block with speed in km/h, altitude in meters, GND (how high you are above the ground, the water or a ship below you) and heading in degrees. GND is gone while you stand on the ground.

Labels try not to sit on top of each other. Things that are closer and more dangerous get their spot first, and the speed block is reserved before everything else.

---

## Units, airbases and waypoints

Every unit gets a symbol for its type. Planes are an arrow that turns with the heading. Helicopters are a circle with a rotor cross, tanks a filled square, APCs a filled diamond, radars a half circle with a line, AA and SAM sites a cross with a diagonal cross over it, ships a hollow diamond, other vehicles a hollow square and buildings a dot. An ejected pilot is an X, and missiles are a thin needle. The legend in the top left lists all of them.

The type comes from the unit's name first. I keep lists of names for the vanilla aircraft and vehicles and for the mods I've installed. When a name isn't in the lists, the game's own base type decides, so a new modded aircraft still shows up as a plane and a new vehicle as a vehicle. Anything that fits nothing gets the plane arrow and counts under "Plane" in MENU > Units. Whether an aircraft is a helicopter comes from the game's own pilot type, so a modded helicopter shows as one even when its name isn't in my lists.

Colors follow the side. Yellow is you and the other human pilots on your team, blue is AI and structures on your side, red is the enemy. You can change all three. Neutral things use the game's neutral color.

Under MENU > Map, Unit icons can be set to Game. Then every unit is drawn with the icon the game's own map uses, taken from your running game the first time a unit of that type shows up, so modded units get theirs too. The legend is hidden while it is on. Buildings keep their own dot. An icon that has no transparency gets it from its brightness, and one that comes out as a solid square or empty is left out and that unit keeps our symbol.

Each unit has its name next to it in its side's color. If a unit is the target of a lock, its name appears in the lock label instead, so the two don't overlap.

Ejected pilots are hidden by default. You can show them under MENU > Units > Unit types.

Airbases are a square in the airbase's color with the name beside it. A line through the square means no hangar is free. Landing runways get a dashed line that reaches 5 km past both ends, so you can line up on final. You can switch these lines off under MENU > Map or change their color. If you have waypoints, a dashed line runs through them.

---

## Missiles, locks and warnings

Your own missiles are a bright cyan needle with the weapon name next to them. No checkbox can hide your own missile. Missiles from teammates are a duller color and carry the pilot's name or callsign with the weapon. A missile flown by AI shows just the weapon.

A missile that has a lock gets a pink line to its target and a ring around the target, with the target's name. Your own lines are solid and your teammates' are fainter.

When one shooter has several missiles out, the page doesn't label every one. It picks the one that will hit first and labels that. The others become small rings, and a "+N" on the label says how many more there are. Missiles flown by AI are never merged with each other.

If an air-to-air missile loses its lock, because of flares, notching or jamming, a ring shows where the target was and the line snaps and fades, with "LOCK LOST" next to it. A missile whose target was destroyed doesn't do this. If the same shooter locks that target again with another missile, the ring goes away.

MENU > Units > Missiles and bombs can hide air-to-air locks, air-to-ground locks and missiles that have no lock. Your own missile always stays.

For incoming missiles the map uses the list your cockpit warning already built. You see a big needle that blinks red and yellow, and a box beside it with the word MISSILE, the speed in km/h and an ETA in seconds. The ETA is the straight-line distance divided by the missile's speed. Under 10 seconds the blink gets faster. If several missiles arrive together, every one is shown, and if their boxes would overlap, the boxes stack while the needles stay where the missiles are. The speed and the ETA are extra information from the map, since your cockpit only gives a tone and arrows, so they have a switch under MENU > Warnings > Missiles.

---

## Who fired, jamming and other marks

All of these are in the menu (Warnings and Flying), each with its own switch, and the hover or long-press note of the switch says what it does.

**ATTACKER.** The aircraft that fired a missile at you gets a red ring and the tag ATTACKER, when it is on your map. The map only knows the shooter if your side tracks it. When the missile is gone, whether you evaded it, it missed or somebody shot it down, the ring stays for 30 more seconds. It dims like LAST POSITION does, follows the aircraft while your side still tracks it, and otherwise stays where it was last seen. Under the tag it says what fired and how long ago, for example `FS-20 Vortex · 12s ago`. Fair play hides it.

**Pulse.** Off by default. One soft glow along the screen edge when a missile starts coming at you (red) or when the jamming on you starts (yellow). It fades out in about a second and a half and never repeats, and there is no flashing. What was already there when the page opened doesn't pulse.

**Jamming.** The game's own map shows JAMMED on a unit whose radar is being jammed, with a line to the jammer. NOTacMap shows the same for the units your side can see: a JAMMED tag, and a line to the jammer when the jammer is on your map too. JAMMING instead of JAMMED means your own jammer is on that unit, but its radar still holds out, or it has no radar at all. The game's map shows nothing in that case. YOUR JAMMER ON shows while you are the one jamming (it goes out within a second of you stopping). YOU ARE JAMMED shows how strong it is when you are the target, and under it who jams you. RADAR DESTROYED shows on a unit whose radar was shot away. A destroyed radar can't wear the jamming off by itself, so without this tag it would stay JAMMED for good. All six are on by default. The radar tag is hidden by Fair play.

**Lost units.** A unit nobody on your side sees anymore stays where it was last seen, as a dark shape with a thin outline in its side's color. Planes turn into that shadow after 10 seconds, helicopters after 20, ground units and ships after two minutes, because they don't get far. Buildings never do. Old ones get paler, but they don't go away on their own. Zoomed in, the time is under the name, for example `2 min ago`, and the info card shows LAST SEEN at any zoom. The times come from the game. If you join a server that is already running, they can be off for units that were spotted before you came, because the game sends those with the server's clock. MENU > Units, Lost units as shadows, switches it off, and Fair play hides it.

**Info card.** Hover a unit with the mouse, or tap it on a touch screen, and a small card shows its name, type, side, and the distance and bearing from you. Speed, altitude and heading are shown for aircraft on your own side, and for enemy aircraft while your side has fresh info on them, the same as the game's own map tooltip. A tap or a click keeps the card open. A tap somewhere else or Esc closes it.

**Measuring tool (BRAA).** Press on a unit and drag. A line from it to the pointer shows bearing and range (`BR 059 / 44.9km`). Drag onto an aircraft and it reads like a BRAA call: bearing, range, altitude and aspect (`BRAA 033 / 45.0km / 5000m / HOT`). Aspect is the angle between where that aircraft flies and the line back to the unit you started from: HOT up to 30°, FLANK up to 70°, BEAM up to 120°, DRAG beyond. If your side hasn't seen that aircraft for a while you get the altitude it was last seen at, marked (old), and no aspect. By default it only stays while you hold and fades out 2 seconds after you let go, because a BRAA is only right at the moment you take it. MENU > Map, Line stays for, sets 1 to 5 seconds, or Stay: the line then stays until you tap or click empty map, press Esc, or start a new one, and it keeps measuring. An end on a unit follows that unit, an end on empty map stays on that spot. Dragging on empty map still moves the map. Idea and spec by Hollow-Ruin.

**LAST POSITION.** When you lose your aircraft (a crash, a shootdown or an ejection), your aircraft symbol stays where you were, with the tag LAST POSITION. It dims slowly while you wait, down to 30 percent over a minute. When you have an aircraft again it stays for 10 more seconds and fades, so you can see how far from the spot you are. A gap of under a second and a half in the data doesn't count as a loss, and neither does leaving an aircraft after a landing.

**Nuclear blast radius.** The radius comes from the game's own numbers, the same formula its shockwave uses: 13 times the cube root of the yield (the 250 kt GPO-N reaches 8.18 km). Rings are amber for your side and red for the enemy. While the weapon you have selected is nuclear and has ammo, a dashed ring with BLAST and the distance sits around your marked target, or around the impact point when it is an unguided bomb. A nuclear missile in the air gets a dashed ring too, around its target, or around you when it is coming at you (NUKE or ENEMY NUKE). Where one really went off, a solid ring stays for a minute and dims. The map only draws that ring when the game itself made its nuclear shockwave there, so a missile that was shot down or didn't explode gets none. Fair play keeps only the rings of your own side. The ring around your own marked target or impact point stays, since it is your own weapon.

**Bomb impact point.** With an unguided bomb selected, a white mark shows where it would land if you let it go now, with IMPACT, the distance and the time the bomb needs to fall, and a dotted line from you. It is worked out the way the cockpit's own bombing display does it (the same drag, the same steps, the same line cast), so it sits on the cockpit's pipper. It isn't shown with the gear down, with no bombs left, or when the bomb would not land within the cockpit's own limit. Around the mark an amber ring shows how far the bomb's blast and fragments reach, taken from the game's damage code (20 times the cube root of the yield). That's the furthest it can hurt, not the area where everything is destroyed. For a nuclear bomb the ring is the nuclear blast radius. Guided and glide bombs don't get a mark. Fair play leaves it on, because it is your own cockpit's information.

---

## Marked targets

These are the targets you marked with your own weapon station. Each gets an amber reticle. The first one, the one that fires first, is bolder and says `TGT:` before its name.

If the tracker loses a marked target, the reticle turns into a dashed spinning marker at the last place it was seen, with `LOST:`, the name and how old that is. It fades over about 20 seconds. That's where the game last showed it, not where it is now. When contact comes back, the marker snaps back with a short spin and flash. If you unmark the target, the marker goes.

---

## Weapon range

The weapon you have selected gets a dashed circle around you showing its range. Guns don't get one.

Once you mark a target, the circle turns into a cone along your heading. The width of the cone is the weapon's own limit for how far off the nose it can go, so different weapons draw different cones. The range is worked out by the game's own missile range calculation, using your speed and altitude and the target's, and it's refreshed about once a second, the same as the cockpit HUD. The distance is written just past the tip of the cone.

The static circle is gray-blue and the cone is orange. Both colors can be changed, and MENU > Flying > Weapon range can switch the whole thing off.

When a marked target is inside the cone, the map tells you in a few ways. Each has its own switch under MENU > Flying > Weapon range, and all are on by default. The cone is tinted. The brackets around the target close in. The range number lights up. One slow fade plays once when it enters, the only animation here, and it never repeats. Arrows show which way to turn when the target is in range but off to the side. A line shows how far is left until it is in range. A small chip counts how many of your marked targets are in range.

---

## Trails

Moving units leave a trail that fades out, 30 seconds long for units and 10 for missiles and bombs. Each trail is drawn in three steps, with the oldest part faintest. A parked unit never grows one.

MENU > Units has a list for trails with five switches: friendly aircraft, enemy aircraft, friendly missiles and bombs, enemy missiles and bombs, and ground units and ships.

---

## The menu

Everything you can set is behind MENU at the top right. On the left are the topics: Units, Map, Flying, Warnings, Style, Keys, Device and Stats. On a phone held upright the menu comes up from the bottom and the topics are two rows at its top. The search box at the top finds a switch by its name, for example "jam" for everything about jamming, from every topic at once. The ? next to it has the symbols, the help and a link to report a bug. Esc closes the menu (and first goes back from the color picker or clears the search).

Lists in the menu are folded. Opening one leaves the others as they are, so nothing moves away under your finger. A folded list says how much of it is on ("3 of 5 on"). Trails, Your radar, Weapon range, Enemy radar and Jamming have one switch for the whole list: off switches everything in it off and remembers how you had it, on brings that back. Many switches have a longer note: hold the mouse over it, or touch and hold it on a phone, and the note shows.

At the bottom right are three buttons that you need while flying: CENTER puts the view back on you, NORTH UP switches between north up and your heading up, and MAP LOOK goes through the map looks (Normal, Night and Low flying, see below). Everything is saved.

**Units.** At the top: All, Combat, Minimal and My choice. Combat reads the weapons on your own aircraft and ticks only what they can hit, and it follows your loadout, so a weapon you run out of drops out. When Combat is on, a second row picks All my weapons or Selected weapon. Minimal shows planes, helicopters, weapon range and missile trails. My choice goes back to the switches the way you set them.

All, Minimal and My choice are saved. Combat is not: when the map opens again, you are back on the switches you had before it, and you pick Combat again when you want it. While Combat hides something, the MENU button turns amber and says COMBAT, and a bar at the bottom of the map says what it shows and how many units are hidden, for example "air targets only · 14 hidden", with a SHOW ALL button that switches to All (your own switches stay under My choice). After a few seconds the bar shrinks to "COMBAT · 14 hidden" and stays like that until you leave Combat. Units outside the screen and ejected pilots are not counted. Until you select a weapon with ammo, Combat changes nothing and the bar does not show.

Fair play is under the presets, see the top of this page.

Then the lists. Unit types: Plane, Helicopter, Tank, APC, Radar, AA / SAM, Ship, Vehicle, Building and Ejected pilot, all on except the pilot, and Neutral units, which hides units that belong to neither side, whatever their type (the All preset turns it on again, Minimal and Combat leave it as you set it). Friendly AI: vehicles, buildings, ships and AI aircraft of your own side, all on. Switch them off when you only want to see what you are after. You, human pilots, missiles and airbases always stay, and no preset touches these, so switching Combat on and off does not bring the trucks back. Missiles and bombs: Air-to-air, Air-to-ground and No lock / other. Trails: the five switches from Trails above.

Names and info: "Pilot names" puts the pilot's name on teammates' missiles. "Real names" shows teammates' real Steam names. If you stream, turn it off: each teammate then gets a callsign from a fixed list for the session, and keeps it for as long as the page stays open. "Lost units as shadows" is explained further up. "Info card" is the card when you tap or hover a unit.

**Map.** Mission objectives, runway lines, grid, scale bar, distance rings (Off, all four, or one of them) and last position. Then the top of the map (North or Heading), the unit icons (NOTacMap's or the game's own) and meters or feet (Auto follows the unit setting in the game). At the bottom the measuring tool and how long its line stays.

Mission objectives are the ones your side has right now, the same list the game's own map shows, with the name the mission gives them. Each place gets a white circle, and above it the icon from the game's own map and what to do: DESTROY, CAPTURE, FIND or GO TO. A dashed circle is the size of the area, if it has one. Places of one objective that are close together share one marker. Objectives the mission keeps hidden are not shown.

**Flying.** Your radar and weapon range, each a list with its own switches, and the bomb impact point and nuclear blast radius.

Your own radar: a thin violet outline shows your radar's range number from the game, as a cone where it looks (30 degrees to each side on the Vortex, Ifrit and Revoker, 60 on the Medusa and the bombers) or a circle for an all-round radar. It is gone while your radar is off. Each time your radar scans (every 4 seconds on the planes in this game) the cone lights up once; a moving sweep can be picked instead. The range number is not a hard edge: the game scales detection with the target's size on radar, so a small fighter is only seen well inside the outline and a big bomber or ship near it, a target low over the ground later, and a plane with weapons or cargo earlier. An aircraft your radar just found gets a violet line from you and DETECTED for its first 3 scans, weaker each time, then a bracket; one off the screen gets its tag at the edge with name and distance. Ground units and ships your radar or eyes see get a bracket; close ones are grouped with a count, and brackets hide when you zoom far out. Only units that are on your map get a mark. Fair play hides the cone and the marks.

**Warnings.** Missiles (speed and ETA, who fired at you, the glow at the screen edge), enemy radar and jamming. Enemy radar: when an enemy radar looks at you, a line from it to you, like on the game's own map, in the game's colors: strong red while it is locked on you (4 s), yellow when it found you (2 s), faint when it only swept over you (1 s, can be switched off). These lines stay with Fair play, they are the game's own.

**Style.** Text size (Small, Normal, Large or X-Large, Large is the default; it scales the text on the map and in the menu), the dark outline behind text (on by default, it keeps labels readable over bright terrain) and Red text, which turns the green text, the grid and the menu red for the night. The page is dark with or without it.

Then the colors, sixteen of them, each a tile with its color: you and other players, friendly AI and buildings, enemy, your missile, teammate missile, missile lock, marked target, runway lines, weapon range, weapon range with a marked target, your radar, the three enemy radar warnings, water and the text on the map. A tile you changed says so. Tap one and the picker opens in its place: a honeycomb of colors with a row of grays, the standard color next to yours, boxes for hex and RGB, and Back to standard. The map shows the new color right away. Text on the map follows the game's own live HUD theme until you pick a color yourself.

**Keys.** For flying without the mouse you can set a key, or a button on your joystick, HOTAS or gamepad, for six things: Combat / All, zoom in, zoom out, the map look, center on you and north up / heading up. Press Set, click into the game, then press the key or button you want within 15 seconds (Esc cancels). Buttons are read through the game's own controller support, so no extra tool is needed. No key or button is set at first, so nothing clashes with the game's own bindings; pick one the game does not use. Setting them works on the game PC only; they are saved in the BepInEx config (section Keys), where the keyboard keys can also be changed by hand. The keys are read by the game, so they work while the game window has the focus, and nothing happens while you type in the chat. The Combat key goes back to the Combat you used last. Every open map follows the keys, unless you switch off "This device follows the keys" on that device, for example on a phone that should stay on Combat.

**Device.** Fullscreen, Rotate (phone and tablet: turns the page sideways while the phone stays upright), Open on a phone or tablet (only on the game PC, see Phone and tablet), and what the page does when it opens. Under "Performance and this tab": "Refresh rate when idle" is 5, 8, 12, 20 or 30 frames a second and 8 is the default; it goes up by itself while you pan, zoom or something is animating. "Sharp text and lines" draws at the screen's real pixel density. A phone gets up to three times, and the game PC is capped at two so it keeps its power for the game. It costs a bit more CPU. "Pause while the tab is hidden" is on, and I explain it further down. "Keep the screen on" only does something on a phone that uses the secure link. "Close this tab with the game" is on.

**Stats.** This life, this round and all time. Kills, assists, deaths and K/D, what you destroyed by type and by name, missiles shot down, friendly fire, best life and best round, K/D per plane and what killed you most; and what your own radar and eyes found: by type, how many were new for your team and how many your team destroyed afterwards (good estimates). Counted from the game's own kill credit and kill feed, so a kill is the one the game credits to you, an assist is a share of the credit, and only while the mod runs.

Stats also open by themselves, as a card of their own. With the game's scoreboard (Esc) a short card shows this round's kills, assists and deaths, this life and what your sensors found, with a button for everything; it closes with the scoreboard. When a round ends the full card opens with VICTORY in green or DEFEAT in red at the top, and stays until you close it. If the menu was open, it comes back after the card. Both can be switched off at the bottom of Stats. All-time numbers are kept apart for singleplayer and multiplayer in BepInEx/config/NOTacMap-stats.json, with a backup copy, and can be reset from Stats on the game PC.

Flight log (off by default): to help find problems, the mod can write one plain text file per flight to BepInEx/NOTacMap-logs, and keeps the newest 20. It is switched on, and off again part by part, in F1 > NOTacMap > Flight log, where a box says exactly what is written, how and where, with a button that opens the folder. It records: problems the mod runs into, once a minute how long the map update takes and the game's frame time, which screens opened the map (this PC or a numbered device, never an address), the controllers the game sees and the map keys, what your radar and eyes find (by unit type), radar warnings on you, radar on/off and jamming, errors inside the map page (also on a phone), and your map settings at the start of a flight. Every file ends with a line saying the flight ended normally; if it is missing, the game stopped unexpectedly. It never records player names, chat, server names, network addresses, the phone link's secret or pictures. Nothing is sent anywhere: to help, open the folder and drag the file of that flight into a GitHub issue or the NOTacMap discussion.

---

## Map looks

MAP LOOK at the bottom right, or a key, goes through three looks. Normal is the picture from the game. Night is dark, colored by height from deep green in the valleys to pale green on the peaks, with light and shadow. Low flying colors the ground by your own altitude: brown is higher than you, olive is less than 150 m below you (MENU > Flying, Close to the ground, sets it from 50 to 500 m), and dark green is lower than that. It follows you as you climb and descend: the colors crawl up and down the slopes with your altitude. They are about a second behind when you climb and much closer when you drop, so a hill doesn't look lower than you for long when it no longer is. That is drawn by the graphics chip. In a browser that can't do that, the colors change in steps of 1.5 seconds instead. Night and Low flying have height lines, every 400 m when zoomed out and down to every 50 m zoomed in (in feet 1000 down to 250), every fifth one stronger. A small box at the top left says what the colors mean, how far apart the lines are, and with a mouse the height of the ground under the pointer. The look is not in the menu, only on its button and its key.

The heights come from the game. The first time a page asks for them on a map, the mod measures the ground, a few milliseconds per frame for four to five seconds, and the button says "measuring" with how far it is. After that they are kept until the game closes. It measures one point every 80 to 160 m, so a single tower or a thin peak can be missing, and the lines are a bit soft. Keep looking out of the window: this is for finding a valley, not for clearing a ridge by a few meters.

---

## Help and the status line

The ? at the top of the menu lists every symbol, and has "How this works": a short guide with quick start, how to read the map, the map looks, the menu, the phone steps and what to check when something is wrong. With the game's icons on (Map > Unit icons), the symbols there are NOTacMap's own.

The status line says what's going on: `connecting...`, `LIVE` (with the number of friendly weapons in flight when there are any), `disconnected, retrying...`, `asleep (tab hidden)`, `reconnecting...`, `game closed, you can close this tab` or `showing the phone link`.

The colors of the HUD come from the game's live theme. Before a mission has loaded, the page uses a fallback palette and tells you so. It switches over on its own once the game's theme is there.

---

## Phone and tablet

This is off by default and works on your home network only.

When the page opens on the game PC it asks where you want to see the map, on this PC or on another device, with a "Remember my choice" box that is ticked by default, so you are only asked the first time. If you pick another device, the PC tab shows only a QR code and a link. It draws no map and keeps no connection open, so it costs no frame rate.

The first time you turn on access from other devices, a prompt says plainly what that opens up. Anyone who has the secret link can see where you and everyone else are, the connection is plain HTTP so it belongs at home and not on public wifi, and Windows may ask about the firewall.

MENU > Device > Open on a phone or tablet, which only the PC has, holds the switch, the Secure link switch, the QR code, New link, the QR screen and the setting for what the page does when it opens (ask me, show the map here, or show the phone link). The screen you get after picking "On another device" has the Secure link switch, New link and "Turn off access from other devices" too, next to the QR code, so you can set the link up without opening the menu. Turning access off there also sets the remembered choice back to "Ask me", so the next start does not turn it on again.

The QR code and the link stay hidden until you press "Show QR code and link". They hide again after two minutes, and when you leave that page of the menu or close it. That's on purpose. It keeps the code away from people next to you, and a code on screen can be hard for some people to look at.

New link makes a fresh secret and cuts off every device that had the old one. Deleting `LanToken` in the config and restarting does the same thing. Switching access off and on again keeps the same link. The QR screen is a big full-screen code and link, for a device that isn't in front of you.

You open the link, or scan the code, once on the phone. The phone keeps a cookie, so after that the page works without the secret in the address.

Only devices on a private network address are let in (192.168.x.x, 10.x.x.x, 172.16 to 31.x.x and 169.254.x.x), and only with the secret. Other websites can't read the map or change your settings. Each device gets three live streams, and the network can have 32 requests going at once, so one device can't take up the whole server.

If the PC changes network, access moves to the new address and the link on the map page updates. With no network at all, access waits until there is one.

Saving settings only works from the PC. A phone keeps its own display settings in its browser. The page is made for touch too: bigger buttons, and a menu that comes up from the bottom on a phone held upright and sits at the side when it is held sideways.

A web page may only keep a screen awake over HTTPS, and the normal link is plain HTTP on your home network. So on the normal link, set a longer screen timeout on the phone. On Android you can also turn on "Stay awake" in the developer options, which keeps the screen on while it charges. On an iPhone, set Auto-Lock to Never. The secure link below is the other way.

**Secure link (HTTPS, experimental).** In MENU > Device > Open on a phone or tablet (and on the screen you get after picking "On another device"), "Secure link" starts a second, encrypted address on port 8124, so it is a second port that Windows may ask about. The page on that link can keep the phone's screen on while the map is open (MENU > Device > Keep the screen on, on by default). The plugin makes its own certificate the first time, in the game, and names only the address of this PC in it. It is self-signed, so the phone's browser warns that it cannot check the certificate. The link is still encrypted, but the phone can't tell who it is talking to, which is fine at home as long as you only tap through on a link you got from your own PC. The menu also shows the SHA-256 fingerprint of the certificate, for a desktop browser that can show it. As far as I know, Chrome and Samsung Internet on Android don't show one, so on a phone there is nothing to compare. You will probably see the warning again later. The link still needs the secret, the same as the normal one, and the secure port is closed again when you switch access off or make a new link. The certificate and its private key are in `BepInEx/cache/https-cert.pfx` on your PC and nowhere else. The file is protected only by a fixed password that is in the source code, so anyone who can read your BepInEx folder can use the key. It is renewed by itself when the address changes or has under 30 days left. The file stays where it is if you go back to an older version, and you can delete it. The secure link is new: it has had no outside security review yet, and I have not run it for hours or with a phone that goes to sleep. It is off by default, and I have only tried it with Chrome and Samsung Internet on Android so far, not with Safari or Firefox. Testing it from outside is still welcome: other browsers, a phone that goes to sleep and wakes up, a long session, and above all someone who knows TLS taking a look at the code. Tell me in the Discussions tab or open an issue. With `HttpsOnly` set to true in the config, other devices can only use the secure link and the plain link refuses them (this PC is not affected).

Don't forward the port. Anything forwarded to the PC (router port forwarding, WSL2, `netsh portproxy` or a reverse proxy) looks like it comes from the PC itself, and that never needs the secret.

---

## Settings and the config file

What you change in the menu goes into `settings.json` next to the plugin, and a phone keeps its own copy. If a later version changes a default, the old file is brought forward.

A few things live in `BepInEx/config/com.bigloude.notacmap.cfg` instead (or press F1 if you have the Configuration Manager). Every entry has a plain description.

| Entry | Default | What it does |
|---|---|---|
| Server > Port | 8123 | The port of the map page. Takes effect the next time the game starts. |
| Server > UpdateInterval | 0.2 | Seconds between updates, so 5 a second. |
| Server > AutoOpenBrowser | true | Opens the page when the game starts. |
| Server > AllowLan | false | Access from other devices. The switch under MENU > Device keeps it in step. |
| Server > LanAddress | empty | The network address to use. Found by itself when empty. |
| Server > LanToken | empty | The secret in the link. Made the first time you turn on access from other devices. If you write your own, use letters, digits, - and _, at least 16 characters. |
| Server > HttpsEnabled | false | The secure link. The switch under MENU > Device keeps it in step. |
| Server > HttpsPort | 8124 | The port of the secure link. |
| Server > HttpsOnly | false | With the secure link on, other devices can only use that one. |

---

## How light it is

The plugin builds one snapshot five times a second on the game's main thread and turns it into text on another thread, straight into a reused buffer so it makes little garbage for the game to clean up. If building takes more than 8 ms, a line appears in the log, at most once every 15 seconds. Flags that aren't set are left out, which keeps the data small on a busy server. The map icons of the Game setting are cut out of the game's textures in small steps, and not at all on a frame that is already slow.

When no page is connected, the plugin builds nothing. A hidden tab hangs up after ten seconds and reconnects when you look at it again. The page redraws slowly while nothing moves and speeds up while you pan, zoom or something animates. If the page is still reading the last update when the next one is ready, the next one is skipped instead of piling up. Every connected page is written to on its own, so a phone that stops answering can't hold up the PC. If it stays stuck for 5 seconds it is dropped, and the page reconnects by itself.

---

## Things to know

Grid references follow the offsets the game gives each map (80,000 meters each way on the standard maps, 120,000 across on the wide naval map). I checked them against the cockpit on two maps. If one map ever disagrees with your cockpit, please tell me which.

Unit types come from names plus the base type. An unknown modded aircraft shows as a plane. A modded helicopter shows as a helicopter when the game's own pilot type says so.

Marked targets are only yours. Sharing them would need two copies of the mod to talk to each other directly, and that's on the README's list of possible add-ons.

The normal phone link isn't encrypted. It's plain HTTP on your home network. The secure link is encrypted, but its certificate is the plugin's own, which is why the browser warns.

If Windows won't let the game listen on the network, the page and the log both say so, and the map keeps working on the PC.

Enemy missiles that your cockpit warning hasn't picked up yet are still drawn as a missile needle, just without the speed and ETA box. No unit filter hides them, the same as the incoming ones. Fair play does hide them. The speed and the ETA on the box are worked out by the mod from the missile's position, the cockpit itself only gives a tone and arrows.

The blast radius of a nuclear weapon and the reach of an ordinary bomb come from the game's own damage code, the impact point from the cockpit's own bombing display. The map shows what the game uses, I haven't measured real damage. The graphics card of one test PC hung in heavy explosion scenes. That was the driver and not this mod, and a newer driver is the first thing to try if it happens to you.
