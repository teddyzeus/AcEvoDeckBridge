# Protocole bridge ↔ plugin

**STATUT : FIGÉ v1** (2026-12-14). Ajouts compatibles du bridge 0.2.0 : touches, valeur cible, assistant d'assignation, marqués **[ajout 0.2.0]**.

> Figé : aucun champ, nom ou sens ci-dessous ne change sans passer en v2. Des **ajouts** restent possibles en v1 (nouveau champ, nouveau contrôle, nouvelle raison) : un client ignore ce qu'il ne connaît pas.
> Schéma : [`schemas/protocole-v1.schema.json`](schemas/protocole-v1.schema.json). Exemples complets : [`exemples/`](exemples/).

## 1. Transport

- WebSocket, messages texte JSON, UTF-8 : `ws://127.0.0.1:18766/` (port modifiable dans la configuration du bridge).
- Écoute locale seulement. Une connexion qui envoie un en-tête `Origin` est refusée (403) : un navigateur ne peut pas se connecter. 8 clients au plus, 4 096 octets par message reçu.
- Chaque message a un champ `type`. Noms en anglais, `camelCase`.
- Unités : m/s, kPa, °C, litres, millisecondes (`…Ms`), fractions de 0 à 1 (jamais de pourcentages), régime en tr/min. Le plugin fait les conversions et le formatage.
- `null` = donnée inconnue ou sans objet. Jamais une fausse valeur.

## 2. Messages du bridge vers le plugin

| `type` | Quand | Contenu |
|---|---|---|
| `hello` | une fois, en premier | versions |
| `state` | à la connexion, à chaque changement (20 par seconde au plus), et au moins une fois par seconde | connexion, jeu, voiture, télémétrie ; toujours **complet** |
| `controls` | à la connexion, puis à chaque changement d'un contrôle (voiture, valeur, touche) | **tous** les contrôles du catalogue ; toujours **complet** |
| `result` | une réponse par commande | résultat |
| `keyResult` **[ajout 0.2.0]** | une réponse par `setKey` | touche enregistrée ou non |
| `pong` | réponse à `ping` | — |
| `error` | message illisible | `id` (ou `null`), `code`, `message` |

À la connexion, l'ordre est garanti : `hello`, `state`, `controls`. Sans `state` pendant 3 secondes, considérer le bridge comme perdu.

### 2.1 `hello`

```json
{ "type": "hello", "protocol": 1, "bridge": { "name": "AcEvoBridge", "version": "0.2.1", "mode": "game", "features": ["keys", "target", "assign"] } }
```

`protocol` différent de 1 : le plugin signale une version incompatible et n'envoie rien. `mode` : `game` (vrai jeu) ou `demo` (données factices, aucune touche envoyée).

`bridge.features` **[ajout 0.2.0]** : ce que ce bridge sait faire en plus de la première v1. Champ absent = liste vide. Ne pas envoyer un message dont la fonction n'est pas annoncée ; ignorer un nom inconnu.

| Nom | Permet |
|---|---|
| `keys` | `setKey` (§3.5) |
| `target` | action `set` de `command` (§3.6) |
| `assign` | `setAssignMode` et le champ `assign` de `state` (§3.7) |

### 2.2 `state`

```json
{
  "type": "state",
  "seq": 42,
  "commandsEnabled": true,
  "game": { "status": "driving", "foreground": true, "version": "0.10.1", "sharedMemoryVersion": "1.0", "online": false, "track": "Eifel" },
  "assign": null,
  "car": { "model": "Porsche 911 GT3 Cup (992)", "maxGears": 6, "hasErs": false },
  "telemetry": { "…": "voir plus bas" }
}
```

`game.status` :

| Valeur | Sens | Commandes |
|---|---|---|
| `closed` | jeu fermé | refusées |
| `unsupported` | version de la mémoire partagée inconnue : aucune donnée n'est lue | refusées |
| `menu` | jeu lancé, pas de voiture en piste | refusées |
| `replay` | replay | refusées |
| `paused` | pause, ou données du jeu figées depuis 2 secondes | refusées |
| `spectator` | la caméra suit la voiture d'un autre | refusées |
| `driving` | en conduite | acceptées si `foreground` est vrai |

