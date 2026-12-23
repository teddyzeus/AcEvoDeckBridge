# Bridge AcEvoDeck : notes de développement

Programme Windows qui relie Assetto Corsa EVO au plugin Stream Deck : il lit la mémoire partagée officielle du jeu, en lecture seule, et envoie au jeu les touches clavier demandées par le plugin. Il ne modifie ni le jeu ni ses réglages.

- Protocole : [`../protocol/PROTOCOLE.md`](../protocol/PROTOCOLE.md).
- État : version 0.2.5. Essayé en jeu du 2026-12-15 au 2026-12-23 sur plus de quinze voitures : lecture, commandes et valeurs cibles. Effet pas encore confirmé en jeu : déploiement ERS, différentiels (touches envoyées) et ESC (sans effet sur la Golf 8 GTI Clubsport, touche peut-être non assignée). Seulement en démo : TC Cut. Le replay n'est pas reconnaissable : il passe pour le menu ou pour la pause, et rien n'est envoyé.
- Les commandes ci-dessous se lancent depuis la racine du dépôt.
- Les commandes `dotnet` demandent le SDK .NET 8 ; l'exécutable autonome ne demande rien. Un seul bridge à la fois. Rien n'est lancé au démarrage de Windows, sauf si on coche la case prévue.

## Lancer la démo, sans le jeu

```powershell
dotnet run --project bridge/src/AcEvoBridge -- --demo
```

Une console s'ouvre, avec la fenêtre d'accueil et une icône près de l'horloge. Trois voitures factices roulent et réagissent aux commandes. **Aucune touche n'est envoyée, et `bridge.json` n'est pas modifié** : les touches choisies dans le plugin durent jusqu'à l'arrêt. Dans la console :

| Touche | Effet |
|---|---|
| `1`, `2`, `3` | 911 GT3 Cup, 911 Turbo 3.6 (964), Ferrari SF25 |
| `P` | pause, ou reprise |
| `H` | hors piste (menus du jeu), ou retour en piste : pour essayer l'assistant d'assignation |
| `T` | TC + fait « au volant » : arrête une valeur cible en cours |
| `F` | ACE au premier plan, ou en arrière-plan |
| `O` | en ligne, ou hors ligne |
| `J` | jeu fermé, ou ouvert |
| `V` | version du jeu inconnue, ou connue |
| `Ctrl + C` | arrêter |

La 964 démarre moteur coupé, pour essayer le contact puis le démarreur. Les feux factices ne bouclent pas au maximum : le retour à « éteints » passe par « - » et prend presque une seconde.

Toutes les commandes ont une touche fictive. Pour ne garder que les touches de la configuration, et voir « sans touche » les contrôles qu'on y a laissés vides :

```powershell
dotnet run --project bridge/src/AcEvoBridge -- --demo --real-keys
```

## Lancer avec le jeu

```powershell
dotnet run --project bridge/src/AcEvoBridge
```

Une petite fenêtre dit que le bridge est lancé ; la fermer ne le quitte pas, il reste une **icône près de l'horloge** (parfois cachée derrière la flèche `^`). Un double-clic sur l'icône ou un second lancement la rouvre. Avec `-- --background`, elle ne s'ouvre pas. Ajouter `-- --console` pour voir le journal en direct.

| Pastille | Sens |
|---|---|
| grise | jeu fermé |
| orange | jeu lancé, commandes refusées (menu, pause, autre fenêtre…) |
| verte | prêt |
| violette | assistant d'assignation actif |

Un clic droit donne la version, l'état, le dernier refus, **Afficher la fenêtre**, la configuration, le journal, la case **Lancer avec Windows** (décochée au départ) et **Quitter**. L'icône, la fenêtre d'accueil, `--help`, les erreurs d'options, la fenêtre de la console et le journal sont en français si Windows est en français, en anglais sinon (`TrayText`, `ConsoleText`). Le texte `message` des réponses du protocole reste en français.

1. Lancer ACE **sans** droits d'administrateur, sinon Windows bloque les touches.
2. Prendre une voiture en piste, **hors ligne**.
3. Garder ACE au premier plan : sinon, rien n'est envoyé.
4. Appuyer sur une touche du Stream Deck. Le bridge écrit chaque commande et son résultat dans le journal.

| Résultat | Que faire |
|---|---|
| `6 -> 7` | la commande a marché, relue dans le jeu |
| `aucun changement` | la touche du bridge et celle du menu Contrôles d'ACE sont différentes, ou ACE est lancé en administrateur |
| `aucune touche configurée` | l'assigner dans ACE **et** dans la configuration |
| `dans l'autre sens` | les touches - et + sont croisées |

