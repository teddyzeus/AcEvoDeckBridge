# Installer AcEvoDeck Bridge

Programme Windows gratuit qui relie Assetto Corsa EVO (ACE) au plugin Stream Deck AcEvoDeck. Projet indépendant, sans lien avec KUNOS Simulazioni, 505 Games ni Elgato.

Il faut Windows 10 ou 11, 64 bits. Rien d'autre à installer.

**État : version 0.2.2, première version.** Vérifié en jeu (ACE 0.10.1, accès anticipé) : la lecture des données (conduite, réglages, ce que chaque voiture permet) et une commande, TC +. Toutes les autres commandes, les combinaisons de touches, la valeur cible et l'assistant d'assignation n'ont été essayés qu'avec la démo intégrée. Rien n'a encore été essayé en ligne.

## 1. Installer

1. Sur la [page des versions](https://github.com/teddyzeus/AcEvoDeckBridge/releases), télécharger `AcEvoBridge-0.2.2-win-x64.zip` et `SHA256SUMS.txt`. Si le navigateur dit que le fichier est rarement téléchargé, choisir de le conserver.
2. Facultatif mais conseillé : vérifier le zip. Dans PowerShell, dans le dossier des téléchargements :

   ```powershell
   Get-FileHash .\AcEvoBridge-0.2.2-win-x64.zip -Algorithm SHA256
   ```

   Le résultat doit être la première ligne de `SHA256SUMS.txt` (majuscules ou minuscules, peu importe). S'il diffère, ne lancez pas le programme : téléchargez-le de nouveau.
3. Extraire le zip dans le dossier de votre choix, par exemple `Documents\AcEvoDeck Bridge`. Il contient `AcEvoBridge.exe`, ce guide, la licence et le journal des versions.
4. Lancer `AcEvoBridge.exe`. **Windows SmartScreen affichera sans doute « Windows a protégé votre ordinateur »** : le programme n'est pas signé, car un certificat de signature est payant chaque année. Si l'empreinte était la bonne et que vous faites confiance au projet : « Informations complémentaires », puis « Exécuter quand même ». Windows s'en souvient pour ce fichier.
5. Aucune fenêtre ne s'ouvre : le bridge est une icône près de l'horloge, parfois cachée derrière la flèche `^`.

La version installée figure en tête du menu de l'icône, et dans les propriétés du fichier, onglet « Détails ».

| Pastille | Sens |
|---|---|
| grise | jeu fermé |
| orange | jeu lancé, commandes refusées (menu, pause, autre fenêtre…) |
| verte | prêt |
| violette | assistant d'assignation actif |

Un clic droit donne la version, l'état, le dernier refus, la configuration, le journal, **Lancer avec Windows** (décoché au départ) et **Quitter**. L'icône parle français si Windows est en français, anglais sinon ; le journal est en français.

## 2. Régler les touches dans ACE

Le jeu ne sait pas recevoir de commandes : le bridge appuie sur des touches du clavier. **Chaque contrôle doit avoir la même touche dans ACE et dans le bridge.** Le bridge ne change rien dans ACE, c'est vous qui assignez.

1. Lancer ACE **sans** droits d'administrateur, sinon Windows bloque les touches.
2. Dans ACE, menu Contrôles, colonne **clavier**, assigner la touche conseillée des contrôles voulus : le tableau est dans le [README](../README.md#set-up-the-keys), et chaque touche figure dans la configuration.
3. Un contrôle a déjà une touche ? La garder, et choisir la même dans le plugin ou dans la configuration.
4. En piste, **hors ligne**, essayer chaque touche.

**Vérifier d'abord les touches simples (A, E, I, J, R, F1 à F6)** : si ACE s'en sert déjà pour autre chose chez vous, choisissez-en une autre des deux côtés.

La configuration est `%USERPROFILE%\AcEvoDeck\bridge.json`, créée au premier lancement. Elle est relue dès qu'elle est enregistrée. `""` = aucune touche.

## 3. En cas de problème

| Constat | Que faire |
|---|---|
| Rien ne bouge dans le jeu | les deux touches sont différentes, ou ACE est lancé en administrateur |
| La valeur part dans l'autre sens | les touches − et + sont croisées |
| La commande est refusée | clic droit sur l'icône : la dernière raison y est écrite |
| « Le bridge ne peut pas ouvrir le port » | un autre bridge est déjà lancé ; sinon, changer `port` dans la configuration et dans le plugin |
| « Version du jeu inconnue » | une mise à jour d'ACE a changé ses données : attendre une nouvelle version du bridge |

## 4. Vie privée

Le bridge n'écoute que sur votre ordinateur (`127.0.0.1`) et n'envoie rien sur Internet : ni compte, ni statistiques. Il n'écrit que sa configuration et son journal, gardé 7 jours, dans `%USERPROFILE%\AcEvoDeck`, et la valeur de démarrage de Windows si vous cochez la case.

## 5. En ligne

**Aucune promesse** que les touches simulées soient acceptées en ligne. Le règlement du serveur, de la ligue ou de l'épreuve prime : lisez-le avant. Dans le doute, mettez `"commandsEnabled": false` : l'affichage reste, aucune commande ne part.

## 6. Désinstaller

Décocher « Lancer avec Windows » s'il est coché, quitter le bridge, puis supprimer le dossier où vous l'avez extrait et le dossier `%USERPROFILE%\AcEvoDeck`.
