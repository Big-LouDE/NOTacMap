# NOTacMap

A live tactical map for Nuclear Option, for a second monitor. A BepInEx plugin reads game state and serves it to a page in your browser. Nothing to calibrate or set up per map.

A second-screen map for Nuclear Option. Made first for HOTAS pilots: it follows your aircraft by itself, so you don't need the mouse during a flight. It also works for anyone who wants more information on a second monitor, a tablet or a phone. Works in multiplayer. Tested on official and community servers. It only shows what your own game already knows and sends nothing to the server.

## Features

- Opens in your browser when the game starts (can be turned off), and closes itself when the game does if the browser allows it. Double-click the map for fullscreen
- Live position, tracked units, airbases and waypoints, with an icon per unit type (the ? in the menu lists them). Units are matched by name, mods included, and anything unknown gets a fallback shape. Icons rotate for your aircraft, helicopter, missiles and bombs
- Teammates, AI/structures and enemies each get their own color, and every map color is editable under MENU > Style, from a honeycomb palette or with RGB and hex values
- Incoming-missile warnings with speed and ETA, from the same RWR detection as the cockpit. Friendly missiles in flight are shown for everyone, labeled with the pilot
- Marked targets get an amber reticle, which turns into a spinning "LOST" marker if you lose contact
- Missile locks show as a pink line and ring. With several missiles out, the closest one gets the label and the rest are small rings (+N). If a missile loses its lock on an aircraft, a ring shows where it was and the line snaps
- Weapon range ring: a circle at your weapon's base range that turns into a cone along your heading once you mark a target. The range matches the cockpit HUD. When a marked target is inside the cone the map tells you: a tinted cone, closing brackets, arrows to turn and the distance still to go
- Mission objectives like on the game's own map, with a circle, the game's icon and what to do there
- Presets, including a Combat view that reads your weapons and shows only what they can hit. The AI of your own side can be hidden separately (Friendly AI). Distance rings and a scale bar. Units in meters or feet, or following the game
- Who fired at you (ATTACKER, kept for 30 seconds after the missile is gone), jamming like the game's own map (JAMMED, the line to the jammer, YOUR JAMMER ON, RADAR DESTROYED) and a JAMMING tag on what your own jammer is on, an info card on tap or hover, and LAST POSITION where you crashed, were shot down or ejected
- Nuclear blast radius from the game's own numbers, and for unguided bombs the impact point, meant to match the cockpit's pipper, with a ring for the blast
- The map can turn so that your heading is up. The icons can be the game's own, and the sea follows the coast in the Water color and carries on past the map's edge
- Fair play: one switch that hides what your cockpit doesn't show you
- Your radar: a thin violet outline of your radar's range from the game, a cone or a circle, that lights up each time your radar really scans. Aircraft your radar just found get a line and DETECTED for a few scans, then a bracket, and enemy radars on you show as the game's own warning lines
- Stats: this life, this round and all time, with kills, assists, deaths, K/D per plane and what your sensors found. It opens by itself when a round ends and with the game's scoreboard (Esc)
- Map keys for flying without the mouse: Combat or All, zoom in and zoom out on any key, or on a joystick, HOTAS or gamepad button (F1 > NOTacMap > Keys). On a PlayStation controller touchpad swipes work too, with Raw Input picked as the input method in the game's control options
- Measuring tool: press on a unit and drag for bearing and range to the pointer. Over an aircraft it reads like a BRAA call, with altitude and aspect (hot, flank, beam, drag). It fades out after you let go, or stays until you tap again
- Map looks: Night colors the ground by height, Low flying shows in brown what is higher than you, both with height lines. Switched with the MAP LOOK button or a key, the heights are measured in the game the first time on a map
- Keys or HOTAS buttons for Combat / All, zoom, the map look, center and north up. An optional pulse (off by default) lights the screen edge once when a missile starts coming at you
- Runway approach lines, and fading trails behind moving units. You pick which kinds of trails show, and the grid can be switched off too
- MENU (top right) has every setting, sorted by topic, with a search. CENTER, NORTH UP and MAP LOOK sit at the bottom right. Saved to a `settings.json` next to the plugin. A dark outline on text keeps labels readable over the terrain. The ? in the menu explains the symbols and the settings. Heads up if you stream: teammates' real Steam names are shown on the map by default. Switch off Real names under MENU > Units and they get random callsigns instead.
- The background map comes from the game's own pictures of the map, so any map works. Pan, zoom out to the whole map, and a button to recenter on you
- Optional LAN mode to open the map on a phone or tablet on your home network. Off by default, touch works. An experimental secure link (HTTPS) lets the phone keep its screen on
- Light on frame rate: redraws slowly when idle, speeds up when you pan or zoom, and sleeps while the tab is hidden

