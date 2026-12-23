# AcEvoDeck — Manuel

AcEvoDeck met **Assetto Corsa EVO** (ACE) sur votre Stream Deck : la télémétrie en direct sur les touches, et les réglages de la voiture à portée de doigt (aides, freinage, moteur, ERS, feux, caméras…), **seulement quand la voiture les possède**.

> Version du plugin : 1.0.0. Les fonctions marquées **à vérifier** ont été vérifiées sans le jeu, mais pas encore en jeu.
> Les icônes de ce manuel sont celles affichées sur les touches aujourd'hui : voyants en couleur (phares, feu de pluie, clignotants, warnings, appels, phares rétractables, essuie-glaces, TC, ABS), icônes de réglage en couleur et pictogrammes blancs, chacun sur le fond sombre de la touche ; pour les touches que le plugin dessine lui-même (affichages, caméras, menus, niveaux), l'image est la touche entière.
> Les images montrent le plugin en français. Version anglaise de ce manuel : [`MANUAL.md`](MANUAL.md).
> Ce manuel appelle **cadran** chaque bouton rotatif du Stream Deck + ; le logiciel Stream Deck emploie peut-être un autre mot en français (à relever).

Le manuel a deux parties. La **partie 1** vous met en piste : installer, lire une touche, utiliser le profil livré, se servir des cadrans d'un Stream Deck +. La **partie 2** est la référence : chaque action, chaque fonction, chaque option du panneau de réglages, chaque état et chaque message, avec le contrôle à assigner dans ACE.

**Sommaire**

**Partie 1 — Prise en main**

