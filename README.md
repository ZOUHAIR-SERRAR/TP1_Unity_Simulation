# TP1 — Simulation Interactive et Collecte de Données

**Module** : Virtual Reality
**École** : ENSA Berrechid  
**Outil** : Unity 6.4  
**Auteur** : Zouhair Serrar  
**Année** : 2025-2026  

---

## 🎯 Objectif

Créer une simulation 3D interactive dans Unity où l'utilisateur se déplace,
interagit avec des objets, et où ses actions sont enregistrées automatiquement
dans un fichier CSV pour une future analyse de comportement utilisateur.

---

## 🗂️ Structure du projet

TP_Simulation/
├── Assets/
│   ├── Script/
│   │   ├── PlayerMovement.cs       # Déplacement du joueur (clavier + souris)
│   │   ├── ClickInteraction.cs     # Clic sur objets → changement de couleur
│   │   ├── DataLogger.cs           # Enregistrement des données (CSV)
│   │   └── AutoMover.cs            # Agent IA qui suit le joueur (Bonus)
│   ├── Scenes/
│   │   └── SampleScene.unity       # Scène principale
│   └── donnees_session.csv         # Fichier de données généré à l'exécution
├── Packages/
├── ProjectSettings/
├── .gitignore
└── README.md
---

## 🕹️ Fonctionnalités

### Partie 1 — Prise en main Unity
- Projet 3D créé avec Unity 6.4
- Interface découverte : Scene, Game, Hierarchy, Inspector, Project

### Partie 2 — Scène interactive
- Sol (Plane) avec plusieurs obstacles (Cubes, Sphères)
- Joueur (Capsule) avec caméra First Person attachée

### Partie 3 — Interaction utilisateur
- Déplacement avec **Z/Q/S/D** ou les **flèches directionnelles**
- Rotation de la caméra avec la **souris**
- **Clic gauche** sur un objet → change sa couleur aléatoirement + message dans la console

### Partie 4 — Collecte de données
Le système enregistre automatiquement dans `donnees_session.csv` :
- Durée totale de la session
- Nombre total de clics
- Position du joueur toutes les 2 secondes
- Nom et horodatage de chaque objet cliqué

### Partie 5 — Bonus IA
- `AgentIA` (sphère rose) qui suit automatiquement le joueur en temps réel

---

## ▶️ Comment lancer le projet

1. Installer **Unity Hub** et **Unity 6.4**
2. Cloner le projet :
```bash
   git clone https://github.com/ZOUHAIR-SERRAR/TP1_Unity_Simulation.git
```
3. Ouvrir le projet dans Unity Hub
4. Ouvrir la scène : `Assets/Scenes/SampleScene.unity`
5. Appuyer sur **Play ▶️**
6. Cliquer dans la fenêtre Game pour activer les contrôles
7. Se déplacer et interagir avec les objets
8. Appuyer sur **Stop ⏹** → le fichier CSV est généré automatiquement

---

## 🎮 Contrôles

| Touche | Action |
|--------|--------|
| Z / ↑ | Avancer |
| S / ↓ | Reculer |
| Q / ← | Aller à gauche |
| D / → | Aller à droite |
| Souris | Regarder autour |
| Clic gauche | Interagir avec un objet |
| Échap | Libérer le curseur |

---

## 📊 Exemple de fichier CSV généré

DUREE_TOTALE,45.23s
NOMBRE_CLICS,7
CLIC,3.12s,Cube1
POSITION,4.00s,1.23,1.00,-0.45
CLIC,8.55s,Sphere1
POSITION,6.00s,2.10,1.00,1.32
CLIC,12.30s,Cube2
POSITION,8.00s,3.45,1.00,0.78

---

## 🛠️ Technologies utilisées

- **Unity 6.4** — Moteur de jeu
- **C#** — Langage de scripting
- **Git / GitHub** — Versioning et partage du projet

---

## 📸 Aperçu de la scène

> Scène avec sol, obstacles, joueur First Person et agent IA (sphère rose)

<img width="563" height="530" alt="image" src="https://github.com/user-attachments/assets/4c290c52-f750-4aa4-bdfc-945e36e8deb9" />