`game.foreground` : ACE est la fenêtre active. L'état « bridge absent » n'est pas un message : c'est l'absence de connexion.
`car` et `telemetry` sont `null` en `closed`, `unsupported`, `menu` et `spectator`. Un statut inconnu du client se traite comme `menu`. `online` et `track` sont `null` s'ils sont inconnus.

`assign` **[ajout 0.2.0]** : `null`, ou `{ "remainingS": 287 }` quand l'assistant d'assignation est actif (§3.7) ; secondes restantes avant l'arrêt automatique.

`telemetry` :

| Champ | Type | Sens |
|---|---|---|
| `speedMps` | nombre | vitesse en m/s |
| `gear` | entier | `-1` = marche arrière, `0` = point mort, `1`… = rapport |
| `rpm` | entier | régime |
| `maxRpm` | entier ou `null` | régime maximal |
| `rpmFraction` | nombre | position dans la plage de régime, 0 à 1 (donnée du jeu) |
| `shiftUp`, `shiftDown` | booléen | le jeu conseille de monter / descendre un rapport |
| `rpmLimiter` | booléen | rupteur atteint |
| `ignition`, `engineRunning` | booléen | contact mis, moteur tournant |
| `starterActive` | booléen | le démarreur tourne |
| `autoPitLimiter` | booléen | le jeu gère lui-même le limiteur de stand |
| `tcActive`, `absActive`, `escActive` | booléen | l'aide **intervient** en ce moment (à distinguer de son niveau) |
| `drsAvailable` | booléen | ouverture du DRS possible |
| `ersChargeFraction` | nombre ou `null` | charge ; `null` sans ERS |
| `inPitLane`, `inPitBox` | booléen | voie des stands, emplacement |
| `waterC` | nombre | température d'eau |
| `fuel` | objet | `liters`, `capacityLiters` (ou `null`), `fraction`, `litersPerLap` (ou `null`), `lapsRemaining` (ou `null` tant que la consommation est inconnue) |
| `lap` | objet | `currentMs`, `lastMs`, `bestMs`, `predictedMs` (ou `null`), `deltaMs` (positif = plus lent, ou `null`), `valid`, `count` (tours effectués), `current` et `total` (tour en cours et total de la course, ou `null`) |
| `race` | objet | `position` (ou `null`), `cars` (ou `null`) |
| `tyres` | 4 objets | ordre **avant gauche, avant droit, arrière gauche, arrière droit** ; `temperatureC`, `pressureKpa`, `brakeTemperatureC` ; `temperatureNormalized`, `pressureNormalized`, `brakeTemperatureNormalized` : valeurs brutes du jeu, sens à vérifier, ou `null` |

### 2.3 `controls`

```json
{
  "type": "controls",
  "car": "Porsche 911 GT3 Cup (992)",
  "items": [
    {
      "id": "tc", "family": "setting", "availability": "adjustable",
      "value": 6, "min": 0, "max": 12, "text": null,
      "keys": { "increase": "Num*", "decrease": "Num/" }
    }
  ]
}
```

- `family` :

| Famille | Actions | Exemple |
|---|---|---|
| `setting` (réglage) | `increase`, `decrease` | TC |
| `toggle` (bascule) | `toggle` | warnings |
| `cycle` (cycle) | `next`, `increase`, `decrease` | feux |
| `pulse` (impulsion) | `pulse` | caméra |
| `hold` (maintien) | `press`, puis `release` | démarreur |

- `availability` :

| Valeur | Sens | Commande |
|---|---|---|
| `adjustable` | réglable ou actionnable | acceptée |
| `fixed` | présent mais fixe sur cette voiture ; `value` est affichable | refusée (`fixed`) |
| `absent` | la voiture ne l'a pas | refusée (`absent`) |
| `unknown` | le jeu ne dit pas si la voiture l'a (caméras, phares rétractables), ou pas de voiture | acceptée en conduite |

