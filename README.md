# Projet 14 – Simulateur de permis de conduire (Unity)

Séance d'entraînement au permis dans une petite ville : panneaux, stops, feux tricolores, rond-point, passages piétons et créneau.
Un **examinateur virtuel** surveille la conduite, note les fautes légères et graves, puis rend un **rapport** (reçu ou ajourné) avec la **carte des fautes**.

> Projet réalisé dans le cadre du cours de Unity – ENSAM Casablanca, Département Génie Électrique.
>  Groupe : Laila MAKHTARI -Rokaya BELAHSSEN – Encadrant : Mr.Abdelhakim ELGHAYOUBI

---

## Démos

| Démo | Contenu | Lien |
|---|---|---|
| Démo 1 | Examen **réussi** (REÇU)  |https://drive.google.com/drive/folders/1gWW0A3cmBvMXPLkUnK_7iml-EWI8tBKh?usp=sharing
| Démo 2 | Examen **raté** (AJOURNÉ)  |https://drive.google.com/drive/folders/1gWW0A3cmBvMXPLkUnK_7iml-EWI8tBKh?usp=sharing



##  Fonctionnalités

- **Voiture physique** à 4 `WheelCollider` : accélération, frein, frein à main, direction qui diminue avec la vitesse, vitesse affichée en km/h.
- **Commandes** par l'Input System : clavier ou manette ; clignotants, warnings, phares, klaxon.
- **Deux caméras** : troisième personne et cockpit.
- **Ville** : zones de vitesse (30 / 50 / 65 km/h), stops avec ligne, feux tricolores (machine à états vert → orange → rouge), passages piétons, rond-point, zone de créneau, garage.
- **Examinateur virtuel** : chaque règle est une classe séparée qui lit l'état de la voiture et signale ses fautes.
- **Rapport final** : décision, liste des fautes (instant, règle, lieu) et **carte des fautes** vue du dessus avec le trajet.

---

##  Lancer le projet

**Prérequis**
- Unity **6.3 LTS (6000.3.27f1)**, pipeline **URP**
- Package **Input System** (inclus dans le projet)

**Étapes**
1. Cloner ou dézipper le projet.
2. Ouvrir le dossier avec Unity Hub (Add > Add project from disk).
3. Ouvrir la scène `Assets/Scenes/Ville_Permis.unity`.
4. Appuyer sur **Play** (cliquer dans la fenêtre Game pour qu'elle reçoive le clavier).

> Le dossier `Library` est régénéré automatiquement à la première ouverture (cela peut prendre quelques minutes).

---

##  Commandes

Les touches sont lues par **position physique** : sur un clavier **AZERTY**, utiliser les lettres entre parenthèses.

| Action | Clavier (QWERTY) | Clavier AZERTY | Manette |
|---|---|---|---|
| Accélérer | W / ↑ | **Z** / ↑ | Gâchette droite |
| Freiner / reculer | S / ↓ | S / ↓ | Gâchette gauche |
| Tourner à gauche / droite | A, D / ← → | **Q**, D / ← → | Stick gauche |
| Frein à main | Espace | Espace | Bouton A (sud) |
| Clignotant gauche | Q | **A** | Croix gauche |
| Clignotant droit | E | E | Croix droite |
| Warnings | X | X | – |
| Phares | L | L | Croix haut |
| Klaxon (maintenir) | H | H | Bouton Y (nord) |
| Changer de caméra | C | C | – |
| Terminer l'examen | S'arrêter 2 s dans la zone de fin | idem | idem |


---

## Comment jouer

1. L'examen démarre dès le lancement de la scène : le chronomètre court, les fautes s'affichent en haut à droite.
2. Suivre le parcours en respectant : limitation de vitesse (affichée à l'écran), stops, feux, clignotants avant chaque virage, plots et obstacles.
3. Effectuer le **créneau** : reculer dans la place délimitée par les 4 cônes, rester **droit à 10° près**, sans toucher les plots, puis s'arrêter environ 1,5 s.
4. Rejoindre la **zone de fin** (garage) et s'y arrêter 2 s : le rapport s'affiche.
5. **Recommencer** relance la scène, **Quitter** ferme le jeu.

---

##  Règles de l'examinateur

Valeurs par défaut du projet (modifiables dans l'Inspector). Elles sont des choix du projet et ne suivent pas un règlement officiel.

| Règle | Faute | Gravité |
|---|---|---|
| **Vitesse** | Dépassement de la limite de zone (tolérance 2 km/h pendant au moins 1 s) : **une seule faute par dépassement**, pas une par image | Légère ; grave si l'excès atteint 20 km/h |
| **Stop** | Franchir la ligne sans arrêt complet (< 0,5 km/h) avant celle-ci | Légère en dessous de 10 km/h, grave au-dessus |
| **Feu rouge** | Franchir la ligne pendant le rouge (le passage à l'orange est permis) | Grave |
| **Clignotant** | Virage sans clignotant, du mauvais côté ou activé trop tard ; clignotant non coupé après le virage | Légère |
| **Collision** | Contact avec un obstacle ou un plot | Plot : légère ; obstacle : légère, grave si choc ≥ 10 km/h |
| **Créneau** | Voiture pas entièrement dans la place, pas droite (> 10°), plot touché ou manœuvre non faite en marche arrière | Grave |

**Décision** : **REÇU** s'il n'y a aucune faute grave, au plus 5 fautes légères et un créneau réussi ; sinon **AJOURNÉ**.

---

##  Architecture du code

Chaque règle est une classe indépendante ; l'examinateur ne fait que **collecter et décider**.

```
Commandes → CarController (4 WheelColliders) → CarState (km/h, clignotant, arrêt...)
                                                    │ (lecture)
              IRule : SpeedLimit / StopSign / RedLight / Indicator / Collision / Parking
                                                    │ événement FaultRaised
                                                Examiner → ReportUI (rapport + carte)
```

| Script | Rôle |
|---|---|
| `CarController` | Moteur, freins, direction, vitesse en km/h |
| `CarInput` | Clavier / manette |
| `CarLights`, `CarHorn` | Clignotants, phares, feux stop et recul, klaxon |
| `CarState` | État de la voiture lu par les règles |
| `CarCamera` | Caméra troisième personne / cockpit |
| `SpeedZone`, `CarZoneTracker` | Zones de vitesse et limite courante |
| `StopZone`, `TrafficLight` | Lignes de stop / de feu, feux tricolores |
| `Fault`, `IRule`, `RuleBase` | Modèle de faute et interface des règles |
| `SpeedLimitRule`, `StopSignRule`, `RedLightRule`, `IndicatorRule`, `CollisionRule`, `ParkingRule` | Une règle par classe |
| `Examiner` | Collecte les fautes, décide reçu / ajourné |
| `ReportUI`, `ExamEndZone` | Rapport, carte des fautes, fin d'examen |

---



##  Packs utilisés (Unity Asset Store)

Les packs tiers ne sont pas redistribués librement ; **[À adapter]** : s'ils sont absents du dépôt, les retélécharger depuis l'Asset Store et les placer dans `Assets/`.

- **SimplePoly City – Low Poly Assets** : routes, bâtiments, feux, panneaux
- **FastMesh** : accessoires de route
- **PolyDrive – FREE** : voiture `Bavaria_Sport-3`
- **Pandazole Ultimate Pack (City Town Pack)** : panneaux de signalisation

---

## Auteur

Laila MAKHTARI et Rokaya BELAHSSEN – ENSAM Casablanca – 2026/2027