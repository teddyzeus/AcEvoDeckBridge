# Installer AcEvoDeck Bridge

Programme Windows gratuit qui relie Assetto Corsa EVO (ACE) au plugin Stream Deck AcEvoDeck. Projet indépendant, sans lien avec KUNOS Simulazioni, 505 Games ni Elgato.

Le manuel complet du plugin (touches, cadrans, réglages, dépannage) : [MANUEL.md](https://github.com/teddyzeus/AcEvoDeckBridge/blob/main/docs/manuel/MANUEL.md).

Il faut Windows 10 ou 11, 64 bits. Rien d'autre à installer.

**État : version 0.2.5 (première version publique : 0.2.4).** Essayé en jeu du 15 au 23 décembre 2026 (accès anticipé), sur plus de quinze voitures, de la Golf GTI Mk1 à la Ferrari SF25 : la lecture des données (conduite, réglages, ce que chaque voiture permet) ; TC, ABS, répartition de freinage, EBB, cartographie, mode de performance, ERS (sauf la carte de déploiement), DRS et essuie-glaces ; une valeur cible de TC, d'ABS, de répartition et d'EBB ; le contact, le démarreur, le limiteur, les phares (rétractables compris), les appels, le feu de pluie, les clignotants, les feux de détresse, le klaxon, les caméras et les regards ; l'assistant d'assignation. Essayés en jeu, effet pas encore confirmé : la carte de déploiement ERS et les différentiels (touches envoyées, changement pas encore confirmé) ; l'ESC, sur une seule voiture (Golf 8 GTI Clubsport), sans effet, peut-être faute de touche assignée dans le jeu. Essayé seulement avec la démo intégrée : TC Cut (aucune voiture essayée n'a permis de le régler). Rien n'a encore été essayé en ligne.

Un replay ne se distingue pas dans les données du jeu : lancé du menu principal, il ressemble au menu ; lancé du menu pause, à la pause. Dans les deux cas, le bridge n'envoie rien.

## 1. Installer