**Quitter** dans le menu de l'icône, ou fermer la fenêtre de la console s'il y en a une, arrête le bridge et relâche toute touche maintenue.

## Assigner les touches dans ACE (assistant)

Pour enregistrer dans ACE une combinaison difficile à taper, ou F13 à F24 qui n'existent sur aucun clavier :

1. Dans Stream Deck, cliquer sur la touche État, puis « Démarrer ». La pastille devient violette.
2. Dans ACE, menu Contrôles, sélectionner une case de la colonne clavier.
3. Appuyer sur la touche du Stream Deck : le bridge envoie la combinaison **une fois**, ACE l'enregistre.

L'assistant s'arrête seul après 5 minutes, si le plugin se déconnecte, ou sur demande. En dehors de lui, rien n'est envoyé dans les menus.

## Changer une touche

Le plus simple : dans Stream Deck, sélectionner la touche, « Modifier », puis appuyer sur la touche voulue ; le bridge l'écrit alors lui-même dans le fichier, sans toucher au reste. À la main :

```powershell
notepad $HOME\AcEvoDeck\bridge.json
```

Le fichier est créé au premier lancement, avec une touche conseillée pour chaque contrôle (depuis 0.2.3, des combinaisons `Ctrl+Shift` partout sauf les caméras, F1 à F6). Un fichier déjà présent n'est jamais remplacé : il garde ses touches, même les lettres seules d'avant 0.2.3. Mettre la même touche que dans le menu Contrôles d'ACE, colonne clavier, puis enregistrer : le bridge la relit aussitôt et le note au journal.

Exemples : `"K"`, `"F5"`, `"Num+"`, `"Home"`, `"Ctrl+Shift+S"`. Les noms français `Maj`, `Origine`, `Fin`, `Suppr`, `Inser` sont acceptés. `""` = aucune touche. `"Code:KeyQ"` désigne une touche par sa position : c'est ainsi que le plugin écrit les lettres captées.

Si le menu d'ACE affiche un caractère dont la touche n'est pas claire (`#` ou `$` par exemple), réassigner le contrôle dans ACE sur une touche claire et la recopier ici.

`"commandsEnabled": false` met le bridge en lecture seule.

## Journaux

Un fichier par jour dans `$HOME\AcEvoDeck\logs`, gardé 7 jours.

## Exécutable autonome

```powershell
dotnet publish bridge/src/AcEvoBridge -p:PublishProfile=autonome
```

Donne `bridge/publication/AcEvoBridge.exe` (environ 66 Mo, hors de git) et son empreinte, `AcEvoBridge.exe.sha256`. Seul le premier est à copier sur un PC Windows 64 bits sans rien installer. Il n'est pas signé : au premier lancement d'un fichier téléchargé, Windows peut afficher un avertissement. `AcEvoBridge.exe --version` écrit sa version et quitte.

## Paquet de téléchargement

```powershell
node scripts/package.mjs
```

Vérifie que la version du projet, celle du journal des versions et celle du README concordent, lance les tests, publie l'exécutable autonome, puis écrit dans `bridge/publication/` : `AcEvoBridge-<version>-win-x64.zip` (exécutable, notices, licence, mentions des tiers, journal des versions), `SHA256SUMS.txt` et les notes de version. Au moindre échec, rien n'est écrit. Rien n'est envoyé nulle part. Demande Node.js 22 ou plus.

L'intégration continue (`.github/workflows/build.yml`) compile et teste à chaque envoi ; sur une étiquette `v*`, elle lance ce même script et joint le paquet à une version GitHub en brouillon, publiée ensuite à la main.

## Tests

```powershell
dotnet test bridge
```

Sans jeu, et sans aucune touche envoyée.

## Organisation du code

| Dossier | Rôle |
|---|---|
| `Telemetry/` | mémoire partagée, traduction en image neutre, jeu factice |
| `Controls/` | catalogue des 49 contrôles, disponibilité par voiture, touches, commandes, assistant d'assignation |
| `Protocol/` | messages JSON |
| `Server/` | serveur WebSocket, repris d'[`orbitdeck-bridge`](https://github.com/teddyzeus/orbitdeck-bridge) |

À la racine : configuration et son écriture, icône (`Tray.cs`), fenêtre d'accueil (`WelcomeWindow.cs`), second lancement (`SingleInstance.cs`), lancement avec Windows (`AutoStart.cs`).

Ajouter un contrôle : une ligne dans `Controls/Catalog.cs`, et son champ dans `Telemetry/FrameMapper.cs` s'il a un état.
