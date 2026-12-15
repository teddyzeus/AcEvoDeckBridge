# AcEvoDeck Bridge

Free, open-source Windows program (MIT license) that connects **Assetto Corsa EVO** to the **AcEvoDeck** Stream Deck plugin. It reads the game's shared memory, read-only, and presses the keyboard keys you assigned in the game when you press a Stream Deck key. The protocol is documented and open: you can write your own client.

> Independent project, not affiliated with, endorsed by or supported by KUNOS Simulazioni, 505 Games or Elgato. Names are used only to say what the program works with.

## Status

Version 0.2.2, early version.

| | |
|---|---|
| **Tested in the game** (Assetto Corsa EVO 0.10.1, Early Access) | reading the shared memory: driving data, car settings and what each car allows; one command, TC + |
| **Tested with the built-in demo only** | every other command, key combinations, target values, the key assignment assistant |
| **Not tested yet** | online sessions, other versions of the game |

Feedback is welcome in the [issues](https://github.com/teddyzeus/AcEvoDeckBridge/issues).

## Install

Requirements: Windows 10 or 11, 64-bit. Nothing else to install.

1. On the [releases page](https://github.com/teddyzeus/AcEvoDeckBridge/releases), download `AcEvoBridge-0.2.2-win-x64.zip` and `SHA256SUMS.txt`. Your browser may say the file is not commonly downloaded: choose to keep it.
2. Optional but recommended: check the zip. In PowerShell, in the download folder:

   ```powershell
   Get-FileHash .\AcEvoBridge-0.2.2-win-x64.zip -Algorithm SHA256
   ```

   The result must be the first line of `SHA256SUMS.txt` (upper or lower case does not matter). If it differs, do not run the program: download it again.
3. Extract the zip into a folder of your choice, for example `Documents\AcEvoDeck Bridge`. It contains `AcEvoBridge.exe`, this guide, the license and the changelog.
4. Start `AcEvoBridge.exe`. **Windows SmartScreen will probably say "Windows protected your PC"**: the program is not signed, because a code signing certificate is a paid yearly service. If the SHA-256 matched and you trust this project, choose *More info*, then *Run anyway*. Windows remembers it for this file. If you would rather not, you can [build it yourself](#build-it-yourself).
5. No window opens: the bridge is an icon near the clock, sometimes hidden behind the `^` arrow.

To check which version you have: right-click the icon (first line), or look at the file's *Properties*, *Details* tab.

| Icon | Meaning |
|---|---|
| grey | game closed |
| orange | game running, commands refused (menu, pause, another window in front…) |
| green | ready |
| purple | key assignment assistant active |

Right-click the icon for the version, the status, the last refusal, the configuration, the log, **start with Windows** (off by default) and quit. The icon is in French when Windows is in French, in English otherwise; the log file is in French.

Guide en français : [docs/installation-fr.md](docs/installation-fr.md).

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
| Ignition | I |
| Starter | J |
| Lights − | Ctrl+Shift+C |
| Lights + | A (single key) |
| Headlight flash | Ctrl+Shift+U |
| Rain light | R |
| Retractable headlights | Ctrl+Shift+N |
| Indicator left / right | Ctrl+Shift+F10 / F11 |
| Hazard lights | E |
| Wipers − / + | Ctrl+Shift+W / X |
| Cameras: driving, free onboard, track, helicopter, onboard | F1, F2, F3, F5, F6 |
| Look left / back / right (hold) | Ctrl+Numpad 4 / 5 / 6 |

**Check the single keys (A, E, I, J, R, F1 to F6) first**: if your game already uses one of them for something else, pressing the Stream Deck key would trigger that instead. Choose another key in both places.

The configuration is `%USERPROFILE%\AcEvoDeck\bridge.json`, created on first start. Save the file and the keys are active immediately. `""` means no key; `"commandsEnabled": false` makes the bridge read-only.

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

[MIT](LICENSE). The "AcEvoDeck" name and the Stream Deck plugin are not covered by this license. The executable includes the .NET runtime: see [third-party notices](THIRD-PARTY-NOTICES.md).