1. Sur la [page des versions](https://github.com/teddyzeus/AcEvoDeckBridge/releases), télécharger `AcEvoBridge-0.2.5-win-x64.zip` et `SHA256SUMS.txt`. Si le navigateur dit que le fichier est rarement téléchargé, choisir de le conserver.
2. Facultatif mais conseillé : vérifier le zip. Dans PowerShell, dans le dossier des téléchargements :

   ```powershell
   Get-FileHash .\AcEvoBridge-0.2.5-win-x64.zip -Algorithm SHA256
   ```

   Le résultat doit être la première ligne de `SHA256SUMS.txt` (majuscules ou minuscules, peu importe). S'il diffère, ne lancez pas le programme : téléchargez-le de nouveau.
3. Extraire le zip dans le dossier de votre choix, par exemple `Documents\AcEvoDeck Bridge`. Il contient `AcEvoBridge.exe`, ce guide, la licence et le journal des versions.
4. Lancer `AcEvoBridge.exe`. **Windows SmartScreen affichera sans doute « Windows a protégé votre ordinateur »** : le programme n'est pas signé, car un certificat de signature est payant chaque année. Si l'empreinte était la bonne et que vous faites confiance au projet : « Informations complémentaires », puis « Exécuter quand même ». Windows s'en souvient pour ce fichier.

   **Windows 11 : Contrôle intelligent des applications.** S'il est actif, il bloque le bridge, qui n'est pas signé. Contrairement à SmartScreen, il ne propose ni « Exécuter quand même », ni exception pour un seul programme. La seule solution est de le désactiver : Sécurité Windows > Contrôle des applications et du navigateur > Paramètres du Contrôle intelligent des applications > Désactivé. Cela réduit la protection de tout l'ordinateur, pas seulement pour le bridge : c'est votre choix. Un Windows 11 à jour permet de le réactiver au même endroit, sans réinstaller Windows.

5. Une petite fenêtre dit que le bridge est lancé, avec l'état du jeu et du Stream Deck. Vous pouvez la fermer : le bridge continue de tourner, en icône près de l'horloge, parfois cachée derrière la flèche `^`. Pour revoir la fenêtre, double-cliquer sur l'icône ou relancer le programme. Pour quitter, clic droit sur l'icône.

La version installée figure en tête du menu de l'icône, et dans les propriétés du fichier, onglet « Détails ».

| Pastille | Sens |
|---|---|
| <img src="images/pastille-grise.png" width="20" alt="pastille grise"> grise | jeu fermé |
| <img src="images/pastille-orange.png" width="20" alt="pastille orange"> orange | jeu lancé, commandes refusées (menu, pause, autre fenêtre…) |
| <img src="images/pastille-verte.png" width="20" alt="pastille verte"> verte | prêt |
| <img src="images/pastille-violette.png" width="20" alt="pastille violette"> violette | assistant d'assignation actif |

Un clic droit donne la version, l'état, le dernier refus, **Afficher la fenêtre**, la configuration, le journal, **Lancer avec Windows** (décoché au départ, aussi dans la fenêtre) et **Quitter**. Lancé avec Windows, le bridge n'ouvre pas sa fenêtre. L'icône, la fenêtre, celle de la console et le journal sont en français si Windows est en français, en anglais sinon.

<img src="images/menu-icone.png" width="198" alt="Menu du clic droit sur l’icône du bridge : version, état, dernier refus, Afficher la fenêtre, Ouvrir la configuration, Ouvrir le journal, Lancer avec Windows, Quitter">

## 2. Régler les touches dans ACE

Le jeu ne sait pas recevoir de commandes : le bridge appuie sur des touches du clavier. **Chaque contrôle doit avoir la même touche dans ACE et dans le bridge.** Le bridge ne change rien dans ACE, c'est vous qui assignez.

1. Lancer ACE **sans** droits d'administrateur, sinon Windows bloque les touches.
2. Dans ACE, menu Contrôles, colonne **clavier**, assigner la touche conseillée des contrôles voulus : le tableau est dans le [README](../README.md#set-up-the-keys), et chaque touche figure dans la configuration.
3. Un contrôle a déjà une touche ? La garder, et choisir la même dans le plugin ou dans la configuration.
4. En piste, **hors ligne**, essayer chaque touche.

**Vérifier d'abord F1 à F6**, seules touches conseillées sans Ctrl : si ACE s'en sert déjà pour autre chose chez vous, choisissez-en une autre des deux côtés.

Une configuration écrite par une version précédente garde ses touches : le bridge ne les remplace jamais. Avant 0.2.3, contact, démarreur, feux de détresse, lumières de pluie et feux + étaient des lettres seules (I, J, E, R, A).

La configuration est `%USERPROFILE%\AcEvoDeck\bridge.json`, créée au premier lancement, en anglais pour tout le monde, avec un commentaire qui nomme chaque contrôle (un fichier créé par une version précédente garde ses commentaires en français). Elle est relue dès qu'elle est enregistrée. `""` = aucune touche.

## 3. Configurer le plugin

1. Installer le plugin AcEvoDeck dans l'application Stream Deck : depuis le Marketplace d'Elgato, ou par un double-clic sur le fichier `.streamDeckPlugin`. Ses 14 actions apparaissent dans la liste des actions, sous « AcEvoDeck ». Appareils pris en charge : le Stream Deck 15 touches et le XL, et, avec leurs cadrans, le **Stream Deck +** et le **Stream Deck + XL** : sept des actions se posent aussi sur un cadran (aides, répartition, cartographie, mode de performance, ERS, différentiels, essuie-glaces, phares, clignotants, clé de contact). Les cadrans ont été essayés sur un vrai Stream Deck +, pas sur un + XL.

2. Installer le profil : il vient avec le plugin, et Stream Deck propose, à l'installation du plugin, le profil **AcEvoDeck** (15 touches), **AcEvoDeck XL**, **AcEvoDeck +** (Stream Deck + : quatre pages de 8 touches et 4 cadrans) et **AcEvoDeck + XL** (les pages du XL, avec 6 cadrans par page). Un profil AcEvoDeck existant n'est jamais remplacé : le nouveau s'ajoute à côté. Le profil suffit pour commencer.

3. Pour une touche à vous : glisser une action AcEvoDeck sur une touche, ou cliquer sur une touche existante. Ses réglages s'affichent dessous ; le bridge doit tourner, le jeu peut être fermé.
4. Dans ces réglages : la **Fonction**, le **Rôle** (Touche +, Touche -, Valeur seule, Valeur cible…) et la **touche clavier**, la même que dans ACE. **Modifier**, puis appuyer sur la touche ; ou **Conseillée** ; ou une touche de **F13 – F24**. Le choix est enregistré dans la configuration du bridge et vaut pour toutes les touches qui font la même chose.

   <img src="images/panneau-reglage-fr.png" width="376" alt="Réglages d'une touche TC + : fonction, rôle, touches clavier - et +">
5. **L'assistant d'assignation**, dans les réglages de la touche État : **Démarrer**, puis dans ACE, menu Contrôles, sélectionner une case de la colonne clavier, et appuyer sur la touche du Stream Deck. Sa combinaison part une fois, ACE l'enregistre. Il s'arrête seul après 5 minutes ; la pastille du bridge est violette pendant ce temps.

   <img src="images/panneau-etat-fr.png" width="376" alt="Réglages de la touche État : assistant d'assignation et réglages communs">
6. **Réglages communs à toutes les touches**, en bas de chaque panneau : commandes permises ou non, unités, **Langue**, et **Port du bridge** (18766). Ne le changer que si `port` a été changé dans la configuration du bridge : la même valeur des deux côtés.
7. **Le pack AcEvoDeck Icons** est inclus dans le plugin. Le haut du panneau de réglages le propose jusqu'à votre réponse (**Installer AcEvoDeck Icons** ou **Non merci**), et le bouton **Installer AcEvoDeck Icons** reste à la fin des réglages communs. Un clic confie le pack à Stream Deck, qui l'installe ou vous demande de confirmer. C'est aussi un produit gratuit à part sur le Marketplace d'Elgato.

## 4. En cas de problème

| Constat | Que faire |
|---|---|
| Windows bloque le bridge sans proposer de l'exécuter | le Contrôle intelligent des applications est actif : voir l'étape 1, point 4 |
| Rien ne bouge dans le jeu | les deux touches sont différentes, ou ACE est lancé en administrateur |
| La valeur part dans l'autre sens | les touches − et + sont croisées |
| La commande est refusée | clic droit sur l'icône : la dernière raison y est écrite |
| « Le bridge ne peut pas ouvrir le port » | un autre programme, ou un bridge plus ancien déjà lancé, occupe ce port : quitter ce bridge ; sinon, changer `port` dans la configuration et dans le plugin |
| « Version du jeu inconnue » | une mise à jour d'ACE a changé ses données : attendre une nouvelle version du bridge |

## 5. Vie privée

Le bridge n'écoute que sur votre ordinateur (`127.0.0.1`) et n'envoie rien sur Internet : ni compte, ni statistiques. Il n'écrit que sa configuration et son journal, gardé 7 jours, dans `%USERPROFILE%\AcEvoDeck`, et la valeur de démarrage de Windows si vous cochez la case.

## 6. En ligne

**Aucune promesse** que les touches simulées soient acceptées en ligne. Le règlement du serveur, de la ligue ou de l'épreuve prime : lisez-le avant. Dans le doute, mettez `"commandsEnabled": false` : l'affichage reste, aucune commande ne part.

## 7. Désinstaller

Décocher « Lancer avec Windows » s'il est coché, quitter le bridge, puis supprimer le dossier où vous l'avez extrait et le dossier `%USERPROFILE%\AcEvoDeck`.
