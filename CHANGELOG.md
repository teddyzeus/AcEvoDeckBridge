# Changelog

## 0.2.5

- A small window now opens when you start the bridge: it says the bridge is running, shows the status of the game and of the Stream Deck, and has the "start with Windows" box. Closing it does not quit the bridge, which stays near the clock.
- Starting the program again while it is running shows that window instead of a "cannot open port" error. Double-clicking the icon, or *Show window* in its menu, does the same.
- Started with Windows, the bridge does not open the window (new `--background` option). If you ticked "start with Windows" in 0.2.4, the entry is updated the first time you start 0.2.5 from the same folder.
- The icon's menu is sharp on enlarged displays (150 %, 200 %).

## 0.2.4

First public version: a free Windows program that connects Assetto Corsa EVO to the AcEvoDeck Stream Deck plugin.

- Reads the game's shared memory, read-only: driving data, car settings and what each car allows.
- Presses the keyboard keys you assigned in the game, only while you drive with the game in front, and checks the effect in the game data when there is one.
- An icon near the clock, optional start with Windows, a demo without the game (`--demo`).
- Not signed: Windows SmartScreen may show a warning, and Smart App Control blocks it. The README explains what to do and how to check the download.
- Not tested online yet. TC Cut has only been tried in the demo; ESC was tried in the game on one car, without effect (its key was perhaps not assigned in the game).

Changes since 0.2.3, which was never released:

- The help (`--help`), the option errors, the console window and the log are in English, or in French when Windows is in French, like the icon. The `message` text of the protocol replies stays in French (protocol v1 unchanged).
- The program has its own icon, a steering wheel, in Explorer and in the Task Manager.
- Retractable headlights: the bridge reads whether they are raised, and whether the car has them. The command is now a `toggle`, checked after each press.
- ERS overtake is now a held key (`press` / `release`, 30 s at most): the game only keeps it on while its key is down.
- New command: horn, Ctrl+Shift+F12 by default. A configuration file that already exists has no key for it: add `"horn": "Ctrl+Shift+F12"`, or set it from the Stream Deck key.
- The configuration file created on first start is in English for everyone, comments and control names included, whatever the language of Windows. A file that already exists is never rewritten: it keeps its French comments, and the plugin can still change its keys.
- Performance mode: in the demo, the mode name now follows its value, as in the game (the SF25 shows PUSH only at 0; the other names are made up for the demo). The log adds the name the game shows after each performance mode command, for example `0 -> 1. [SPORT]`.

## 0.2.3 (not released)

Prepared, never released. Changes since 0.2.2, after the first tests on track:

- Suggested keys: no single letters any more. Ignition Ctrl+Shift+I, starter Ctrl+Shift+J, hazard lights Ctrl+Shift+E, rain light Ctrl+Shift+Z, lights + Ctrl+Shift+A. An existing configuration keeps its keys.
- Brake bias target value: the target is the game's fraction (0.552 for 55.2 % front), compared within 0.0001, up to 50 presses (10 %). The demo uses the game's 0.2 % step.
- Status in the guides: what has been tested in the game on December 15, 2026; replays look like the menu or the pause, and nothing is sent.

## 0.2.2 (not released)

Prepared, never released.

- Download package: `AcEvoBridge-0.2.2-win-x64.zip` (executable, guides, license, changelog) with `SHA256SUMS.txt`.
- The icon near the clock is in English, or in French when Windows is in French. The log stays in French.
- Version shown in the icon menu, in the file properties, and by `AcEvoBridge.exe --version`.
- The last refusal in the icon menu now gives its reason.
- Builds and tests on GitHub Actions; a version tag prepares a draft release.

## 0.2.1 (not released)

Prepared for publication, never released.

- Reads Assetto Corsa EVO's shared memory, read-only: driving data, settings and what each car allows.
- 48 key slots for 34 controls, each with a suggested key; refuses what the car does not have, and checks the effect in the game data when there is one.
- Keys chosen from the plugin, target value (offline only), key assignment assistant.
- Icon near the clock, optional start with Windows (off by default), demo without the game.
- Single executable for 64-bit Windows, with its SHA-256.
