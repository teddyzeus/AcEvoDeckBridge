# AcEvoDeck Bridge

Free, open-source Windows program (MIT license) that connects **Assetto Corsa EVO** to the **AcEvoDeck** Stream Deck plugin. It reads the game's shared memory, read-only, and presses the keyboard keys you assigned in the game when you press a Stream Deck key. The protocol is documented and open: you can write your own client.

> Independent project, not affiliated with, endorsed by or supported by KUNOS Simulazioni, 505 Games or Elgato. Names are used only to say what the program works with.

**User manual** (plugin, keys, dials, settings, troubleshooting): [English](https://github.com/teddyzeus/AcEvoDeckBridge/blob/main/docs/manuel/MANUAL.md) · [Français](https://github.com/teddyzeus/AcEvoDeckBridge/blob/main/docs/manuel/MANUEL.md)

**On Windows 11, read this first:** [Smart App Control can block the bridge](#windows-11-smart-app-control).

## Status

Version 0.2.5. The first public version was 0.2.4.

| | |
|---|---|
| **Tested in the game** (Early Access, December 15 to 23, 2026, more than fifteen cars, from the Golf GTI Mk1 to the Ferrari SF25) | reading the shared memory: driving data, car settings and what each car allows; TC, ABS, brake bias, EBB, engine map, performance mode, ERS (except the deployment map), DRS and wipers; a target value for TC, ABS, brake bias and EBB; ignition, starter, pit limiter, headlights (pop-up ones too), flash, rain light, indicators, hazard lights, horn, cameras and looks; the key assignment assistant |
| **Tried in the game, effect not confirmed yet** | ERS deployment map and differentials: keys sent, change not confirmed yet; ESC: tried on one car (Golf 8 GTI Clubsport), no effect, perhaps because its key was not assigned in the game |
| **Tested with the built-in demo only** | TC Cut (no car we tried lets us change it) |
| **Not tested yet** | online sessions, other versions of the game |

Replays cannot be told apart in the game data: started from the main menu, a replay looks like the menu; started from the pause menu, it looks like the pause. Either way, the bridge sends nothing.

Feedback is welcome in the [issues](https://github.com/teddyzeus/AcEvoDeckBridge/issues).

## Install

Requirements: Windows 10 or 11, 64-bit. Nothing else to install.

1. On the [releases page](https://github.com/teddyzeus/AcEvoDeckBridge/releases), download `AcEvoBridge-0.2.5-win-x64.zip` and `SHA256SUMS.txt`. Your browser may say the file is not commonly downloaded: choose to keep it.
2. Optional but recommended: check the zip. In PowerShell, in the download folder:

   ```powershell
   Get-FileHash .\AcEvoBridge-0.2.5-win-x64.zip -Algorithm SHA256
   ```

   The result must be the first line of `SHA256SUMS.txt` (upper or lower case does not matter). If it differs, do not run the program: download it again.
3. Extract the zip into a folder of your choice, for example `Documents\AcEvoDeck Bridge`. It contains `AcEvoBridge.exe`, this guide, the license and the changelog.
4. Start `AcEvoBridge.exe`. **Windows SmartScreen will probably say "Windows protected your PC"**: the program is not signed, because a code signing certificate is a paid yearly service. If the SHA-256 matched and you trust this project, choose *More info*, then *Run anyway*. Windows remembers it for this file. If you would rather not, you can [build it yourself](#build-it-yourself).

   **Blocked, with no *Run anyway*?** See [Smart App Control](#windows-11-smart-app-control).
5. A small window says that the bridge is running, with the status of the game and of the Stream Deck. You can close it: the bridge keeps running, as an icon near the clock, sometimes hidden behind the `^` arrow. To see the window again, double-click the icon or start the program again. To quit, right-click the icon.

To check which version you have: right-click the icon (first line), or look at the file's *Properties*, *Details* tab.

| Icon | Meaning |
|---|---|
| grey | game closed |
| orange | game running, commands refused (menu, pause, another window in front…) |
| green | ready |
| purple | key assignment assistant active |

Right-click the icon for the version, the status, the last refusal, the window, the configuration, the log, **start with Windows** (off by default, also in the window) and quit. Started with Windows, the bridge does not open its window. The icon, the window, the console window and the log are in French when Windows is in French, in English otherwise.

Guide en français : [docs/installation-fr.md](docs/installation-fr.md).

## Windows 11: Smart App Control

Smart App Control is a Windows 11 protection that blocks unsigned programs. **If it is on, it blocks the bridge**, because the bridge is not signed. Unlike SmartScreen, it offers no *Run anyway* and no exception for a single program.

- **Check it**: Windows Security > App & browser control > Smart App Control settings.
- **It is off**: nothing to do.
- **It is on**: the only way to run the bridge is to choose **Off** on that page. This lowers the protection of the whole computer, not just for the bridge: it is your choice.
- **To turn it back on**: an up-to-date Windows 11 lets you do it in the same place, without reinstalling Windows.

## Set up the keys

The game has no official way to receive commands, so the bridge presses keyboard keys. **Each control must have the same key in the game and in the bridge.** The bridge never changes the game's settings: you assign the keys yourself.

1. Start Assetto Corsa EVO **without** administrator rights, otherwise Windows blocks the keys.
2. In the game, open the Controls menu and use the **keyboard** column.
3. For each control you want on your Stream Deck, assign the suggested key below. Already have a key there? Keep it, and choose the same one in the plugin or in the configuration file.
4. On track, **offline**, try each key. "No effect" means the two keys are different.

| Control | Suggested key |
|---|---|
| TC − / + | Ctrl+Shift+1 / 2 |
| TC Cut − / + | Ctrl+Shift+3 / 4 |
| ABS − / + | Ctrl+Shift+5 / 6 |
| ESC − / + | Ctrl+Shift+7 / 8 |
| EBB − / + | Ctrl+Shift+9 / 0 |
| Brake bias rear / front | Ctrl+Numpad − / + |
| Engine map − / + | Ctrl+Shift+K / L |
| Performance mode − / + | Ctrl+Shift+O / P |
| ERS recharge − / + | Ctrl+Shift+F / G |
| ERS deployment − / + | Ctrl+Shift+T / Y |
| ERS heat charging | Ctrl+Shift+H |
| ERS overtake | Ctrl+Shift+B |
| DRS | Ctrl+Shift+D |
| Pit limiter | Ctrl+Shift+S |
| Differential, power − / + | Ctrl+Shift+Delete / Insert |
| Differential, coast − / + | Ctrl+Shift+End / Home |
| Ignition | Ctrl+Shift+I |
| Starter | Ctrl+Shift+J |
| Lights − | Ctrl+Shift+C |
| Lights + | Ctrl+Shift+A |
| Headlight flash | Ctrl+Shift+U |
| Horn (hold) | Ctrl+Shift+F12 |
| Rain light | Ctrl+Shift+Z |
| Retractable headlights | Ctrl+Shift+N |
| Indicator left / right | Ctrl+Shift+F10 / F11 |
| Hazard lights | Ctrl+Shift+E |
| Wipers − / + | Ctrl+Shift+W / X |
| Cameras: driving, free onboard, track, helicopter, onboard | F1, F2, F3, F5, F6 |
| Look left / back / right (hold) | Ctrl+Numpad 4 / 5 / 6 |

**Check F1 to F6 first**, the only suggested keys without Ctrl: if your game already uses one of them for something else, pressing the Stream Deck key would trigger that instead. Choose another key in both places.

A configuration file written by an older version keeps its keys: the bridge never replaces them. Before 0.2.3, ignition, starter, hazard lights, rain light and lights + were single letters (I, J, E, R, A).

The configuration is `%USERPROFILE%\AcEvoDeck\bridge.json`, created on first start, in English, with a comment naming each control. Save the file and the keys are active immediately. `""` means no key; `"commandsEnabled": false` makes the bridge read-only.

**Windows blocks the bridge and offers no way to run it?** Smart App Control is on: see [Smart App Control](#windows-11-smart-app-control).

## Set up the plugin

The essentials are below. Every key, dial, option and message is in the [user manual](https://github.com/teddyzeus/AcEvoDeckBridge/blob/main/docs/manuel/MANUAL.md).

1. Install the AcEvoDeck plugin in the Stream Deck app: from the Elgato Marketplace, or by double-clicking the `.streamDeckPlugin` file. Its 14 actions appear in the actions list, under "AcEvoDeck". Supported devices: the 15-key Stream Deck and the XL, and, with their dials, the **Stream Deck +** and the **Stream Deck + XL**: seven of the actions also go on a dial (aids, brake bias, engine map, performance mode, ERS, differentials, wipers, headlights, indicators, ignition key). The dials have been tried on a real Stream Deck +, not on a + XL.
2. Install the profile: it comes with the plugin, and Stream Deck offers, when the plugin is installed, the **AcEvoDeck** profile (15 keys), **AcEvoDeck XL**, **AcEvoDeck +** (Stream Deck +: four pages of 8 keys and 4 dials) and **AcEvoDeck + XL** (the XL pages, with 6 dials per page). An existing AcEvoDeck profile is never replaced: the new one is added next to it. The profile is enough to get started.
3. For a key of your own: drag an AcEvoDeck action onto a key, or click an existing key. Its settings appear below; the bridge must be running, the game can be closed.
4. In these settings: the **Function**, the **Role** (+ key, − key, value only, target value…) and the **keyboard key**, the same as in the game. *Change*, then press the key; or *Recommended*; or a key from **F13 – F24**. The choice is saved in the bridge configuration and applies to every key that does the same thing.

   <img src="docs/images/panneau-reglage-en.png" width="376" alt="Settings of a TC + key: function, role, − and + keyboard keys">
5. **The key assistant**, in the settings of the Status key: *Start*, then in the game, Controls menu, select a box in the keyboard column, and press the Stream Deck key. Its combination is sent once and the game stores it. It stops by itself after 5 minutes; the bridge icon is purple meanwhile.

   <img src="docs/images/panneau-etat-en.png" width="376" alt="Settings of the Status key: key assistant and settings shared by all keys">
6. **Settings shared by all keys**, at the bottom of every panel: commands allowed or not, units, **Language**, and **Bridge port** (18766). Only change it if `port` was changed in the bridge configuration: the same value on both sides.
7. **The AcEvoDeck Icons pack** is included in the plugin. The top of the settings panel offers it until you answer (*Install AcEvoDeck Icons* or *No thanks*), and the *Install AcEvoDeck Icons* button stays at the end of the settings shared by all keys. A click hands the pack to Stream Deck, which installs it, or asks you to confirm. It is also a free product of its own on the Elgato Marketplace.

## Privacy

- The bridge listens on your own computer only (`127.0.0.1`, port 18766). Web pages are refused.
- It sends nothing over the Internet: no account, no statistics, no update check.
- It writes two things, in `%USERPROFILE%\AcEvoDeck`: its configuration, and a log kept for 7 days. If you tick "start with Windows", it also adds one value to your user's Windows startup list, and removes it when you untick it.

## What it does not do

- It does not modify the game, its files or its settings, and does not inject anything into it.
- It does not write to the game's memory; it only opens the shared memory the game publishes, read-only.
- It does not drive: no steering, throttle, brake, clutch or gear change.
- It does not act on its own: a command always starts with a key press on your side, only while the game is the active window. A target value (for example "TC 4") takes several key presses, is offline only, and stops at the first surprise.
- Outside driving, nothing is sent, except by the key assignment assistant, which you start yourself and which stops after 5 minutes.

## Online

We make **no promise** that simulated key presses are accepted online. Read the rules of the server, league or event first: they prevail. If in doubt, do not use commands online; `"commandsEnabled": false` keeps the display and cuts every command.

## Try it without the game

```powershell
.\AcEvoBridge.exe --demo
```

Three fake cars react to the commands. No key is sent and no configuration is written. `--help` lists the options.

## Build it yourself

With the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0):

```powershell
dotnet test bridge
```

```powershell
dotnet publish bridge/src/AcEvoBridge -p:PublishProfile=autonome
```

The second command writes `bridge/publication/AcEvoBridge.exe` and its SHA-256. Your SHA-256 may differ from the published one.

To build the same download package as the releases (versions checked, tests, executable, zip and `SHA256SUMS.txt` in `bridge/publication/`), with Node.js 22 or later:

```powershell
node scripts/package.mjs
```

Every push is built and tested by GitHub Actions ([workflow](.github/workflows/build.yml)). A `v*` tag also builds the package and attaches it to a draft release, which a maintainer checks before publishing it.

- [Protocol](protocol/PROTOCOLE.md) (in French), with a [JSON schema](protocol/schemas/protocole-v1.schema.json) and [examples](protocol/exemples/)
- [Developer notes](bridge/README.md) (in French)
- [Changelog](CHANGELOG.md)

This repository is generated from the project's working repository: please open an issue rather than a pull request.

## Uninstall

Untick "start with Windows" if you ticked it, quit the bridge, then delete the folder where you extracted it and the `%USERPROFILE%\AcEvoDeck` folder.

## License

[MIT](LICENSE). The "AcEvoDeck" name, its icon, the Stream Deck plugin and the user manual with its pictures (`docs/manuel/`) are not covered by this license. The executable includes the .NET runtime: see [third-party notices](THIRD-PARTY-NOTICES.md).