Want the details? [FEATURES.md](https://github.com/Big-LouDE/NOTacMap/blob/master/FEATURES.md) explains each feature and setting.

## Install

Install with r2modman or the Thunderstore app. The map page opens in your default browser when the game starts. Drag it to your second monitor. To stop that, set `Server > AutoOpenBrowser` to false in the BepInEx config and open `http://127.0.0.1:8123/` yourself. Use that address and not `localhost`: some browsers (Firefox often) reach `localhost` by a route the game's web server doesn't answer, and you get "Bad Request (Invalid host)".

Requires BepInEx 5, which the mod manager installs for you.

## Phone or tablet

Off by default. To open the map on another device on your home network:

1. Start the game. The map page on your PC first asks where you want to see the map. Pick "On another device".
2. The first time, a prompt says what that opens up. Confirm it. On the next screen you can switch on the experimental Secure link, then press "Show QR code and link". Open the link, or scan the code with the camera, on the other device once. The phone remembers the link afterwards.
3. If Windows asks about the firewall, allow it on private networks only.

"Remember my choice" is ticked by default, so you are only asked the first time. Untick it if you want to be asked every time.

Once access from other devices is on, it stays on after a restart until you switch it off. Picking "On this PC" does not turn it off. MENU > Device > Open on a phone or tablet has the switch and the setting for what the page does when it opens. The QR code and the link stay hidden until you press "Show QR code and link", and hide again after 2 minutes. While the PC tab is on that screen it draws no map and keeps no connection open. You can also set `Server > AllowLan` in the config; the switch keeps that value in step.

Only devices on a private network address (192.168.x.x, 10.x.x.x, 172.16 to 31.x.x or 169.254.x.x) are accepted, and they need the secret in the link. The New link button there makes a new link and cuts off every device that has the old one. Deleting `LanToken` from the config and restarting the game does the same. Switching access off and on again keeps the same link.

Anyone who has the link can see your map, and the normal connection isn't encrypted, so use it at home and not on public wifi. Don't forward the port (router port forwarding, WSL2 or `netsh portproxy`, a reverse proxy): anything forwarded to this PC looks like it comes from the PC itself and needs no secret. Saving settings only works from the PC, so a phone keeps its own display settings.

If Windows won't let the game listen on the network, the page and the log say so, and the map keeps working on the PC.

**Keeping the screen on.** A web page may only keep a screen awake over HTTPS, and the normal link is plain HTTP on your home network. So on the normal link, set a longer screen timeout on the phone. On Android you can also turn on "Stay awake" in the developer options, which keeps the screen on while it charges. On an iPhone, set Auto-Lock to Never.

**Secure link (experimental).** That page has a "Secure link (HTTPS)" switch, and so has the screen you get after picking "On another device". It starts a second address on a second port (8124) with a certificate the plugin makes itself, and the page on that link keeps the phone's screen on. The phone's browser warns that it cannot check the certificate, because the plugin makes it itself. The link is still encrypted. Only tap through on a link you got from your own PC. As far as I know, Chrome and Samsung Internet on Android don't show a certificate fingerprint, so there is nothing to compare on the phone. You will probably see the warning again later. The certificate and its private key are in `BepInEx/cache/https-cert.pfx` on your PC. The file is protected only by a fixed password that is in the source code, so anyone who can read your BepInEx folder can use the key. It is off by default, it has had no outside security review yet, and I have only tried it with Chrome and Samsung Internet on Android so far. Testing it from outside is still welcome: other browsers (Safari, Firefox), a phone that goes to sleep and wakes up, and a long session. Someone who knows TLS taking a look at the code would help most. Tell me in the Discussions tab or open an issue.

## How it works

The plugin runs inside the game and starts a local HTTP server (`http://127.0.0.1:8123/` by default). Only this PC can reach it, unless you turn on LAN access (see Phone or tablet). It only reads data your client already has, and never asks the game server for anything extra or sends networked commands. Marked targets and locks only show what the game's own tracker knows. Other websites can't read it or change your settings. The page is a single HTML/JS file that connects over Server-Sent Events and draws on a canvas.

## Troubleshooting

**The page says "Bad Request (Invalid host)".** Open `http://127.0.0.1:8123/` and not `localhost`. Some browsers (Firefox often) reach `localhost` over a route the game's web server doesn't answer. Since 1.2.2 the mod opens the right address by itself, so this only happens if you typed `localhost` or run an older version.

**The page doesn't load at all.** Check that the game is running. If you changed the port in the config, restart the game and use the new port. If something else already uses the port (the NOX mod uses 8111), pick a free one with `Server > Port` in `BepInEx/config/com.bigloude.notacmap.cfg`. The game has to be restarted for a new port to apply.

**The page loads but says "disconnected, retrying".** The game closed, or it is still starting up. The page connects by itself as soon as the game is back.

**The phone can't open the link.** Both devices need to be on the same wifi, and the access switch under MENU > Device has to be on. If Windows asks about the firewall, allow it on private networks. The link changes when the PC changes network, and "New link" cuts off the old one, so open it again and scan the current code.

**Where is the log?** In `BepInEx/LogOutput.log` in the game folder. The lines with NOTacMap say what the mod is doing and why a request was turned away. It never contains your phone link.

## Feedback and bugs

Found a bug? Open an issue on GitHub: https://github.com/Big-LouDE/NOTacMap/issues (it needs a free GitHub account). Say what you did and what you expected. If something broke, add the NOTacMap lines from `BepInEx/LogOutput.log`.

Have an idea or a question? Start a discussion on the [Discussions page](https://github.com/Big-LouDE/NOTacMap/discussions). If you found a security problem, please report it privately, as described in [SECURITY.md](https://github.com/Big-LouDE/NOTacMap/blob/master/SECURITY.md). If you want to change the code, read [CONTRIBUTING.md](https://github.com/Big-LouDE/NOTacMap/blob/master/CONTRIBUTING.md) first.

## About this project

Claude helped out here and there while I was building this, mostly to make sense of how the game's code works.

Source: https://github.com/Big-LouDE/NOTacMap

## Credits / third-party components

- [BepInEx](https://github.com/BepInEx/BepInEx) (LGPL-2.1): mod loader
- [Newtonsoft.Json](https://github.com/JamesNK/Newtonsoft.Json) (MIT): JSON serialization
- [Share Tech Mono](https://fonts.google.com/specimen/Share+Tech+Mono) by Carrois Type Design (SIL Open Font License 1.1): the letters on the map, cut down to the characters it needs
- [Mirage](https://github.com/MirageNet/Mirage) (MIT): referenced read-only against the game's own networking types, not redistributed

No in-game assets are bundled. The background map is captured from the game's own terrain texture on your machine each time the plugin loads, and is never stored.

## License

MIT