1. [Démarrer en 5 minutes](#1-démarrer-en-5-minutes)
2. [Lire une touche](#2-lire-une-touche)
3. [Le profil livré, page par page](#3-le-profil-livré-page-par-page)
4. [Cadrans (Stream Deck + et + XL)](#4-cadrans-stream-deck--et--xl)
5. [Régler une touche, l'essentiel](#5-régler-une-touche-lessentiel)
6. [Édition Lite](#6-édition-lite)
7. [Questions fréquentes et dépannage](#7-questions-fréquentes-et-dépannage)

**Partie 2 — Référence**

- [R1. Lire la référence](#r1-lire-la-référence)
- [R2. Le panneau de réglages, champ par champ](#r2-le-panneau-de-réglages-champ-par-champ)
- [R3. Rôles des réglages](#r3-rôles-des-réglages)
- [R4. États communs à toutes les touches](#r4-états-communs-à-toutes-les-touches)
- Les actions, dans l'ordre de la liste de Stream Deck : [R5. État](#r5-état) · [R6. Conduite](#r6-conduite) · [R7. Contact et moteur](#r7-contact-et-moteur) · [R8. Antipatinage](#r8-antipatinage) · [R9. Freinage](#r9-freinage) · [R10. Monoplace](#r10-monoplace) · [R11. Moteur et transmission](#r11-moteur-et-transmission) · [R12. Éclairage](#r12-éclairage) · [R13. Course](#r13-course) · [R14. Chronos](#r14-chronos) · [R15. Carburant](#r15-carburant) · [R16. Pneus](#r16-pneus) · [R17. Caméra](#r17-caméra) · [R18. Utilitaire](#r18-utilitaire)
- [R19. Pages de menu, niveaux et touches de dossier](#r19-pages-de-menu-niveaux-et-touches-de-dossier)
- [R21. Tous les messages](#r21-tous-les-messages)
- [R22. Contrôles à assigner dans ACE](#r22-contrôles-à-assigner-dans-ace)
- [R23. Cadrans, fonction par fonction](#r23-cadrans-fonction-par-fonction)

---

# Partie 1 — Prise en main

## 1. Démarrer en 5 minutes

AcEvoDeck a deux parties : le **plugin** Stream Deck et le **bridge**, un petit programme Windows qui lit les données du jeu et lui envoie les commandes sous forme de touches clavier. Il ne modifie ni le jeu ni ses réglages.

| # | Étape | Détail |
|---|---|---|
| 1 | Télécharger et lancer le bridge | Gratuit, sur sa [page des versions](https://github.com/teddyzeus/AcEvoDeckBridge/releases) : téléchargez le zip, extrayez-le, lancez `AcEvoBridge.exe` ; rien à installer. Le programme n'est pas signé : Windows peut afficher un avertissement, ou le bloquer si le Contrôle intelligent des applications est actif ([que faire](#7-questions-fréquentes-et-dépannage)). Une petite fenêtre dit que le bridge est lancé ; vous pouvez la fermer, il continue de tourner. Il vit dans une **icône près de l'horloge** (parfois derrière la flèche `^`) : grise = jeu fermé, orange = jeu lancé mais commandes refusées, verte = prêt, violette = assistant actif. Pour revoir la fenêtre, double-cliquez sur l'icône ou relancez le programme. Clic droit : état, **Afficher la fenêtre**, **Lancer avec Windows** (décoché au départ), **Quitter**. |
| 2 | Installer le plugin | Ses **14 actions** apparaissent dans la liste des actions sous « AcEvoDeck », rangées par thème ([R2](#r2-le-panneau-de-réglages-champ-par-champ)) ; sept d'entre elles se posent aussi sur un cadran ([§4](#4-cadrans-stream-deck--et--xl)). Les profils et le pack **AcEvoDeck Icons** viennent avec lui (étape 3, et le pack sous ce tableau). |
| 3 | Ajouter le profil | Les profils viennent **avec le plugin** : à son installation, Stream Deck propose le profil **AcEvoDeck** (15 touches), **AcEvoDeck XL**, et, pour les appareils à cadrans, **AcEvoDeck +** (Stream Deck +) et **AcEvoDeck + XL** (Stream Deck + XL). Un profil AcEvoDeck existant n'est jamais remplacé : le nouveau s'ajoute à côté. |
| 4 | Lancer ACE | **Sans** droits d'administrateur, sinon Windows bloque les touches. Prendre une voiture en piste, **hors ligne** pour commencer. La touche **État** (dossier Vues) passe à **PRÊT** et au nom de la voiture. |
| 5 | Assigner les touches dans ACE | Une commande ne marche que si la même touche clavier est assignée dans ACE (menu **Contrôles**, colonne **clavier**). Le plus simple : **l'assistant** (ci-dessous). Liste complète : [R22](#r22-contrôles-à-assigner-dans-ace). Commencez par celles que vous utilisez. |
| 6 | Essayer | En piste, ACE au premier plan, appuyez sur une touche. Si la valeur ou le voyant change, le jeu a bien reçu la commande. **PAS D'EFFET** = assignation à reprendre. |

Le plugin parle la langue de Stream Deck. Pour choisir le français ou l'anglais, utilisez le réglage **Langue** de n'importe quelle touche ([R2](#r2-le-panneau-de-réglages-champ-par-champ)).

**Le pack AcEvoDeck Icons** est inclus dans le plugin : 291 icônes dans le style des touches, pour vos propres touches, avec n'importe quel plugin ou raccourci. La première fois que vous ouvrez les réglages d'une touche, le haut du panneau le propose : **Installer AcEvoDeck Icons** ou **Non merci**. La proposition reste affichée jusqu'à votre réponse, puis ne revient plus. Le bouton **Installer AcEvoDeck Icons** reste à la fin des réglages communs à toutes les touches ([R2](#réglages-communs-à-toutes-les-touches)) ; il indique **Installé.** une fois le pack dans Stream Deck. Un clic confie le pack à Stream Deck, qui l'installe ou vous demande de confirmer ; les icônes apparaissent ensuite dans la bibliothèque d'icônes de l'éditeur de touche. Rien n'est installé sans votre clic. Le pack est aussi un produit gratuit à part sur l'Elgato Marketplace.

**L'assistant d'assignation** (touche État, dans le logiciel Stream Deck) :

1. Cliquez sur la touche **État**, puis **Démarrer** sous la touche. Elle passe au violet avec le temps restant ; les autres touches montrent la combinaison qu'elles enverront.
2. Dans ACE, menu Contrôles, sélectionnez une case de la colonne clavier.
3. Appuyez sur la touche du Stream Deck : sa combinaison part une fois, ACE l'enregistre.

Pour **Contact et moteur**, qui envoie deux contrôles, chaque appui envoie tour à tour la touche du contact puis celle du démarreur ; la touche montre celle qu'elle va envoyer.

Il s'arrête seul après 5 minutes, ou avec **Arrêter**. C'est toujours vous qui assignez : le plugin ne touche jamais à votre configuration.

---

## 2. Lire une touche

L'affichage vient **toujours du jeu**, jamais de l'appui : si vous changez un réglage au volant, la touche suit.

### Couleurs

| Couleur | Sens | Exemples |
|---|---|---|
| **Vert** | actif, prêt, mieux | moteur tournant, feux de croisement allumés, clignotant allumé (voyant vert et cadre vert, qui battent), DRS disponible ou ouvert, delta plus rapide, PRÊT |
| **Ambre / orange** | attention | monter un rapport, carburant bas, limiteur actif, démarreur maintenu, COUPER ?, RÉIMPORTER LE PROFIL |
| **Rouge** | critique ou refus | rupteur, carburant sous 1 tour, warnings allumés (voyant et cadre rouges qui battent) et feu de pluie allumé (voyant rouge et cadre rouge), delta plus lent, bandeau de refus |
| **Bleu** | réglage possible, valeur atteinte | valeur cible atteinte (fond bleu), feux de route, appels de phares pendant l'appui (voyant bleu et cadre bleu), essuie-glaces en marche (bleu clair) |
| **Violet** | assistant d'assignation actif ; meilleur tour ; mode DÉMO | |
| **Gris** | éteint, absent, ou pas de donnée | « — » grisé : rien à afficher pour l'instant |

### Repères et messages

| Vous voyez | Sens |
|---|---|
| Cadre **vert** bref | le changement est relu dans le jeu : c'est fait |
| Cadre **gris** bref | commande envoyée ; le jeu ne dit pas si elle a agi (caméras, regard) |
| Petite flèche **coudée ↵** en haut à droite | « entrée » : la touche ouvre une page (touche Menu d'une aide ou de la répartition, dossier du profil) |
| Petite flèche **droite →** en haut à droite | « sans retour » : le jeu ne donne pas l'état de cette fonction |
| Clavier barré (ambre) | aucune touche clavier choisie pour cette commande (sur Contact et moteur : pour la commande attendue maintenant, contact ou démarreur) |
| Cadenas gris + **FIXE** | la voiture a ce réglage mais ne permet pas de le changer (sur une touche Menu, le cadenas est en haut à gauche) |
| Icône barrée + **ABSENT** | la voiture n'a pas cette fonction ; la touche reste à sa place, grisée |
| Cadenas noir sur rond blanc | commande réservée à la version complète (Lite) |
| Rond de visée | touche « valeur cible » : elle va à une valeur précise |
| Rond de visée **barré**, niveaux grisés | session en ligne : les niveaux sont désactivés |
| Symbole pause, touche estompée | jeu en pause : dernières valeurs gardées |
| **MAX** / **MIN** | borne de la voiture atteinte, rien n'est envoyé. Mode de performance : le nom du mode (PUSH…) prend la place du mot |
| Bandeau orange **PAS D'EFFET** | la commande est partie mais rien n'a changé : touche non assignée dans ACE, ou ACE lancé en administrateur |
| Bandeau orange **INVERSÉ** | les touches - et + sont croisées dans ACE |
| Bandeau rouge **HORS LIGNE SEULEMENT** | valeur cible refusée en ligne ; utilisez + et - |
| **PAGE ?** | la page de menu n'existe pas sur cet appareil : Stream Deck autre que le 15 touches, le XL et le + XL ; le profil **AcEvoDeck +** du Stream Deck + n'a pas non plus de pages de menu |
| **RÉIMPORTER LE PROFIL** (orange, 3 s) | la page de menu n'est pas venue : le profil affiché vient d'une ancienne version, sans les pages des menus (pages des aides, page Répartition). Importez de nouveau le profil AcEvoDeck |

La liste complète des messages est en [R21](#r21-tous-les-messages).

### Retour automatique

Une page de menu (TC, ABS, TC Cut, ESC, EBB et Répartition) **se referme seule 2 s après le dernier appui** et revient là d'où elle a été ouverte (l'accueil, ou le dossier). Jamais pendant un réglage en cours, ni avec un doigt posé ; un message est lu en entier avant le retour. Un appui sur la touche en haut à gauche de la page (« ↩ ») revient tout de suite.

**Depuis un dossier**, chaque touche de commande ou de réglage a un réglage **« Retour à l'accueil après »** : **Jamais** (par défaut), ou de **1 à 10 s**. Après le dernier appui sur une touche qui l'a, le plugin revient à l'accueil du profil AcEvoDeck, ce qui **ferme le dossier**. Le délai attend la fin d'une valeur cible ou d'une commande, et la lecture d'un message ; un nouvel appui le relance. Les affichages ne s'en servent pas. Dans le profil livré, il vaut **2 s** sur les touches de commande et de réglage du dossier **Pneus et châssis**, et nulle part ailleurs. Sur une touche posée dans **votre propre profil**, le retour ouvre l'accueil du profil AcEvoDeck, pas le vôtre.

### En ligne

En session en ligne, **un appui = une commande** : + et - marchent, et chaque cran d'un cadran aussi, mais les **valeurs cibles** (niveaux, cibles de répartition) sont refusées, de même que l'appui court d'un cadran qui va à une valeur (valeur de référence ; arrêt et reprise des essuie-glaces). Maintenir un cadran pour mémoriser sa valeur marche quand même. Si le jeu ne dit pas si la session est en ligne, AcEvoDeck se comporte comme en ligne. *Pas encore vérifié en session en ligne.*

<img src="images/etats/8-valeur-cible-assistant.png" width="760" alt="Valeur cible, refus et assistant">

---

## 3. Le profil livré, page par page

Images : Porsche 911 GT3 Cup, Stream Deck 15 touches. Le profil a cinq dossiers ; ce sont des pages Stream Deck : la touche **↩** en haut à gauche revient à l'accueil. Ce que fait chaque touche est dans la partie 2 (liens dans le texte).

### Accueil

<img src="images/ecrans/gt3-00-home.png" width="520" alt="Accueil GT3 Cup">

| | C1 | C2 | C3 | C4 | C5 |
|---|---|---|---|---|---|
| **L1** | Phares | Vitesse | Rapport | Régime | Carburant |
| **L2** | Menu ABS | Menu TC | Menu Répartition | 📁 Pneus et châssis | Contact et moteur |
| **L3** | 📁 Vues | 📁 Monoplace | 📁 Course GT | 📁 Commandes | Limiteur |

**Contact et moteur** fait tout le démarrage d'une seule touche : un appui met le contact, un appui maintenu lance le moteur, deux appuis le coupent ([R7](#r7-contact-et-moteur)). Le **limiteur** est juste dessous, et reste aussi dans Course GT, Chrono et Monoplace.

Les touches Menu et les dossiers se reconnaissent à leur petite flèche **↵** en haut à droite : un appui ouvre une page. Icônes des dossiers, sans texte :

| <img src="images/dossiers/chassis.png" width="56"> | <img src="images/dossiers/views.png" width="56"> | <img src="images/dossiers/single.png" width="56"> | <img src="images/dossiers/race.png" width="56"> | <img src="images/dossiers/signals.png" width="56"> |
|---|---|---|---|---|
| Pneus et châssis (roue et amortisseur) | Vues (caméra) | Monoplace (monoplace vue de dessus) | Course GT (drapeau) | Commandes (phare, essuie-glace, klaxon) |

Dans Course GT, le sous-dossier **Chrono** a l'icône <img src="images/dossiers/chrono.png" width="40"> (chronomètre).

Même voiture, autre allure : la SF25 (TC et ABS absents, grisés) et la 911 Turbo 3.6 (964, ABS fixe).

<img src="images/ecrans/sf25-00-home.png" width="380" alt="Accueil SF25"> <img src="images/ecrans/964-00-home.png" width="380" alt="Accueil 964">

### Pages de menu des aides (TC, ABS, TC Cut, ESC, EBB)

Ouvertes par les touches **Menu** : Menu TC et Menu ABS (accueil), Menu TC Cut et Menu ESC (Pneus et châssis, Course GT), Menu EBB (Monoplace). Les cinq pages ont la même disposition. La répartition a aussi sa page de menu, avec des cibles en % au lieu des niveaux (plus bas). Chaque touche de ces pages : [R19](#r19-pages-de-menu-niveaux-et-touches-de-dossier).

<img src="images/ecrans/gt3-01-menu-tc.png" width="520" alt="Page du menu TC">

| | C1 | C2 à C5 |
|---|---|---|
| **L1** | valeur de l'aide (appui : retour) | niveaux 0, 1, 2, 3 |
| **L2** | + | niveaux 4, 5, 6, 7 |
| **L3** | - | niveaux 8, 9, 10, 11 |

- Le niveau actuel est **allumé en bleu**. Un appui sur un niveau y va pas à pas (hors ligne seulement).
- Sur la page **EBB**, les douze niveaux vont de **1 à 12**, car le bandeau du jeu compte depuis 1 ([R9](#r9-freinage)).
- Au-delà de 11 (TC 12 de la GT3 Cup) : la touche « 11 » porte un petit « + » ; on y va avec **+**.
- Aide **absente** sur la voiture : le Menu est grisé et l'appui dit **ABSENT** sans ouvrir la page.
- Aide **fixe** (ABS de la 964) : la page s'ouvre, tout grisé, la valeur actuelle allumée en gris.

<img src="images/ecrans/964-02-menu-abs.png" width="380" alt="964 : ABS fixe"> <img src="images/ecrans/sf25-05-menu-ebb.png" width="380" alt="SF25 : page EBB">

Ouvert depuis un dossier (Pneus et châssis, Monoplace, Course GT), un menu **revient à ce dossier** ; ouvert depuis l'accueil, il revient à l'accueil.

### Page de menu Répartition

<img src="images/ecrans/gt3-06-menu-brakeBias.png" width="520" alt="Page du menu Répartition">

Ouverte par **Menu Répartition** (accueil : disque et étrier, part avant en direct, repère ↵). Même disposition que les pages des aides : en haut à gauche la **part avant** (appui : retour à l'accueil), dessous **Répart. avant** (+) et **Répart. arrière** (-), puis douze **cibles de 49 à 60 %** (part avant ; bleu = cible atteinte). Elle revient seule à l'accueil comme les pages des aides. Sur la 964, tout est **FIXE**.

### 📁 Pneus et châssis

<img src="images/ecrans/gt3-07-chassis.png" width="520" alt="Dossier Pneus et châssis">

Menus ABS, TC, TC Cut et ESC, différentiel (glisse et puissance, + et -), pressions et températures des pneus, température des freins. Ses touches de commande et de réglage (le différentiel ; sur le XL, aussi la répartition + et -) sont réglées **« Retour à l'accueil après 2 s »** : 2 s après le dernier appui, le dossier se ferme et l'accueil revient. Les menus ouvrent leur page, puis reviennent à ce dossier.

### 📁 Vues

<img src="images/ecrans/gt3-08-views.png" width="520" alt="Dossier Vues">

Les cinq caméras, les trois regards (maintenus), la touche **État**, vitesse et rapport.

### 📁 Monoplace

<img src="images/ecrans/sf25-09-single.png" width="520" alt="Dossier Monoplace, SF25">

ERS déploiement et recharge, cartographie moteur, mode de performance (+ et -), Menu EBB, DRS, ERS thermique (MGU-H), ERS dépassement, **charge ERS**, limiteur. Page conseillée pour la SF25 ; sur une GT, tout y est grisé sauf le limiteur. La touche **+** du mode de performance (en haut) va vers le mode le plus offensif (PUSH sur la SF25), et sa jauge se remplit vers lui ([R10](#r10-monoplace)).

### 📁 Course GT

<img src="images/ecrans/gt3-10-race.png" width="520" alt="Dossier Course GT">

Pour rouler en GT sans quitter la page. En haut : pneus et freins (températures), carburant, limiteur (en coin). Au milieu : le dossier **Chrono**, clignotant gauche, warnings, clignotant droit, rapport. En bas : les **menus** TC Cut, ESC, TC, ABS et Répartition ; après un réglage, la page de menu revient à Course GT, pas à l'accueil.

#### 📁 Chrono (dans Course GT)

<img src="images/ecrans/gt3-11-chrono.png" width="520" alt="Sous-dossier Chrono">

Meilleur tour, tour actuel, dernier tour, puis autonomie, tours, rapport, delta, carburant, et en bas pneus, freins, position, phares, limiteur. La case en haut à droite est libre pour vous. Le Retour ramène à Course GT.

### 📁 Commandes

<img src="images/ecrans/gt3-11-signals.png" width="520" alt="Dossier Commandes">

En haut : rapport, vitesse, régime et **klaxon**. Au milieu : Contact et moteur, clignotant gauche, warnings, clignotant droit, essuie-glaces +. En bas : appels, phares, feu de pluie, phares rétractables, essuie-glaces -.

### Stream Deck XL

Le XL reprend le 15 touches à l'identique en haut à gauche, puis ajoute trois colonnes à droite et une ligne en bas.

<img src="images/ecrans/xl-gt3-00-home.png" width="520" alt="Accueil XL"> <img src="images/ecrans/xl-gt3-01-menu-tc.png" width="520" alt="Page TC du XL">

- **Accueil** : en plus, delta, position, **État** (en haut à droite), autonomie, chronos, appels, clignotants, warnings, tours, pneus, freins, regards gauche et droit.
- **Pages de menu des aides** : les cinq Menus des aides (passer d'une aide à l'autre ; celui de la page affichée est entouré d'orange), le **Menu Répartition** (L2 C8), la répartition + et -, le limiteur, les **niveaux 12 à 15**, et en bas rapport, régime, carburant et delta.
- **Page Répartition** : cibles de **45 à 70 %**, puis vitesse, rapport et delta ; pas de Menus, la place sert aux cibles.

<img src="images/ecrans/xl-gt3-06-menu-brakeBias.png" width="520" alt="Page Répartition du XL">

---

## 4. Cadrans (Stream Deck + et + XL)

Le **Stream Deck +** (4 cadrans, 8 touches) et le **Stream Deck + XL** (6 cadrans, 36 touches) ont des cadrans, chacun avec un petit écran au-dessus. AcEvoDeck s'en sert : un cadran par réglage, avec son écran dessiné dans le style des touches (icône en couleur, cadre de la couleur du réglage, valeur, jauge entre les bornes de la voiture).

> Les cadrans ont été essayés et validés sur un vrai **Stream Deck +**. Le **Stream Deck + XL** et son profil livré n'ont été vérifiés que sur le banc d'essai du plugin, pas sur un vrai appareil.

### Poser une fonction sur un cadran

Pas de nouvelle action : **sept des 14 actions se posent aussi sur un cadran**. Glissez-en une sur un cadran ; son menu **Fonction** ne propose alors que les fonctions qui ont un cadran :

| Action | Fonctions sur un cadran (la première est le choix par défaut) |
|---|---|
| **Antipatinage** | TC, TC Cut, ESC |
| **Freinage** | ABS, Répartition de freinage, EBB |
| **Monoplace** | ERS : déploiement, ERS : recharge, Mode de performance |
| **Moteur et transmission** | Cartographie moteur, Différentiel : puissance, Différentiel : glisse |
| **Éclairage** | Phares, Clignotants |
| **Utilitaire** | Essuie-glaces |
| **Contact et moteur** | Clé (la seule : pas de menu Fonction) |

Les autres actions (État, Conduite, Course, Chronos, Carburant, Pneus, Caméra) restent sur les touches. Les réglages d'un cadran : [R2](#les-réglages-dun-cadran) ; chaque fonction : [R23](#r23-cadrans-fonction-par-fonction).

### Les gestes

Trois gestes : **tourner** (des crans, à droite ou à gauche), **appuyer** (bref ou maintenu), **toucher l'écran**.

- L'écran montre **ce que dit le jeu**, jamais ce que vous avez demandé : changez un réglage au volant, le cadran suit.
- **Rien n'est envoyé sans un geste.**
- **Un cran = un pas**, jamais d'accélération.
- **Droite = « + »** partout : plus d'aide, répartition vers l'avant, mode suivant. Une exception, le **mode de performance** : droite = **plus offensif** (plus bas).
- **Toucher l'écran** d'un réglage, d'un ERS, des essuie-glaces ou de la clé **ne fait rien** : un doigt qui cherche le cadran en roulant ne change rien. Seuls les phares (feu de pluie) et les clignotants (retour au milieu) s'en servent.
- Stream Deck montre ce que fait chaque geste dans l'aide du cadran (pour un réglage : tourner « Régler », appuyer « Valeur de référence (maintenir : mémoriser) ») ; les réglages du cadran disent la même chose dans une ligne d'aide ([R2](#les-réglages-dun-cadran)).

### Tourner un réglage : la file de crans

Sur un réglage (TC, TC Cut, ESC, ABS, répartition, EBB, cartographie, mode de performance, ERS, différentiels, essuie-glaces, phares), les crans entrent dans une file :

1. Chaque cran déplace une **valeur visée** d'un pas, dans les bornes de la voiture. L'écran montre la **valeur du jeu en grand**, et la valeur visée en petit (« → 8 ») avec un repère ▲ sous la jauge, jusqu'à ce qu'elles se rejoignent.
2. **Une commande à la fois** : la suivante part une fois la précédente relue dans le jeu. Un cran = une commande, **en ligne aussi**.
3. Tourner dans l'autre sens rapproche la valeur visée ; quand elle redevient égale à la valeur du jeu, la file s'arrête.
4. La valeur visée n'a jamais plus de **10 pas** d'avance sur le jeu (2 % pour la répartition) : les crans en plus sont ignorés, jamais amplifiés.
5. À la borne de la voiture, un cran n'envoie rien et l'écran affiche **MAX** ou **MIN** 2 s à la place des bornes ; jamais de boucle.
6. La file s'arrête à la première commande qui ne passe pas (PAS D'EFFET, un refus…), et quand ACE quitte le premier plan ou que le bridge est perdu ; le bas de l'écran dit pourquoi.

*La vitesse de la file dépend du temps que met le jeu à relire un pas : à vérifier en jeu.*

<img src="images/cadrans/tc.svg" width="200" alt="Cadran TC"> <img src="images/cadrans/repartition.svg" width="200" alt="Cadran de répartition"> <img src="images/cadrans/mode.svg" width="200" alt="Cadran du mode de performance">

*TC 9 sur la GT3 Cup ; répartition à 55,6 % à l'avant (AR 44,4) ; mode de performance PUSH sur la SF25, jauge pleine.*

### La valeur de référence (appui)

Sur le cadran d'une aide, de la répartition, de la cartographie, du mode de performance ou d'un différentiel, l'appui sert à deux choses :

- **Maintenir 1 s** : la valeur actuelle devient la **Valeur de référence** de ce cadran, et l'écran l'affiche 2 s (« RÉF. 8 »). Rien n'est envoyé au jeu : cela marche donc aussi en ligne.
- **Appui court** : retour à la valeur de référence, pas à pas, **hors ligne seulement** ; un second appui pendant le déroulé l'arrête. En ligne, l'écran affiche **HORS LIGNE SEULEMENT**.

Trouvez donc votre réglage en roulant, maintenez le cadran, et un appui vous y ramène.

<img src="images/cadrans/reference-memorisee.svg" width="200" alt="Valeur mémorisée"> <img src="images/cadrans/reference-absente.svg" width="200" alt="Aucune valeur mémorisée">

*Cadran maintenu : TC 8 est mémorisé. Appui court sans valeur mémorisée : maintenir le cadran pour mémoriser.*

Sans valeur de référence, l'appui court n'envoie rien et l'écran affiche **MAINTENIR = MÉMORISER** 2 s. Tourner le cadran en appuyant annule l'appui. La valeur est gardée dans les réglages du cadran, où vous pouvez aussi la saisir ; elle est la même pour toutes les voitures. Les cadrans ERS et les essuie-glaces se servent de l'appui pour autre chose (plus bas).

### Mode de performance : à droite, plus offensif

Le jeu numérote les modes du **plus offensif (0 : PUSH sur la SF25, SPORT+ sur une voiture de route)** au plus doux. Dans AcEvoDeck, le haut et la droite vont **vers le mode le plus offensif** : un cran à droite va vers PUSH, la jauge se remplit vers lui, et à chaque bout le **nom du mode** prend la place de MAX et MIN (mode sans nom : une flèche grisée vers le sens bloqué). Les touches **+** et **-** font de même ([R10](#r10-monoplace)). La valeur de référence est le numéro du jeu (0 = le plus offensif).

### Clignotants : le comodo

Un cadran tourne sans fin et n'a pas de ressort : la position du comodo est **lue dans le jeu**, jamais retenue par le plugin.

| Jeu | Position lue |
|---|---|
| Gauche allumé, droit éteint | **G** |
| Droit allumé, gauche éteint | **D** |
| Aucun des deux, ou les deux (warnings) | **milieu** |

| Geste | Depuis G | Depuis le milieu | Depuis D |
|---|---|---|---|
| Un cran à droite | **milieu** : coupe le gauche | **D** : allume le droit | rien (butée) |
| Un cran à gauche | rien (butée) | **G** : allume le gauche | **milieu** : coupe le droit |
| Deux crans à droite, d'un même geste | D : coupe le gauche, puis allume le droit | D | rien |
| **Toucher l'écran** | **milieu** | rien | **milieu** |
| **Appui** | warnings (allume / éteint) | warnings | warnings |

- « Remettre au milieu » = **tourner d'un cran vers le centre**, comme on ramène un comodo ; toucher l'écran est un raccourci pour arrêter.
- Une butée n'envoie rien : un second cran à droite ne coupe **jamais** le clignotant droit.
- Warnings allumés : la rotation agit quand même sur les clignotants ; le jeu décide.
- Chaque bascule est relue dans le jeu ; sans effet, **PAS D'EFFET**.
- La flèche allumée bat en vert **en phase avec les touches** ; warnings : un triangle rouge au centre, qui bat. Dessous, un petit levier montre G, milieu ou D.

*Ce que fait le jeu est à vérifier : passage direct d'un clignotant à l'autre ; les deux clignotants lus allumés pendant les warnings.*

<img src="images/cadrans/comodo-droite.svg" width="200" alt="Cadran des clignotants, droit allumé"> <img src="images/cadrans/comodo-warnings.svg" width="200" alt="Cadran des clignotants, warnings">

*Clignotant droit allumé ; warnings (le levier est au milieu).*

### La clé

| Geste | Contact coupé | Contact mis, moteur arrêté | Moteur tournant |
|---|---|---|---|
| Un cran à **droite** | met le contact | démarre : le démarreur tourne jusqu'à ce que le moteur tourne (5 s au plus) | rien |
| Un cran à **gauche** | rien | coupe le contact | premier cran : **COUPER ?** en orange (3 s), rien n'est coupé ; un second cran dans les 3 s coupe le contact |
| **Appui maintenu** | **CONTACT D'ABORD** | démarreur tant que vous appuyez | **MOTEUR TOURNE** |
| Toucher l'écran | rien | rien | rien |

L'écran montre un barillet **OFF · ON · START**, la clé pointée sur la position lue, et un mot : **COUPÉ**, **CONTACT**, **DÉMARREUR**, ou **MOTEUR** en vert. Comme la touche Contact et moteur, la clé est toujours présente : le jeu ne dit pas si une voiture a un contact. Contrairement à la touche, un cran à gauche coupe le contact moteur arrêté : sur un barillet, c'est le geste attendu.

*À vérifier en jeu : si le démarreur lancé par un cran ne démarre pas le moteur, le démarreur ne sera plus que sur l'appui maintenu.*

<img src="images/cadrans/cle-off.svg" width="200" alt="Cadran clé, contact coupé"> <img src="images/cadrans/cle-moteur.svg" width="200" alt="Cadran clé, moteur tournant"> <img src="images/cadrans/cle-couper.svg" width="200" alt="Cadran clé, couper ?">

*Contact coupé ; moteur tournant ; premier cran à gauche.*

### Phares, essuie-glaces, ERS

- **Phares** : tourner = mode (éteints, croisement, route), avec des butées, sans boucle. Chaque sens a son contrôle dans ACE : assigner **les deux**, *Alterner feux +* et *Alterner feux -*, sinon tourner à gauche ne fait rien (**PAS D'EFFET**) ; **appui maintenu** = appels (phare bleu tant qu'on appuie) ; **toucher l'écran** = feu de pluie, si la voiture en a un (petite goutte rouge en haut à droite quand il est allumé). L'écran écrit les positions **OFF · CROIS. · ROUTE**, celle qui est lue allumée.
- **Essuie-glaces** : tourner = niveau ; **appui** = arrêt (niveau 0), puis un second appui les relance au dernier niveau (« reprise 1 »), hors ligne seulement. Une case par niveau, celle du niveau lu allumée.
- **ERS déploiement** : tourner = carte de déploiement ; **appui maintenu** = **dépassement**, tout l'écran en orange tant qu'il est actif. **ERS recharge** : tourner = carte de recharge ; **appui** = **charge thermique** (MGU-H) allumée ou éteinte, petit éclair vert quand elle est active. Les deux montrent la **charge de la batterie** en bas (verte, orange sous 30 %, rouge sous 10 %).

<img src="images/cadrans/phares-croisement.svg" width="200" alt="Cadran des phares, croisement"> <img src="images/cadrans/essuie-glaces.svg" width="200" alt="Cadran des essuie-glaces, niveau 1"> <img src="images/cadrans/ers-deploiement.svg" width="200" alt="Cadran ERS déploiement"> <img src="images/cadrans/ers-depassement.svg" width="200" alt="Cadran ERS déploiement pendant le dépassement">

*Croisement ; essuie-glaces au niveau 1 ; ERS déploiement ; le même pendant le dépassement.*

### Lite

La règle de la Lite s'applique **fonction par fonction et geste par geste** : l'écran montre toujours la valeur ; un geste réservé affiche **« Disponible dans AcEvoDeck »** 3 s et n'envoie rien. Un **cadenas** est en haut à droite de l'écran dès qu'un geste du cadran est réservé.

| Cadran | Tourner | Appuyer | Toucher |
|---|---|---|---|
| Aides, répartition, cartographie, mode, différentiels | cadenas | cadenas | rien |
| ERS (les deux) | cadenas | cadenas (dépassement, MGU-H) | rien |
| Essuie-glaces | **oui** | **oui** (arrêt, reprise) | rien |
| Phares | **oui** | **oui** (appels) | cadenas (feu de pluie) |
| Clignotants | **oui** | **oui** (warnings) | **oui** |
| Clé | **oui** | **oui** | rien |

<img src="images/cadrans/lite-reserve.svg" width="200" alt="Geste réservé dans la Lite">

### Les profils livrés

**AcEvoDeck +** (Stream Deck +) : quatre pages de 8 touches et 4 cadrans. La touche en bas à droite ouvre la page suivante ; **↩** en haut à gauche revient à la précédente. Les clignotants sont toujours en cadran 4, sauf sur Monoplace (la SF25 n'en a pas). Ce profil n'a **pas de pages de menu** : une touche Menu posée dessus dit **PAGE ?**.

| Page | Cadran 1 | Cadran 2 | Cadran 3 | Cadran 4 | Touches, ligne du haut | Touches, ligne du bas |
|---|---|---|---|---|---|---|
| 1 · Aides (accueil) | TC | ABS | Répartition | Clignotants | État, Vitesse, Contact et moteur, Limiteur | Carburant, Position, Tour actuel, → Monoplace |
| 2 · Monoplace | ERS déploiement | ERS recharge | Cartographie | Mode de performance | ↩, DRS, Charge ERS, ERS thermique | Vitesse, Tour actuel, Delta, → Route |
| 3 · Route | Phares | Essuie-glaces | Clé | Clignotants | ↩, Feu de pluie, Appels, Warnings | Limiteur, Vitesse, Carburant, → Aides avancées |
| 4 · Aides avancées | TC Cut | ESC | EBB | Répartition | ↩, Vue de conduite, Vue à bord, Caméra du circuit | Regard gauche, Regard derrière, Regard droit, Hélicoptère |

**AcEvoDeck + XL** (Stream Deck + XL) : les touches sont celles du profil **AcEvoDeck XL**, page pour page ([§3](#stream-deck-xl)), la neuvième colonne restant libre pour vous ; les pages de menu marchent comme sur le XL. Six cadrans par page, les **clignotants toujours en cadran 6**, sous la main droite, sauf sur Monoplace :

| Page | Cadran 1 | Cadran 2 | Cadran 3 | Cadran 4 | Cadran 5 | Cadran 6 |
|---|---|---|---|---|---|---|
| Accueil, et les pages de menu, Vues, Course GT, Chrono | TC | ABS | Répartition | Phares | Essuie-glaces | Clignotants |
| Monoplace | ERS déploiement | ERS recharge | Cartographie | Mode de performance | Répartition | EBB |
| Pneus et châssis (aides avancées) | TC Cut | ESC | EBB | Différentiel : puissance | Différentiel : glisse | Clignotants |
| Commandes (démarrage) | Clé | Phares | Essuie-glaces | Cartographie | Mode de performance | Clignotants |

Le cadran clé est sur Commandes, pas sur l'accueil, où la touche Contact et moteur est déjà. La Lite a les mêmes profils, avec des cadenas.

---

## 5. Régler une touche, l'essentiel

1. Glissez une action **AcEvoDeck** sur une touche, ou cliquez sur une touche existante : ses réglages s'affichent dessous (le bridge doit tourner ; le jeu peut être fermé).
2. Choisissez la **Fonction** (ou l'**Affichage**) dans le menu, puis, pour un réglage, son **Rôle** : valeur seule, touche +, touche -, valeur cible, menu.
3. Pour une commande, vérifiez la **touche clavier** : la même que dans le menu Contrôles d'ACE. Le bouton **Conseillée** pose la touche du plugin.

Les 14 actions, chaque champ et chaque choix sont décrits en [R2](#r2-le-panneau-de-réglages-champ-par-champ), et chaque fonction dans sa propre section ([R5](#r5-état) à [R18](#r18-utilitaire)). Sur un cadran, les réglages sont plus courts : [§4](#4-cadrans-stream-deck--et--xl) et [R23](#r23-cadrans-fonction-par-fonction).

**Exemples**

| Je veux… | Action | Réglages | Référence |
|---|---|---|---|
| une touche « TC 4 » | Antipatinage | Fonction : Antipatinage (TC) ; Rôle : Valeur cible ; Valeur cible : 4 | [R8](#r8-antipatinage) |
| l'EBB sur l'accueil d'une monoplace | Freinage | Fonction : EBB ; Rôle : Menu | [R9](#r9-freinage) |
| la répartition à 55,2 % d'un appui | Freinage | Répartition de freinage ; Valeur cible ; 55,2 (part avant, pas de 0,2) | [R9](#r9-freinage) |
| revenir à l'accueil 3 s après un réglage, dans un dossier à vous | celle de la touche | Retour à l'accueil après : 3 s | [R2](#r2-le-panneau-de-réglages-champ-par-champ) |
| ABS + seul, hors des pages de menu | Freinage | ABS ; Touche + | [R9](#r9-freinage) |
| le limiteur sur une autre page | Course | Fonction : Limiteur de stand | [R13](#r13-course) |
| une alerte carburant plus tôt | Carburant | Orange sous : 5 ; Rouge sous : 2 | [R15](#r15-carburant) |
| revenir d'un mode de phares | Éclairage | Fonction : Phares, mode précédent | [R12](#r12-éclairage) |
| tout le plugin en anglais | n'importe laquelle | Langue : English | [R2](#r2-le-panneau-de-réglages-champ-par-champ) |
| un cadran de répartition qui revient à 56 % à l'appui | Freinage, sur un cadran | Fonction : Répartition de freinage ; Valeur de référence : 56 (ou maintenir le cadran 1 s quand la voiture est à 56 %) | [R23](#r23-cadrans-fonction-par-fonction) |

Une touche **Menu** ouvre sa page **seulement dans le profil AcEvoDeck livré** ; ailleurs, elle affiche sa valeur et dit **PAGE ?** (appareil sans profil livré) ou **RÉIMPORTER LE PROFIL** (profil d'une ancienne version) à l'appui.

---

## 6. Édition Lite

La Lite, gratuite, **montre tout et commande l'essentiel**. Elle s'installe à côté de la version complète et partage le même bridge. Elle a les mêmes 14 actions ; ce qui est réservé l'est fonction par fonction (colonne **Lite** de chaque tableau de la partie 2).

| | Lite | Complète |
|---|---|---|
| Affichages, touche État, valeur de tous les réglages | oui | oui |
| Contact et moteur, limiteur | oui | oui |
| Phares (mode suivant et précédent), appels, clignotants, warnings | oui | oui |
| Rôles Menu et Valeur du menu, pages de menu, retour automatique | oui (rien n'est envoyé au jeu) | oui |
| Régler les aides et réglages : + / -, niveaux, valeurs cibles, cibles de répartition (essuie-glaces : plus bas) | cadenas | oui |
| DRS, ERS, EBB, cartographie, mode, différentiel | état visible, cadenas | oui |
| Essuie-glaces (+ / -, valeur cible), klaxon, vue de conduite | oui | oui |
| Feu de pluie, phares rétractables | état visible, cadenas | oui |
| Les autres caméras, les regards | cadenas | oui |
| Assistant d'assignation | oui, pour les commandes permises | oui |
| Seuils de l'alerte carburant | fixes : 3 et 1 tours | réglables |
| Cadrans : phares, essuie-glaces, clignotants, clé | oui, sauf le feu de pluie (toucher du cadran des phares) | oui |
| Cadrans : aides, répartition, cartographie, mode, ERS, différentiels | valeur visible, cadenas | oui |
| Profils 15 touches, XL, + et + XL | mêmes pages, avec cadenas | oui |
| Pack AcEvoDeck Icons, inclus | oui | oui |

Une touche à cadenas garde son aspect et sa valeur ; un appui affiche 3 s **« Disponible dans AcEvoDeck »** et n'envoie rien. Dans ses réglages, les lignes de touche clavier sont remplacées par « Disponible dans AcEvoDeck. Dans AcEvoDeck Lite, un appui n'envoie rien. »

<img src="images/ecrans/lite-gt3.png" width="760" alt="Profil Lite, GT3 Cup">

*La Lite n'a pas encore été essayée dans le vrai logiciel Stream Deck.*

---

## 7. Questions fréquentes et dépannage

**Windows ne veut pas lancer le bridge.** Le programme n'est pas signé. Si Windows dit « Windows a protégé votre ordinateur » (SmartScreen) : « Informations complémentaires », puis « Exécuter quand même ». Si ce choix n'existe pas, le **Contrôle intelligent des applications** (Smart App Control, Windows 11) est actif et le bloque, sans exception possible pour un seul programme. La seule solution est de le désactiver : Sécurité Windows > Contrôle des applications et du navigateur > Paramètres du Contrôle intelligent des applications > Désactivé. Cela réduit la protection de tout l'ordinateur, pas seulement pour le bridge : c'est votre choix. Un Windows 11 à jour permet de le réactiver au même endroit, sans réinstaller Windows.

**Toutes les touches affichent « — ».** Regardez la touche État (dossier Vues) : BRIDGE ABSENT = lancez le bridge ([téléchargement](https://github.com/teddyzeus/AcEvoDeckBridge/releases)) ; JEU FERMÉ = lancez ACE ; HORS PISTE = prenez la piste. En pause, les dernières valeurs restent, estompées.

**PAS D'EFFET.** La commande est partie, rien n'a changé dans le jeu. Vérifiez que la même touche est assignée dans ACE (Contrôles, colonne clavier) et dans le plugin, et qu'ACE n'est pas lancé en administrateur. Le limiteur peut aussi dire PAS D'EFFET sur une voiture qui n'en a pas.

**Rien ne part, AUTRE FENÊTRE.** ACE doit être la fenêtre active : le plugin n'envoie jamais de touche à un autre programme.

**En ligne.** + et - marchent (un appui = une commande). Les valeurs cibles et les niveaux des pages de menu sont refusés (HORS LIGNE SEULEMENT).

**Ma voiture n'a pas l'aide.** La touche est grisée ABSENT et n'envoie rien ; une touche Menu ne s'ouvre pas. Rien à régler : c'est la voiture.

**La page de menu ne s'ouvre pas.** **PAGE ?** : cet appareil n'a pas de pages de menu (seuls le 15 touches, le XL et le + XL en ont ; le profil du Stream Deck + n'en a pas). **RÉIMPORTER LE PROFIL** : le profil affiché vient d'une ancienne version, sans les pages des menus (la page Répartition est la plus récente). Importez de nouveau le profil AcEvoDeck (Stream Deck, Profils, Importer, ou réinstallez le plugin) : il s'ajoute à côté du vôtre.

**Contact et moteur : le contact est mis, le moteur ne démarre pas.** Il faut **maintenir** l'appui (la touche dit MAINTENIR) : un appui bref ne fait rien. L'appui qui vient de mettre le contact ne démarre pas, même prolongé : relâchez, puis appuyez de nouveau en maintenant.

**Un menu ouvert depuis Pneus et châssis, Monoplace ou Course GT me ramène à l'accueil.** Le profil installé est ancien : réimportez le profil AcEvoDeck.

**Le dossier Pneus et châssis s'est refermé tout seul.** Normal : ses touches de réglage sont réglées « Retour à l'accueil après 2 s ». Pour rester dans le dossier, mettez ce réglage à **Jamais** sur la touche.

**Un cadran dit MAINTENIR = MÉMORISER quand j'appuie.** Aucune valeur de référence n'est choisie : maintenez le cadran 1 s pour mémoriser la valeur actuelle, ou saisissez-en une dans les réglages du cadran ([R2](#les-réglages-dun-cadran)).

**Je tourne vite, la valeur suit plus lentement.** C'est la file de crans : une commande à la fois, chacune relue dans le jeu, 10 pas d'avance au plus ([§4](#tourner-un-réglage--la-file-de-crans)).

**Le mode de performance va « à l'envers ».** Le haut et la droite vont vers le mode le plus offensif (PUSH), que le jeu numérote 0 : c'est voulu ([§4](#mode-de-performance--à-droite-plus-offensif)).

**Le plugin est dans la mauvaise langue.** Réglage **Langue** de n'importe quelle touche : Français ou English. Les noms des actions dans la liste suivent la langue de Stream Deck.

**Je veux les icônes pour mes propres touches.** Cliquez sur **Installer AcEvoDeck Icons** à la fin des réglages de n'importe quelle touche ([R2](#réglages-communs-à-toutes-les-touches)). Si le panneau indique que le pack n'a pas pu être ouvert, installez **AcEvoDeck Icons** depuis l'Elgato Marketplace : il est gratuit.

**Un message que je ne connais pas.** Ils sont tous en [R21](#r21-tous-les-messages).

---

# Partie 2 — Référence

## R1. Lire la référence

Une section par action, dans l'ordre de la liste des actions de Stream Deck (R5 à R18) ; les cadrans du Stream Deck + et du + XL ont leur propre section ([R23](#r23-cadrans-fonction-par-fonction)). Chaque fonction est dans **une seule action** ; la place de sa touche dans le profil livré ne dépend pas de cette liste (le Menu EBB, rangé dans Freinage, est dans le dossier Monoplace).

Colonnes des tableaux de fonctions :

| Colonne | Contenu |
|---|---|
| **Icône** | l'icône dessinée sur la touche aujourd'hui : le voyant ou le pictogramme de la fonction, ou la touche entière quand le plugin la dessine lui-même (chiffres, jauges, mots). Tous les états : images de [R4](#r4-états-communs-à-toutes-les-touches) |
| **Fonction** | nom en français / en anglais, comme dans le menu **Fonction** (ou **Affichage**) des réglages de la touche |
| **La touche montre** | ce qui est dessiné, état par état |
| **Appui** | bref, maintenu, ou rien ; ce qui part vers le jeu |
| **Options** | ce que le panneau de réglages propose pour cette fonction (champs décrits en [R2](#r2-le-panneau-de-réglages-champ-par-champ)) |
| **Contrôle ACE · touche** | le contrôle à assigner dans le menu Contrôles d'ACE (nom de l'interface française d'ACE) et la touche conseillée. « — » = rien à assigner |
| **Lite** | oui = marche dans la Lite ; cadenas = réservé à la version complète |
| **Voitures · jeu** | état relevé sur la 911 GT3 Cup (GT3), la 911 Turbo 3.6 (964) et la Ferrari SF25 (SF25) : R = réglable ou actionnable, F = fixe, — = absente ; puis « oui » si essayé en jeu, sinon « à vérifier ». Pour une commande, « oui » veut dire que son effet a été relu dans le jeu, sur au moins une voiture qui a la fonction, pas sur toutes |

Les touches `Ctrl + Maj` sont celles que conseille le plugin : si un contrôle a déjà une touche chez vous, gardez-la et choisissez-la dans le plugin.

---

## R2. Le panneau de réglages, champ par champ

Glissez une action **AcEvoDeck** sur une touche, ou cliquez sur une touche existante : ses réglages (le « Property Inspector » de Stream Deck) s'affichent dessous. Le bridge doit tourner pour les lignes de touche clavier ; le jeu peut être fermé. Sans bridge, le panneau dit « Lancez d'abord le bridge AcEvoDeck. » ; avec un bridge trop ancien, « Ce bridge est trop ancien pour cela. Mettez-le à jour en version 0.2.0 ou plus ; le reste continue de marcher. » ; si le plugin ne répond pas, « Le plugin ne répond pas. Redémarrez-le, ou redémarrez Stream Deck. »

### Les 14 actions et leurs champs

| # | Action (FR / EN) | Champs | Choix de Fonction ou d'Affichage (le premier est le choix par défaut) | Section |
|---|---|---|---|---|
| 1 | **État** / *Status* | assistant d'assignation | Démarrer, Arrêter | [R5](#r5-état) |
| 2 | **Conduite** / *Driving* | Affichage | Vitesse, Rapport, Régime | [R6](#r6-conduite) |
| 3 | **Contact et moteur** / *Ignition and engine* | Touche du contact, Touche du démarreur ; Retour à l'accueil après | (une seule touche) | [R7](#r7-contact-et-moteur) |
| 4 | **Antipatinage** / *Traction control* | Fonction, Rôle, Valeur cible, Clavier - / +, Retour à l'accueil après | Antipatinage (TC), TC Cut, ESC | [R8](#r8-antipatinage) |
| 5 | **Freinage** / *Brakes* | Fonction, Rôle, Valeur cible, Clavier - / +, Retour à l'accueil après | ABS, Répartition de freinage, EBB (répartition électronique), Freins : température | [R9](#r9-freinage) |
| 6 | **Monoplace** / *Single-seater* | Fonction ; Rôle et Valeur cible pour les réglages ; touche(s) clavier ; Retour à l'accueil après | DRS, ERS : charge, ERS : déploiement, ERS : recharge, ERS : charge thermique, ERS : dépassement, Mode de performance | [R10](#r10-monoplace) |
| 7 | **Moteur et transmission** / *Engine and drivetrain* | Fonction, Rôle, Valeur cible, Clavier - / +, Retour à l'accueil après | Cartographie moteur, Différentiel : puissance, Différentiel : glisse | [R11](#r11-moteur-et-transmission) |
| 8 | **Éclairage** / *Lighting* | Fonction, touche(s) clavier, Retour à l'accueil après | Phares, mode suivant ; Phares, mode précédent ; Feu de pluie ; Clignotant gauche ; Clignotant droit ; Feux de détresse ; Appels de phares ; Phares rétractables | [R12](#r12-éclairage) |
| 9 | **Course** / *Race* | Fonction ; Touche clavier pour le limiteur ; Retour à l'accueil après | Position, Tours, Limiteur de stand | [R13](#r13-course) |
| 10 | **Chronos** / *Lap times* | Affichage | Tour actuel, Dernier tour, Meilleur tour, Delta | [R14](#r14-chronos) |
| 11 | **Carburant** / *Fuel* | Affichage ; Orange sous (tours), Rouge sous (tours) | Carburant, Autonomie | [R15](#r15-carburant) |
| 12 | **Pneus** / *Tyres* | Affichage | Pneus : température, Pneus : pression | [R16](#r16-pneus) |
| 13 | **Caméra** / *Camera* | Fonction, Touche clavier, Retour à l'accueil après | Vue de conduite, Vue à bord, Vue libre à bord, Caméra du circuit, Hélicoptère, Regarder à gauche (maintenir), Regarder à droite (maintenir), Regarder derrière (maintenir) | [R17](#r17-caméra) |
| 14 | **Utilitaire** / *Utilities* | Fonction ; Rôle et Valeur cible pour les essuie-glaces ; touche(s) clavier ; Retour à l'accueil après | Essuie-glaces, Klaxon | [R18](#r18-utilitaire) |

Chaque panneau se termine par les **réglages communs à toutes les touches** (plus bas).

### Champs

| Champ | Où | Choix | Ce qu'il fait |
|---|---|---|---|
| **Fonction** / *Function* | actions par thème (4 à 9, 13, 14) | les fonctions de l'action | ce qu'est la touche. La changer redessine la touche aussitôt |
| **Affichage** / *Display* | Conduite, Chronos, Carburant, Pneus | les affichages de l'action | ce que montre la touche. Sur Chronos, un appui sur la touche change lui-même ce champ (actuel → dernier → meilleur) |
| **Rôle** / *Role* | réglages seulement | Valeur seule, Touche +, Touche -, Valeur cible, Menu : ouvre sa page, Valeur du menu : retour | l'usage du réglage ([R3](#r3-rôles-des-réglages)). Le menu **ne propose que les rôles permis** pour la fonction choisie (pas de Valeur cible pour ERS : recharge ; rôles Menu seulement pour TC, TC Cut, ESC, ABS, EBB et la répartition), et **disparaît** pour une commande ou un affichage. Un rôle non permis revient à Valeur seule |
| **Valeur cible** / *Target value* | Rôle = Valeur cible | un nombre | la valeur à atteindre : nombre entier (négatif permis, 4 chiffres au plus) ; pour la répartition, la part avant en %, une décimale au plus, au pas de 0,2 (« 55,2 »). Dessous : « Voiture actuelle : *min* à *max* » (répartition : « % à l'avant, par pas de 0,2 »), puis « Hors ligne seulement. La touche fait les pas un par un ; un second appui arrête. » Une valeur vide, ou hors du pas, affiche **CIBLE ?** sur la touche |
| **Touche clavier** / *Keyboard key* | commandes (une ligne) | voir la ligne de touche clavier plus bas | la touche envoyée à ACE pour cette commande |
| **Clavier -** et **Clavier +** / *Keyboard -*, *Keyboard +* | réglages et phares (deux lignes) | voir plus bas | les touches des contrôles - et + ; affichées quel que soit le rôle, car la touche +, la touche -, la valeur cible et les niveaux s'en servent tous |
| **Touche du contact**, **Touche du démarreur** / *Ignition key*, *Starter key* | Contact et moteur | voir plus bas | les touches des contrôles Contact et Démarreur d'ACE |
| **Retour à l'accueil après** / *Back to home after* | touches de commande et de réglage (actions 3 à 9, 13, 14) | **Jamais** (par défaut), **1 s** à **10 s** | après le dernier appui sur cette touche, le plugin revient à l'accueil du profil AcEvoDeck, ce qui ferme le dossier. Le délai attend la fin d'une valeur cible ou d'une commande, et la lecture d'un message ; un nouvel appui le relance. Sur une touche de votre propre profil, il ouvre le profil AcEvoDeck. Masqué quand une action par thème montre une fonction d'affichage (Freins : température, ERS : charge, Position, Tours) |
| **Orange sous (tours)**, **Rouge sous (tours)** / *Orange below*, *Red below (laps)* | Carburant (version complète) | un nombre de tours, décimales permises (« 2,5 » ou « 2.5 ») | seuils d'alerte de **cette touche** : vide = 3 et 1 tours, 0 = pas d'alerte. La Lite n'a pas ces champs : son panneau dit « Orange sous 3 tours, rouge sous 1. Choisir ces seuils : disponible dans AcEvoDeck. » |
| **Assistant** / *Key assistant* | État | **Démarrer** (**Relancer les 5 minutes** une fois actif), **Arrêter** | voir [R5](#r5-état) |

**La ligne de touche clavier**, élément par élément :

| Élément | Ce qu'il fait |
|---|---|
| Touche affichée | la touche actuelle (« Aucune touche » s'il n'y en a pas ; « Aucune touche (démo) » en démonstration) |
| **Modifier** / *Change* | puis appuyez sur la touche, avec Ctrl, Maj ou Alt au besoin (AltGr compte à part) ; **Échap** annule ; le bouton devient **Annuler** pendant l'attente |
| **Effacer** / *Clear* | retire la touche : la commande montre alors le clavier barré et refuse avec **SANS TOUCHE** |
| **F13 – F24** | touches absentes des claviers : les assigner dans ACE avec l'assistant de la touche État |
| **Conseillée : …** / *Recommended: …* | pose la touche conseillée par le plugin ([R22](#r22-contrôles-à-assigner-dans-ace)) ; grisé quand c'est déjà elle |
| « Aussi utilisée par : … » | avertissement : une autre commande a la même touche. Permis, mais les deux réagiront |
| Note | « La même touche doit être assignée dans le jeu : menu Contrôles, colonne clavier. » |

Le choix vaut pour **toutes les touches qui font la même chose** (toutes les touches TC +, par exemple) : il est gardé par le bridge, commande par commande.

**Lignes d'aide** du panneau : « PAS D'EFFET : vérifiez que la touche est assignée dans la colonne clavier du menu Contrôles du jeu, et que le jeu n'est pas lancé en administrateur. SANS TOUCHE : choisissez une touche clavier ci-dessus. » Avec un rôle Menu : la page ne s'ouvre que dans le profil AcEvoDeck ; RÉIMPORTER LE PROFIL veut dire que le profil utilisé vient d'une ancienne version ; la page revient seule 2 s après le dernier appui, ou tout de suite avec la touche Valeur du menu. Sur Caméra : « Le jeu ne dit pas quelle vue est active : la touche confirme seulement l'envoi. »

### Réglages communs à toutes les touches

Affichés en bas de chaque panneau ; les changer sur une touche les change pour toutes.

| Réglage | Choix | Par défaut | Ce qu'il fait |
|---|---|---|---|
| **Commandes** / *Commands* | « Permises (toutes les touches) » coché ou non | coché | décoché : plus rien n'est envoyé au jeu, toute commande dit **LECTURE SEULE** ; les affichages continuent |
| **Vitesse** / *Speed* | km/h, mph | km/h | unité des touches Vitesse (un appui sur une touche Vitesse la change aussi) |
| **Température** / *Temperature* | °C, °F | °C | unité des températures des pneus et des freins |
| **Pression** / *Pressure* | psi, bar | psi | unité des pressions des pneus |
| **Langue** / *Language* | Automatique (Stream Deck), Français, English | Automatique | langue des touches, des messages, des réglages des touches et des textes de l'assistant ; la page des réglages se recharge dans la nouvelle langue. Les noms et infobulles des actions dans la liste de Stream Deck suivent toujours la langue de Stream Deck |
| **Port du bridge** / *Bridge port* | un nombre (4 ou 5 chiffres) | 18766 | port du bridge ; à changer seulement si celui du bridge a été changé |
| **Pack d'icônes** / *Icon pack* | bouton **Installer AcEvoDeck Icons** / *Install AcEvoDeck Icons* | — | dernière ligne du panneau. Un clic confie le pack AcEvoDeck Icons, inclus dans le plugin, à Stream Deck, qui l'installe ou vous demande de confirmer. Sous le bouton : **Installé.** une fois le pack dans Stream Deck ; après un clic, les messages de [R21](#r21-tous-les-messages). Le bouton reste, pack installé ou non. Absent si le plugin ne peut pas ouvrir le pack sur cet ordinateur |

**Proposition du pack d'icônes.** En tête de chaque panneau, tant que le pack n'est pas installé et que vous n'avez pas répondu : « AcEvoDeck Icons, le pack d'icônes qui va avec le plugin, donne le même style à vos propres touches. L'installer maintenant ? Vous pourrez aussi le faire plus tard, dans les réglages communs à toutes les touches. », avec **Installer AcEvoDeck Icons** et **Non merci**. L'une ou l'autre réponse est gardée pour toutes les touches : la proposition ne revient plus, le bouton reste. Rien n'est installé sans un clic sur Installer.

### Les réglages d'un cadran

Sur un cadran du Stream Deck + ou du + XL, les mêmes sept actions ([§4](#poser-une-fonction-sur-un-cadran)) montrent un panneau plus court : ni Rôle, ni Valeur cible, ni Retour à l'accueil après.

| Champ | Où | Ce qu'il fait |
|---|---|---|
| **Fonction** / *Function* | toutes les actions à cadran sauf Contact et moteur | seulement les fonctions qui ont un cadran ([§4](#poser-une-fonction-sur-un-cadran)) |
| **Valeur de référence** / *Reference value* | aides, répartition, cartographie, mode de performance, différentiels (pas les ERS, essuie-glaces, phares, clignotants, clé) | la valeur où va un **appui court** : vide par défaut (l'appui dit alors **MAINTENIR = MÉMORISER**) ; maintenir le cadran 1 s y écrit la valeur actuelle ; un nombre entier, la répartition en part avant en %, au pas de 0,2 (« 56,4 »), la cartographie et l'EBB comme à l'écran du jeu (depuis 1), le mode de performance en numéro du jeu (0 = le plus offensif). Dessous : « Voiture actuelle : *min* à *max* », puis « Appuyer sur le cadran va à cette valeur, hors ligne seulement ; un second appui arrête. Maintenez le cadran 1 s pour mémoriser ici la valeur actuelle. » |
| Ligne d'aide | tous les cadrans | ce que font tourner, appuyer et toucher, par exemple « Tourner : régler. Appuyer : valeur de référence (maintenir : mémoriser). Toucher l'écran : rien. » |
| Lignes de touche clavier | tous les cadrans | les touches de **chaque contrôle que le cadran envoie**, une ligne chacun, à son nom : Clavier - et + pour un réglage ; pour les clignotants, clignotant gauche, clignotant droit et feux de détresse ; pour les phares, Phares - et +, appels de phares et feu de pluie ; pour la clé, Contact et Démarreur ; pour les ERS, la carte - et + plus le dépassement (déploiement) ou la charge thermique (recharge). Même ligne que sur une touche (Modifier, Effacer, F13 – F24, Conseillée), et même choix pour toutes les touches et tous les cadrans qui envoient la même commande |

Suivent les lignes d'aide et les réglages communs à toutes les touches, comme sur une touche. Dans la Lite, seules les lignes des contrôles permis sont affichées.

| | | |
|---|---|---|
| <img src="images/cadrans/pi-repartition.png" width="250" alt="Réglages d'un cadran de répartition"> | <img src="images/cadrans/pi-clignotants.png" width="250" alt="Réglages du cadran des clignotants"> | <img src="images/cadrans/pi-cle.png" width="250" alt="Réglages du cadran clé"> |
| Cadran **Répartition**, valeur de référence 56,4 | Cadran **Clignotants** : trois touches | Cadran **Clé** : ligne d'aide, touches du contact et du démarreur |

### Les réglages en images

Voiture : 911 GT3 Cup de la démonstration ; les touches clavier affichées sont celles de l'exemple, choisissez les vôtres.

| | |
|---|---|
| <img src="images/reglages/fr-01-antipatinage.png" width="300" alt="Réglages d'Antipatinage, valeur cible"> | <img src="images/reglages/fr-02-antipatinage-menu.png" width="300" alt="Réglages d'Antipatinage, rôle Menu"> |
| **Antipatinage**, TC en valeur cible 4 : bornes de la voiture sous la valeur, touches - et +, réglages communs | **Antipatinage**, TC en rôle Menu |
| <img src="images/reglages/fr-03-freinage.png" width="300" alt="Réglages de Freinage"> | <img src="images/reglages/fr-04-eclairage.png" width="300" alt="Réglages d'Éclairage"> |
| **Freinage**, répartition de freinage en Touche + | **Éclairage**, feux de détresse (une commande : pas de rôle) |
| <img src="images/reglages/fr-05-contact-et-moteur.png" width="300" alt="Réglages de Contact et moteur"> | <img src="images/reglages/fr-06-etat.png" width="300" alt="Réglages de la touche État"> |
| **Contact et moteur** : touche du contact et touche du démarreur | **État** : l'assistant d'assignation |
| <img src="images/reglages/fr-07-utilitaire.png" width="300" alt="Réglages d'Utilitaire"> | <img src="images/reglages/fr-09-repartition-menu.png" width="300" alt="Réglages de Freinage, rôle Menu de la répartition"> |
| **Utilitaire**, essuie-glaces en valeur cible 2 | **Freinage**, répartition de freinage en rôle Menu (touche **Menu Répartition** de l'accueil), avec le champ **Retour à l'accueil après** |

---

## R3. Rôles des réglages

Un **réglage** (TC, TC Cut, ESC, ABS, répartition, EBB, cartographie, mode de performance, ERS déploiement, ERS recharge, différentiel, essuie-glaces) se pose avec un **rôle**. Les commandes et les affichages n'en ont pas.

| Rôle (FR / EN) | Pour | Ce qui s'affiche | Appui | Lite | Jeu |
|---|---|---|---|---|---|
| **Valeur seule** / *Value only* | tous les réglages | nom court en haut, valeur en grand (avec un petit « % » pour la répartition et la recharge ERS), et une jauge entre les bornes de la voiture (un cran par niveau, ou un curseur au-delà de 16 niveaux). Aide en action (TC, ABS, ESC) : toute la touche prend sa couleur. Fixe : valeur grise et FIXE. Absent : l'icône du réglage grisée et barrée, ABSENT. Essuie-glaces : leur voyant avec ARRÊT, NIV. 1, NIV. 2… | rien n'est envoyé | oui | oui (TC) |
| **Touche +** / *+ key* et **Touche -** / *- key* | tous les réglages | l'**icône** seule sur la touche +, la **valeur** et la jauge sur la touche - (répartition : une part sur chacune, à côté d'une voiture dont l'essieu avant ou arrière est allumé). Posées l'une au-dessus de l'autre, elles forment un bloc : un **cadre de la couleur du réglage**, avec une flèche vers le haut ou vers le bas. À MAX et MIN, le mot remplace la flèche (mode de performance : le nom du mode ; sans nom, la flèche grisée). Sans touche clavier, le cadre s'assourdit et un clavier barré apparaît ; gris si FIXE ou ABSENT, ou sous un message. Aide en action : les deux touches prennent sa couleur | un pas (un appui = une commande, en ligne aussi). Seul moyen de dépasser 11 sur une page de menu | cadenas, sauf les essuie-glaces | oui (tous, sauf TC Cut, ESC, ERS : déploiement et différentiels) |
| **Valeur cible** / *Target value* | tous, sauf ERS : recharge | rond de visée et nom court ; la cible en grand, **ACTUEL** et la valeur lue dessous ; **bleu** une fois atteinte ; **HORS BORNES** si la voiture ne l'atteint pas ; FIXE ; **CIBLE ?** sans cible valable. Pendant le déroulé : un bandeau qui se remplit, « 4 → 7 ». **Sur la page de menu de son aide**, elle est dessinée en touche de **niveau** ([R19](#r19-pages-de-menu-niveaux-et-touches-de-dossier)) | va à la valeur pas à pas, chaque pas relu (15 pas au plus, 50 pour la répartition), **hors ligne seulement** ; un second appui arrête | cadenas, sauf les essuie-glaces | oui (TC, ABS, répartition, EBB, essuie-glaces) ; cartographie, mode de performance, ERS déploiement, différentiel, TC Cut, ESC et niveaux à vérifier |
| **Menu : ouvre sa page** / *Menu: opens its page* | TC, TC Cut, ESC, ABS, EBB, répartition | icône et valeur en direct sur toute la touche, repère ↵ en haut à droite ; cadenas en haut à gauche si FIXE ; gris avec « — » si absent ; cadre de la couleur de l'aide quand elle intervient (TC, ABS, ESC ; pas pour la répartition) ; sur les pages de menu du XL, le Menu de la page affichée est entouré d'orange | ouvre la page de l'aide, rien n'est envoyé au jeu. Aide absente : **ABSENT** 1 s, pas de page. Appareil sans profil livré : **PAGE ?** (3 s). Page pas venue après 1 s : **RÉIMPORTER LE PROFIL** (3 s). Menu de la page déjà affichée (XL) : relance seulement les 2 s | oui | navigation : oui ; le reste à vérifier |
| **Valeur du menu : retour** / *Menu value: back* | TC, TC Cut, ESC, ABS, EBB, répartition | la même icône et la même valeur, avec un bandeau « ↩ » en bas ; cadenas en haut à droite si FIXE | retour immédiat là d'où le menu a été ouvert | oui | à vérifier |

Couleur de chaque réglage (cadre de + et -, icône, éclat) : TC jaune, ABS rouge, TC Cut vert anis, ESC rose, EBB turquoise, répartition orange, cartographie bleu clair, mode de performance violet, ERS déploiement orange, ERS recharge vert, différentiel puissance orange, différentiel glisse bleu-mauve, essuie-glaces bleu clair.

| <img src="images/touches/menu-aide.png" width="72"> | <img src="images/touches/menu-valeur.png" width="72"> | <img src="images/touches/valeur-cible.png" width="72"> | <img src="images/touches/niveau.png" width="72"> |
|---|---|---|---|
| Menu (une aide) | Valeur du menu : retour | Valeur cible | Valeur cible sur la page de son menu : niveau |

Les touches + et - : images de [R4](#r4-états-communs-à-toutes-les-touches) (réglages, tous les états).

---

## R4. États communs à toutes les touches

| État | Affichages | Réglages | Commandes |
|---|---|---|---|
| **Bridge absent, jeu fermé, hors piste** | nom grisé, « — », petit symbole de la cause en bas (prise, écran) | idem | icône grise, symbole de la cause ; un appui est refusé avec la cause ([R21](#r21-tous-les-messages)) |
| **Pause** (et replay) | estompé, symbole pause en haut à droite, dernières valeurs gardées | idem | idem ; rien n'est envoyé |
| **Absent** (la voiture ne l'a pas) | ABSENT (charge ERS) | icône grisée et barrée, ABSENT | icône grisée et barrée, ABSENT ; rien n'est envoyé |
| **Fixe** | — | valeur grise, cadenas et FIXE | — |
| **Sans touche clavier** | — | clavier barré ; cadre assourdi sur + et - | clavier barré ambre en haut à droite ; un appui dit **SANS TOUCHE** |
| **Sans retour** | — | — | flèche → en haut à droite : le jeu ne donne pas l'état (caméras, klaxon) |
| **Réservé** (Lite) | — | cadenas noir sur rond blanc | idem ; un appui affiche 3 s « Disponible dans AcEvoDeck » |
| **Assistant actif** | inchangés | les touches + et - montrent la touche qu'elles enverront, en violet | les commandes aussi |
| **En ligne** | inchangés | valeurs cibles refusées (HORS LIGNE SEULEMENT) ; niveaux grisés, rond de visée barré | inchangées |

Toutes les touches d'affichage en un coup d'œil :

<img src="images/etats/4-touches-vivantes.png" width="760" alt="Ce que chaque touche montre">

États des réglages et des commandes (réglable, aide en action, borne, fixe, absent, sans touche, confirmé, sans effet, refusé, pause, jeu fermé, bridge absent) :

<img src="images/etats/5-etats-reglages.png" width="760" alt="Réglages : tous les états">

<img src="images/etats/6-etats-commandes.png" width="640" alt="Commandes : tous les états">

<img src="images/etats/7-etats-affichages.png" width="380" alt="Affichages : tous les états">

---

## R5. État

Action **État** / *Status*. Une seule touche, pas de menu Fonction. Dans le profil livré : dossier Vues ; en haut à droite de l'accueil du XL.

| Icône | Fonction | La touche montre | Appui | Options | Contrôle ACE · touche | Lite | Voitures · jeu |
|---|---|---|---|---|---|---|---|
| <img src="images/touches/etat.png" width="48"> | **État** / *Status* | une seule cause, la première vraie, dans cet ordre : **BRIDGE ABSENT** (prise rouge), **METTRE À JOUR** (prise ambre), **JEU FERMÉ** (manette grise), **VERSION INCONNUE** (manette ambre), **HORS PISTE** (drapeau), **SPECTATEUR** (œil), **REPLAY** et **PAUSE** (signe pause), **AUTRE FENÊTRE** (fenêtre ambre), **LECTURE SEULE** (cadenas ambre) ; sinon **PRÊT** sur un bandeau vert et le nom de la voiture (3 lignes au plus). Démonstration : **DÉMO** sur un bandeau violet, ou une pastille violette en haut à droite. Assistant actif : touche violette, **ASSISTANT**, temps restant (m:ss) et ACTIF, EN PISTE, JEU FERMÉ ou AUTRE FENÊTRE | 3 s, les versions : **ACE** (jeu), **MÉM.** (mémoire partagée), **BRIDGE**. En BRIDGE ABSENT : relance aussitôt la connexion | assistant : **Démarrer** / **Relancer les 5 minutes**, **Arrêter**, état (« Actif, encore 4:12. » ou « Arrêté. Une fois démarré, il s'arrête seul après 5 minutes. ») ; réglages communs | — | oui ; assistant pour les commandes permises seulement | toutes · oui |

**L'assistant d'assignation** : une fois démarré, pendant 5 minutes, chaque commande et chaque touche + / - montre la touche qu'elle enverra (violet) ; un appui l'envoie **une fois**, sans maintien, pour qu'ACE l'enregistre dans la case choisie de son menu Contrôles. Contact et moteur envoie tour à tour la touche du contact puis celle du démarreur. L'icône du bridge passe au violet.

---

## R6. Conduite

Action **Conduite** / *Driving*. Champ **Affichage**. Rien n'est envoyé au jeu. Dans le profil livré : accueil (vitesse, rapport, régime), Vues, Commandes, Course GT, Chrono, et les pages de menu du XL.

| Icône | Fonction | La touche montre | Appui | Options | Contrôle ACE · touche | Lite | Voitures · jeu |
|---|---|---|---|---|---|---|---|
| <img src="images/touches/vitesse.png" width="48"> | **Vitesse** / *Speed* | nombre entier, unité dessous (km/h ou mph) | change l'unité commune Vitesse, km/h ↔ mph, sur **toutes** les touches | Affichage ; réglages communs | — | oui | toutes · oui |
| <img src="images/touches/rapport.png" width="48"> | **Rapport** / *Gear* | R (ambre), N (vert), 1 à n (blanc), en très grand ; rampe de 8 diodes au-dessus, qui se remplit avec le régime (vert, ambre, rouge). Toute la touche **orange** = monter un rapport, **rouge** = rupteur | rien | Affichage ; réglages communs | — | oui | toutes · oui |
| <img src="images/touches/regime.png" width="48"> | **Régime** / *Engine speed* | tr/min (« 7 400 ») et « tr/min », jauge en arc de 14 segments (vert, ambre, rouge). Toute la touche orange = monter, rouge = rupteur | tr/min ↔ % (cette touche seulement) | Affichage ; réglages communs | — | oui | toutes · oui |

Sans donnée : titre grisé et « — ».

---

## R7. Contact et moteur

Action **Contact et moteur** / *Ignition and engine*. Une seule touche pour le contact et le démarreur. Dans le profil livré : accueil (L2 C5) et dossier Commandes.

| Icône | Fonction | La touche montre | Appui | Options | Contrôle ACE · touche | Lite | Voitures · jeu |
|---|---|---|---|---|---|---|---|
| <img src="images/pictos/key.png" width="40"> <img src="images/pictos/motor.png" width="40"> <img src="images/touches/contact-et-moteur.png" width="48"> <img src="images/touches/contact-absent.png" width="48"> | **Contact et moteur** / *Ignition and engine* | contact coupé : clé grise, **CONTACT**. Contact mis, moteur arrêté : moteur gris, **MAINTENIR** en ambre ; fond ambre pendant que le démarreur tourne. Moteur tournant : fond vert, **MOTEUR**. Après un premier appui, moteur tournant : fond ambre, **COUPER ?** (3 s). Sans donnée : clé grisée, « — ». Voiture sans contact : clé grisée et barrée, ABSENT. Clavier barré quand la commande attendue maintenant (contact ou démarreur) n'a pas de touche | contact coupé : appui **bref**, met le contact. Contact mis : appui **maintenu**, démarreur jusqu'à ce que le moteur tourne, que le doigt se lève, ou 5 s. Moteur tournant : **deux appuis** en 3 s coupent le contact. Un appui = une action : l'appui qui met le contact ne démarre pas. Sans donnée : rien n'est envoyé | **Touche du contact**, **Touche du démarreur** (lignes de touche clavier) ; ligne d'aide ; Retour à l'accueil après ; réglages communs | *Activer/désactiver allumage* · Ctrl + Maj + I ; *Démarreur* · Ctrl + Maj + J | oui | GT3 R, 964 R, SF25 R · oui |

- Après un calage, la touche montre de nouveau le moteur : un appui maintenu redémarre.
- Contact mis, moteur arrêté, la touche ne coupe pas le contact : coupez-le depuis le jeu, ou démarrez puis coupez par deux appuis.
- Dans une action multiple de Stream Deck, le démarreur est tenu 0,3 s.
- Assistant : chaque appui envoie tour à tour la touche du contact, puis celle du démarreur ; la touche montre la suivante.
- Sur un cadran, cette action est la **Clé** ([R23](#r23-cadrans-fonction-par-fonction)).

---

## R8. Antipatinage

Action **Antipatinage** / *Traction control*. Champs : Fonction, Rôle, Valeur cible, Clavier - / +, Retour à l'accueil après. Les aides s'allument dans **leur couleur** quand elles **interviennent** en ce moment (TC jaune, ESC rose ; touche remplie, ou cadre sur les touches Menu) ; le TC Cut n'a pas ce signal. Dans le profil livré : Menu TC sur l'accueil ; Menus TC, TC Cut et ESC dans Pneus et châssis et dans Course GT ; + et - sur les pages de menu. TC, TC Cut et ESC se posent aussi sur un cadran ([R23](#r23-cadrans-fonction-par-fonction)).

| Icône | Fonction | La touche montre | Appui | Options | Contrôle ACE · touche | Lite | Voitures · jeu |
|---|---|---|---|---|---|---|---|
| <img src="images/voyants/tcOn.png" width="40"> <img src="images/voyants/tcOff.png" width="40"> <img src="images/voyants/tcAbsent.png" width="40"> <img src="images/pictos/tc.png" width="40"> | **Antipatinage (TC)** / *Traction control (TC)* : limite le patinage à l'accélération ; plus haut = plus d'aide, 0 = coupé | Valeur seule : « TC », niveau, jauge. Menu et Valeur du menu : **voyant en couleur**, jaune avec le niveau dedans, orange « OFF » à 0, gris si absent. Touche + : le même voyant (allumé quand le TC est au-dessus de 0) ; touche - : niveau et jauge. Valeur cible et niveau : [R3](#r3-rôles-des-réglages), [R19](#r19-pages-de-menu-niveaux-et-touches-de-dossier) | selon le rôle | Rôle : les six ; Valeur cible : niveau entier ; Clavier - / + | *Alterner antipatinage - / +* · Ctrl + Maj + 1 / 2 | valeur, Menu, Valeur du menu : oui ; +, -, cible, niveaux : cadenas | GT3 R (0 à 12), 964 —, SF25 — · oui (+, -, cible) ; menu à vérifier |
| <img src="images/pictos/tcCut.png" width="40"> | **TC Cut** / *TC Cut* : force de la coupure moteur du TC | icône vert anis : « TC CUT » au-dessus d'une roue dans un panneau rond barré ; niveau. Absent : icône grisée (elle est déjà barrée) | selon le rôle | Rôle : les six ; Clavier - / + | *Alterner antipatinage TC Cut - / +* · Ctrl + Maj + 3 / 4 | comme le TC | GT3 —, 964 —, SF25 — · à vérifier (aucune voiture relevée ne l'a) |
| <img src="images/pictos/esc.png" width="40"> | **ESC** / *ESC* (contrôle de stabilité) : corrige les dérives de la voiture | voiture rose entre deux flèches qui tournent ; niveau ; éclat rose quand il intervient | selon le rôle | Rôle : les six ; Clavier - / + | *Alterner ESC - / +* · Ctrl + Maj + 7 / 8 | comme le TC | GT3 —, 964 —, SF25 — · à vérifier (aucune voiture relevée ne l'a) |

---

## R9. Freinage

Action **Freinage** / *Brakes*. Champs : Fonction, Rôle, Valeur cible, Clavier - / +, Retour à l'accueil après (Rôle et lignes de clavier disparaissent pour Freins : température). Dans le profil livré : Menu ABS et Menu Répartition sur l'accueil ; Menu ABS aussi dans Pneus et châssis et Course GT ; Menu EBB dans Monoplace ; températures des freins dans Pneus et châssis, Course GT et Chrono. ABS, répartition et EBB se posent aussi sur un cadran ([R23](#r23-cadrans-fonction-par-fonction)).

| Icône | Fonction | La touche montre | Appui | Options | Contrôle ACE · touche | Lite | Voitures · jeu |
|---|---|---|---|---|---|---|---|
| <img src="images/voyants/absOn.png" width="40"> <img src="images/voyants/absOff.png" width="40"> <img src="images/voyants/absAbsent.png" width="40"> <img src="images/pictos/abs.png" width="40"> | **ABS** / *ABS* : empêche le blocage des roues au freinage ; plus haut = plus d'aide | Valeur seule : « ABS », niveau, jauge. Menu et Valeur du menu : **voyant en couleur**, rouge avec le niveau, orange « OFF » à 0, gris si absent. Touche + : le même voyant ; touche - : niveau et jauge. Éclat rouge quand il intervient | selon le rôle ([R3](#r3-rôles-des-réglages)) | Rôle : les six ; Valeur cible : niveau entier ; Clavier - / + | *Alterner ABS - / +* · Ctrl + Maj + 5 / 6 | valeur, Menu, Valeur du menu : oui ; +, -, cible, niveaux : cadenas | GT3 R (0 à 11), 964 F (1), SF25 — · oui (+, -, cible) ; menu à vérifier |
| <img src="images/etats/repartition-avant.png" width="48"> <img src="images/etats/repartition-arriere.png" width="48"> <img src="images/pictos/brakeDisc.png" width="40"> | **Répartition de freinage** / *Brake bias* : part du freinage à l'avant | Valeur seule : « FREIN AV. », part avant au dixième et « % ». Touche + (**Répart. avant**) : voiture aux roues avant allumées, part avant. Touche - (**Répart. arrière**) : roues arrière allumées, part **arrière** (100 - avant) ; sa borne s'appelle MAX. Valeur cible : part avant (« 55,2 »). Menu et Valeur du menu : disque et étrier orange, part avant (« 56,0 % ») ; pas d'éclat | + : 0,2 % vers l'avant ; - : 0,2 % vers l'arrière ; cible : 50 pas au plus, hors ligne seulement ; Menu : ouvre la page Répartition | Rôle : les six ; Valeur cible : part avant en %, une décimale, pas de 0,2 ; Clavier - (arrière) / + (avant) | *Répartition du freinage arrière / avant* · Ctrl + pavé num. - / + | comme l'ABS | GT3 R (45 à 60), 964 F (63,0), SF25 R (50 à 70) · oui (+, -, cible) ; menu à vérifier |
| <img src="images/pictos/ebb.png" width="40"> | **EBB (répartition électronique)** / *EBB (electronic brake balance)* : répartition gérée par l'électronique (freinage récupératif) | disque turquoise à l'éclair ; niveau ; « EBB » écrit au-dessus sur les touches Menu et Valeur du menu | selon le rôle | Rôle : les six ; Clavier - / + | *Cycler l'EBB - / +* · Ctrl + Maj + 9 / 0 | comme l'ABS | GT3 —, 964 —, SF25 R (1 à 5) · oui (+, -, cible) ; menu à vérifier |
| <img src="images/touches/freins-temperature.png" width="48"> | **Freins : température** / *Brakes: temperature* | « FREINS » et l'unité, 4 cases (avant en haut, gauche à gauche) | change l'unité commune Température, °C ↔ °F, sur toutes les touches | Fonction ; réglages communs (pas de rôle, pas de clavier) | — | oui | toutes · oui (lecture) |

- Les cibles de la page Répartition (49 à 60 %, 45 à 70 sur XL) sont des valeurs cibles de la répartition ; 49 est hors bornes sur la SF25.
- La répartition est lue dans le jeu comme une fraction et montrée en part avant en %, au dixième ; le pas de 0,2 % a été mesuré en jeu.
- **Compter depuis 1** : l'EBB, la cartographie et le déploiement ERS s'affichent, et leurs valeurs cibles se saisissent, comme dans le bandeau du jeu, qui compte depuis 1. Le message bref du jeu (« 4 EBB LEVEL ») compte depuis 0 : il dit un de moins que le bandeau et la touche.
- Les cases de température ne changent pas encore de couleur.

---

## R10. Monoplace

Action **Monoplace** / *Single-seater*. Champs : Fonction ; pour les trois réglages (ERS déploiement, ERS recharge, mode de performance) Rôle, Valeur cible et Clavier - / + ; pour le DRS, la charge thermique et le dépassement une ligne Touche clavier ; Retour à l'accueil après. ERS : charge est un affichage : ni rôle ni clavier. Dans le profil livré : dossier Monoplace. ERS déploiement, ERS recharge et mode de performance se posent aussi sur un cadran ([R23](#r23-cadrans-fonction-par-fonction)).

| Icône | Fonction | La touche montre | Appui | Options | Contrôle ACE · touche | Lite | Voitures · jeu |
|---|---|---|---|---|---|---|---|
| <img src="images/etats/drs-ferme.png" width="48"> <img src="images/etats/drs-disponible.png" width="48"> <img src="images/etats/drs-ouvert.png" width="48"> | **DRS** / *DRS* : ouvre ou ferme le volet de l'aileron arrière ; ouvert, la voiture va plus vite en ligne droite, avec moins d'appui | « DRS » au-dessus d'une monoplace vue de l'arrière : **FERMÉ** (gris, volet plein) ; **DISPO** (vert, cadre vert) = zone DRS ouverte ; **OUVERT** (fond vert, fente dans l'aileron). Absent : gris, barré, ABSENT | bref ; envoyé même hors zone, le jeu décide | Fonction ; Touche clavier | *Activer/Désactiver le DRS* · Ctrl + Maj + D | état visible, cadenas | GT3 —, 964 —, SF25 R · oui |
| <img src="images/etats/ers-pleine.png" width="48"> <img src="images/etats/ers-basse.png" width="48"> <img src="images/etats/ers-vide.png" width="48"> | **ERS : charge** / *ERS charge* : ce qu'il reste dans la batterie | « ERS », pourcentage et batterie : **verte** ; **orange** sous 30 % ; **rouge** sous 10 %. Sans ERS : rond barré, ABSENT | rien | Fonction ; réglages communs | — | oui | SF25 · oui (lecture) |
| <img src="images/pictos/ersDeploy.png" width="40"> <img src="images/touches/ers-deploiement.png" width="48"> | **ERS : déploiement** / *ERS deployment* : carte d'utilisation de l'énergie électrique | icône orange sur la touche + ; niveau et jauge sur la touche - ; « ERS DÉPL. » en valeur seule | selon le rôle | Rôle : Valeur seule, Touche +, Touche -, Valeur cible ; Clavier - / + | *ERS Deployment Map Setting Cycle - / +* · Ctrl + Maj + T / Y | valeur : oui ; +, -, cible : cadenas | SF25 R (1 à 6, comme dans le bandeau du jeu) · à vérifier (touches envoyées en jeu, aucun changement vu pour l'instant) |
| <img src="images/pictos/ersRecharge.png" width="40"> | **ERS : recharge** / *ERS recharge* : carte de recharge de la batterie | icône verte sur la touche + ; % et jauge sur la touche - ; « ERS RECH. » en valeur seule | selon le rôle ; **pas de valeur cible** | Rôle : Valeur seule, Touche +, Touche - ; Clavier - / + | *ERS Recharging Map Setting Cycle - / +* · Ctrl + Maj + F / G | comme le déploiement | SF25 R · oui (+, -) ; unité à confirmer |
| <img src="images/pictos/ersHeat.png" width="40"> <img src="images/touches/ers-thermique.png" width="48"> | **ERS : charge thermique** / *ERS heat charging* (MGU-H) : recharge par les gaz d'échappement | **MGU-H** ; fond vert = actif | bref | Fonction ; Touche clavier | *Activer/Désactiver la charge thermique ERS* · Ctrl + Maj + H | état visible, cadenas | SF25 R · oui |
| <img src="images/pictos/ersOvertake.png" width="40"> <img src="images/touches/ers-depassement.png" width="48"> | **ERS : dépassement** / *ERS overtake* : puissance électrique maximale pour attaquer | éclair jaune et **DÉPASS.** au repos ; bleu pendant que la touche est tenue ; fond jaune = actif. ABSENT sur une voiture sans ERS | **maintenu** : actif tant que la touche est tenue, 30 s au plus | Fonction ; Touche clavier | *Dépassement ERS* · Ctrl + Maj + B | état visible, cadenas | SF25 R · oui |
| <img src="images/pictos/performanceMode.png" width="40"> | **Mode de performance** / *Performance mode* : mode moteur global de la voiture | icône violette sur la touche + ; **nom du mode** (« PUSH »), sinon son numéro, et jauge sur la touche - ; « MODE » en valeur seule. La jauge **se remplit vers le mode le plus offensif** (pleine à PUSH). À une borne, le **nom du mode** prend la place de MAX ou MIN dans le bandeau (« PUSH » sur la touche +, le mode le plus doux sur la touche -) ; sans nom, la flèche grisée sur un cadre gris | **touche + (en haut) : un mode plus offensif** ; touche - : un mode plus doux ; valeur cible : le numéro du jeu | Rôle : Valeur seule, Touche +, Touche -, Valeur cible (numéro du jeu, 0 = le plus offensif) ; Clavier - / + | *Basculer mode performance - / +* · Ctrl + Maj + O / P ; la **touche + envoie le contrôle « - » du jeu** (ligne Clavier -) | comme le déploiement | SF25 R (0 à 5) · oui (+, -) ; cible à vérifier |

**Mode de performance, dans quel sens.** Le jeu numérote les modes du plus offensif (0 : PUSH sur la SF25, SPORT+ sur une voiture de route) au plus doux. AcEvoDeck les montre dans l'autre sens, pour que **le haut aille vers le plus offensif** : la touche + envoie le contrôle « Basculer mode performance - » du jeu (la ligne **Clavier -** du panneau), la touche - son contrôle « + ». Assistant actif, chaque touche montre sa flèche (vers le haut sur la touche +, vers le bas sur la touche -) et, dessous, le signe du contrôle d'ACE à assigner : « ACE : − » sur la touche +, « ACE : + » sur la touche -. Un cadran fait de même : à droite = plus offensif ([R23](#r23-cadrans-fonction-par-fonction)).

---

## R11. Moteur et transmission

Action **Moteur et transmission** / *Engine and drivetrain*. Champs : Fonction, Rôle (Valeur seule, Touche +, Touche -, Valeur cible), Valeur cible, Clavier - / +, Retour à l'accueil après. Dans le profil livré : cartographie dans Monoplace, différentiel dans Pneus et châssis. Les trois fonctions se posent aussi sur un cadran ([R23](#r23-cadrans-fonction-par-fonction)).

| Icône | Fonction | La touche montre | Appui | Options | Contrôle ACE · touche | Lite | Voitures · jeu |
|---|---|---|---|---|---|---|---|
| <img src="images/pictos/engineMap.png" width="40"> | **Cartographie moteur** / *Engine map* : puissance, consommation | icône bleu clair sur la touche + ; niveau et jauge sur la touche - ; « CARTO » en valeur seule. Le niveau est celui de l'écran du jeu (les données du jeu comptent depuis 0, l'écran depuis 1) | selon le rôle | Rôle : les quatre ; Valeur cible : niveau comme à l'écran du jeu ; Clavier - / + | *Alterner cartographie moteur - / +* · Ctrl + Maj + K / L | valeur : oui ; +, -, cible : cadenas | GT3 —, 964 —, SF25 R (1 à 12) · oui (+, -) ; cible à vérifier |
| <img src="images/pictos/diffPower.png" width="40"> | **Différentiel : puissance** / *Differential: power* : blocage à l'accélération ; plus haut = plus stable en sortie, moins agile | touche + : essieu orange, flèche vers l'avant ; touche - : niveau et jauge ; « DIFF. PUIS. » en valeur seule | selon le rôle | Rôle : les quatre ; Clavier - / + | *Cycler le niveau de puissance du différentiel - / +* · Ctrl + Maj + Suppr / Inser | comme la cartographie | GT3 —, 964 F (10), SF25 R (0 à 50) · à vérifier (touches envoyées en jeu, changement pas encore confirmé) |
| <img src="images/pictos/diffCoast.png" width="40"> | **Différentiel : glisse** / *Differential: coast* : blocage au lever de pied et au freinage | touche + : essieu bleu-mauve, flèche vers l'arrière ; touche - : niveau (négatif possible) et jauge ; « DIFF. GLIS. » en valeur seule | selon le rôle | Rôle : les quatre ; Valeur cible : négatif permis ; Clavier - / + | *Cycler le niveau de glisse du différentiel - / +* · Ctrl + Maj + Fin / Origine | comme la cartographie | GT3 —, 964 F (-7), SF25 R (0 à 50) · à vérifier (touches envoyées en jeu, changement pas encore confirmé) |

---

## R12. Éclairage

Action **Éclairage** / *Lighting*. Champs : Fonction, ligne(s) de touche clavier (Clavier - et Clavier + pour les phares, une Touche clavier sinon), Retour à l'accueil après. Pas de rôle. Dans le profil livré : phares sur l'accueil et dans Chrono ; clignotants et warnings dans Course GT et Commandes ; appels, feu de pluie et phares rétractables dans Commandes ; appels, clignotants et warnings sur l'accueil du XL.

| Icône | Fonction | La touche montre | Appui | Options | Contrôle ACE · touche | Lite | Voitures · jeu |
|---|---|---|---|---|---|---|---|
| <img src="images/voyants/lightsOff.png" width="40"> <img src="images/voyants/lightsDipped.png" width="40"> <img src="images/voyants/lightsHigh.png" width="40"> | **Phares, mode suivant** / *Headlights, next mode* | une pastille par mode en haut (l'actuelle plus grosse), voyant du mode : **ÉTEINTS** (dessin du croisement en gris), **CROISEMENT** (vert), **ROUTE** (bleu) ; au-delà, **NIVEAU n** avec le numéro dans une pastille (bleu) ; voiture à un seul mode : **ALLUMÉS**. Absents : pictogramme <img src="images/pictos/lightsDipped.png" width="28"> grisé et barré | bref : mode suivant, puis retour à éteints. Au dernier mode, si le jeu ne boucle pas, le plugin revient à éteints par des pas « - », hors ligne seulement et si « - » a une touche ; sinon PAS D'EFFET | Fonction ; Clavier - / + | *Alterner feux - / +* · Ctrl + Maj + C / A | oui | GT3 R, 964 R, SF25 — · oui |
| (même touche) | **Phares, mode précédent** / *Headlights, previous mode* | idem | bref : revient d'un mode (« - ») | Fonction ; Clavier - / + | idem | oui | idem · oui |
| <img src="images/voyants/rainOff.png" width="40"> <img src="images/voyants/rainOn.png" width="40"> | **Feu de pluie** / *Rain light* | **PLUIE** ; voyant gris éteint ; voyant rouge et cadre rouge allumé. Absent : pictogramme <img src="images/pictos/rainLight.png" width="28"> grisé | bref | Fonction ; Touche clavier | *Lumières de pluie* · Ctrl + Maj + Z | état visible, cadenas | GT3 R, 964 R, SF25 R · oui |
| <img src="images/voyants/indicatorLeftOff.png" width="40"> <img src="images/voyants/indicatorLeftOn.png" width="40"> | **Clignotant gauche** / *Left indicator* | grande flèche, sans mot : grise éteinte ; allumé, elle **bat** : verte avec un cadre vert, puis grise, environ 75 fois par minute. Warnings allumés : bat avec eux, en phase. Absent : pictogramme <img src="images/pictos/indicatorLeft.png" width="28"> grisé | bref | Fonction ; Touche clavier | *Indicateur de direction gauche* · Ctrl + Maj + F10 | oui | GT3 R, 964 R, SF25 — · oui |
| <img src="images/voyants/indicatorRightOff.png" width="40"> <img src="images/voyants/indicatorRightOn.png" width="40"> | **Clignotant droit** / *Right indicator* | idem, vers la droite. Absent : pictogramme <img src="images/pictos/indicatorRight.png" width="28"> grisé | bref | Fonction ; Touche clavier | *Indicateur de direction droit* · Ctrl + Maj + F11 | oui | GT3 R, 964 R, SF25 — · oui |
| <img src="images/voyants/hazardsOff.png" width="40"> <img src="images/voyants/hazardsOn.png" width="40"> <img src="images/touches/warnings-absent.png" width="48"> | **Feux de détresse** / *Hazard lights* (warnings) | grand triangle, sans mot : gris éteint ; allumés, toute la touche **bat** : triangle rouge et cadre rouge, puis gris, en phase avec les clignotants. Absent : triangle grisé et barré | bref | Fonction ; Touche clavier | *Feux de détresse* · Ctrl + Maj + E | oui | GT3 R, 964 R, SF25 — · oui |
| <img src="images/voyants/flashOff.png" width="40"> <img src="images/voyants/flashOn.png" width="40"> | **Appels de phares** / *Flash headlights* | **APPELS** ; voyant gris ; voyant bleu et cadre bleu pendant l'appui ou quand le jeu dit qu'il y a appel. Absent : pictogramme <img src="images/pictos/flash.png" width="28"> grisé | **maintenu** : appel tant que la touche est tenue | Fonction ; Touche clavier | *Appels de phares* · Ctrl + Maj + U | oui | GT3 R, 964 R, SF25 — · oui |
| <img src="images/voyants/popup.png" width="40"> <img src="images/voyants/popupOut.png" width="40"> | **Phares rétractables** / *Pop-up headlights* | **RÉTRACT.** ; **rentrés** : voyant gris, flèche vers le haut ; **sortis** : voyant vert, flèche vers le bas, cadre vert. La position est lue dans le jeu : la touche suit aussi un appel de phares qui les sort. Voiture sans : pictogramme <img src="images/pictos/popup.png" width="28"> grisé, ABSENT | bref : sort ou rentre | Fonction ; Touche clavier | *Activer/Désactiver les phares rétractables* · Ctrl + Maj + N | état visible, cadenas | GT3 —, 964 —, SF25 — (Honda NSX-R : R) · oui |

- Le battement des clignotants et des warnings est fait par le plugin, pour l'affichage seulement : le jeu dit s'ils sont mis, pas quand la lampe s'allume. Rien de plus n'est envoyé au jeu. Un appui sur un clignotant pendant les warnings part comme d'habitude (le jeu décide) ; la touche montre les warnings tant qu'ils sont allumés. *Battement vérifié en démo seulement.*
- Antibrouillards : ACE ne propose pas cette commande, AcEvoDeck non plus. Les essuie-glaces et le klaxon sont dans **Utilitaire** ([R18](#r18-utilitaire)).
- Sur un cadran, Éclairage propose **Phares** (avec appels et feu de pluie) et **Clignotants** (le comodo, avec les warnings) : [R23](#r23-cadrans-fonction-par-fonction).

---

## R13. Course

Action **Course** / *Race*. Champs : Fonction ; Touche clavier et Retour à l'accueil après pour le limiteur. Position et Tours sont des affichages (ni rôle ni clavier).

| Icône | Fonction | La touche montre | Appui | Options | Contrôle ACE · touche | Lite | Voitures · jeu |
|---|---|---|---|---|---|---|---|
| <img src="images/touches/position.png" width="48"> | **Position** / *Position* | « POSITION », « P4 » et « / 18 » (nombre de voitures) ; « — » si le jeu n'en donne pas | rien | Fonction ; réglages communs | — | oui | toutes · oui (lecture) |
| <img src="images/touches/tours.png" width="48"> | **Tours** / *Laps* | « TOURS », « 4 » et « / 15 » ; tours effectués si la session n'a pas de total | rien | Fonction ; réglages communs | — | oui | toutes · oui (lecture) |
| <img src="images/touches/limiteur.png" width="48"> | **Limiteur de stand** / *Pit limiter* | **LIMITEUR** sous un anneau « PIT » ; **fond ambre** = actif ; **anneau et cadre ambre** si vous êtes dans la voie des stands sans limiteur ; **AUTO** si le jeu le gère | bref | Fonction ; Touche clavier ; Retour à l'accueil après | *Activer/Désactiver le limiteur de stand* · Ctrl + Maj + S | oui | GT3 R, 964 R, SF25 R · oui |

Le limiteur est toujours proposé : sur une voiture qui n'en a pas, l'appui finit en **PAS D'EFFET**. Dans le profil livré : accueil (L3 C5), Monoplace, Course GT, Chrono, et les pages de menu du XL ; position et tours dans Chrono et sur l'accueil du XL.

---

## R14. Chronos

Action **Chronos** / *Lap times*. Champ **Affichage**. Rien n'est envoyé au jeu. Dans le profil livré : sous-dossier Chrono, et l'accueil du XL.

| Icône | Fonction | La touche montre | Appui | Options | Contrôle ACE · touche | Lite | Voitures · jeu |
|---|---|---|---|---|---|---|---|
| <img src="images/touches/tour-actuel.png" width="48"> | **Tour actuel** / *Current lap* | « TOUR », temps m:ss et ,mmm ; **INVALIDE** en rouge, temps grisé et barré, si le tour est invalidé | devient Dernier tour | Affichage ; réglages communs | — | oui | toutes · oui (lecture) |
| <img src="images/touches/dernier-tour.png" width="48"> | **Dernier tour** / *Last lap* | « DERNIER », temps | devient Meilleur tour | Affichage | — | oui | toutes · oui (lecture) |
| <img src="images/touches/meilleur-tour.png" width="48"> | **Meilleur tour** / *Best lap* | « MEILLEUR », temps en violet ; « — » s'il n'y en a pas | devient Tour actuel | Affichage | — | oui | toutes · oui (lecture) |
| <img src="images/touches/delta.png" width="48"> | **Delta** / *Delta* | « DELTA », écart signé avec le tour de référence ; **vert** = plus rapide, **rouge** = plus lent ; barre centrée, pleine à 1 s ; « — » sans tour de référence | rien | Affichage | — | oui | toutes · oui (lecture) |

Un appui sur une touche de tour change son champ **Affichage** : la touche reste sur son nouveau choix.

---

## R15. Carburant

Action **Carburant** / *Fuel*. Champs : Affichage, Orange sous (tours), Rouge sous (tours). Rien n'est envoyé au jeu. Dans le profil livré : accueil, Course GT, Chrono, pages de menu du XL.

| Icône | Fonction | La touche montre | Appui | Options | Contrôle ACE · touche | Lite | Voitures · jeu |
|---|---|---|---|---|---|---|---|
| <img src="images/pictos/fuel.png" width="40"> <img src="images/touches/carburant.png" width="48"> | **Carburant** / *Fuel* | pompe, « ESSENCE », litres au dixième (« 42,5 L ») et jauge ; **orange** sous le seuil orange d'autonomie, **rouge** sous le rouge | litres ↔ % (cette touche seulement) | Affichage ; seuils ; réglages communs | — | oui ; seuils fixés à 3 et 1 tours | toutes · oui (lecture) |
| <img src="images/touches/autonomie.png" width="48"> | **Autonomie** / *Range* | « AUTONOMIE », tours possibles au dixième et « tours », dans la couleur de l'alerte ; « — » tant que le jeu ne connaît pas la consommation | tours ↔ litres par tour (« L / tour », toujours en blanc) | Affichage ; seuils | — | idem | toutes · oui (lecture) |

- Seuils, par touche : **Orange sous** (3 tours par défaut) et **Rouge sous** (1 tour par défaut) ; 0 = pas d'alerte. Ils se comparent à l'autonomie en tours estimée par le jeu.
- Une alerte ne s'éteint que 0,2 tour au-dessus de son seuil, pour ne pas clignoter d'un virage à l'autre.

---

## R16. Pneus

Action **Pneus** / *Tyres*. Champ **Affichage**. Rien n'est envoyé au jeu. Dans le profil livré : Pneus et châssis, Course GT, Chrono, accueil du XL.

| Icône | Fonction | La touche montre | Appui | Options | Contrôle ACE · touche | Lite | Voitures · jeu |
|---|---|---|---|---|---|---|---|
| <img src="images/touches/pneus-temperature.png" width="48"> | **Pneus : température** / *Tyres: temperature* | « PNEUS » et l'unité, 4 cases : avant en haut, gauche à gauche | change l'unité commune Température, °C ↔ °F, sur toutes les touches | Affichage ; réglages communs | — | oui | toutes · oui (lecture) |
| <img src="images/touches/pneus-pression.png" width="48"> | **Pneus : pression** / *Tyres: pressure* | « PNEUS » et l'unité, 4 cases | change l'unité commune Pression, psi ↔ bar, sur toutes les touches | Affichage ; réglages communs | — | oui | toutes · oui (lecture) |

Les températures des freins sont dans **Freinage** ([R9](#r9-freinage)). Les cases ne changent pas encore de couleur selon la température.

---

## R17. Caméra

Action **Caméra** / *Camera*. Champs : Fonction, Touche clavier, Retour à l'accueil après. Le jeu ne dit pas quelle vue est active : ces touches portent la flèche « sans retour » → et confirment seulement l'envoi (cadre gris). Elles marchent sur toutes les voitures. Dans le profil livré : dossier Vues ; regards gauche et droit sur l'accueil du XL. Dans la Lite, son infobulle dans la liste des actions dit : « Retour à la vue de conduite. Les autres vues et les regards sont disponibles dans AcEvoDeck. »

| Icône | Fonction | La touche montre | Appui | Options | Contrôle ACE · touche | Lite | Voitures · jeu |
|---|---|---|---|---|---|---|---|
| <img src="images/pictos/steeringWheel.png" width="40"> <img src="images/touches/vue-conduite.png" width="48"> | **Vue de conduite** / *Driving view* | volant, **CONDUITE** | bref | Fonction ; Touche clavier | *Pilotable* · F1 | oui | toutes · essayé en jeu (il ne donne pas d'état pour le confirmer) |
| <img src="images/touches/vue-a-bord.png" width="48"> | **Vue à bord** / *Onboard view* | dessin, **À BORD** | bref | idem | *À bord* · F6 | cadenas | toutes · essayé en jeu (il ne donne pas d'état pour le confirmer) |
| <img src="images/touches/vue-libre.png" width="48"> | **Vue libre à bord** / *Free onboard view* | œil, **VUE LIBRE** | bref | idem | *Vue libre à bord* · F2 | cadenas | toutes · essayé en jeu (il ne donne pas d'état pour le confirmer) |
| <img src="images/pictos/camera.png" width="40"> <img src="images/touches/vue-circuit.png" width="48"> | **Caméra du circuit** / *Track camera* | caméra, **CIRCUIT** | bref | idem | *Circuit* · F3 | cadenas | toutes · essayé en jeu (il ne donne pas d'état pour le confirmer) |
| <img src="images/touches/vue-helicoptere.png" width="48"> | **Hélicoptère** / *Helicopter* | dessin, **HÉLICO** | bref | idem | *Hélicoptère* · F5 | cadenas | toutes · essayé en jeu (il ne donne pas d'état pour le confirmer) |
| <img src="images/touches/regard-gauche.png" width="48"> | **Regarder à gauche (maintenir)** / *Look left (hold)* | **GAUCHE**, bleu pendant l'appui | **maintenu** : le regard revient au relâchement | idem | *Regarder à gauche* · Ctrl + pavé num. 4 | cadenas | toutes · essayé en jeu (il ne donne pas d'état pour le confirmer) |
| <img src="images/touches/regard-droit.png" width="48"> | **Regarder à droite (maintenir)** / *Look right (hold)* | **DROITE**, bleu pendant l'appui | maintenu | idem | *Regarder à droite* · Ctrl + pavé num. 6 | cadenas | toutes · essayé en jeu (il ne donne pas d'état pour le confirmer) |
| <img src="images/touches/regard-arriere.png" width="48"> | **Regarder derrière (maintenir)** / *Look behind (hold)* | **DERRIÈRE**, bleu pendant l'appui | maintenu ; relâché même si la page change pendant l'appui | idem | *Regarder derrière* · Ctrl + pavé num. 5 | cadenas | toutes · essayé en jeu (il ne donne pas d'état pour le confirmer) |

F1, F2, F3, F5 et F6 sont les touches d'ACE.

---

## R18. Utilitaire

Action **Utilitaire** / *Utilities*. Champs : Fonction ; pour les essuie-glaces Rôle (Valeur seule, Touche +, Touche -, Valeur cible), Valeur cible et Clavier - / + ; pour le klaxon une Touche clavier ; Retour à l'accueil après. Dans le profil livré : dossier Commandes (essuie-glaces + et -, klaxon). Son infobulle dans la liste des actions : « Essuie-glaces : valeur, + et -, ou aller directement à un niveau (valeur cible). Klaxon : sonne tant que la touche est tenue. Essuie-glaces aussi sur un cadran du Stream Deck +. » Tout, dans cette action, marche dans la Lite.

| Icône | Fonction | La touche montre | Appui | Options | Contrôle ACE · touche | Lite | Voitures · jeu |
|---|---|---|---|---|---|---|---|
| <img src="images/voyants/wipersOff.png" width="40"> <img src="images/voyants/wipersOn.png" width="40"> | **Essuie-glaces** / *Wipers* : vitesse des essuie-glaces | Valeur seule : voyant avec **ARRÊT**, **NIV. 1**, **NIV. 2**… (gris à l'arrêt, bleu clair en marche). Touche + : le même voyant ; touche - : niveau (0 = arrêt) et jauge. Absent : voyant estompé, barré, ABSENT | selon le rôle | Rôle : les quatre ; Valeur cible : niveau ; Clavier - / + | *Alterner essuie-glaces - / +* · Ctrl + Maj + W / X | oui | GT3 R (0 à 3), 964 R (0 à 4), SF25 — · oui (+, -, cible) |
| <img src="images/etats/klaxon.png" width="48"> | **Klaxon** / *Horn* | **KLAXON**, bleu pendant l'appui ; flèche → : le jeu ne dit pas s'il a klaxonné | **maintenu** : klaxonne tant que la touche est tenue | Fonction ; Touche clavier | *Klaxon* (rubrique Divers) · Ctrl + Maj + F12 | oui | toujours active · essayé en jeu (il ne donne pas d'état pour le confirmer) |

Les essuie-glaces se posent aussi sur un cadran ([R23](#r23-cadrans-fonction-par-fonction)) ; le klaxon, non.

---

## R19. Pages de menu, niveaux et touches de dossier

### Pages de menu

Le profil livré a six pages de menu, ouvertes par les touches Menu : TC, ABS, TC Cut, ESC, EBB (pages des aides) et Répartition. Disposition : [§3](#pages-de-menu-des-aides-tc-abs-tc-cut-esc-ebb).

| Touche de la page | Ce que c'est | Comportement |
|---|---|---|
| En haut à gauche | l'aide (ou la répartition) en rôle **Valeur du menu : retour** | valeur en direct ; un appui revient tout de suite |
| + et - | le réglage en rôles **Touche +** et **Touche -** | un pas par appui ; seul moyen de dépasser 11, et le moyen en ligne |
| Niveaux 0 à 11 (12 à 15 sur le XL) ; EBB : 1 à 12 (13 à 16) | l'aide en rôle **Valeur cible** | dessinés en touches de niveau (plus bas) |
| Cibles de répartition 49 à 60 % (45 à 70 sur le XL) | la répartition en rôle **Valeur cible** | dessinées en touches de valeur cible ([R3](#r3-rôles-des-réglages)) |
| XL : les cinq Menus des aides et le Menu Répartition | rôle **Menu** | passer d'une page à l'autre ; le Menu de la page affichée est entouré d'orange, et l'appui ne fait que relancer les 2 s |

<img src="images/touches/niveau.png" width="72" alt="Touche de niveau">

**Touches de niveau** : sigle de l'aide en haut, le niveau en très grand. **Fond bleu** = niveau actuel ; **estompé** = hors des bornes de la voiture ; petit **« + »** sur la touche « 11 » quand le niveau actuel est au-delà de 11 ; en ligne : grisé, avec un **rond de visée barré** ; fixe : le niveau actuel sur fond gris avec un cadenas, les autres estompés. Pendant le déroulé : un bandeau qui se remplit et « 4 → 7 ». Un appui va au niveau pas à pas, hors ligne seulement ; ce qui se voit déjà sur la touche est refusé tout de suite, sans rien envoyer : **ABSENT**, **FIXE**, **HORS BORNES**, **HORS LIGNE SEULEMENT**. Lite : cadenas. Sur la page EBB, les niveaux sont ceux du bandeau du jeu, depuis 1 : 1 à 5 servent sur la SF25.

**Retour automatique** : 2 s après le dernier appui, jamais pendant un réglage en cours ni avec un doigt posé ; un message est lu en entier avant ([§2](#retour-automatique)).

### Touches de dossier

| Touche | Ce que c'est | Comportement |
|---|---|---|
| Dossiers Pneus et châssis, Monoplace, Course GT, et leur touche ↩ | touches de l'action cachée **Page**, posées par le profil (ses réglages : « Posée par le profil AcEvoDeck : ouvre une de ses pages, ou revient à l'accueil. Rien à régler. ») | ouvrent le dossier comme une page du plugin, pour qu'un menu ouvert depuis lui y revienne ; rien n'est envoyé au jeu. Si la page ne peut pas s'ouvrir, Stream Deck affiche son signe d'alerte sur la touche |
| Dossiers Vues et Commandes, sous-dossier Chrono | dossiers ordinaires de Stream Deck | Stream Deck les ouvre et les ferme |

L'action Page n'est pas dans la liste des actions : copiez une de ces touches plutôt que d'en créer une.

---

## R21. Tous les messages

| Message (FR / EN) | Où | Sens | Que faire |
|---|---|---|---|
| BRIDGE ABSENT / *NO BRIDGE* | État, refus | le bridge ne répond pas | le lancer ; appui sur État : nouvelle tentative |
| METTRE À JOUR / *UPDATE NEEDED* | État, refus | le bridge et le plugin ne vont pas ensemble | mettre les deux à jour |
| BRIDGE ANCIEN / *UPDATE BRIDGE* | refus | bridge trop ancien pour cette fonction (valeurs cibles) | mettre le bridge à jour |
| JEU FERMÉ / *GAME CLOSED* | État, refus | ACE n'est pas lancé | |
| VERSION INCONNUE / *UNKNOWN VERSION* | État, refus | version d'ACE non reconnue ; rien n'est affiché ni envoyé | attendre une mise à jour |
| HORS PISTE / *OFF TRACK* | État, refus | menus du jeu ; rien n'est envoyé | prendre la piste |
| PAUSE / *PAUSED* | État | jeu en pause ; rien n'est envoyé | |
| REPLAY | État | le jeu passe un replay | |
| SPECTATEUR / *SPECTATOR* | État | vous regardez une autre voiture | |
| AUTRE FENÊTRE / *OTHER WINDOW* | État, refus | ACE n'est pas au premier plan | cliquer dans le jeu |
| LECTURE SEULE / *READ ONLY* | État, refus | « Commandes : Permises » décoché | le recocher |
| PRÊT / *READY*, DÉMO / *DEMO* | État | tout est prêt ; mode démonstration du bridge | |
| ASSISTANT, puis ACTIF / EN PISTE / JEU FERMÉ / AUTRE FENÊTRE | État | assistant actif, et où en est le jeu | |
| ACE, MÉM., BRIDGE | État, après un appui | versions du jeu, de sa mémoire partagée et du bridge | |
| ABSENT | toutes | la voiture n'a pas la fonction | |
| FIXE / *FIXED* | réglages | la voiture ne permet pas de le changer | |
| SANS TOUCHE / *NO KEY SET* | commandes | aucune touche clavier choisie | la choisir dans les réglages de la touche |
| PAS D'EFFET / *NO EFFECT* | commandes | rien n'a changé dans le jeu | même touche dans ACE et dans le plugin, ACE pas en administrateur |
| INVERSÉ / *REVERSED* | + et - | - et + croisés dans ACE | les échanger dans ACE |
| MAX / MIN | + et -, cadrans | borne atteinte, rien n'est envoyé (un cadran l'affiche 2 s à la place des bornes). Mode de performance : le nom du mode à la place (PUSH…), aussi quand on appuie encore à la borne ; sans nom, une flèche grisée, et MAX ou MIN à un nouvel appui | |
| CONTACT / *IGNITION*, MAINTENIR / *HOLD* | Contact et moteur | le geste attendu (un appui ; un appui maintenu) | |
| MOTEUR / *ENGINE* | Contact et moteur | moteur tournant | |
| COUPER ? / *SWITCH OFF?* | Contact et moteur ; cadran clé | premier appui (touche) ou premier cran à gauche (cadran), moteur tournant ; rien n'est coupé | un second appui, ou un second cran à gauche, dans les 3 s |
| CONTACT D'ABORD / *IGNITION FIRST*, MOTEUR TOURNE / *ENGINE RUNNING* | appui sur le cadran clé | contact coupé / moteur déjà tournant | |
| OFF · ON · START, puis COUPÉ / *OFF*, CONTACT / *IGNITION*, DÉMARREUR / *STARTER*, MOTEUR / *ENGINE* | cadran clé | position de la clé, et état lu dans le jeu | |
| OFF · CROIS. · ROUTE / *OFF · LOW · HIGH* ; CROISEMENT / *LOW BEAM*, ROUTE / *HIGH BEAM*, APPELS / *FLASH* | cadran phares | positions des phares, celle qui est lue allumée | |
| VITESSE n / *SPEED n*, ARRÊT / *OFF*, reprise n / *resume n* | cadran essuie-glaces | niveau lu ; arrêt, et le niveau que l'appui relancera | |
| G, D / *L, R* | cadran clignotants | sous le levier : gauche, droite | |
| MAINTENIR = MÉMORISER / *HOLD = STORE* | cadrans | appui court sans valeur de référence | maintenir le cadran 1 s, ou saisir une valeur dans ses réglages |
| RÉF. n / *REF. n* | cadrans | la valeur actuelle vient d'être mémorisée | rien |
| HORS LIGNE SEULEMENT / *OFFLINE ONLY* | valeurs cibles, niveaux ; appui d'un cadran (valeur de référence, essuie-glaces) | refusé en ligne | utiliser + et -, ou tourner le cadran |
| HORS BORNES / *OUT OF RANGE* | valeurs cibles, niveaux | cible hors des limites de la voiture | |
| CIBLE ? / *TARGET?*, CIBLE À RÉGLER / *SET A TARGET* | valeurs cibles | cible vide ou hors du pas | la saisir dans les réglages |
| ACTUEL / *NOW* | valeurs cibles | valeur lue dans le jeu, sous la cible | |
| DÉJÀ RÉGLÉ / *ALREADY SET* | valeurs cibles | déjà à la cible | |
| ARRÊTÉ / *STOPPED* | valeurs cibles | second appui pendant le déroulé | |
| CHANGÉ AU VOLANT / *CHANGED BY WHEEL* | valeurs cibles | réglage changé au volant pendant le déroulé | |
| CIBLE DÉPASSÉE / *TARGET PASSED*, AUTRE VOITURE / *CAR CHANGED* | valeurs cibles | le déroulé s'est arrêté par sécurité | réappuyer |
| 15 PAS FAITS / *15 STEPS DONE* | valeurs cibles | plafond de pas atteint (50 pour la répartition) | réappuyer pour finir |
| OCCUPÉ / *BUSY*, ÉCHEC / *FAILED* | commandes | commande précédente en cours / envoi impossible | réessayer |
| RÉSERVÉ / *RESERVED* | commandes | commande refusée car réservée à la version complète | |
| Disponible dans AcEvoDeck / *Available in AcEvoDeck* | Lite | commande réservée, rien n'est envoyé | |
| PAGE ? | touches Menu | pas de pages de menu sur cet appareil (appareils sans profil livré, et le Stream Deck +) | |
| RÉIMPORTER LE PROFIL / *REIMPORT PROFILE* | touches Menu | profil d'une ancienne version, sans pages de menu | importer de nouveau le profil AcEvoDeck |
| « Confié à Stream Deck : suivez sa fenêtre si elle demande une confirmation. Les icônes apparaissent ensuite dans la bibliothèque d'icônes de l'éditeur de touche. » / *"Sent to Stream Deck: follow its window if it asks for a confirmation. The icons then appear in the icon library of the key editor."* | panneau de réglages, Pack d'icônes | le pack a été confié à Stream Deck après un clic sur Installer | suivre Stream Deck s'il vous demande quelque chose |
| « Le pack n'a pas pu être ouvert. Installez AcEvoDeck Icons depuis l'Elgato Marketplace. » / *"The pack could not be opened. Install AcEvoDeck Icons from the Elgato Marketplace."* | panneau de réglages, Pack d'icônes | le plugin n'a pas pu confier le pack à Stream Deck | installer le pack gratuit depuis le Marketplace |
| Installé. / *Installed.* | panneau de réglages, Pack d'icônes | le pack est déjà dans Stream Deck | |

---

## R22. Contrôles à assigner dans ACE

Menu **Contrôles** d'ACE, colonne **clavier**. La touche conseillée est proposée par le plugin ; si un contrôle a déjà une touche chez vous, gardez-la et choisissez-la dans le plugin (**Modifier**). `Ctrl + Maj` = Ctrl + Shift. N'assignez que ce dont vous vous servez.

| Touche Stream Deck | Action | Contrôle d'ACE | Touche conseillée |
|---|---|---|---|
| TC - / + | Antipatinage | Alterner antipatinage - / + | Ctrl + Maj + 1 / 2 |
| TC Cut - / + | Antipatinage | Alterner antipatinage TC Cut - / + | Ctrl + Maj + 3 / 4 |
| ESC - / + | Antipatinage | Alterner ESC - / + | Ctrl + Maj + 7 / 8 |
| ABS - / + | Freinage | Alterner ABS - / + | Ctrl + Maj + 5 / 6 |
| Répartition arrière / avant | Freinage | Répartition du freinage arrière / avant | Ctrl + pavé num. - / + |
| EBB - / + | Freinage | Cycler l'EBB - / + | Ctrl + Maj + 9 / 0 |
| ERS déploiement - / + | Monoplace | ERS Deployment Map Setting Cycle - / + | Ctrl + Maj + T / Y |
| ERS recharge - / + | Monoplace | ERS Recharging Map Setting Cycle - / + | Ctrl + Maj + F / G |
| ERS thermique | Monoplace | Activer/Désactiver la charge thermique ERS | Ctrl + Maj + H |
| ERS dépassement | Monoplace | Dépassement ERS | Ctrl + Maj + B |
| DRS | Monoplace | Activer/Désactiver le DRS | Ctrl + Maj + D |
| Mode + (plus offensif) / Mode - (plus doux) | Monoplace | Basculer mode performance - / + (dans cet ordre : la touche + se sert du « - » du jeu) | Ctrl + Maj + O / P |
| Cartographie - / + | Moteur et transmission | Alterner cartographie moteur - / + | Ctrl + Maj + K / L |
| Différentiel puissance - / + | Moteur et transmission | Cycler le niveau de puissance du différentiel - / + | Ctrl + Maj + Suppr / Inser |
| Différentiel glisse - / + | Moteur et transmission | Cycler le niveau de glisse du différentiel - / + | Ctrl + Maj + Fin / Origine |
| Phares, mode précédent / suivant | Éclairage | Alterner feux - / + | Ctrl + Maj + C / A |
| Appels | Éclairage | Appels de phares | Ctrl + Maj + U |
| Feu de pluie | Éclairage | Lumières de pluie | Ctrl + Maj + Z |
| Phares rétractables | Éclairage | Activer/Désactiver les phares rétractables | Ctrl + Maj + N |
| Clignotant gauche / droit | Éclairage | Indicateur de direction gauche / droit | Ctrl + Maj + F10 / F11 |
| Warnings | Éclairage | Feux de détresse | Ctrl + Maj + E |
| Limiteur | Course | Activer/Désactiver le limiteur de stand | Ctrl + Maj + S |
| Contact et moteur (le contact) | Contact et moteur | Activer/désactiver allumage | Ctrl + Maj + I |
| Contact et moteur (le démarreur) | Contact et moteur | Démarreur | Ctrl + Maj + J |
| Essuie-glaces - / + | Utilitaire | Alterner essuie-glaces - / + | Ctrl + Maj + W / X |
| Klaxon | Utilitaire | Klaxon (rubrique Divers) | Ctrl + Maj + F12 |
| Vue conduite, libre à bord, circuit, hélicoptère, à bord | Caméra | Pilotable, Vue libre à bord, Circuit, Hélicoptère, À bord | F1, F2, F3, F5, F6 (touches d'ACE) |
| Regard gauche / arrière / droit | Caméra | Regarder à gauche / derrière / à droite | Ctrl + pavé num. 4 / 5 / 6 |

Les touches F13 à F24 n'existent sur aucun clavier : elles ne s'assignent qu'avec l'assistant.

Les **cadrans** se servent des mêmes contrôles et des mêmes touches : rien de plus à assigner. Le cadran clé utilise Contact et Démarreur ; le cadran phares, Phares - / +, Appels et Feu de pluie ; le cadran clignotants, les deux clignotants et les warnings ; les cadrans ERS, leur carte et le dépassement ERS ou la charge thermique.

---

## R23. Cadrans, fonction par fonction

Pour le Stream Deck + et le + XL. Gestes, file de crans, comodo, clé et Lite : [§4](#4-cadrans-stream-deck--et--xl). Réglages d'un cadran : [R2](#les-réglages-dun-cadran). Les cadrans ont été essayés et validés sur un vrai Stream Deck +, pas sur un + XL. Toutes les fonctions n'ont pas été essayées en jeu avec un cadran : ce qui reste **à vérifier** pour un réglage en touche l'est aussi ici. Les images viennent du banc d'essai.

### Les écrans

Un cadran de réglage montre, de gauche à droite : son **icône en couleur**, puis le **nom court** et les **bornes de la voiture** (« 0–12 »), la **valeur lue dans le jeu** en grand, la **valeur visée** (« → 8 ») pendant une rotation, et une **jauge** entre les bornes (une case par pas, ou un curseur quand il y en a beaucoup), avec un ▲ sous la valeur visée.

| État | Écran |
|---|---|
| Réglable | icône et cadre de la couleur du réglage, valeur blanche, jauge |
| Aide qui intervient (TC, ABS, ESC) | tout l'écran dans la couleur de l'aide, comme les touches |
| Rotation en cours | « → 8 » et ▲ sous la jauge |
| MIN, MAX | le mot en couleur à la place des bornes, 2 s (mode de performance : le nom du mode ; sans nom, une flèche grisée vers le sens bloqué) |
| FIXE | tout en gris, cadenas et **FIXE** ; rien n'est envoyé |
| ABSENT | icône grise et barrée, **ABSENT** ; un geste n'envoie rien et affiche ABSENT 2 s. Le cadran garde sa fonction : il revit au changement de voiture |
| Réservé (Lite) | écran normal, petit cadenas en haut à droite |
| Pause, replay | dernier écran estompé, repère pause |
| Jeu fermé, hors piste, bridge absent | « — » et le repère de la cause, avec **JEU FERMÉ**, **HORS PISTE** ou **BRIDGE ABSENT** |
| Refus, sans effet | un bandeau en bas avec la raison, 2 à 3 s : rouge avec une croix (refus), orange (PAS D'EFFET, INVERSÉ), blanc avec un cadenas (Lite), gris (DÉJÀ RÉGLÉ, ARRÊTÉ, MAINTENIR = MÉMORISER), vert (RÉF. 8 : valeur mémorisée) |

Pour **PAS D'EFFET**, **INVERSÉ**, **SANS TOUCHE** et **AUTRE FENÊTRE**, Stream Deck montre aussi son propre signe d'alerte sur le cadran (*à vérifier sur un vrai Stream Deck + : qu'il ne masque pas l'écran trop longtemps*). Pas pour MIN, MAX, ABSENT ou FIXE, qui ne sont pas des échecs.

<img src="images/cadrans/abs.svg" width="200" alt="Cadran ABS"> <img src="images/cadrans/ebb.svg" width="200" alt="Cadran EBB"> <img src="images/cadrans/carto.svg" width="200" alt="Cadran de la cartographie"> <img src="images/cadrans/diff-fixe.svg" width="200" alt="Cadran du différentiel, fixe"> <img src="images/cadrans/tc-absent.svg" width="200" alt="Cadran TC absent">

*ABS 4 (GT3 Cup), EBB 3 et cartographie 2 (SF25), différentiel de puissance 10 FIXE (964), TC ABSENT (SF25).*

### Fonction par fonction

| Écran | Fonction (action) | Tourner | Appuyer | Toucher | Panneau | Contrôle ACE · touche | Lite | Voitures |
|---|---|---|---|---|---|---|---|---|
| <img src="images/cadrans/tc.svg" width="110"> | **TC** (Antipatinage) | niveau, un pas par cran | **court** : valeur de référence, hors ligne seulement ; **maintenir 1 s** : mémoriser la valeur actuelle | rien | Fonction, Valeur de référence, Clavier - / + | *Alterner antipatinage - / +* · Ctrl + Maj + 1 / 2 | cadenas | GT3 0 à 12 ; 964, SF25 ABSENT |
| | **TC Cut** (Antipatinage) | idem | idem | rien | idem | *Alterner antipatinage TC Cut - / +* · Ctrl + Maj + 3 / 4 | cadenas | ABSENT sur les trois voitures relevées |
| | **ESC** (Antipatinage) | idem | idem | rien | idem | *Alterner ESC - / +* · Ctrl + Maj + 7 / 8 | cadenas | ABSENT sur les trois voitures relevées |
| <img src="images/cadrans/abs.svg" width="110"> | **ABS** (Freinage) | idem | idem | rien | idem | *Alterner ABS - / +* · Ctrl + Maj + 5 / 6 | cadenas | GT3 0 à 11 ; 964 « 1 FIXE » ; SF25 ABSENT |
| <img src="images/cadrans/repartition.svg" width="110"> | **Répartition de freinage** (Freinage) : part avant en grand (« AV 55,6 »), part arrière en petit (« AR 44,4 »), voiture vue de dessus, essieu avant allumé | à droite = vers l'avant, 0,2 % par cran ; 10 crans (2 %) d'avance au plus | **court** : valeur de référence (part avant en %), hors ligne seulement ; **maintenir 1 s** : mémoriser la valeur actuelle | rien | idem ; Valeur de référence en % à l'avant, pas de 0,2 | *Répartition du freinage arrière / avant* · Ctrl + pavé num. - / + | cadenas | GT3 réglable ; 964 « 63,0 FIXE » ; SF25 50 à 70 |
| <img src="images/cadrans/ebb.svg" width="110"> | **EBB** (Freinage) : niveau comme dans le bandeau du jeu, depuis 1 | niveau | **court** : valeur de référence ; **maintenir 1 s** : mémoriser la valeur actuelle | rien | idem | *Cycler l'EBB - / +* · Ctrl + Maj + 9 / 0 | cadenas | SF25 1 à 5 ; GT3, 964 ABSENT |
| <img src="images/cadrans/ers-deploiement.svg" width="110"> <img src="images/cadrans/ers-depassement.svg" width="110"> | **ERS : déploiement** (Monoplace) : carte en haut, charge de la batterie en bas sur toute la largeur (verte, orange sous 30 %, rouge sous 10 %) | carte de déploiement | **maintenu** : dépassement tant qu'on appuie ; tout l'écran orange tant qu'il est actif | rien | Fonction, Clavier - / +, ERS : dépassement | *ERS Deployment Map Setting Cycle - / +* · Ctrl + Maj + T / Y ; *Dépassement ERS* · Ctrl + Maj + B | cadenas | SF25 1 à 6 ; GT3, 964 ABSENT (charge « — ») |
| <img src="images/cadrans/ers-recharge.svg" width="110"> | **ERS : recharge** (Monoplace) : recharge en %, charge de la batterie | carte de recharge (pas de valeur visée affichée : la taille d'un pas n'est pas connue) | charge thermique (MGU-H) allumée / éteinte ; petit éclair vert quand elle est active | rien | Fonction, Clavier - / +, ERS : charge thermique (pas de valeur de référence) | *ERS Recharging Map Setting Cycle - / +* · Ctrl + Maj + F / G ; *Activer/Désactiver la charge thermique ERS* · Ctrl + Maj + H | cadenas | SF25 réglable ; GT3 ABSENT |
| <img src="images/cadrans/carto.svg" width="110"> | **Cartographie moteur** (Moteur et transmission) : niveau comme à l'écran du jeu, depuis 1 | niveau | **court** : valeur de référence (comme à l'écran du jeu) ; **maintenir 1 s** : mémoriser la valeur actuelle | rien | Fonction, Valeur de référence, Clavier - / + | *Alterner cartographie moteur - / +* · Ctrl + Maj + K / L | cadenas | SF25 1 à 12 ; GT3, 964 ABSENT |
| <img src="images/cadrans/mode.svg" width="110"> | **Mode de performance** (Monoplace) : le nom du mode en grand (« PUSH »), son numéro en petit (« MODE 0 ») ; sans nom, le numéro. Jauge pleine vers le plus offensif | **à droite = plus offensif** (envoie le « - » du jeu), à gauche = plus doux ; à chaque bout, le nom du mode (sans nom, une flèche grisée) | **court** : valeur de référence (numéro du jeu, 0 = le plus offensif) ; **maintenir 1 s** : mémoriser la valeur actuelle | rien | Fonction, Valeur de référence, Clavier - / + | *Basculer mode performance - / +* · Ctrl + Maj + O / P | cadenas | SF25, par son nom ; GT3, 964 ABSENT |
| <img src="images/cadrans/diff-fixe.svg" width="110"> | **Différentiel : puissance** et **Différentiel : glisse** (Moteur et transmission) | niveau (glisse : négatif possible) | **court** : valeur de référence ; **maintenir 1 s** : mémoriser la valeur actuelle | rien | Fonction, Valeur de référence, Clavier - / + | *Cycler le niveau de puissance / de glisse du différentiel - / +* · Ctrl + Maj + Suppr / Inser, Fin / Origine | cadenas | 964 « 10 FIXE », « -7 FIXE » ; SF25 0 à 50. Pas dans le profil livré du + ; sur le + XL, page Pneus et châssis |
| <img src="images/cadrans/essuie-glaces.svg" width="110"> <img src="images/cadrans/essuie-glaces-arret.svg" width="110"> | **Essuie-glaces** (Utilitaire) : icône, **VITESSE n** ou **ARRÊT** (avec « reprise n »), une case par niveau | niveau | arrêt (niveau 0), puis un second appui relance au dernier niveau ; hors ligne seulement | rien | Fonction, Clavier - / + (pas de valeur de référence) | *Alterner essuie-glaces - / +* · Ctrl + Maj + W / X | oui | GT3 0 à 3 ; 964 0 à 4 ; SF25 ABSENT |
| <img src="images/cadrans/phares-croisement.svg" width="110"> | **Phares** (Éclairage) : voyant du mode lu, son nom, positions **OFF · CROIS. · ROUTE** ; goutte rouge en haut à droite quand le feu de pluie est allumé | mode : à droite éteints → croisement → route, à gauche l'inverse ; butées, jamais de boucle | **maintenu** : appels (phare bleu, APPELS) | feu de pluie allumé / éteint, si la voiture en a un (sinon ABSENT) | Fonction, Phares - / +, Appels de phares, Feu de pluie | *Alterner feux - / +* · Ctrl + Maj + C / A ; *Appels de phares* · Ctrl + Maj + U ; *Lumières de pluie* · Ctrl + Maj + Z | tourner et appuyer : oui ; toucher : cadenas | GT3, 964 modes 0 à 2 ; SF25 ABSENT |
| <img src="images/cadrans/comodo-droite.svg" width="110"> <img src="images/cadrans/comodo-warnings.svg" width="110"> <img src="images/cadrans/comodo-absent.svg" width="110"> | **Clignotants** (Éclairage) : flèche gauche, centre, flèche droite, levier G · milieu · D ; la flèche allumée bat en vert avec les touches ; warnings : triangle rouge au centre | le comodo ([§4](#clignotants--le-comodo)) : un cran vers un côté l'allume, un cran vers le centre l'éteint, butées | warnings allumés / éteints | retour au milieu | Fonction, Clignotant gauche, Clignotant droit, Feux de détresse | *Indicateur de direction gauche / droit* · Ctrl + Maj + F10 / F11 ; *Feux de détresse* · Ctrl + Maj + E | oui | GT3, 964 oui ; SF25 ABSENT. Passage direct d'un côté à l'autre : à vérifier |
| <img src="images/cadrans/cle-off.svg" width="110"> <img src="images/cadrans/cle-moteur.svg" width="110"> <img src="images/cadrans/cle-couper.svg" width="110"> | **Clé** (Contact et moteur) : barillet OFF · ON · START, clé sur la position lue ; COUPÉ, CONTACT, DÉMARREUR, MOTEUR (vert) ; COUPER ? en orange | à droite : contact, puis démarreur jusqu'à ce que le moteur tourne (5 s au plus) ; à gauche : couper le contact (moteur tournant : deux crans, COUPER ? au premier) | **maintenu** : démarreur tant qu'on appuie (CONTACT D'ABORD si le contact est coupé, MOTEUR TOURNE s'il tourne) | rien | Touche du contact, Touche du démarreur (pas de menu Fonction) | *Activer/désactiver allumage* · Ctrl + Maj + I ; *Démarreur* · Ctrl + Maj + J | oui | toujours présente. Démarreur lancé par un cran : à vérifier |

*Voitures : relevés de la 911 GT3 Cup (GT3), de la 911 Turbo 3.6 (964) et de la Ferrari SF25 (SF25), comme pour les touches ; pas vérifiés un par un avec un cadran.*

---

*AcEvoDeck n'est pas affilié à Kunos Simulazioni.*
