# AcEvoDeck — Manual

AcEvoDeck puts **Assetto Corsa EVO** (ACE) on your Stream Deck: live telemetry on the keys, and your car's settings at your fingertips (driver aids, brakes, engine, ERS, lights, cameras…), **only when the car has them**.

> Plugin version: 1.0.0. Functions marked **to be checked** have been checked without the game, but not yet in it.
> The icons in this manual are the ones shown on the keys today: colour warning lights (headlights, rain light, indicators, hazards, flash, pop-up headlights, wipers, TC, ABS), colour setting icons and white pictograms, each on the dark background of the key; for the keys that the plugin draws itself (displays, cameras, menus, levels), the picture is the whole key.
> The pictures show the plugin in English: with the Language setting on English, the keys read as in this manual. French version of this manual: [`MANUEL.md`](MANUEL.md).

The manual has two parts. **Part 1** gets you driving: install, read a key, use the supplied profile, use the dials of a Stream Deck +. **Part 2** is the reference: every action, every function, every option of the settings panel, every state and every message, with the control to assign in ACE.

**Contents**

**Part 1 — Getting started**

1. [Get started in 5 minutes](#1-get-started-in-5-minutes)
2. [Reading a key](#2-reading-a-key)
3. [The supplied profile, page by page](#3-the-supplied-profile-page-by-page)
4. [Dials (Stream Deck + and + XL)](#4-dials-stream-deck--and--xl)
5. [Setting up a key: the essentials](#5-setting-up-a-key-the-essentials)
6. [Lite edition](#6-lite-edition)
7. [FAQ and troubleshooting](#7-faq-and-troubleshooting)

**Part 2 — Reference**

- [R1. How to read the reference](#r1-how-to-read-the-reference)
- [R2. The settings panel, field by field](#r2-the-settings-panel-field-by-field)
- [R3. Setting roles](#r3-setting-roles)
- [R4. States shared by all keys](#r4-states-shared-by-all-keys)
- Actions, in the order of the Stream Deck list: [R5. Status](#r5-status) · [R6. Driving](#r6-driving) · [R7. Ignition and engine](#r7-ignition-and-engine) · [R8. Traction control](#r8-traction-control) · [R9. Brakes](#r9-brakes) · [R10. Single-seater](#r10-single-seater) · [R11. Engine and drivetrain](#r11-engine-and-drivetrain) · [R12. Lighting](#r12-lighting) · [R13. Race](#r13-race) · [R14. Lap times](#r14-lap-times) · [R15. Fuel](#r15-fuel) · [R16. Tyres](#r16-tyres) · [R17. Camera](#r17-camera) · [R18. Utilities](#r18-utilities)
- [R19. Menu pages, levels and folder keys](#r19-menu-pages-levels-and-folder-keys)
- [R21. All messages](#r21-all-messages)
- [R22. Controls to assign in ACE](#r22-controls-to-assign-in-ace)
- [R23. Dials, function by function](#r23-dials-function-by-function)

---

# Part 1 — Getting started

## 1. Get started in 5 minutes

AcEvoDeck has two parts: the Stream Deck **plugin** and the **bridge**, a small Windows program that reads the game's data and sends it commands as keyboard keys. It changes neither the game nor its settings.

| # | Step | Details |
|---|---|---|
| 1 | Download and start the bridge | Free, on its [releases page](https://github.com/teddyzeus/AcEvoDeckBridge/releases): download the zip, extract it, start `AcEvoBridge.exe`; nothing to install. The program is not signed: Windows may show a warning, or block it if Smart App Control is on ([what to do](#7-faq-and-troubleshooting)). A small window says the bridge is running; you can close it, the bridge keeps running. It lives in an **icon near the clock** (sometimes behind the `^` arrow): grey = game closed, orange = game running but commands refused, green = ready, purple = assistant active. Double-click the icon, or start the program again, to see the window. Right-click: status, **Show window**, **Start with Windows** (unticked at first), **Quit**. |
| 2 | Install the plugin | Its **14 actions** appear in the actions list under "AcEvoDeck", sorted by theme ([R2](#r2-the-settings-panel-field-by-field)); seven of them also go on a dial ([§4](#4-dials-stream-deck--and--xl)). The profiles and the **AcEvoDeck Icons** pack come with it (step 3, and the pack below this table). |
| 3 | Add the profile | The profiles come **with the plugin**: when it is installed, Stream Deck offers the **AcEvoDeck** profile (15 keys), **AcEvoDeck XL**, and, for the devices with dials, **AcEvoDeck +** (Stream Deck +) and **AcEvoDeck + XL** (Stream Deck + XL). An existing AcEvoDeck profile is never replaced: the new one is added next to it. |
| 4 | Start ACE | **Without** administrator rights, otherwise Windows blocks the keys. Take a car on track, **offline** to begin with. The **Status** key (Views folder) turns to **READY** and the car's name. |
| 5 | Assign the keys in ACE | A command only works if the same keyboard key is assigned in ACE (**Controls** menu, **keyboard** column). The easiest way: **the key assistant** (below). Full list: [R22](#r22-controls-to-assign-in-ace). Start with the ones you use. |
| 6 | Try it | On track, ACE in front, press a key. If the value or the light changes, the game did get the command. **NO EFFECT** = the assignment needs another look. |

The plugin speaks the language of Stream Deck. To choose English or French, use the **Language** setting of any key ([R2](#r2-the-settings-panel-field-by-field)).

**The AcEvoDeck Icons pack** is included in the plugin: 291 icons in the style of the keys, for your own keys, with any plugin or hotkey. The first time you open the settings of a key, the top of the panel offers it: **Install AcEvoDeck Icons** or **No thanks**. The offer is shown until you answer it, then never again. The **Install AcEvoDeck Icons** button stays at the end of the settings shared by all keys ([R2](#settings-shared-by-all-keys)); it says **Installed.** once the pack is in Stream Deck. A click hands the pack to Stream Deck, which installs it, or asks you to confirm; the icons then appear in the icon library of the key editor. Nothing is installed without your click. The pack is also a separate free product on the Elgato Marketplace.

**The key assistant** (Status key, in the Stream Deck software):

1. Click the **Status** key, then **Start** under the key. It turns purple with the time left; the other keys show the combination they will send.
2. In ACE, Controls menu, select a box in the keyboard column.
3. Press the Stream Deck key: its combination is sent once, and ACE stores it.

For **Ignition and engine**, which sends two controls, each press sends in turn the ignition key, then the starter key; the key shows the one it is about to send.

It stops by itself after 5 minutes, or with **Stop**. You always do the assigning: the plugin never touches your configuration.

---

## 2. Reading a key

What a key shows **always comes from the game**, never from the press: if you change a setting on the wheel, the key follows.

### Colours

| Colour | Meaning | Examples |
|---|---|---|
| **Green** | active, ready, better | engine running, low beam on, indicator on (green light and green frame, blinking), DRS available or open, faster delta, READY |
| **Amber / orange** | attention | shift up, low fuel, pit limiter on, starter held, SWITCH OFF?, REIMPORT PROFILE |
| **Red** | critical or refused | rev limiter, fuel for less than 1 lap, hazards on (red light and frame, blinking) and rain light on (red light and red frame), slower delta, refusal banner |
| **Blue** | setting possible, value reached | target value reached (blue background), high beam, flash while pressed (blue light and blue frame), wipers running (light blue) |
| **Purple** | key assistant active; best lap; DEMO mode | |
| **Grey** | off, absent, or no data | greyed "—": nothing to show for now |

### Marks and messages

| You see | Meaning |
|---|---|
| Brief **green** frame | the change was read back in the game: done |
| Brief **grey** frame | command sent; the game does not say whether it worked (cameras, look) |
| Small **bent arrow ↵** top right | "enter": the key opens a page (Menu key of an aid or of brake bias, folder of the profile) |
| Small **straight arrow →** top right | "one way": the game does not report the state of this function |
| Crossed-out keyboard (amber) | no keyboard key chosen for this command (on Ignition and engine: for the command expected now, ignition or starter) |
| Grey padlock + **FIXED** | the car has this setting but does not let you change it (on a Menu key, the padlock is top left) |
| Crossed-out icon + **ABSENT** | the car does not have this function; the key stays in place, greyed out |
| Black padlock on a white disc | command reserved for the full version (Lite) |
| Target ring | "target value" key: it goes to a precise value |
| **Crossed-out** target ring, greyed levels | online session: levels are disabled |
| Pause symbol, faded key | game paused: last values kept |
| **MAX** / **MIN** | the car's limit is reached, nothing is sent. Performance mode: the name of the mode (PUSH…) takes the place of the word |
| Orange **NO EFFECT** banner | the command went out but nothing changed: key not assigned in ACE, or ACE running as administrator |
| Orange **REVERSED** banner | the - and + keys are swapped in ACE |
| Red **OFFLINE ONLY** banner | target value refused online; use + and - |
| **PAGE ?** | the menu page does not exist on this device: a Stream Deck other than the 15-key, the XL and the + XL; the **AcEvoDeck +** profile of the Stream Deck + has no menu pages either |
| **REIMPORT PROFILE** (orange, 3 s) | the menu page did not come up: the profile shown comes from an older version, without the menu pages (aid pages, Brake bias page). Import the AcEvoDeck profile again |

The full list of messages is in [R21](#r21-all-messages).

### Automatic return

A menu page (TC, ABS, TC Cut, ESC, EBB and Brake bias) **closes by itself 2 s after the last press** and goes back to where it was opened (the home page, or the folder). Never during a setting in progress, nor with a finger down; a message is read in full before the return. A press on the top-left key of the page ("↩") goes back at once.

**From a folder**, each command or setting key has a **"Back to home after"** setting: **Never** (the default), or **1 to 10 s**. After the last press on a key that has it, the plugin goes back to the home page of the AcEvoDeck profile, which **closes the folder**. The delay waits for a target value or a command to finish, and for a message to be read; a new press starts it again. Displays do not use this setting. In the supplied profile, it is set to **2 s** on the command and setting keys of the **Tyres and chassis** folder, and nowhere else. On a key placed in **your own profile**, the return opens the home page of the AcEvoDeck profile, not yours.

### Online

In an online session, **one press = one command**: + and - work, and so does each click of a dial, but **target values** (levels, brake bias targets) are refused, and so is the short push of a dial that goes to a value (reference value; wipers off and resume). Holding a dial to store its value still works. If the game does not say whether the session is online, AcEvoDeck behaves as online. *Not yet checked in an online session.*

<img src="images/etats/en/8-valeur-cible-assistant.png" width="760" alt="Target value, refusals and assistant">

---

## 3. The supplied profile, page by page

Pictures: Porsche 911 GT3 Cup, 15-key Stream Deck. The profile has five folders; they are Stream Deck pages: the **↩** key top left goes back to the home page. What each key does is in Part 2 (links in the text).

### Home

<img src="images/ecrans/en/gt3-00-home.png" width="520" alt="GT3 Cup home page">

| | C1 | C2 | C3 | C4 | C5 |
|---|---|---|---|---|---|
| **R1** | Headlights | Speed | Gear | Engine speed | Fuel |
| **R2** | ABS menu | TC menu | Brake bias menu | 📁 Tyres and chassis | Ignition and engine |
| **R3** | 📁 Views | 📁 Single-seater | 📁 Race GT | 📁 Controls | Pit limiter |

**Ignition and engine** handles the whole start on one key: a press switches the ignition on, a held press starts the engine, two presses switch it off ([R7](#r7-ignition-and-engine)). The **pit limiter** is just below it, and is also in Race GT, Timing and Single-seater.

Menu keys and folders are recognised by their small **↵** arrow top right: a press opens a page. Folder icons, without text:

| <img src="images/dossiers/chassis.png" width="56"> | <img src="images/dossiers/views.png" width="56"> | <img src="images/dossiers/single.png" width="56"> | <img src="images/dossiers/race.png" width="56"> | <img src="images/dossiers/signals.png" width="56"> |
|---|---|---|---|---|
| Tyres and chassis (wheel and damper) | Views (camera) | Single-seater (single-seater seen from above) | Race GT (flag) | Controls (headlight, wiper, horn) |

In Race GT, the **Timing** sub-folder has the icon <img src="images/dossiers/chrono.png" width="40"> (stopwatch).

Same page, other looks: the SF25 (TC and ABS absent, greyed out) and the 911 Turbo 3.6 (964, ABS fixed).

<img src="images/ecrans/en/sf25-00-home.png" width="380" alt="SF25 home page"> <img src="images/ecrans/en/964-00-home.png" width="380" alt="964 home page">

### Aid menu pages (TC, ABS, TC Cut, ESC, EBB)

Opened by the **menu** keys: TC menu and ABS menu (home), TC Cut menu and ESC menu (Tyres and chassis, Race GT), EBB menu (Single-seater). The five pages share the same layout. Brake bias also has its menu page, with targets in % instead of levels (further down). Every key of these pages: [R19](#r19-menu-pages-levels-and-folder-keys).

<img src="images/ecrans/en/gt3-01-menu-tc.png" width="520" alt="TC menu page">

| | C1 | C2 to C5 |
|---|---|---|
| **R1** | value of the aid (press: back) | levels 0, 1, 2, 3 |
| **R2** | + | levels 4, 5, 6, 7 |
| **R3** | - | levels 8, 9, 10, 11 |

- The current level is **lit in blue**. A press on a level goes there step by step (offline only).
- On the **EBB** page, the twelve levels go from **1 to 12**, as the game's banner counts from 1 ([R9](#r9-brakes)).
- Above 11 (TC 12 on the GT3 Cup): the "11" key carries a small "+"; get there with **+**.
- Aid **absent** on the car: the menu key is greyed out and a press says **ABSENT** without opening the page.
- Aid **fixed** (ABS of the 964): the page opens, all greyed out, the current value lit in grey.

<img src="images/ecrans/en/964-02-menu-abs.png" width="380" alt="964: fixed ABS"> <img src="images/ecrans/en/sf25-05-menu-ebb.png" width="380" alt="SF25: EBB page">

Opened from a folder (Tyres and chassis, Single-seater, Race GT), a menu **goes back to that folder**; opened from the home page, it goes back to the home page.

### Brake bias menu page

<img src="images/ecrans/en/gt3-06-menu-brakeBias.png" width="520" alt="Brake bias menu page">

Opened by the **Brake bias menu** key (home page: disc and calliper, live front share, ↵ mark). Same layout as the aid pages: top left the **front share** (press: back to home), below it **Front bias** (+) and **Rear bias** (-), then twelve **targets from 49 to 60 %** (front share; blue = target reached). It goes back to the home page by itself, like the aid pages. On the 964, everything is **FIXED**.

### 📁 Tyres and chassis

<img src="images/ecrans/en/gt3-07-chassis.png" width="520" alt="Tyres and chassis folder">

ABS, TC, TC Cut and ESC menus, differential (coast and power, + and -), tyre pressures and temperatures, brake temperatures. Its command and setting keys (the differential; on the XL, brake bias + and - as well) are set to **"Back to home after 2 s"**: 2 s after the last press, the folder closes and the home page comes back. The menus open their page, then come back to this folder.

### 📁 Views

<img src="images/ecrans/en/gt3-08-views.png" width="520" alt="Views folder">

The five cameras, the three looks (held), the **Status** key, speed and gear.

### 📁 Single-seater

<img src="images/ecrans/en/sf25-09-single.png" width="520" alt="Single-seater folder, SF25">

ERS deployment and recharge, engine map, performance mode (+ and -), EBB menu, DRS, ERS heat charging (MGU-H), ERS overtake, **ERS charge**, pit limiter. The page to use with the SF25; on a GT car, everything is greyed out except the pit limiter. The performance mode **+** key (top) goes towards the most aggressive mode (PUSH on the SF25), and its gauge fills up towards it ([R10](#r10-single-seater)).

### 📁 Race GT

<img src="images/ecrans/en/gt3-10-race.png" width="520" alt="Race GT folder">

To drive a GT car without leaving the page. Top: tyre and brake temperatures, fuel, pit limiter (in the corner). Middle: the **Timing** folder, left indicator, hazards, right indicator, gear. Bottom: the TC Cut, ESC, TC, ABS and brake bias **menus**; after a setting, the menu page goes back to Race GT, not to the home page.

#### 📁 Timing (in Race GT)

<img src="images/ecrans/en/gt3-11-chrono.png" width="520" alt="Timing sub-folder">

Best lap, current lap, last lap, then range, laps, gear, delta, fuel, and at the bottom tyres, brakes, position, headlights, pit limiter. The top-right key is free for you. Back returns to Race GT.

### 📁 Controls

<img src="images/ecrans/en/gt3-12-signals.png" width="520" alt="Controls folder">

Top: gear, speed, engine speed and **horn**. Middle: ignition and engine, left indicator, hazards, right indicator, wipers +. Bottom: flash, headlights, rain light, pop-up headlights, wipers -.

### Stream Deck XL

The XL repeats the 15-key layout as is in the top left, then adds three columns on the right and one row at the bottom.

<img src="images/ecrans/en/xl-gt3-00-home.png" width="520" alt="XL home page"> <img src="images/ecrans/en/xl-gt3-01-menu-tc.png" width="520" alt="XL TC page">

- **Home**: in addition, delta, position, **Status** (top right), range, lap times, flash, indicators, hazards, laps, tyres, brakes, look left and right.
- **Aid menu pages**: the five aid menu keys (to move from one aid to another; the one of the page shown has an orange frame), the **Brake bias menu** (R2 C8), brake bias + and -, pit limiter, **levels 12 to 15**, and at the bottom gear, engine speed, fuel and delta.
- **Brake bias page**: targets from **45 to 70 %**, then speed, gear and delta; no menu keys, the room goes to the targets.

<img src="images/ecrans/en/xl-gt3-06-menu-brakeBias.png" width="520" alt="XL Brake bias page">

---

## 4. Dials (Stream Deck + and + XL)

The **Stream Deck +** (4 dials, 8 keys) and the **Stream Deck + XL** (6 dials, 36 keys) have dials, each with a small screen above it. AcEvoDeck uses them: one dial per setting, with its screen drawn in the style of the keys (colour icon, frame of the setting's colour, value, gauge between the car's limits).

> The dials have been tried and approved on a real **Stream Deck +**. The **Stream Deck + XL** and its supplied profile have only been checked on the plugin's test bench, not on a real device.

### Putting a function on a dial

There is no new action: **seven of the 14 actions also go on a dial**. Drag one of them onto a dial; its **Function** menu then only offers the functions that have a dial:

| Action | Functions on a dial (the first one is the default) |
|---|---|
| **Traction control** | TC, TC Cut, ESC |
| **Brakes** | ABS, Brake bias, EBB |
| **Single-seater** | ERS deployment, ERS recharge, Performance mode |
| **Engine and drivetrain** | Engine map, Differential: power, Differential: coast |
| **Lighting** | Headlights, Indicators |
| **Utilities** | Wipers |
| **Ignition and engine** | Key (the only one: no Function menu) |

The other actions (Status, Driving, Race, Lap times, Fuel, Tyres, Camera) stay on the keys. The settings of a dial: [R2](#the-settings-of-a-dial); every function: [R23](#r23-dials-function-by-function).

### Gestures

Three gestures: **rotate** (clicks to the right or to the left), **push** (short or held), **touch the screen**.

- The screen shows **what the game says**, never what you asked for: change a setting on the wheel, the dial follows.
- **Nothing is sent without a gesture.**
- **One click = one step**, never accelerated.
- **Right = "+"** everywhere: more help, brake bias towards the front, next mode. One exception, the **performance mode**: right = **more aggressive** (below).
- **Touching the screen** of a setting, an ERS, the wipers or the key **does nothing**: a finger looking for the dial while driving changes nothing. Only the headlights (rain light) and the indicators (back to the middle) use it.
- Stream Deck shows what each gesture does in the help of the dial (for a setting: rotate "Adjust", push "Reference value (hold: store it)"); the dial's settings say the same in a help line ([R2](#the-settings-of-a-dial)).

### Turning a setting: the click queue

On a setting (TC, TC Cut, ESC, ABS, brake bias, EBB, engine map, performance mode, ERS, differentials, wipers, headlights), the clicks go into a queue:

1. Each click moves an **aimed value** by one step, within the car's limits. The screen shows the **game's value in large type**, and the aimed value in small type ("→ 8") with a ▲ mark under the gauge, until they meet.
2. **One command at a time**: the next one leaves once the previous one has been read back in the game. One click = one command, **online too**.
3. Turning the other way brings the aimed value back; when it is equal to the game's value again, the queue stops.
4. The aimed value is never more than **10 steps** ahead of the game (2 % for brake bias): further clicks are ignored, never amplified.
5. At the car's limit, a click sends nothing and the screen shows **MAX** or **MIN** for 2 s in place of the limits; it never wraps round.
6. The queue stops at the first command that does not go through (NO EFFECT, a refusal…), and when ACE leaves the foreground or the bridge is lost; the bottom of the screen says why.

*How fast the queue goes depends on how fast the game reads a step back: to be checked in the game.*

<img src="images/cadrans/en/tc.svg" width="200" alt="TC dial"> <img src="images/cadrans/en/repartition.svg" width="200" alt="Brake bias dial"> <img src="images/cadrans/en/mode.svg" width="200" alt="Performance mode dial">

*TC 9 on the GT3 Cup; brake bias 55.6 % front (FR), 44.4 % rear (RR); performance mode PUSH on the SF25, gauge full.*

### The reference value (push)

On the dial of an aid, of brake bias, of the engine map, of the performance mode or of a differential, the push does two things:

- **Hold for 1 s**: the current value becomes the **Reference value** of this dial, and the screen shows it for 2 s ("REF. 8"). Nothing is sent to the game, so this also works online.
- **Short push**: goes back to the reference value, step by step, **offline only**; a second push during the run stops it. Online, the screen shows **OFFLINE ONLY**.

So find your setting while driving, hold the dial, and one push brings you back to it.

<img src="images/cadrans/en/reference-memorisee.svg" width="200" alt="Value stored"> <img src="images/cadrans/en/reference-absente.svg" width="200" alt="No value stored yet">

*Dial held: TC 8 is stored. Short push with nothing stored: hold the dial to store.*

Without a reference value, a short push sends nothing and the screen shows **HOLD = STORE** for 2 s. Turning the dial while pushing cancels the push. The value is kept in the dial's settings, where you can also type it; it is the same for every car. The ERS dials and the wipers use the push for something else (below).

### Performance mode: right is more aggressive

The game numbers the modes from the **most aggressive (0: PUSH on the SF25, SPORT+ on a road car)** to the gentlest. On AcEvoDeck, up and right go **towards the most aggressive mode**: a click to the right goes towards PUSH, the gauge fills up towards it, and at each end the **name of the mode** takes the place of MAX and MIN (a mode without a name: a greyed arrow pointing the way that is blocked). The **+** and **-** keys work the same way ([R10](#r10-single-seater)). The reference value is the game's number (0 = the most aggressive).

### Indicators: the stalk

A dial turns endlessly and has no spring: the position of the stalk is **read from the game**, never remembered by the plugin.

| Game | Position read |
|---|---|
| Left on, right off | **L** (left) |
| Right on, left off | **R** (right) |
| Neither, or both (hazards) | **middle** |

| Gesture | From L | From the middle | From R |
|---|---|---|---|
| One click to the right | **middle**: switches the left one off | **R**: switches the right one on | nothing (end stop) |
| One click to the left | nothing (end stop) | **L**: switches the left one on | **middle**: switches the right one off |
| Two clicks to the right, in one turn | R: left off, then right on | R | nothing |
| **Touch the screen** | **middle** | nothing | **middle** |
| **Push** | hazards (on / off) | hazards | hazards |

- "Back to the middle" = **one click towards the centre**, as you would bring a stalk back; touching the screen is a shortcut to stop.
- An end stop sends nothing: a second click to the right **never** switches the right indicator off.
- Hazards on: turning still acts on the indicators; the game decides.
- Each switch is read back in the game; without effect, **NO EFFECT**.
- The lit arrow blinks green **in step with the keys**; hazards: a red triangle in the centre, blinking. Below, a small lever shows L, middle or R.

*What the game does is to be checked: going straight from one indicator to the other; both indicators read as on while the hazards are on.*

<img src="images/cadrans/en/comodo-droite.svg" width="200" alt="Indicators dial, right indicator on"> <img src="images/cadrans/en/comodo-warnings.svg" width="200" alt="Indicators dial, hazards on">

*Right indicator on; hazards (the lever is in the middle).*

### The key

| Gesture | Ignition off | Ignition on, engine stopped | Engine running |
|---|---|---|---|
| One click to the **right** | switches the ignition on | starts: the starter runs until the engine runs (5 s at most) | nothing |
| One click to the **left** | nothing | switches the ignition off | first click: **SWITCH OFF?** in amber (3 s), nothing is cut; a second click within 3 s switches the ignition off |
| **Held push** | **IGNITION FIRST** | starter while you hold | **ENGINE RUNNING** |
| Touch the screen | nothing | nothing | nothing |

The screen shows a barrel **OFF · ON · START**, the key pointing at the position read, and a word: **OFF**, **IGNITION**, **STARTER**, or **ENGINE** in green. As on the Ignition and engine key, the key is always there: the game does not say whether a car has an ignition. Unlike the key, one click to the left switches the ignition off with the engine stopped: on a key barrel, that is the expected gesture.

*To be checked in the game: if the starter launched by a click does not start the engine, the starter will only be on the held push.*

<img src="images/cadrans/en/cle-off.svg" width="200" alt="Key dial, ignition off"> <img src="images/cadrans/en/cle-moteur.svg" width="200" alt="Key dial, engine running"> <img src="images/cadrans/en/cle-couper.svg" width="200" alt="Key dial, switch off?">

*Ignition off; engine running; first click to the left.*

### Headlights, wipers, ERS

- **Headlights**: rotate = mode (off, low beam, high beam), with end stops, no wrapping. Each direction has its own control in ACE: assign **both** *Alterner feux +* and *Alterner feux -*, otherwise turning left does nothing (**NO EFFECT**); **held push** = flash (blue headlight while held); **touch the screen** = rain light, if the car has one (small red drop top right when it is on). The screen writes the positions **OFF · LOW · HIGH**, the one read lit.
- **Wipers**: rotate = level; **push** = stop (level 0), then a second push starts them again at the last level ("resume 1"), offline only. One box per level, the level read lit.
- **ERS deployment**: rotate = deployment map; **held push** = **overtake**, the whole screen amber while it is on. **ERS recharge**: rotate = recharge map; **push** = **heat charging** (MGU-H) on or off, small green bolt when on. Both show the **battery charge** across the bottom (green, orange below 30 %, red below 10 %).

<img src="images/cadrans/en/phares-croisement.svg" width="200" alt="Headlights dial, low beam"> <img src="images/cadrans/en/essuie-glaces.svg" width="200" alt="Wipers dial, level 1"> <img src="images/cadrans/en/ers-deploiement.svg" width="200" alt="ERS deployment dial"> <img src="images/cadrans/en/ers-depassement.svg" width="200" alt="ERS deployment dial during overtake">

*Low beam; wipers at level 1; ERS deployment; the same during overtake.*

### Lite

The rule of the Lite applies **function by function and gesture by gesture**: the screen always shows the value; a reserved gesture shows **"Available in AcEvoDeck"** for 3 s and sends nothing. A **padlock** sits top right of the screen as soon as one gesture of the dial is reserved.

| Dial | Rotate | Push | Touch |
|---|---|---|---|
| Aids, brake bias, engine map, mode, differentials | padlock | padlock | nothing |
| ERS (both) | padlock | padlock (overtake, MGU-H) | nothing |
| Wipers | **yes** | **yes** (stop, resume) | nothing |
| Headlights | **yes** | **yes** (flash) | padlock (rain light) |
| Indicators | **yes** | **yes** (hazards) | **yes** |
| Key | **yes** | **yes** | nothing |

<img src="images/cadrans/en/lite-reserve.svg" width="200" alt="Reserved gesture in the Lite">

### The supplied profiles

**AcEvoDeck +** (Stream Deck +): four pages of 8 keys and 4 dials. The key bottom right opens the next page; **↩** top left goes back to the previous one. The indicators are always on dial 4, except on Single-seater (the SF25 has none). This profile has **no menu pages**: a Menu key placed on it says **PAGE ?**.

| Page | Dial 1 | Dial 2 | Dial 3 | Dial 4 | Keys, top row | Keys, bottom row |
|---|---|---|---|---|---|---|
| 1 · Aids (home) | TC | ABS | Brake bias | Indicators | Status, Speed, Ignition and engine, Pit limiter | Fuel, Position, Current lap, → Single-seater |
| 2 · Single-seater | ERS deployment | ERS recharge | Engine map | Performance mode | ↩, DRS, ERS charge, ERS heat charging | Speed, Current lap, Delta, → Road |
| 3 · Road | Headlights | Wipers | Key | Indicators | ↩, Rain light, Flash, Hazards | Pit limiter, Speed, Fuel, → Advanced aids |
| 4 · Advanced aids | TC Cut | ESC | EBB | Brake bias | ↩, Driving view, Onboard view, Track camera | Look left, Look behind, Look right, Helicopter |

**AcEvoDeck + XL** (Stream Deck + XL): the keys are those of the **AcEvoDeck XL** profile, page for page ([§3](#stream-deck-xl)), the ninth column left free for you; the menu pages work as on the XL. Six dials per page, the **indicators always on dial 6**, under the right hand, except on Single-seater:

| Page | Dial 1 | Dial 2 | Dial 3 | Dial 4 | Dial 5 | Dial 6 |
|---|---|---|---|---|---|---|
| Home, and the menu pages, Views, Race GT, Timing | TC | ABS | Brake bias | Headlights | Wipers | Indicators |
| Single-seater | ERS deployment | ERS recharge | Engine map | Performance mode | Brake bias | EBB |
| Tyres and chassis (advanced aids) | TC Cut | ESC | EBB | Differential: power | Differential: coast | Indicators |
| Controls (start) | Key | Headlights | Wipers | Engine map | Performance mode | Indicators |

The key dial is on Controls, not on the home page, where the Ignition and engine key already is. The Lite has the same profiles, with padlocks.

---

## 5. Setting up a key: the essentials

1. Drag an **AcEvoDeck** action onto a key, or click an existing key: its settings appear below (the bridge must be running; the game can be closed).
2. Choose the **Function** (or the **Display**) in the menu, then, for a setting, its **Role**: value only, + key, - key, target value, menu.
3. For a command, check the **keyboard key**: it must be the same as in ACE's Controls menu. The **Recommended** button sets the plugin's key.

The 14 actions, every field and every choice are described in [R2](#r2-the-settings-panel-field-by-field), and each function in its own section ([R5](#r5-status) to [R18](#r18-utilities)). On a dial, the settings are shorter: [§4](#4-dials-stream-deck--and--xl) and [R23](#r23-dials-function-by-function).

**Examples**

| I want… | Action | Settings | Reference |
|---|---|---|---|
| a "TC 4" key | Traction control | Function: Traction control (TC); Role: Target value; Target value: 4 | [R8](#r8-traction-control) |
| the EBB on the home page of a single-seater | Brakes | Function: EBB; Role: Menu | [R9](#r9-brakes) |
| brake bias to 55.2 % in one press | Brakes | Brake bias; Target value; 55.2 (front share, steps of 0.2) | [R9](#r9-brakes) |
| back to home 3 s after a setting, in a folder of your own | the key's action | Back to home after: 3 s | [R2](#r2-the-settings-panel-field-by-field) |
| ABS + alone, outside the menu pages | Brakes | ABS; + key | [R9](#r9-brakes) |
| the pit limiter on another page | Race | Function: Pit limiter | [R13](#r13-race) |
| an earlier fuel alert | Fuel | Orange below: 5; Red below: 2 | [R15](#r15-fuel) |
| go back one headlight mode | Lighting | Function: Headlights, previous mode | [R12](#r12-lighting) |
| the whole plugin in French | any of them | Language: Français | [R2](#r2-the-settings-panel-field-by-field) |
| a brake bias dial that goes back to 56 % when pushed | Brakes, on a dial | Function: Brake bias; Reference value: 56 (or hold the dial for 1 s when the car is at 56 %) | [R23](#r23-dials-function-by-function) |

A **Menu** key opens its page **only in the supplied AcEvoDeck profile**; elsewhere, it shows its value and says **PAGE ?** (device without a supplied profile) or **REIMPORT PROFILE** (profile from an older version) when pressed.

---

## 6. Lite edition

The free Lite **shows everything and drives the essentials**. It installs next to the full version and shares the same bridge. It has the same 14 actions; what is reserved is reserved function by function (column **Lite** of each table of Part 2).

| | Lite | Full |
|---|---|---|
| Displays, Status key, value of every setting | yes | yes |
| Ignition and engine, pit limiter | yes | yes |
| Headlights (next and previous mode), flash, indicators, hazards | yes | yes |
| Menu and Menu value roles, menu pages, automatic return | yes (nothing is sent to the game) | yes |
| Adjusting aids and settings: + / -, levels, target values, brake bias targets (wipers: below) | padlock | yes |
| DRS, ERS, EBB, engine map, mode, differential | state visible, padlock | yes |
| Wipers (+ / -, target value), horn, driving view | yes | yes |
| Rain light, pop-up headlights | state visible, padlock | yes |
| The other cameras, looks | padlock | yes |
| Key assistant | yes, for the allowed commands | yes |
| Fuel alert thresholds | fixed: 3 and 1 laps | adjustable |
| Dials: headlights, wipers, indicators, key | yes, except the rain light (touch on the headlights dial) | yes |
| Dials: aids, brake bias, engine map, mode, ERS, differentials | value visible, padlock | yes |
| 15-key, XL, + and + XL profiles | same pages, with padlocks | yes |
| AcEvoDeck Icons pack, included | yes | yes |

A padlocked key keeps its look and its value; a press shows **"Available in AcEvoDeck"** for 3 s and sends nothing. In its settings, the keyboard rows are replaced by the line "Available in AcEvoDeck. In AcEvoDeck Lite, pressing this key sends nothing."

<img src="images/ecrans/en/lite-gt3.png" width="760" alt="Lite profile, GT3 Cup">

*The Lite has not been tried in the real Stream Deck software yet.*

---

## 7. FAQ and troubleshooting

**Windows will not start the bridge.** The program is not signed. If Windows says "Windows protected your PC" (SmartScreen): *More info*, then *Run anyway*. If there is no such choice, **Smart App Control** (Windows 11) is on and blocks it, with no exception for a single program. The only way is to turn it off: Windows Security > App & browser control > Smart App Control settings > Off. This lowers the protection of the whole computer, not just for the bridge: it is your choice. An up-to-date Windows 11 lets you turn it back on in the same place, without reinstalling Windows.

**Every key shows "—".** Look at the Status key (Views folder): NO BRIDGE = start the bridge ([download](https://github.com/teddyzeus/AcEvoDeckBridge/releases)); GAME CLOSED = start ACE; OFF TRACK = go on track. When paused, the last values stay, faded.

**NO EFFECT.** The command went out, nothing changed in the game. Check that the same key is assigned in ACE (Controls, keyboard column) and in the plugin, and that ACE is not running as administrator. The pit limiter can also say NO EFFECT on a car that has none.

**Nothing goes out, OTHER WINDOW.** ACE must be the active window: the plugin never sends a key to another program.

**Online.** + and - work (one press = one command). Target values and the levels of menu pages are refused (OFFLINE ONLY).

**My car does not have the aid.** The key is greyed out ABSENT and sends nothing; a Menu key does not open. Nothing to set: it is the car.

**The menu page does not open.** **PAGE ?**: this device has no menu pages (only the 15-key, the XL and the + XL have them; the Stream Deck + profile has none). **REIMPORT PROFILE**: the profile shown comes from an older version, without the menu pages (the Brake bias page is the newest). Import the AcEvoDeck profile again (Stream Deck, Profiles, Import, or reinstall the plugin): it is added next to yours.

**Ignition and engine: the ignition is on, the engine does not start.** You must **hold** the press (the key says HOLD): a short press does nothing. The press that has just switched the ignition on does not start the engine, even if held: release, then press again and hold.

**A menu opened from Tyres and chassis, Single-seater or Race GT takes me back to the home page.** The installed profile is an old one: import the AcEvoDeck profile again.

**The Tyres and chassis folder closed by itself.** That is expected: its setting keys are set to "Back to home after 2 s". To stay in the folder, set this to **Never** on the key.

**A dial says HOLD = STORE when I push it.** No reference value is set: hold the dial for 1 s to store the current value, or enter one in the dial's settings ([R2](#the-settings-of-a-dial)).

**I turn the dial fast, the value follows more slowly.** That is the click queue: one command at a time, each read back in the game, 10 steps ahead at most ([§4](#turning-a-setting-the-click-queue)).

**The performance mode goes the "wrong" way.** Up and right go towards the most aggressive mode (PUSH), which the game numbers 0: that is expected ([§4](#performance-mode-right-is-more-aggressive)).

**The plugin is in the wrong language.** **Language** setting of any key: English or Français. Action names in the list follow the language of Stream Deck.

**I want the icons for my own keys.** Click **Install AcEvoDeck Icons** at the end of the settings of any key ([R2](#settings-shared-by-all-keys)). If the panel says the pack could not be opened, install **AcEvoDeck Icons** from the Elgato Marketplace: it is free.

**A message I do not know.** All of them are in [R21](#r21-all-messages).

---

# Part 2 — Reference

## R1. How to read the reference

There is one section per action, in the order of the Stream Deck actions list (R5 to R18); the dials of the Stream Deck + and + XL have their own section ([R23](#r23-dials-function-by-function)). Each function is in **a single action**; where its key sits in the supplied profile does not depend on that list (the EBB menu, filed under Brakes, is in the Single-seater folder).

Columns of the function tables:

| Column | Content |
|---|---|
| **Icon** | the icon drawn on the key today: the light or pictogram of the function, or the whole key when the plugin draws it itself (numbers, gauges, words). All states: pictures of [R4](#r4-states-shared-by-all-keys) |
| **Function** | name in English / in French, as in the **Function** (or **Display**) menu of the key settings |
| **The key shows** | what is drawn, state by state |
| **Press** | short press, held press, or nothing; what is sent to the game |
| **Options** | what the settings panel offers for this function (fields described in [R2](#r2-the-settings-panel-field-by-field)) |
| **ACE control · key** | the control to assign in ACE's Controls menu (name in ACE's French interface, the only one recorded so far) and the recommended key. "—" = nothing to assign |
| **Lite** | yes = works in the Lite; padlock = reserved for the full version |
| **Cars · game** | state read on the 911 GT3 Cup (GT3), the 911 Turbo 3.6 (964) and the Ferrari SF25 (SF25): A = adjustable or usable, F = fixed, — = absent; then "yes" if tried in the game, otherwise "to be checked". For a command, "yes" means that its effect was read back in the game, on at least one car that has the function, not on every car |

The `Ctrl + Shift` keys are the plugin's recommendation: if a control already has a key on your side, keep it and choose it in the plugin.

---

## R2. The settings panel, field by field

Drag an **AcEvoDeck** action onto a key, or click an existing key: its settings (Stream Deck's "Property Inspector") appear below. The bridge must be running for the keyboard rows; the game can be closed. Without the bridge, the panel says "Start the AcEvoDeck bridge first."; with a bridge too old, "This bridge is too old for this. Update it to version 0.2.0 or later; everything else keeps working."; if the plugin does not answer, "The plugin does not answer. Restart it, or restart Stream Deck."

### The 14 actions and their fields

| # | Action (EN / FR) | Fields | Choices of Function or Display (the first one is the default) | Section |
|---|---|---|---|---|
| 1 | **Status** / *État* | key assistant | Start, Stop | [R5](#r5-status) |
| 2 | **Driving** / *Conduite* | Display | Speed, Gear, Engine speed | [R6](#r6-driving) |
| 3 | **Ignition and engine** / *Contact et moteur* | Ignition key, Starter key; Back to home after | (one key) | [R7](#r7-ignition-and-engine) |
| 4 | **Traction control** / *Antipatinage* | Function, Role, Target value, Keyboard - / +, Back to home after | Traction control (TC), TC Cut, ESC | [R8](#r8-traction-control) |
| 5 | **Brakes** / *Freinage* | Function, Role, Target value, Keyboard - / +, Back to home after | ABS, Brake bias, EBB (electronic brake balance), Brakes: temperature | [R9](#r9-brakes) |
| 6 | **Single-seater** / *Monoplace* | Function; Role and Target value for settings; Keyboard key(s); Back to home after | DRS, ERS charge, ERS deployment, ERS recharge, ERS heat charging, ERS overtake, Performance mode | [R10](#r10-single-seater) |
| 7 | **Engine and drivetrain** / *Moteur et transmission* | Function, Role, Target value, Keyboard - / +, Back to home after | Engine map, Differential: power, Differential: coast | [R11](#r11-engine-and-drivetrain) |
| 8 | **Lighting** / *Éclairage* | Function, Keyboard key(s), Back to home after | Headlights, next mode; Headlights, previous mode; Rain light; Left indicator; Right indicator; Hazard lights; Flash headlights; Pop-up headlights | [R12](#r12-lighting) |
| 9 | **Race** / *Course* | Function; Keyboard key for the pit limiter; Back to home after | Position, Laps, Pit limiter | [R13](#r13-race) |
| 10 | **Lap times** / *Chronos* | Display | Current lap, Last lap, Best lap, Delta | [R14](#r14-lap-times) |
| 11 | **Fuel** / *Carburant* | Display; Orange below (laps), Red below (laps) | Fuel, Range | [R15](#r15-fuel) |
| 12 | **Tyres** / *Pneus* | Display | Tyres: temperature, Tyres: pressure | [R16](#r16-tyres) |
| 13 | **Camera** / *Caméra* | Function, Keyboard key, Back to home after | Driving view, Onboard view, Free onboard view, Track camera, Helicopter, Look left (hold), Look right (hold), Look behind (hold) | [R17](#r17-camera) |
| 14 | **Utilities** / *Utilitaire* | Function; Role and Target value for the wipers; Keyboard key(s); Back to home after | Wipers, Horn | [R18](#r18-utilities) |

Every panel ends with the **settings shared by all keys** (below).

### Fields

| Field | Where | Choices | What it does |
|---|---|---|---|
| **Function** / *Fonction* | themed actions (4 to 9, 13, 14) | the functions of the action | what the key is. Changing it redraws the key at once |
| **Display** / *Affichage* | Driving, Lap times, Fuel, Tyres | the displays of the action | what the key shows. On Lap times, a press on the key changes this field itself (current → last → best) |
| **Role** / *Rôle* | settings only | Value only, + key, - key, Target value, Menu: opens its page, Menu value: back | how the setting is used ([R3](#r3-setting-roles)). The menu **only lists the roles allowed** for the chosen function (no Target value for ERS recharge; Menu roles only for TC, TC Cut, ESC, ABS, EBB and brake bias), and **disappears** for a command or a display. A role that is not allowed falls back to Value only |
| **Target value** / *Valeur cible* | Role = Target value | a number | the value to reach: whole number (negative allowed, 4 digits at most); for brake bias, the front share in % with at most one decimal, on a step of 0.2 ("55.2"). Below it: "This car: *min* to *max*" (brake bias: "% front, in steps of 0.2"), then "Offline only. The key sends the steps one by one; press again to stop." An empty value, or a value off the step, shows **TARGET?** on the key |
| **Keyboard key** / *Touche clavier* | commands (one row) | see the keyboard row below | the key sent to ACE for this command |
| **Keyboard -** and **Keyboard +** / *Clavier -*, *Clavier +* | settings and headlights (two rows) | see the keyboard row below | the keys of the - and + controls; shown whatever the role, since the + key, the - key, the target value and the levels all use them |
| **Ignition key**, **Starter key** / *Touche du contact*, *Touche du démarreur* | Ignition and engine | see the keyboard row below | the keys of ACE's Ignition and Starter controls |
| **Back to home after** / *Retour à l'accueil après* | command and setting keys (actions 3 to 9, 13, 14) | **Never** (default), **1 s** to **10 s** | after the last press on this key, the plugin goes back to the home page of the AcEvoDeck profile, which closes the folder. The delay waits for a target value or a command to finish, and for a message to be read; a new press starts it again. On a key of your own profile, it opens the AcEvoDeck profile. Hidden when a themed action shows a display function (Brakes: temperature, ERS charge, Position, Laps) |
| **Orange below (laps)**, **Red below (laps)** / *Orange sous (tours)*, *Rouge sous (tours)* | Fuel (full version) | a number of laps, decimals allowed ("2.5" or "2,5") | alert thresholds of **this key**: empty = 3 and 1 laps, 0 = no alert. The Lite has no such fields: its panel says "Orange below 3 laps, red below 1. Choosing these limits: available in AcEvoDeck." |
| **Key assistant** / *Assistant* | Status | **Start** (**Restart the 5 minutes** once active), **Stop** | see [R5](#r5-status) |

**The keyboard row**, element by element:

| Element | What it does |
|---|---|
| Key shown | the current key ("No key" if none; "No key (demo)" in demonstration) |
| **Change** / *Modifier* | then press the key, with Ctrl, Shift or Alt if needed (AltGr counts on its own); **Esc** cancels; the button reads **Cancel** while waiting |
| **Clear** / *Effacer* | removes the key: the command then shows the crossed-out keyboard and refuses with **NO KEY SET** |
| **F13 – F24** | keys that no keyboard has: assign them in ACE with the assistant of the Status key |
| **Recommended: …** / *Conseillée : …* | sets the plugin's recommended key ([R22](#r22-controls-to-assign-in-ace)); greyed out when it is already set |
| "Also used by: …" | warning: another command uses the same key. Allowed, but both will react |
| Note | "The same key must be assigned in the game: Controls menu, keyboard column." |

The choice applies to **every key that does the same thing** (all the TC + keys, for example): it is stored by the bridge, per command.

**Help lines** of the panel: "NO EFFECT: check that the key is assigned in the keyboard column of the game's Controls menu, and that the game does not run as administrator. NO KEY SET: choose a keyboard key above." With a Menu role: the page opens only in the AcEvoDeck profile; REIMPORT PROFILE means the profile in use comes from an older version; the page goes back by itself 2 s after the last press, or at once with the menu value key. On Camera: "The game does not report the current view: the key only confirms that the command was sent."

### Settings shared by all keys

Shown at the bottom of every panel; changing them on one key changes them for all.

| Setting | Choices | Default | What it does |
|---|---|---|---|
| **Commands** / *Commandes* | "Allowed (all keys)" ticked or not | ticked | unticked: nothing is sent to the game any more, every command says **READ ONLY**; displays carry on |
| **Speed** / *Vitesse* | km/h, mph | km/h | unit of the Speed keys (a press on a Speed key switches it too) |
| **Temperature** / *Température* | °C, °F | °C | unit of tyre and brake temperatures |
| **Pressure** / *Pression* | psi, bar | psi | unit of tyre pressures |
| **Language** / *Langue* | Automatic (Stream Deck), Français, English | Automatic | language of the keys, messages, key settings and assistant texts; the settings page reloads in the new language. The names and tooltips of the actions in the Stream Deck list always follow the language of Stream Deck |
| **Bridge port** / *Port du bridge* | a number (4 or 5 digits) | 18766 | port of the bridge; change it only if the bridge's port was changed |
| **Icon pack** / *Pack d'icônes* | **Install AcEvoDeck Icons** / *Installer AcEvoDeck Icons* button | — | last line of the panel. A click hands the AcEvoDeck Icons pack, included in the plugin, to Stream Deck, which installs it, or asks you to confirm. Under the button: **Installed.** once the pack is in Stream Deck; after a click, the messages of [R21](#r21-all-messages). The button stays, installed or not. Not shown if the plugin cannot open the pack on this computer |

**Offer of the icon pack.** At the top of every panel, as long as the pack is not installed and you have not answered: "AcEvoDeck Icons, the icon pack that goes with the plugin, gives your own keys the same look. Install it now? You can also do it later from the settings shared by all keys.", with **Install AcEvoDeck Icons** and **No thanks**. Either answer is kept for all keys: the offer does not come back, the button stays. Nothing is installed without a click on Install.

### The settings of a dial

On a dial of the Stream Deck + or + XL, the same seven actions ([§4](#putting-a-function-on-a-dial)) show a shorter panel: no Role, no Target value, no Back to home after.

| Field | Where | What it does |
|---|---|---|
| **Function** / *Fonction* | every dial action except Ignition and engine | only the functions that have a dial ([§4](#putting-a-function-on-a-dial)) |
| **Reference value** / *Valeur de référence* | aids, brake bias, engine map, performance mode, differentials (not the ERS, wipers, headlights, indicators, key) | the value a **short push** goes to: empty by default (a push then says **HOLD = STORE**); holding the dial for 1 s writes the current value here; a whole number, brake bias as the front share in % on a step of 0.2 ("56.4"), engine map and EBB as on the game's screen (from 1), performance mode as the game's number (0 = the most aggressive). Below it: "This car: *min* to *max*", then "Pushing the dial goes to this value, offline only; push again to stop. Hold the dial for 1 s to store the current value here." |
| Help line | every dial | what rotate, push and touch do, for example "Rotate: adjust. Push: reference value (hold: store it). Touch the screen: nothing." |
| Keyboard rows | every dial | the keys of **every control the dial sends**, one row each, named after it: Keyboard - and + for a setting; for the indicators, left indicator, right indicator and hazard lights; for the headlights, Headlights - and +, flash and rain light; for the key, Ignition and Starter; for the ERS, the map - and + plus overtake (deployment) or heat charging (recharge). Same row as on a key (Change, Clear, F13 – F24, Recommended), and the same choice for every key and dial that sends the same command |

The help lines and the settings shared by all keys follow, as on a key. In the Lite, only the rows of the allowed controls are shown.

| | | |
|---|---|---|
| <img src="images/cadrans/en/pi-cle.png" width="250" alt="Settings of the key dial"> | <img src="images/cadrans/en/pi-repartition.png" width="250" alt="Settings of a brake bias dial"> | <img src="images/cadrans/en/pi-clignotants.png" width="250" alt="Settings of the indicators dial"> |
| **Key** dial: help line, ignition and starter keys | **Brake bias** dial, reference value 56.4 | **Indicators** dial: three keys |

### The settings in pictures

Car: the demo 911 GT3 Cup; the keyboard keys shown are those of the example, choose your own.

| | |
|---|---|
| <img src="images/reglages/en-01-antipatinage.png" width="300" alt="Traction control settings, target value"> | <img src="images/reglages/en-02-antipatinage-menu.png" width="300" alt="Traction control settings, Menu role"> |
| **Traction control**, TC as target value 4: the car's limits under the value, - and + keys, shared settings | **Traction control**, TC in the Menu role |
| <img src="images/reglages/en-03-freinage.png" width="300" alt="Brakes settings"> | <img src="images/reglages/en-04-eclairage.png" width="300" alt="Lighting settings"> |
| **Brakes**, brake bias as + key | **Lighting**, hazard lights (a command: no role) |
| <img src="images/reglages/en-05-contact-et-moteur.png" width="300" alt="Ignition and engine settings"> | <img src="images/reglages/en-06-etat.png" width="300" alt="Status key settings"> |
| **Ignition and engine**: ignition key and starter key | **Status**: the key assistant |
| <img src="images/reglages/en-07-utilitaire.png" width="300" alt="Utilities settings"> | <img src="images/reglages/en-09-repartition-menu.png" width="300" alt="Brakes settings, brake bias in Menu role"> |
| **Utilities**, wipers as target value 2 | **Brakes**, brake bias in Menu role (the **Brake bias menu** key of the home page), with the **Back to home after** field |

---

## R3. Setting roles

A **setting** (TC, TC Cut, ESC, ABS, brake bias, EBB, engine map, performance mode, ERS deployment, ERS recharge, differential, wipers) is placed with a **role**. Commands and displays have no role.

| Role (EN / FR) | For | What it shows | Press | Lite | Game |
|---|---|---|---|---|---|
| **Value only** / *Valeur seule* | all settings | short name on top, value in large type (with a small "%" for brake bias and ERS recharge), and a gauge between the car's limits (one notch per level, or a slider when there are more than 16 levels). Aid at work (TC, ABS, ESC): the whole key fills with its colour. Fixed: grey value and FIXED. Absent: the setting's icon greyed out and crossed out, ABSENT. Wipers: their light with OFF, LVL 1, LVL 2… | nothing is sent | yes | yes (TC) |
| **+ key** / *Touche +* and **- key** / *Touche -* | all settings | the **icon** alone on the + key, the **value** and gauge on the - key (brake bias: a share on each, next to a car whose front or rear axle is lit). Placed one above the other, they form one block: a **frame in the colour of the setting**, with an up or down arrow. At MAX and MIN, the word replaces the arrow (performance mode: the name of the mode; without a name, the arrow greyed out). Without a keyboard key, the frame is dimmed and a crossed-out keyboard appears; grey when FIXED or ABSENT, or under a message. Aid at work: both keys fill with its colour | one step (one press = one command, also online). The only way above 11 on a menu page | padlock, except the wipers | yes (all except TC Cut, ESC, ERS deployment and differentials) |
| **Target value** / *Valeur cible* | all except ERS recharge | target ring and short name; the target in large type, **NOW** and the value read below; **blue** once reached; **OUT OF RANGE** if the car cannot reach it; FIXED; **TARGET?** if no valid target is set. While running: a bar filling up, "4 → 7". **On the menu page of its aid**, it is drawn as a **level** key ([R19](#r19-menu-pages-levels-and-folder-keys)) | goes to the value step by step, each step read back (15 steps at most, 50 for brake bias), **offline only**; a second press stops | padlock, except the wipers | yes (TC, ABS, brake bias, EBB, wipers); engine map, performance mode, ERS deployment, differential, TC Cut, ESC and levels to be checked |
| **Menu: opens its page** / *Menu : ouvre sa page* | TC, TC Cut, ESC, ABS, EBB, brake bias | live icon and value over the whole key, ↵ mark top right; padlock top left if FIXED; grey with "—" if absent; a frame in the aid's colour when it is working (TC, ABS, ESC; not for brake bias); on the XL menu pages, the menu of the page shown has an orange frame | opens the page of the aid, nothing is sent to the game. Aid absent: **ABSENT** for 1 s, no page. Device without supplied profile: **PAGE ?** (3 s). Page not shown after 1 s: **REIMPORT PROFILE** (3 s). Menu of the page already shown (XL): only restarts the 2 s | yes | navigation: yes; the rest to be checked |
| **Menu value: back** / *Valeur du menu : retour* | TC, TC Cut, ESC, ABS, EBB, brake bias | the same icon and value, with a "↩" banner at the bottom; padlock top right if FIXED | goes back at once to where the menu was opened | yes | to be checked |

Colour of each setting (frame of + and -, icon, glow): TC yellow, ABS red, TC Cut lime green, ESC pink, EBB turquoise, brake bias orange, engine map light blue, performance mode purple, ERS deployment orange, ERS recharge green, differential power orange, differential coast periwinkle, wipers light blue.

| <img src="images/touches/en/menu-aide.png" width="72"> | <img src="images/touches/en/menu-valeur.png" width="72"> | <img src="images/touches/en/valeur-cible.png" width="72"> | <img src="images/touches/en/niveau.png" width="72"> |
|---|---|---|---|
| Menu (an aid) | Menu value: back | Target value | Target value on its menu page: level |

The + and - keys: pictures of [R4](#r4-states-shared-by-all-keys) (settings, all states).

---

## R4. States shared by all keys

| State | Display keys | Setting keys | Command keys |
|---|---|---|---|
| **No bridge, game closed, off track** | name greyed, "—", small symbol of the cause at the bottom (plug, screen) | the same | grey icon, symbol of the cause; a press refuses with the cause ([R21](#r21-all-messages)) |
| **Paused** (also replay) | faded, pause symbol top right, last values kept | the same | the same; nothing is sent |
| **Absent** (the car does not have it) | ABSENT (ERS charge) | icon greyed and crossed out, ABSENT | icon greyed and crossed out, ABSENT; nothing is sent |
| **Fixed** | — | grey value, padlock and FIXED | — |
| **No keyboard key** | — | crossed-out keyboard; dimmed frame on + and - | amber crossed-out keyboard top right; a press says **NO KEY SET** |
| **One way** | — | — | → arrow top right: the game does not report the state (cameras, horn) |
| **Reserved** (Lite) | — | black padlock on a white disc | the same; a press shows "Available in AcEvoDeck" for 3 s |
| **Key assistant on** | unchanged | + and - keys show the key they will send, purple | commands too |
| **Online** | unchanged | target values refused (OFFLINE ONLY); levels greyed, crossed-out target ring | unchanged |

Every display key at a glance:

<img src="images/etats/en/4-touches-vivantes.png" width="760" alt="What each key shows">

States of settings and commands (adjustable, aid working, limit, fixed, absent, no key, confirmed, no effect, refused, pause, game closed, no bridge):

<img src="images/etats/en/5-etats-reglages.png" width="760" alt="Settings: all states">

<img src="images/etats/en/6-etats-commandes.png" width="640" alt="Commands: all states">

<img src="images/etats/en/7-etats-affichages.png" width="380" alt="Displays: all states">

---

## R5. Status

Action **Status** / *État*. One key, no Function menu. In the supplied profile: Views folder; top right of the XL home page.

| Icon | Function | The key shows | Press | Options | ACE control · key | Lite | Cars · game |
|---|---|---|---|---|---|---|---|
| <img src="images/touches/en/etat.png" width="48"> | **Status** / *État* | a single cause, the first true one, in this order: **NO BRIDGE** (red plug), **UPDATE NEEDED** (amber plug), **GAME CLOSED** (grey game pad), **UNKNOWN VERSION** (amber game pad), **OFF TRACK** (flag), **SPECTATOR** (eye), **REPLAY** and **PAUSED** (pause sign), **OTHER WINDOW** (amber window), **READ ONLY** (amber padlock); otherwise **READY** on a green band and the car's name (3 lines at most). Demonstration: **DEMO** on a purple band, or a purple dot top right. Key assistant on: purple key, **ASSISTANT**, time left (m:ss) and ACTIVE, ON TRACK, GAME CLOSED or OTHER WINDOW | for 3 s, the versions: **ACE** (game), **MEM.** (shared memory), **BRIDGE**. With NO BRIDGE: tries to connect again at once | key assistant: **Start** / **Restart the 5 minutes**, **Stop**, state ("Active, 4:12 left." or "Stopped. Once started, it stops by itself after 5 minutes."); shared settings | — | yes; assistant for the allowed commands only | all · yes |

**The key assistant**: once started, for 5 minutes, every command and every + / - key shows the key it will send (purple); a press sends it **once**, without holding, for ACE to store it in the box selected in its Controls menu. Ignition and engine sends in turn the ignition key, then the starter key. The bridge's icon turns purple.

---

## R6. Driving

Action **Driving** / *Conduite*. Field **Display**. Nothing is sent to the game. In the supplied profile: home page (speed, gear, engine speed), Views, Controls, Race GT, Timing, and the XL menu pages.

| Icon | Function | The key shows | Press | Options | ACE control · key | Lite | Cars · game |
|---|---|---|---|---|---|---|---|
| <img src="images/touches/en/vitesse.png" width="48"> | **Speed** / *Vitesse* | whole number, unit below (km/h or mph) | switches the shared Speed unit, km/h ↔ mph, on **all** keys | Display; shared settings | — | yes | all · yes |
| <img src="images/touches/en/rapport.png" width="48"> | **Gear** / *Rapport* | R (amber), N (green), 1 to n (white), in very large type; a row of 8 lights above, filling with the engine speed (green, amber, red). Whole key **orange** = shift up, **red** = rev limiter | nothing | Display; shared settings | — | yes | all · yes |
| <img src="images/touches/en/regime.png" width="48"> | **Engine speed** / *Régime* | rpm ("7 400") and "rpm", arc gauge of 14 segments (green, amber, red). Whole key orange = shift up, red = rev limiter | rpm ↔ % (this key only) | Display; shared settings | — | yes | all · yes |

No data: title greyed and "—".

---

## R7. Ignition and engine

Action **Ignition and engine** / *Contact et moteur*. One key for ignition and starter. In the supplied profile: home page (R2 C5) and Controls folder.

| Icon | Function | The key shows | Press | Options | ACE control · key | Lite | Cars · game |
|---|---|---|---|---|---|---|---|
| <img src="images/pictos/key.png" width="40"> <img src="images/pictos/motor.png" width="40"> <img src="images/touches/en/contact-et-moteur.png" width="48"> <img src="images/touches/en/contact-absent.png" width="48"> | **Ignition and engine** / *Contact et moteur* | ignition off: grey key, **IGNITION**. Ignition on, engine stopped: grey engine, **HOLD** in amber; amber background while the starter turns. Engine running: green background, **ENGINE**. After a first press, engine running: amber background, **SWITCH OFF?** (3 s). No data: greyed key, "—". Car without ignition: key greyed and crossed out, ABSENT. Crossed-out keyboard when the command expected now (ignition or starter) has no key | ignition off: **short** press, switches the ignition on. Ignition on: **held** press, starter until the engine runs, the finger is lifted, or 5 s. Engine running: **two presses** within 3 s switch the ignition off. One press = one action: the press that switches the ignition on does not start the engine. No data: nothing is sent | **Ignition key**, **Starter key** (keyboard rows); help line; Back to home after; shared settings | *Activer/désactiver allumage* · Ctrl + Shift + I; *Démarreur* · Ctrl + Shift + J | yes | GT3 A, 964 A, SF25 A · yes |

- After a stall, the key shows the engine again: a held press restarts it.
- Ignition on, engine stopped, the key does not switch the ignition off: switch it off from the game, or start and then switch it off with two presses.
- In a Stream Deck multi-action, the starter is held for 0.3 s.
- Key assistant: each press sends in turn the ignition key, then the starter key; the key shows the next one.
- On a dial, this action is the **Key** ([R23](#r23-dials-function-by-function)).

---

## R8. Traction control

Action **Traction control** / *Antipatinage*. Fields: Function, Role, Target value, Keyboard - / +, Back to home after. Aids light up in **their own colour** when they are **working** right now (TC yellow, ESC pink; key filled, or a frame on Menu keys); TC Cut has no "working" signal. In the supplied profile: TC menu on the home page; TC, TC Cut and ESC menus in Tyres and chassis and in Race GT; + and - on the menu pages. TC, TC Cut and ESC also go on a dial ([R23](#r23-dials-function-by-function)).

| Icon | Function | The key shows | Press | Options | ACE control · key | Lite | Cars · game |
|---|---|---|---|---|---|---|---|
| <img src="images/voyants/tcOn.png" width="40"> <img src="images/voyants/tcOff.png" width="40"> <img src="images/voyants/tcAbsent.png" width="40"> <img src="images/pictos/tc.png" width="40"> | **Traction control (TC)** / *Antipatinage (TC)*: limits wheelspin under acceleration; higher = more help, 0 = off | Value only: "TC", level, gauge. Menu and Menu value: **colour light**, yellow with the level inside, orange "OFF" at 0, grey if absent. + key: the same light (lit when TC is above 0); - key: level and gauge. Target value and level: [R3](#r3-setting-roles), [R19](#r19-menu-pages-levels-and-folder-keys) | by role | Role: all six; Target value: whole level; Keyboard - / + | *Alterner antipatinage - / +* · Ctrl + Shift + 1 / 2 | value, Menu, Menu value: yes; +, -, target, levels: padlock | GT3 A (0 to 12), 964 —, SF25 — · yes (+, -, target); menu to be checked |
| <img src="images/pictos/tcCut.png" width="40"> | **TC Cut** / *TC Cut*: how hard the TC cuts the engine | lime-green icon: "TC CUT" above a wheel in a crossed-out round sign; level. Absent: icon greyed (it is already crossed) | by role | Role: all six; Keyboard - / + | *Alterner antipatinage TC Cut - / +* · Ctrl + Shift + 3 / 4 | as TC | GT3 —, 964 —, SF25 — · to be checked (none of the cars read has it) |
| <img src="images/pictos/esc.png" width="40"> | **ESC** / *ESC* (stability control): corrects the car's slides | pink car between two turning arrows; level; glows pink when working | by role | Role: all six; Keyboard - / + | *Alterner ESC - / +* · Ctrl + Shift + 7 / 8 | as TC | GT3 —, 964 —, SF25 — · to be checked (none of the cars read has it) |

---

## R9. Brakes

Action **Brakes** / *Freinage*. Fields: Function, Role, Target value, Keyboard - / +, Back to home after (Role and keyboard rows disappear for Brakes: temperature). In the supplied profile: ABS menu and Brake bias menu on the home page; ABS menu also in Tyres and chassis and Race GT; EBB menu in Single-seater; brake temperatures in Tyres and chassis, Race GT and Timing. ABS, brake bias and EBB also go on a dial ([R23](#r23-dials-function-by-function)).

| Icon | Function | The key shows | Press | Options | ACE control · key | Lite | Cars · game |
|---|---|---|---|---|---|---|---|
| <img src="images/voyants/absOn.png" width="40"> <img src="images/voyants/absOff.png" width="40"> <img src="images/voyants/absAbsent.png" width="40"> <img src="images/pictos/abs.png" width="40"> | **ABS** / *ABS*: stops the wheels locking under braking; higher = more help | Value only: "ABS", level, gauge. Menu and Menu value: **colour light**, red with the level, orange "OFF" at 0, grey if absent. + key: the same light; - key: level and gauge. Glows red when working | by role ([R3](#r3-setting-roles)) | Role: all six; Target value: whole level; Keyboard - / + | *Alterner ABS - / +* · Ctrl + Shift + 5 / 6 | value, Menu, Menu value: yes; +, -, target, levels: padlock | GT3 A (0 to 11), 964 F (1), SF25 — · yes (+, -, target); menu to be checked |
| <img src="images/etats/en/repartition-avant.png" width="48"> <img src="images/etats/en/repartition-arriere.png" width="48"> <img src="images/pictos/brakeDisc.png" width="40"> | **Brake bias** / *Répartition de freinage*: share of braking at the front | Value only: "FRONT BIAS", front share with one decimal and "%". + key (**Front bias**): car with its front wheels lit, front share. - key (**Rear bias**): rear wheels lit, **rear** share (100 - front); its limit is called MAX. Target value: front share ("55.2"). Menu and Menu value: orange disc and calliper, front share ("56.0 %"); no glow | +: 0.2 % to the front; -: 0.2 % to the rear; target: 50 steps at most, offline only; Menu: opens the Brake bias page | Role: all six; Target value: front share in %, one decimal, step 0.2; Keyboard - (rear) / + (front) | *Répartition du freinage arrière / avant* · Ctrl + Numpad - / + | as ABS | GT3 A (45 to 60), 964 F (63.0), SF25 A (50 to 70) · yes (+, -, target); menu to be checked |
| <img src="images/pictos/ebb.png" width="40"> | **EBB (electronic brake balance)** / *EBB (répartition électronique)*: balance managed by the electronics (regenerative braking) | turquoise disc with a bolt; level; "EBB" written above on the Menu and Menu value keys | by role | Role: all six; Keyboard - / + | *Cycler l'EBB - / +* · Ctrl + Shift + 9 / 0 | as ABS | GT3 —, 964 —, SF25 A (1 to 5) · yes (+, -, target); menu to be checked |
| <img src="images/touches/en/freins-temperature.png" width="48"> | **Brakes: temperature** / *Freins : température* | "BRAKES" and the unit, 4 boxes (front at the top, left on the left) | switches the shared Temperature unit, °C ↔ °F, on all keys | Function; shared settings (no role, no keyboard) | — | yes | all · yes (reading) |

- The targets of the Brake bias page (49 to 60 %, 45 to 70 on XL) are brake bias target values; 49 is out of range on the SF25.
- Brake bias is read from the game as a fraction and shown as a front share in %, to one decimal; the step of 0.2 % was measured in the game.
- **Counting from 1**: the EBB, the engine map and the ERS deployment are shown, and their target values entered, as on the game's banner, which counts from 1. The game's own short message ("4 EBB LEVEL") counts from 0: it says one less than the banner and the key.
- The temperature boxes do not change colour yet.

---

## R10. Single-seater

Action **Single-seater** / *Monoplace*. Fields: Function; for the three settings (ERS deployment, ERS recharge, performance mode) Role, Target value and Keyboard - / +; for DRS, ERS heat charging and ERS overtake one Keyboard key row; Back to home after. ERS charge is a display: no role, no keyboard. In the supplied profile: Single-seater folder. ERS deployment, ERS recharge and performance mode also go on a dial ([R23](#r23-dials-function-by-function)).

| Icon | Function | The key shows | Press | Options | ACE control · key | Lite | Cars · game |
|---|---|---|---|---|---|---|---|
| <img src="images/etats/en/drs-ferme.png" width="48"> <img src="images/etats/en/drs-disponible.png" width="48"> <img src="images/etats/en/drs-ouvert.png" width="48"> | **DRS** / *DRS*: opens or closes the rear wing flap; open, the car is faster on straights, with less downforce | "DRS" above a single-seater seen from behind: **CLOSED** (grey, solid flap); **READY** (green, green frame) = DRS zone open; **OPEN** (green background, slot in the wing). Absent: grey, crossed out, ABSENT | short; sent even outside the zone, the game decides | Function; Keyboard key | *Activer/Désactiver le DRS* · Ctrl + Shift + D | state visible, padlock | GT3 —, 964 —, SF25 A · yes |
| <img src="images/etats/en/ers-pleine.png" width="48"> <img src="images/etats/en/ers-basse.png" width="48"> <img src="images/etats/en/ers-vide.png" width="48"> | **ERS charge** / *ERS : charge*: what is left in the battery | "ERS", percentage and a battery: **green**; **orange** below 30 %; **red** below 10 %. Without ERS: crossed-out circle, ABSENT | nothing | Function; shared settings | — | yes | SF25 · yes (reading) |
| <img src="images/pictos/ersDeploy.png" width="40"> <img src="images/touches/en/ers-deploiement.png" width="48"> | **ERS deployment** / *ERS : déploiement*: map of electric energy use | orange icon on the + key; level and gauge on the - key; "ERS DEPLOY" on Value only | by role | Role: Value only, + key, - key, Target value; Keyboard - / + | *ERS Deployment Map Setting Cycle - / +* · Ctrl + Shift + T / Y | value: yes; +, -, target: padlock | SF25 A (1 to 6, as on the game's banner) · to be checked (keys sent in the game, no change seen yet) |
| <img src="images/pictos/ersRecharge.png" width="40"> | **ERS recharge** / *ERS : recharge*: map of battery recharge | green icon on the + key; % and gauge on the - key; "ERS RECH." on Value only | by role; **no target value** | Role: Value only, + key, - key; Keyboard - / + | *ERS Recharging Map Setting Cycle - / +* · Ctrl + Shift + F / G | as ERS deployment | SF25 A · yes (+, -); unit to be confirmed |
| <img src="images/pictos/ersHeat.png" width="40"> <img src="images/touches/en/ers-thermique.png" width="48"> | **ERS heat charging** / *ERS : charge thermique* (MGU-H): recharging from the exhaust gases | **MGU-H**; green background = on | short | Function; Keyboard key | *Activer/Désactiver la charge thermique ERS* · Ctrl + Shift + H | state visible, padlock | SF25 A · yes |
| <img src="images/pictos/ersOvertake.png" width="40"> <img src="images/touches/en/ers-depassement.png" width="48"> | **ERS overtake** / *ERS : dépassement*: maximum electric power to attack | yellow bolt and **OVERTAKE** at rest; blue while the key is held; yellow background = on. ABSENT on a car without ERS | **held**: on while the key is held, 30 s at most | Function; Keyboard key | *Dépassement ERS* · Ctrl + Shift + B | state visible, padlock | SF25 A · yes |
| <img src="images/pictos/performanceMode.png" width="40"> | **Performance mode** / *Mode de performance*: overall engine mode of the car | purple icon on the + key; **name of the mode** ("PUSH"), otherwise its number, and gauge on the - key; "MODE" on Value only. The gauge **fills up towards the most aggressive mode** (full at PUSH). At a limit, the **name of the mode** takes the place of MAX or MIN in the band ("PUSH" on the + key, the gentlest mode on the - key); without a name, the arrow greyed out on a grey frame | **+ key (top): one mode more aggressive**; - key: one mode gentler; target value: the game's number | Role: Value only, + key, - key, Target value (the game's number, 0 = the most aggressive); Keyboard - / + | *Basculer mode performance - / +* · Ctrl + Shift + O / P; the **+ key sends the game's "-" control** (Keyboard - row) | as ERS deployment | SF25 A (0 to 5) · yes (+, -); target to be checked |

**Performance mode, which way.** The game numbers the modes from the most aggressive (0: PUSH on the SF25, SPORT+ on a road car) to the gentlest. AcEvoDeck shows them the other way round, so that **up goes towards the most aggressive**: the + key sends the game's "Basculer mode performance -" control (the **Keyboard -** row of the panel), the - key its "+" control. With the key assistant on, each key shows its own arrow (up on the + key, down on the - key) and, below it, the sign of the ACE control to assign: "ACE : −" on the + key, "ACE : +" on the - key. A dial does the same: right = more aggressive ([R23](#r23-dials-function-by-function)).

On Value only, ERS recharge is titled "ERS RECH." (recharge): not to be confused with the **ERS charge** display (titled "ERS"), which shows the battery.

---

## R11. Engine and drivetrain

Action **Engine and drivetrain** / *Moteur et transmission*. Fields: Function, Role (Value only, + key, - key, Target value), Target value, Keyboard - / +, Back to home after. In the supplied profile: engine map in Single-seater, differential in Tyres and chassis. The three functions also go on a dial ([R23](#r23-dials-function-by-function)).

| Icon | Function | The key shows | Press | Options | ACE control · key | Lite | Cars · game |
|---|---|---|---|---|---|---|---|
| <img src="images/pictos/engineMap.png" width="40"> | **Engine map** / *Cartographie moteur*: power, consumption | light-blue icon on the + key; level and gauge on the - key; "ENG. MAP" on Value only. The level is the one of the game's screen (the game's data count from 0, the screen from 1) | by role | Role: four roles; Target value: level as on the game's screen; Keyboard - / + | *Alterner cartographie moteur - / +* · Ctrl + Shift + K / L | value: yes; +, -, target: padlock | GT3 —, 964 —, SF25 A (1 to 12) · yes (+, -); target to be checked |
| <img src="images/pictos/diffPower.png" width="40"> | **Differential: power** / *Différentiel : puissance*: locking under acceleration; higher = more stable on exit, less agile | + key: orange axle, arrow to the front; - key: level and gauge; "DIFF POWER" on Value only | by role | Role: four roles; Keyboard - / + | *Cycler le niveau de puissance du différentiel - / +* · Ctrl + Shift + Delete / Insert | as engine map | GT3 —, 964 F (10), SF25 A (0 to 50) · to be checked (keys sent in the game, change not confirmed yet) |
| <img src="images/pictos/diffCoast.png" width="40"> | **Differential: coast** / *Différentiel : glisse*: locking off throttle and under braking | + key: periwinkle axle, arrow to the rear; - key: level (can be negative) and gauge; "DIFF COAST" on Value only | by role | Role: four roles; Target value: negative allowed; Keyboard - / + | *Cycler le niveau de glisse du différentiel - / +* · Ctrl + Shift + End / Home | as engine map | GT3 —, 964 F (-7), SF25 A (0 to 50) · to be checked (keys sent in the game, change not confirmed yet) |

---

## R12. Lighting

Action **Lighting** / *Éclairage*. Fields: Function, keyboard row(s) (Keyboard - and Keyboard + for the headlights, one Keyboard key otherwise), Back to home after. No role. In the supplied profile: headlights on the home page and in Timing; indicators and hazards in Race GT and Controls; flash, rain light and pop-up headlights in Controls; flash, indicators and hazards on the XL home page.

| Icon | Function | The key shows | Press | Options | ACE control · key | Lite | Cars · game |
|---|---|---|---|---|---|---|---|
| <img src="images/voyants/lightsOff.png" width="40"> <img src="images/voyants/lightsDipped.png" width="40"> <img src="images/voyants/lightsHigh.png" width="40"> | **Headlights, next mode** / *Phares, mode suivant* | one dot per mode on top (the current one larger), light of the mode: **OFF** (low-beam drawing in grey), **LOW BEAM** (green), **HIGH BEAM** (blue); beyond, **LEVEL n** with the number in a dot (blue); a car with a single mode: **ON**. Absent: pictogram <img src="images/pictos/lightsDipped.png" width="28"> greyed and crossed out | short: next mode, then back to off. At the last mode, if the game does not loop, the plugin goes back to off with "-" steps, offline only and if "-" has a key; otherwise NO EFFECT | Function; Keyboard - / + | *Alterner feux - / +* · Ctrl + Shift + C / A | yes | GT3 A, 964 A, SF25 — · yes |
| (same key) | **Headlights, previous mode** / *Phares, mode précédent* | the same | short: one mode back ("-") | Function; Keyboard - / + | the same | yes | the same · yes |
| <img src="images/voyants/rainOff.png" width="40"> <img src="images/voyants/rainOn.png" width="40"> | **Rain light** / *Feu de pluie* | **RAIN LIGHT**; grey light when off; red light and red frame when on. Absent: pictogram <img src="images/pictos/rainLight.png" width="28"> greyed out | short | Function; Keyboard key | *Lumières de pluie* · Ctrl + Shift + Z | state visible, padlock | GT3 A, 964 A, SF25 A · yes |
| <img src="images/voyants/indicatorLeftOff.png" width="40"> <img src="images/voyants/indicatorLeftOn.png" width="40"> | **Left indicator** / *Clignotant gauche* | large arrow, no word: grey when off; when on, it **blinks**: green with a green frame, then grey, about 75 times a minute. Hazards on: blinks with them, in phase. Absent: pictogram <img src="images/pictos/indicatorLeft.png" width="28"> greyed out | short | Function; Keyboard key | *Indicateur de direction gauche* · Ctrl + Shift + F10 | yes | GT3 A, 964 A, SF25 — · yes |
| <img src="images/voyants/indicatorRightOff.png" width="40"> <img src="images/voyants/indicatorRightOn.png" width="40"> | **Right indicator** / *Clignotant droit* | the same, pointing right. Absent: pictogram <img src="images/pictos/indicatorRight.png" width="28"> greyed out | short | Function; Keyboard key | *Indicateur de direction droit* · Ctrl + Shift + F11 | yes | GT3 A, 964 A, SF25 — · yes |
| <img src="images/voyants/hazardsOff.png" width="40"> <img src="images/voyants/hazardsOn.png" width="40"> <img src="images/touches/en/warnings-absent.png" width="48"> | **Hazard lights** / *Feux de détresse* | large triangle, no word: grey when off; when on, the whole key **blinks**: red triangle and red frame, then grey, in phase with the indicators. Absent: triangle greyed and crossed out | short | Function; Keyboard key | *Feux de détresse* · Ctrl + Shift + E | yes | GT3 A, 964 A, SF25 — · yes |
| <img src="images/voyants/flashOff.png" width="40"> <img src="images/voyants/flashOn.png" width="40"> | **Flash headlights** / *Appels de phares* | **FLASH**; grey light; blue light and blue frame while pressed or while the game says it flashes. Absent: pictogram <img src="images/pictos/flash.png" width="28"> greyed out | **held**: flashes while the key is held | Function; Keyboard key | *Appels de phares* · Ctrl + Shift + U | yes | GT3 A, 964 A, SF25 — · yes |
| <img src="images/voyants/popup.png" width="40"> <img src="images/voyants/popupOut.png" width="40"> | **Pop-up headlights** / *Phares rétractables* | **POP-UP**; **lowered**: grey light, arrow pointing up; **raised**: green light, arrow pointing down, green frame. The position is read from the game: the key also follows a headlight flash that raises them. Car without: pictogram <img src="images/pictos/popup.png" width="28"> greyed out, ABSENT | short: raises or lowers | Function; Keyboard key | *Activer/Désactiver les phares rétractables* · Ctrl + Shift + N | state visible, padlock | GT3 —, 964 —, SF25 — (Honda NSX-R: A) · yes |

- The blinking of the indicators and hazards is done by the plugin, for display only: the game says whether they are on, not when the lamp lights up. Nothing more is sent to the game. Pressing an indicator while the hazards are on sends the command as usual (the game decides); the key shows the hazards as long as they are on. *Blinking checked in demo only.*
- Fog lights: ACE does not offer this command, and neither does AcEvoDeck. Wipers and the horn are in **Utilities** ([R18](#r18-utilities)).
- On a dial, Lighting offers **Headlights** (with flash and rain light) and **Indicators** (the stalk, with the hazards): [R23](#r23-dials-function-by-function).

---

## R13. Race

Action **Race** / *Course*. Fields: Function; Keyboard key and Back to home after for the pit limiter. Position and Laps are displays (no role, no keyboard).

| Icon | Function | The key shows | Press | Options | ACE control · key | Lite | Cars · game |
|---|---|---|---|---|---|---|---|
| <img src="images/touches/en/position.png" width="48"> | **Position** / *Position* | "POSITION", "P4" and "/ 18" (number of cars); "—" when the game gives none | nothing | Function; shared settings | — | yes | all · yes (reading) |
| <img src="images/touches/en/tours.png" width="48"> | **Laps** / *Tours* | "LAPS", "4" and "/ 15"; laps done if the session has no total | nothing | Function; shared settings | — | yes | all · yes (reading) |
| <img src="images/touches/en/limiteur.png" width="48"> | **Pit limiter** / *Limiteur de stand* | **PIT LIMIT** under a "PIT" ring; **amber background** = on; **amber ring and frame** if you are in the pit lane without the limiter; **AUTO** if the game handles it | short | Function; Keyboard key; Back to home after | *Activer/Désactiver le limiteur de stand* · Ctrl + Shift + S | yes | GT3 A, 964 A, SF25 A · yes |

The pit limiter is always offered: on a car that has none, a press ends in **NO EFFECT**. In the supplied profile: home page (R3 C5), Single-seater, Race GT, Timing, and the XL menu pages; position and laps in Timing and on the XL home page.

---

## R14. Lap times

Action **Lap times** / *Chronos*. Field **Display**. Nothing is sent to the game. In the supplied profile: Timing sub-folder, and the XL home page.

| Icon | Function | The key shows | Press | Options | ACE control · key | Lite | Cars · game |
|---|---|---|---|---|---|---|---|
| <img src="images/touches/en/tour-actuel.png" width="48"> | **Current lap** / *Tour actuel* | "LAP", time m:ss and .mmm; **INVALID** in red, time greyed and crossed out, if the lap is invalidated | becomes Last lap | Display; shared settings | — | yes | all · yes (reading) |
| <img src="images/touches/en/dernier-tour.png" width="48"> | **Last lap** / *Dernier tour* | "LAST", time | becomes Best lap | Display | — | yes | all · yes (reading) |
| <img src="images/touches/en/meilleur-tour.png" width="48"> | **Best lap** / *Meilleur tour* | "BEST", time in purple; "—" if none | becomes Current lap | Display | — | yes | all · yes (reading) |
| <img src="images/touches/en/delta.png" width="48"> | **Delta** / *Delta* | "DELTA", signed gap to the reference lap; **green** = faster, **red** = slower; bar centred, full at 1 s; "—" without a reference lap | nothing | Display | — | yes | all · yes (reading) |

A press on a lap key changes its **Display** field: the key stays on its new choice.

---

## R15. Fuel

Action **Fuel** / *Carburant*. Fields: Display, Orange below (laps), Red below (laps). Nothing is sent to the game. In the supplied profile: home page, Race GT, Timing, XL menu pages.

| Icon | Function | The key shows | Press | Options | ACE control · key | Lite | Cars · game |
|---|---|---|---|---|---|---|---|
| <img src="images/pictos/fuel.png" width="40"> <img src="images/touches/en/carburant.png" width="48"> | **Fuel** / *Carburant* | pump icon, "FUEL", litres with one decimal ("42.5 L") and a gauge; **orange** below the orange threshold of range, **red** below the red one | litres ↔ % (this key only) | Display; thresholds; shared settings | — | yes; thresholds fixed at 3 and 1 laps | all · yes (reading) |
| <img src="images/touches/en/autonomie.png" width="48"> | **Range** / *Autonomie* | "RANGE", laps possible with one decimal and "laps", in the alert colour; "—" as long as the game does not know the consumption | laps ↔ litres per lap ("L / lap", always white) | Display; thresholds | — | the same | all · yes (reading) |

- Thresholds, per key: **Orange below** (default 3 laps) and **Red below** (default 1 lap); 0 = no alert. They are compared with the game's estimated range in laps.
- An alert goes off only 0.2 lap above its threshold, so that it does not flicker from one corner to the next.

---

## R16. Tyres

Action **Tyres** / *Pneus*. Field **Display**. Nothing is sent to the game. In the supplied profile: Tyres and chassis, Race GT, Timing, XL home page.

| Icon | Function | The key shows | Press | Options | ACE control · key | Lite | Cars · game |
|---|---|---|---|---|---|---|---|
| <img src="images/touches/en/pneus-temperature.png" width="48"> | **Tyres: temperature** / *Pneus : température* | "TYRES" and the unit, 4 boxes: front at the top, left on the left | switches the shared Temperature unit, °C ↔ °F, on all keys | Display; shared settings | — | yes | all · yes (reading) |
| <img src="images/touches/en/pneus-pression.png" width="48"> | **Tyres: pressure** / *Pneus : pression* | "TYRES" and the unit, 4 boxes | switches the shared Pressure unit, psi ↔ bar, on all keys | Display; shared settings | — | yes | all · yes (reading) |

Brake temperatures are in **Brakes** ([R9](#r9-brakes)). The boxes do not change colour with temperature yet.

---

## R17. Camera

Action **Camera** / *Caméra*. Fields: Function, Keyboard key, Back to home after. The game does not say which view is active: these keys carry the "one way" arrow → and only confirm sending (grey frame). They work on every car. In the supplied profile: Views folder; look left and right on the XL home page. In the Lite, its tooltip in the actions list says: "Back to the driving view. The other views and looking around are available in AcEvoDeck."

| Icon | Function | The key shows | Press | Options | ACE control · key | Lite | Cars · game |
|---|---|---|---|---|---|---|---|
| <img src="images/pictos/steeringWheel.png" width="40"> <img src="images/touches/en/vue-conduite.png" width="48"> | **Driving view** / *Vue de conduite* | steering wheel, **DRIVING** | short | Function; Keyboard key | *Pilotable* · F1 | yes | all · tried in the game (it reports no state to confirm it) |
| <img src="images/touches/en/vue-a-bord.png" width="48"> | **Onboard view** / *Vue à bord* | drawing, **ONBOARD** | short | the same | *À bord* · F6 | padlock | all · tried in the game (it reports no state to confirm it) |
| <img src="images/touches/en/vue-libre.png" width="48"> | **Free onboard view** / *Vue libre à bord* | eye, **FREE LOOK** | short | the same | *Vue libre à bord* · F2 | padlock | all · tried in the game (it reports no state to confirm it) |
| <img src="images/pictos/camera.png" width="40"> <img src="images/touches/en/vue-circuit.png" width="48"> | **Track camera** / *Caméra du circuit* | camera, **TRACKSIDE** | short | the same | *Circuit* · F3 | padlock | all · tried in the game (it reports no state to confirm it) |
| <img src="images/touches/en/vue-helicoptere.png" width="48"> | **Helicopter** / *Hélicoptère* | drawing, **HELICOPTER** | short | the same | *Hélicoptère* · F5 | padlock | all · tried in the game (it reports no state to confirm it) |
| <img src="images/touches/en/regard-gauche.png" width="48"> | **Look left (hold)** / *Regarder à gauche (maintenir)* | **LOOK LEFT**, blue while held | **held**: the view comes back on release | the same | *Regarder à gauche* · Ctrl + Numpad 4 | padlock | all · tried in the game (it reports no state to confirm it) |
| <img src="images/touches/en/regard-droit.png" width="48"> | **Look right (hold)** / *Regarder à droite (maintenir)* | **LOOK RIGHT**, blue while held | held | the same | *Regarder à droite* · Ctrl + Numpad 6 | padlock | all · tried in the game (it reports no state to confirm it) |
| <img src="images/touches/en/regard-arriere.png" width="48"> | **Look behind (hold)** / *Regarder derrière (maintenir)* | **LOOK BACK**, blue while held | held; released even if the page changes during the press | the same | *Regarder derrière* · Ctrl + Numpad 5 | padlock | all · tried in the game (it reports no state to confirm it) |

F1, F2, F3, F5 and F6 are ACE's own keys.

---

## R18. Utilities

Action **Utilities** / *Utilitaire*. Fields: Function; for the wipers Role (Value only, + key, - key, Target value), Target value and Keyboard - / +; for the horn one Keyboard key; Back to home after. In the supplied profile: Controls folder (wipers + and -, horn). Its tooltip in the actions list: "Wipers: value, + and -, or go straight to a level (target value). Horn: sounds while the key is held. Wipers also on a Stream Deck + dial." Everything in this action works in the Lite.

| Icon | Function | The key shows | Press | Options | ACE control · key | Lite | Cars · game |
|---|---|---|---|---|---|---|---|
| <img src="images/voyants/wipersOff.png" width="40"> <img src="images/voyants/wipersOn.png" width="40"> | **Wipers** / *Essuie-glaces*: wiper speed | Value only: light with **OFF**, **LVL 1**, **LVL 2**… (grey when stopped, light blue when running). + key: the same light; - key: level (0 = stopped) and gauge. Absent: faded light, crossed out, ABSENT | by role | Role: four roles; Target value: level; Keyboard - / + | *Alterner essuie-glaces - / +* · Ctrl + Shift + W / X | yes | GT3 A (0 to 3), 964 A (0 to 4), SF25 — · yes (+, -, target) |
| <img src="images/etats/en/klaxon.png" width="48"> | **Horn** / *Klaxon* | **HORN**, blue while pressed; → arrow: the game does not say whether it sounded | **held**: sounds while the key is held | Function; Keyboard key | *Klaxon* (Divers section) · Ctrl + Shift + F12 | yes | always active · tried in the game (it reports no state to confirm it) |

The wipers also go on a dial ([R23](#r23-dials-function-by-function)); the horn does not.

---

## R19. Menu pages, levels and folder keys

### Menu pages

The supplied profile has six menu pages, opened by the Menu keys: TC, ABS, TC Cut, ESC, EBB (aid pages) and Brake bias. Layout: [§3](#aid-menu-pages-tc-abs-tc-cut-esc-ebb).

| Key of the page | What it is | Behaviour |
|---|---|---|
| Top left | the aid (or brake bias) in **Menu value: back** role | live value; a press goes back at once |
| + and - | the setting in **+ key** and **- key** roles | one step per press; the only way above 11, and the way online |
| Levels 0 to 11 (12 to 15 on the XL); EBB: 1 to 12 (13 to 16) | the aid in **Target value** role | drawn as level keys (below) |
| Brake bias targets 49 to 60 % (45 to 70 on the XL) | brake bias in **Target value** role | drawn as target value keys ([R3](#r3-setting-roles)) |
| XL: the five aid menus and the Brake bias menu | **Menu** role | move from one page to another; the menu of the page shown has an orange frame, and pressing it only restarts the 2 s |

<img src="images/touches/en/niveau.png" width="72" alt="Level key">

**Level keys**: short name of the aid on top, the level in very large type. **Blue background** = current level; **faded** = outside the car's limits; small **"+"** on the "11" key when the current level is above 11; online: greyed, with a **crossed-out target ring**; fixed: the current level on grey with a padlock, the others faded. During a run: a bar filling up and "4 → 7". A press goes to the level step by step, offline only; what can be seen on the key is refused at once, without sending: **ABSENT**, **FIXED**, **OUT OF RANGE**, **OFFLINE ONLY**. Lite: padlock. On the EBB page, the levels are those of the game's banner, from 1: 1 to 5 can be used on the SF25.

**Automatic return**: 2 s after the last press, never during a setting in progress or with a finger down; a message is read in full first ([§2](#automatic-return)).

### Folder keys

| Key | What it is | Behaviour |
|---|---|---|
| Tyres and chassis, Single-seater, Race GT folders, and their ↩ key | keys of the hidden **Page** action, placed by the profile (its settings: "Placed by the AcEvoDeck profile: opens one of its pages, or goes back to the home page. Nothing to set.") | open the folder as a page of the plugin, so that a menu opened from it comes back to it; nothing is sent to the game. If the page cannot be opened, Stream Deck shows its warning sign on the key |
| Views and Controls folders, Timing sub-folder | ordinary Stream Deck folders | Stream Deck opens and closes them |

The Page action is not in the actions list: copy one of these keys rather than creating one.

---

## R21. All messages

| Message (EN / FR) | Where | Meaning | What to do |
|---|---|---|---|
| NO BRIDGE / *BRIDGE ABSENT* | Status, refusal | the bridge does not answer | start it; press Status: new attempt |
| UPDATE NEEDED / *METTRE À JOUR* | Status, refusal | bridge and plugin do not match | update both |
| UPDATE BRIDGE / *BRIDGE ANCIEN* | refusal | bridge too old for this function (target values) | update the bridge |
| GAME CLOSED / *JEU FERMÉ* | Status, refusal | ACE is not running | |
| UNKNOWN VERSION / *VERSION INCONNUE* | Status, refusal | ACE version not recognised; nothing is shown or sent | wait for an update |
| OFF TRACK / *HORS PISTE* | Status, refusal | game menus; nothing is sent | go on track |
| PAUSED / *PAUSE* | Status | game paused; nothing is sent | |
| REPLAY | Status | the game is playing a replay | |
| SPECTATOR / *SPECTATEUR* | Status | you are watching another car | |
| OTHER WINDOW / *AUTRE FENÊTRE* | Status, refusal | ACE is not in front | click in the game |
| READ ONLY / *LECTURE SEULE* | Status, refusal | "Commands: Allowed" unticked | tick it again |
| READY / *PRÊT*, DEMO / *DÉMO* | Status | everything is ready; demonstration mode of the bridge | |
| ASSISTANT, then ACTIVE / ON TRACK / GAME CLOSED / OTHER WINDOW | Status | key assistant on, and where the game is | |
| ACE, MEM., BRIDGE | Status, after a press | versions of the game, of its shared memory and of the bridge | |
| ABSENT | any | the car does not have the function | |
| FIXED / *FIXE* | settings | the car does not let you change it | |
| NO KEY SET / *SANS TOUCHE* | commands | no keyboard key chosen | choose it in the key's settings |
| NO EFFECT / *PAS D'EFFET* | commands | nothing changed in the game | same key in ACE and in the plugin, ACE not as administrator |
| REVERSED / *INVERSÉ* | + and - | - and + swapped in ACE | swap them in ACE |
| MAX / MIN | + and -, dials | limit reached, nothing sent (a dial shows it 2 s in place of the limits). Performance mode: the name of the mode instead (PUSH…), also when you press again at the limit; without a name, a greyed arrow, and MAX or MIN on a further press | |
| IGNITION / *CONTACT*, HOLD / *MAINTENIR* | Ignition and engine | the expected gesture (a press; a held press) | |
| ENGINE / *MOTEUR* | Ignition and engine | engine running | |
| SWITCH OFF? / *COUPER ?* | Ignition and engine; key dial | first press (key) or first click to the left (dial) with the engine running; nothing is cut | a second press, or a second click to the left, within 3 s |
| IGNITION FIRST / *CONTACT D'ABORD*, ENGINE RUNNING / *MOTEUR TOURNE* | push on the key dial | ignition off / engine already running | |
| OFF · ON · START, then OFF / *COUPÉ*, IGNITION / *CONTACT*, STARTER / *DÉMARREUR*, ENGINE / *MOTEUR* | key dial | position of the key, and state read in the game | |
| OFF · LOW · HIGH / *OFF · CROIS. · ROUTE*; LOW BEAM / *CROISEMENT*, HIGH BEAM / *ROUTE*, FLASH / *APPELS* | headlights dial | positions of the headlights, the one read lit | |
| SPEED n / *VITESSE n*, OFF / *ARRÊT*, resume n / *reprise n* | wipers dial | level read; stopped, and the level a push will resume | |
| L, R / *G, D* | indicators dial | under the lever: left, right | |
| HOLD = STORE / *MAINTENIR = MÉMORISER* | dials | short push without a reference value | hold the dial for 1 s, or enter a value in its settings |
| REF. n / *RÉF. n* | dials | the current value has just been stored | nothing |
| OFFLINE ONLY / *HORS LIGNE SEULEMENT* | target values, levels; push of a dial (reference value, wipers) | refused online | use + and -, or turn the dial |
| OUT OF RANGE / *HORS BORNES* | target values, levels | target outside the car's limits | |
| TARGET? / *CIBLE ?*, SET A TARGET / *CIBLE À RÉGLER* | target values | target empty or off the step | enter it in the settings |
| NOW / *ACTUEL* | target values | value read in the game, under the target | |
| ALREADY SET / *DÉJÀ RÉGLÉ* | target values | already at the target | |
| STOPPED / *ARRÊTÉ* | target values | second press during a run | |
| CHANGED BY WHEEL / *CHANGÉ AU VOLANT* | target values | setting changed on the wheel during a run | |
| TARGET PASSED / *CIBLE DÉPASSÉE*, CAR CHANGED / *AUTRE VOITURE* | target values | the run stopped for safety | press again |
| 15 STEPS DONE / *15 PAS FAITS* | target values | step ceiling reached (50 for brake bias) | press again to finish |
| BUSY / *OCCUPÉ*, FAILED / *ÉCHEC* | commands | previous command in progress / could not send | try again |
| RESERVED / *RÉSERVÉ* | commands | command refused as reserved for the full version | |
| Available in AcEvoDeck / *Disponible dans AcEvoDeck* | Lite | reserved command, nothing sent | |
| PAGE ? | Menu keys | no menu pages on this device (devices without a supplied profile, and the Stream Deck +) | |
| REIMPORT PROFILE / *RÉIMPORTER LE PROFIL* | Menu keys | profile from an older version, without menu pages | import the AcEvoDeck profile again |
| "Sent to Stream Deck: follow its window if it asks for a confirmation. The icons then appear in the icon library of the key editor." / *« Confié à Stream Deck : suivez sa fenêtre si elle demande une confirmation. Les icônes apparaissent ensuite dans la bibliothèque d'icônes de l'éditeur de touche. »* | settings panel, Icon pack | the pack was handed to Stream Deck after a click on Install | follow Stream Deck if it asks you something |
| "The pack could not be opened. Install AcEvoDeck Icons from the Elgato Marketplace." / *« Le pack n'a pas pu être ouvert. Installez AcEvoDeck Icons depuis l'Elgato Marketplace. »* | settings panel, Icon pack | the plugin could not hand the pack to Stream Deck | install the free pack from the Marketplace |
| Installed. / *Installé.* | settings panel, Icon pack | the pack is already in Stream Deck | |

---

## R22. Controls to assign in ACE

ACE's **Controls** menu, **keyboard** column. The recommended key is offered by the plugin; if a control already has a key on your side, keep it and choose it in the plugin (**Change**). Only assign what you use.

The control names below are those of ACE's French interface, where they were recorded (two of them are in English in the game itself); the names in the English interface have not been recorded yet.

| Stream Deck key | Action | ACE control (French interface) | Recommended key |
|---|---|---|---|
| TC - / + | Traction control | Alterner antipatinage - / + | Ctrl + Shift + 1 / 2 |
| TC Cut - / + | Traction control | Alterner antipatinage TC Cut - / + | Ctrl + Shift + 3 / 4 |
| ESC - / + | Traction control | Alterner ESC - / + | Ctrl + Shift + 7 / 8 |
| ABS - / + | Brakes | Alterner ABS - / + | Ctrl + Shift + 5 / 6 |
| Rear / front bias | Brakes | Répartition du freinage arrière / avant | Ctrl + Numpad - / + |
| EBB - / + | Brakes | Cycler l'EBB - / + | Ctrl + Shift + 9 / 0 |
| ERS deployment - / + | Single-seater | ERS Deployment Map Setting Cycle - / + | Ctrl + Shift + T / Y |
| ERS recharge - / + | Single-seater | ERS Recharging Map Setting Cycle - / + | Ctrl + Shift + F / G |
| ERS heat charging | Single-seater | Activer/Désactiver la charge thermique ERS | Ctrl + Shift + H |
| ERS overtake | Single-seater | Dépassement ERS | Ctrl + Shift + B |
| DRS | Single-seater | Activer/Désactiver le DRS | Ctrl + Shift + D |
| Mode + (more aggressive) / Mode - (gentler) | Single-seater | Basculer mode performance - / + (in this order: the + key uses the game's "-") | Ctrl + Shift + O / P |
| Engine map - / + | Engine and drivetrain | Alterner cartographie moteur - / + | Ctrl + Shift + K / L |
| Differential power - / + | Engine and drivetrain | Cycler le niveau de puissance du différentiel - / + | Ctrl + Shift + Delete / Insert |
| Differential coast - / + | Engine and drivetrain | Cycler le niveau de glisse du différentiel - / + | Ctrl + Shift + End / Home |
| Headlights, previous / next mode | Lighting | Alterner feux - / + | Ctrl + Shift + C / A |
| Flash | Lighting | Appels de phares | Ctrl + Shift + U |
| Rain light | Lighting | Lumières de pluie | Ctrl + Shift + Z |
| Pop-up headlights | Lighting | Activer/Désactiver les phares rétractables | Ctrl + Shift + N |
| Left / right indicator | Lighting | Indicateur de direction gauche / droit | Ctrl + Shift + F10 / F11 |
| Hazards | Lighting | Feux de détresse | Ctrl + Shift + E |
| Pit limiter | Race | Activer/Désactiver le limiteur de stand | Ctrl + Shift + S |
| Ignition and engine (ignition) | Ignition and engine | Activer/désactiver allumage | Ctrl + Shift + I |
| Ignition and engine (starter) | Ignition and engine | Démarreur | Ctrl + Shift + J |
| Wipers - / + | Utilities | Alterner essuie-glaces - / + | Ctrl + Shift + W / X |
| Horn | Utilities | Klaxon (Divers section) | Ctrl + Shift + F12 |
| Driving, free onboard, track, helicopter, onboard view | Camera | Pilotable, Vue libre à bord, Circuit, Hélicoptère, À bord | F1, F2, F3, F5, F6 (ACE's own keys) |
| Look left / behind / right | Camera | Regarder à gauche / derrière / à droite | Ctrl + Numpad 4 / 5 / 6 |

Keys F13 to F24 exist on no keyboard: they can only be assigned with the assistant.

The **dials** use the same controls and the same keys: nothing more to assign. The key dial uses Ignition and Starter; the headlights dial uses Headlights - / +, Flash and Rain light; the indicators dial uses the two indicators and the hazards; the ERS dials use their map and ERS overtake or ERS heat charging.

---

## R23. Dials, function by function

For the Stream Deck + and + XL. Gestures, click queue, stalk, key and Lite: [§4](#4-dials-stream-deck--and--xl). Settings of a dial: [R2](#the-settings-of-a-dial). The dials have been tried and approved on a real Stream Deck +, not on a + XL. Not every function has been tried in the game with a dial: what a setting still has **to be checked** as a key also applies here. The pictures come from the test bench.

### Screens

A setting dial shows, from left to right: its **icon in colour**, then the **short name** and the **car's limits** ("0–12"), the **value read in the game** in large type, the **aimed value** ("→ 8") during a rotation, and a **gauge** between the limits (one box per step, or a slider when there are many), with a ▲ under the aimed value.

| State | Screen |
|---|---|
| Adjustable | icon and frame in the setting's colour, white value, gauge |
| Aid working (TC, ABS, ESC) | the whole screen in the aid's colour, as on the keys |
| Turning | "→ 8" and ▲ under the gauge |
| MIN, MAX | the word in colour in place of the limits, 2 s (performance mode: the name of the mode; without a name, a greyed arrow pointing the way that is blocked) |
| FIXED | all grey, padlock and **FIXED**; nothing is sent |
| ABSENT | icon grey and crossed out, **ABSENT**; a gesture sends nothing and shows ABSENT 2 s. The dial keeps its function: it comes back to life when you change car |
| Reserved (Lite) | normal screen, small padlock top right |
| Paused, replay | last screen faded, pause mark |
| Game closed, off track, no bridge | "—" and the mark of the cause, with **GAME CLOSED**, **OFF TRACK** or **NO BRIDGE** |
| Refusal, no effect | a band at the bottom with the reason, 2 to 3 s: red with a cross (refusal), amber (NO EFFECT, REVERSED), white with a padlock (Lite), grey (ALREADY SET, STOPPED, HOLD = STORE), green (REF. 8: value stored) |

For **NO EFFECT**, **REVERSED**, **NO KEY SET** and **OTHER WINDOW**, Stream Deck also shows its own warning sign on the dial (*to be checked on a real Stream Deck +: that it does not hide the screen for too long*). Not for MIN, MAX, ABSENT or FIXED, which are not failures.

<img src="images/cadrans/en/abs.svg" width="200" alt="ABS dial"> <img src="images/cadrans/en/ebb.svg" width="200" alt="EBB dial"> <img src="images/cadrans/en/carto.svg" width="200" alt="Engine map dial"> <img src="images/cadrans/en/diff-fixe.svg" width="200" alt="Fixed differential dial"> <img src="images/cadrans/en/tc-absent.svg" width="200" alt="Absent TC dial">

*ABS 4 (GT3 Cup), EBB 3 and engine map 2 (SF25), differential power 10 FIXED (964), TC ABSENT (SF25).*

### Function by function

| Screen | Function (action) | Rotate | Push | Touch | Panel | ACE control · key | Lite | Cars |
|---|---|---|---|---|---|---|---|---|
| <img src="images/cadrans/en/tc.svg" width="110"> | **TC** (Traction control) | level, one step per click | **short**: reference value, offline only; **hold 1 s**: store the current value | nothing | Function, Reference value, Keyboard - / + | *Alterner antipatinage - / +* · Ctrl + Shift + 1 / 2 | padlock | GT3 0 to 12; 964, SF25 ABSENT |
| | **TC Cut** (Traction control) | the same | the same | nothing | the same | *Alterner antipatinage TC Cut - / +* · Ctrl + Shift + 3 / 4 | padlock | ABSENT on the three cars read |
| | **ESC** (Traction control) | the same | the same | nothing | the same | *Alterner ESC - / +* · Ctrl + Shift + 7 / 8 | padlock | ABSENT on the three cars read |
| <img src="images/cadrans/en/abs.svg" width="110"> | **ABS** (Brakes) | the same | the same | nothing | the same | *Alterner ABS - / +* · Ctrl + Shift + 5 / 6 | padlock | GT3 0 to 11; 964 "1 FIXED"; SF25 ABSENT |
| <img src="images/cadrans/en/repartition.svg" width="110"> | **Brake bias** (Brakes): front share large ("FR 55.6"), rear share small ("RR 44.4"), car seen from above, front axle lit | right = towards the front, 0.2 % per click; 10 clicks (2 %) ahead at most | **short**: reference value (front share in %), offline only; **hold 1 s**: store the current value | nothing | the same; Reference value in % front, step 0.2 | *Répartition du freinage arrière / avant* · Ctrl + Numpad - / + | padlock | GT3 adjustable; 964 "63.0 FIXED"; SF25 50 to 70 |
| <img src="images/cadrans/en/ebb.svg" width="110"> | **EBB** (Brakes): level as on the game's banner, from 1 | level | **short**: reference value; **hold 1 s**: store the current value | nothing | the same | *Cycler l'EBB - / +* · Ctrl + Shift + 9 / 0 | padlock | SF25 1 to 5; GT3, 964 ABSENT |
| <img src="images/cadrans/en/ers-deploiement.svg" width="110"> <img src="images/cadrans/en/ers-depassement.svg" width="110"> | **ERS deployment** (Single-seater): map on top, battery charge across the bottom (green, orange below 30 %, red below 10 %) | deployment map | **held**: overtake while held; whole screen amber while it is on | nothing | Function, Keyboard - / +, ERS overtake | *ERS Deployment Map Setting Cycle - / +* · Ctrl + Shift + T / Y; *Dépassement ERS* · Ctrl + Shift + B | padlock | SF25 1 to 6; GT3, 964 ABSENT (charge "—") |
| <img src="images/cadrans/en/ers-recharge.svg" width="110"> | **ERS recharge** (Single-seater): recharge in %, battery charge | recharge map (no aimed value shown: the size of a step is not known) | heat charging (MGU-H) on / off; small green bolt when on | nothing | Function, Keyboard - / +, ERS heat charging (no reference value) | *ERS Recharging Map Setting Cycle - / +* · Ctrl + Shift + F / G; *Activer/Désactiver la charge thermique ERS* · Ctrl + Shift + H | padlock | SF25 adjustable; GT3 ABSENT |
| <img src="images/cadrans/en/carto.svg" width="110"> | **Engine map** (Engine and drivetrain): level as on the game's screen, from 1 | level | **short**: reference value (as on the game's screen); **hold 1 s**: store the current value | nothing | Function, Reference value, Keyboard - / + | *Alterner cartographie moteur - / +* · Ctrl + Shift + K / L | padlock | SF25 1 to 12; GT3, 964 ABSENT |
| <img src="images/cadrans/en/mode.svg" width="110"> | **Performance mode** (Single-seater): the name of the mode large ("PUSH"), its number small ("MODE 0"); without a name, the number. Gauge full towards the most aggressive | **right = more aggressive** (sends the game's "-"), left = gentler; at each end, the name of the mode (without a name, a greyed arrow) | **short**: reference value (the game's number, 0 = the most aggressive); **hold 1 s**: store the current value | nothing | Function, Reference value, Keyboard - / + | *Basculer mode performance - / +* · Ctrl + Shift + O / P | padlock | SF25, by its name; GT3, 964 ABSENT |
| <img src="images/cadrans/en/diff-fixe.svg" width="110"> | **Differential: power** and **Differential: coast** (Engine and drivetrain) | level (coast: can be negative) | **short**: reference value; **hold 1 s**: store the current value | nothing | Function, Reference value, Keyboard - / + | *Cycler le niveau de puissance / de glisse du différentiel - / +* · Ctrl + Shift + Delete / Insert, End / Home | padlock | 964 "10 FIXED", "-7 FIXED"; SF25 0 to 50. Not in the supplied + profile; on the + XL, page Tyres and chassis |
| <img src="images/cadrans/en/essuie-glaces.svg" width="110"> <img src="images/cadrans/en/essuie-glaces-arret.svg" width="110"> | **Wipers** (Utilities): icon, **SPEED n** or **OFF** (with "resume n"), one box per level | level | stop (level 0), then a second push resumes the last level; offline only | nothing | Function, Keyboard - / + (no reference value) | *Alterner essuie-glaces - / +* · Ctrl + Shift + W / X | yes | GT3 0 to 3; 964 0 to 4; SF25 ABSENT |
| <img src="images/cadrans/en/phares-croisement.svg" width="110"> | **Headlights** (Lighting): light of the mode read, its name, positions **OFF · LOW · HIGH**; red drop top right when the rain light is on | mode: right off → low → high, left the other way; end stops, never wraps | **held**: flash (blue headlight, FLASH) | rain light on / off, if the car has one (otherwise ABSENT) | Function, Headlights - / +, Flash headlights, Rain light | *Alterner feux - / +* · Ctrl + Shift + C / A; *Appels de phares* · Ctrl + Shift + U; *Lumières de pluie* · Ctrl + Shift + Z | rotate and push: yes; touch: padlock | GT3, 964 modes 0 to 2; SF25 ABSENT |
| <img src="images/cadrans/en/comodo-droite.svg" width="110"> <img src="images/cadrans/en/comodo-warnings.svg" width="110"> <img src="images/cadrans/en/comodo-absent.svg" width="110"> | **Indicators** (Lighting): left arrow, centre, right arrow, lever L · middle · R; the lit arrow blinks green with the keys; hazards: red triangle in the centre | the stalk ([§4](#indicators-the-stalk)): one click towards a side switches it on, one click towards the centre switches it off, end stops | hazards on / off | back to the middle | Function, Left indicator, Right indicator, Hazard lights | *Indicateur de direction gauche / droit* · Ctrl + Shift + F10 / F11; *Feux de détresse* · Ctrl + Shift + E | yes | GT3, 964 yes; SF25 ABSENT. Going straight from one side to the other: to be checked |
| <img src="images/cadrans/en/cle-off.svg" width="110"> <img src="images/cadrans/en/cle-moteur.svg" width="110"> <img src="images/cadrans/en/cle-couper.svg" width="110"> | **Key** (Ignition and engine): barrel OFF · ON · START, key on the position read; OFF, IGNITION, STARTER, ENGINE (green); SWITCH OFF? in amber | right: ignition, then starter until the engine runs (5 s at most); left: ignition off (engine running: two clicks, SWITCH OFF? at the first) | **held**: starter while held (IGNITION FIRST if the ignition is off, ENGINE RUNNING if it runs) | nothing | Ignition key, Starter key (no Function menu) | *Activer/désactiver allumage* · Ctrl + Shift + I; *Démarreur* · Ctrl + Shift + J | yes | always there. Starter launched by a click: to be checked |

*Cars: readings of the 911 GT3 Cup (GT3), the 911 Turbo 3.6 (964) and the Ferrari SF25 (SF25), as for the keys; not checked one by one with a dial.*

---

*AcEvoDeck is not affiliated with Kunos Simulazioni.*