- `value` : nombre pour `setting` et `cycle`, booléen pour les autres, `null` si aucun état n'est lisible. `min` et `max` : nombres, ou `null`.
- `text` : nom donné par le jeu à la valeur (mode de performance), sinon `null`.
- `keys` : pour **chaque action permise**, le nom de la touche, ou `null` si aucune n'est configurée dans le bridge. Pour `press` et `release`, c'est la même touche. Pour `next`, c'est celle de `increase`. `set` n'y figure pas : elle se sert des touches de `increase` et de `decrease`.

## 3. Messages du plugin vers le bridge

### 3.1 `command`

```json
{ "type": "command", "id": "c17", "control": "tc", "action": "increase" }
```

`id` : chaîne de 1 à 64 caractères choisie par le client, reprise dans la réponse. **Un appui du joueur = une commande.** Valeur cible : action `set`, §3.6.

Une seule raison de refus est donnée, la première dans cet ordre : celles de la situation (jeu, conduite, premier plan, commandes coupées), puis celles du contrôle. Le second appui demandé pour couper le contact moteur tournant est l'affaire du plugin.

Maintien : envoyer `press` à l'appui et `release` au relâchement, chacun avec son `id`. Si le client se déconnecte, après 10 secondes (5 pour le démarreur), si ACE perd le premier plan, ou si une autre commande arrive, le bridge relâche la touche lui-même. `release` reçoit quand même sa réponse.

### 3.2 `setCommandsEnabled`

```json
{ "type": "setCommandsEnabled", "enabled": false }
```

Interrupteur général, commun à tous les clients, valable jusqu'à l'arrêt du bridge. La réponse est un nouveau `state`. Si les commandes sont coupées dans la configuration du bridge, elles le restent.

### 3.3 `ping`

`{ "type": "ping" }` → `{ "type": "pong" }`.

### 3.4 `demo` (mode démo seulement)

```json
{ "type": "demo", "car": "sf25", "status": "driving", "foreground": true, "online": false }
```

Change la situation factice ; chaque champ est facultatif. `car` : `gt3cup`, `964`, `sf25`. `status` : une valeur de `game.status` (en `driving`, la voiture roule). En mode `game` : `error` avec le code `notDemo`.

`wheel` **[ajout 0.2.0]**, facultatif : imite un changement fait au volant, sans passer par les commandes. Exemple : `{ "type": "demo", "wheel": { "control": "tc", "action": "increase" } }`.

### 3.5 `setKey` **[ajout 0.2.0]**

Choisit la touche clavier d'un contrôle. Permis à tout moment, jeu fermé compris ; n'envoie aucune touche au jeu.

```json
{ "type": "setKey", "id": "k1", "control": "pitLimiter", "action": "toggle", "key": { "code": "KeyS", "ctrl": true, "shift": true } }
```

- `id`, `control`, `action` : comme pour `command`. `next` et `increase` désignent la même touche ; `press` et `release` aussi. `set` n'a pas de touche.
- `key`, obligatoire, prend l'une de ces formes :

| Forme | Usage |
|---|---|
| `{ "code", "ctrl", "shift", "alt", "altGr" }` | touche **captée**. `code` est le `KeyboardEvent.code` du navigateur : la **position** de la touche, la même quel que soit le clavier (`KeyQ` = la touche marquée A en AZERTY). Modificateurs facultatifs, `false` par défaut |
| `"Ctrl+Shift+S"` | touche **écrite**, par exemple une touche conseillée. Même écriture que `bridge.json` |
| `null` | effacer la touche |

- Codes acceptés : `KeyA` à `KeyZ`, `Digit0` à `Digit9`, `F1` à `F24`, `Numpad0` à `Numpad9`, `NumpadAdd`, `NumpadSubtract`, `NumpadMultiply`, `NumpadDivide`, `NumpadDecimal`, `NumpadEnter`, `Enter`, `Space`, `Tab`, `Backspace`, `Insert`, `Delete`, `Home`, `End`, `PageUp`, `PageDown`, `ArrowUp`, `ArrowDown`, `ArrowLeft`, `ArrowRight`, `Minus`, `Equal`, `BracketLeft`, `BracketRight`, `Semicolon`, `Quote`, `Backquote`, `Backslash`, `IntlBackslash`, `Comma`, `Period`, `Slash`.
- Client web : attendre une touche qui n'est pas un modificateur. `altGr` = `event.getModifierState("AltGraph")` ; s'il est vrai, `ctrl` et `alt` sont ignorés, car Windows les ajoute de lui-même. F13 à F24 n'existent pas sur les claviers : les proposer dans une liste.

Réponse :

```json
{
  "type": "keyResult", "id": "k1", "control": "pitLimiter", "action": "toggle",
  "outcome": "saved", "reason": null, "key": "Ctrl+Shift+S",
  "conflicts": [{ "control": "drs", "action": "toggle" }],
  "message": "pitLimiter : Ctrl+Shift+S, aussi utilisée par drs"
}
```

- `outcome` : `saved` (écrit dans `bridge.json`, le reste du fichier est intact, et actif aussitôt) ou `rejected` (rien n'a changé).
- `key` : nom lisible de la touche en place **après** la demande, selon le clavier de Windows, ou `null`.
- `conflicts` : autres contrôles sur exactement la même touche. C'est un **avertissement** : la touche est enregistrée quand même. Liste vide sinon.
- Les `controls` suivants portent la nouvelle touche, pour tous les clients.
- En démo, rien n'est écrit sur le disque : le choix dure jusqu'à l'arrêt du bridge.

| `reason` avec `rejected` | Sens |
|---|---|
| `unknownControl`, `unsupportedAction` | contrôle ou action inconnu, ou sans touche |
| `invalidKey` | touche inconnue ou modificateur seul |
| `reservedKey` | réservée par Windows ou par les menus : Échap, touche Windows, `Alt+Tab`, `Alt+F4`, `Alt+Espace`, `Ctrl+Alt+Suppr` |
| `configInvalid` | `bridge.json` contient une faute : il n'est pas touché |
| `saveFailed` | `bridge.json` n'a pas pu être écrit |

### 3.6 `command` avec l'action `set` **[ajout 0.2.0]**

```json
{ "type": "command", "id": "c18", "control": "tc", "action": "set", "target": 4 }
```

Amène un réglage à une valeur, **hors ligne seulement**. Pour la famille `setting`, sauf `ersRecharge` (`unsupportedAction`). `target` : obligatoire ; nombre entier, sauf pour `brakeBias` **[depuis 0.2.3]** : fraction du champ du jeu, comme dans `controls` (0,552 = 55,2 % à l'avant, pas de 0,002). Pour `brakeBias`, égalité et bornes se comparent à 1e-4 près ; une cible entre deux crans s'arrête en `overshoot`. Un bridge 0.2.2 ou plus ancien répond `unsupportedAction` à une cible de `brakeBias`.

Le bridge envoie un pas, attend sa relecture, puis le suivant ; 15 pas au plus, 50 pour `brakeBias`. Tous les refus sont revérifiés avant **chaque** pas. Une seule réponse, `result`, à la fin : jusqu'à 20 secondes au pire, 55 pour `brakeBias` (chaque relecture juste sous sa limite d'une seconde) ; les `controls` montrent la valeur pendant ce temps.

| `outcome` | `reason` | Sens |
|---|---|---|
| `confirmed` | `null` | cible atteinte |
| `noEffect` | `null` ou `oppositeDirection` | un pas n'a rien changé, ou est parti dans l'autre sens |
| `rejected` | voir §4 et ci-dessous | rien n'a été envoyé |
| `stopped` | voir ci-dessous, ou une raison de §4 | des pas ont été envoyés, puis arrêt avant la cible ; `value` = valeur à l'arrêt |

| `reason` propre à `set` | Avec | Sens |
|---|---|---|
| `offlineOnly` | `rejected`, `stopped` | en ligne, ou on ne sait pas |
| `outOfRange` | `rejected` | cible hors des bornes de la voiture, non entière (sauf `brakeBias`), ou bornes inconnues |
| `atTarget` | `rejected` | déjà à la cible : rien à faire |
| `superseded` | `rejected`, `stopped` | une autre commande est arrivée ; elle est exécutée ensuite |
| `stopRequested` | `rejected` | même contrôle et même cible qu'un `set` en cours : ce second appui l'arrête, sans en relancer un |
| `externalChange` | `stopped` | la valeur a changé sans nous (volant) |
| `overshoot` | `stopped` | un pas a dépassé la cible |
| `stepLimit` | `stopped` | 15 pas faits (50 pour `brakeBias`) ; un nouvel appui continue |
| `carChanged` | `stopped` | la voiture a changé |
| `clientGone` | — | client parti : arrêt, visible seulement au journal |

### 3.7 `setAssignMode` **[ajout 0.2.0]**

```json
{ "type": "setAssignMode", "enabled": true }
```

Assistant d'assignation : dans le menu Contrôles d'ACE, le joueur sélectionne une case puis appuie sur la touche du Stream Deck ; le bridge envoie la combinaison et ACE l'enregistre. **Seule exception** à « rien n'est envoyé hors conduite ».

- Réponse : un nouveau `state`, avec `assign` non nul. Tous les clients voient `assign`.
- Jamais actif au démarrage. Fin : après 5 minutes, à la déconnexion du client qui l'a activé, ou avec `"enabled": false`, envoyé par n'importe quel client. Un nouveau `"enabled": true` relance les 5 minutes.
- Pendant ce mode, si `game.status` vaut `menu`, `paused` ou `replay` et qu'ACE est au premier plan, une `command` envoie **une** frappe brève, quelle que soit l'action et sans regarder la voiture : `next` envoie la touche « + », et `press` une frappe et non un maintien (le `release` qui suit reçoit `notPressed`, à ignorer). `set` reste refusée.
- Réponse à la commande : `sent`, ou `rejected` avec `gameNotForeground`, `commandsDisabled`, `noKey`, `busy` ou `sendFailed`.
- En conduite, les commandes marchent comme d'habitude. Jeu fermé, version inconnue ou spectateur : refusées comme d'habitude.

## 4. Réponse à une commande : `result`

```json
{
  "type": "result", "id": "c17", "control": "tc", "action": "increase",
  "outcome": "confirmed", "reason": null, "previous": 6, "value": 7,
  "message": "tc : 6 -> 7"
}
```

| `outcome` | Sens |
|---|---|
| `confirmed` | touche envoyée, et changement **relu** dans la télémétrie |
| `noEffect` | touche envoyée, rien n'a changé (touche non assignée dans ACE ?) |
| `sent` | touche envoyée, effet **non vérifiable** : contrôle sans état, ou `press` d'un maintien |
| `rejected` | rien n'a été envoyé ; `reason` dit pourquoi |
| `stopped` **[ajout 0.2.0]** | action `set` seulement : arrêt avant la cible (§3.6) |

`message` sert au journal (en français) ; le plugin affiche d'après `outcome` et `reason`.

| `reason` avec `rejected` | Sens |
|---|---|
| `unknownControl`, `unsupportedAction` | contrôle ou action inconnu de ce bridge |
| `commandsDisabled` | commandes coupées |
| `gameClosed`, `unsupportedVersion`, `notDriving` | voir `game.status` |
| `absent`, `fixed` | voir `availability` |
| `noKey` | aucune touche configurée dans le bridge |
| `atLimit` | déjà au maximum (ou au minimum) |
| `ignitionOff`, `engineRunning` | démarreur seulement : contact coupé, ou moteur déjà en marche |
| `gameNotForeground` | ACE n'est pas la fenêtre active |
| `busy` | trop d'appuis en attente, ou appui en attente depuis plus d'une seconde |
| `notPressed` | `release` sans `press` réussi |
| `sendFailed` | Windows a refusé la touche |

Avec `noEffect`, `reason` vaut `null`, ou `oppositeDirection` : la valeur a bougé dans l'autre sens (touches - et + inversées).

Les réponses peuvent arriver dans un autre ordre que les commandes : se fier à `id`. Délai habituel inférieur à 1 seconde, au pire 4 secondes (20 pour `set`).

### Cas du cycle des feux (`lights`, action `next`)

- Sous le maximum : un pas vers le haut.
- Au maximum : le bridge essaie « + » et relit. Si rien ne change, il redescend à 0 avec « - », **hors ligne seulement** et si « - » a une touche. Sinon : `noEffect`.

## 5. Catalogue des contrôles (première version)

État : la donnée dont vient `value`. « — » : aucun état, `value` vaut toujours `null`.

| `id` | Famille | Contrôle d'ACE | `value` |
|---|---|---|---|
| `tc` | setting | Antipatinage | niveau |
| `tcCut` | setting | Antipatinage TC Cut | niveau |
| `abs` | setting | ABS | niveau |
| `esc` | setting | ESC | niveau |
| `brakeBias` | setting | Répartition du freinage ; `increase` = vers l'avant | fraction à l'avant (0,56 = 56 %) |
| `ebb` | setting | EBB | niveau |
| `engineMap` | setting | Cartographie moteur | niveau |
| `performanceMode` | setting | Mode performance | niveau, et son nom dans `text` |
| `ersRecharge` | setting | ERS Recharging Map | valeur brute du jeu, 0 à 1 (unité à vérifier) |
| `ersDeployment` | setting | ERS Deployment Map | niveau |
| `diffPower` | setting | Différentiel, puissance | niveau |
| `diffCoast` | setting | Différentiel, glisse | niveau |
| `wipers` | setting | Essuie-glaces | niveau |
| `lights` | cycle | Feux | 0 = éteints, 1, 2… |
| `ignition` | toggle | Allumage | contact mis |
| `pitLimiter` | toggle | Limiteur de stand | actif |
| `ersHeat` | toggle | Charge thermique ERS | active |
| `ersOvertake` | hold | Dépassement ERS | actif (tant que la touche est tenue) |
| `drs` | toggle | DRS | ouvert |
| `rainLights` | toggle | Lumières de pluie | allumées |
| `indicatorLeft` | toggle | Indicateur de direction gauche | allumé |
| `indicatorRight` | toggle | Indicateur de direction droit | allumé |
| `hazards` | toggle | Feux de détresse | allumés |
| `starter` | hold | Démarreur | moteur tournant |
| `flash` | hold | Appels de phares | allumés |
| `horn` | hold | Klaxon | — |
| `lookLeft` | hold | Regarder à gauche | — |
| `lookRight` | hold | Regarder à droite | — |
| `lookBack` | hold | Regarder derrière | — |
| `retractableLights` | toggle | Phares rétractables | sortis |
| `cameraDriving` | pulse | Pilotable (vue de conduite) | — |
| `cameraOnboard` | pulse | À bord | — |
| `cameraOnboardFree` | pulse | Vue libre à bord | — |
| `cameraTrack` | pulse | Circuit | — |
| `cameraHelicopter` | pulse | Hélicoptère | — |

`ignition`, `pitLimiter` et `starter` sont toujours `adjustable` quand une voiture est en piste : le jeu les annonce « non modifiables » à tort. `ersOvertake` est `adjustable` sur toute voiture à ERS, sinon `absent`.

Les clignotants et les warnings suivent la donnée du jeu telle quelle. On ne sait pas encore si elle clignote ou reste fixe **[À VÉRIFIER]** : le plugin doit supporter les deux.

## 6. Exemples

| Fichier | Contenu |
|---|---|
| `exemples/hello.json` | accueil |
| `exemples/gt3cup.state.json`, `gt3cup.controls.json` | Porsche 911 GT3 Cup (992) |
| `exemples/964.state.json`, `964.controls.json` | Porsche 911 Turbo 3.6 (964) |
| `exemples/sf25.state.json`, `sf25.controls.json` | Ferrari SF25 |
| `exemples/closed.state.json`, `closed.controls.json` | jeu fermé |
| `exemples/results.json` | tableau de réponses typiques |
| `exemples/targetResults.json` | tableau de réponses à `set` |
| `exemples/keyResults.json` | tableau de réponses à `setKey` |
| `exemples/requests.json` | tableau de messages du plugin |
| `exemples/assign.state.json` | menu du jeu, assistant d'assignation actif |

Capacités et valeurs des contrôles : relevés réels du 2026-12-13 (ACE 0.10.1), sauf le contact, accordé au moteur. Télémétrie : valeurs plausibles inventées. Touches : une configuration d'exemple, où certains contrôles n'en ont pas ; ce ne sont pas les touches par défaut.
