# Golden Train

Jeu 3D à la troisième personne réalisé avec Unity dans le cadre du projet final du cours
*Développement de jeux vidéo 2D et 3D avec Unity* (groupe 00002).

Au Far West, un long train gardé par des shérifs traverse le désert. Le joueur part du
dernier wagon et doit avancer sur les toits jusqu'à la locomotive. En chemin, il saute d'un
wagon à l'autre, élimine les ennemis et ramasse des bandages et des munitions.

## Comment jouer

| Action | Touche |
|---|---|
| Se déplacer | W A S D |
| Sauter | Espace |
| Viser et tirer | Souris |
| Ramasser un objet | E |
| Pause | Échap |

**Victoire :** tous les ennemis sont éliminés et le joueur atteint la locomotive.
**Défaite :** le joueur perd tous ses points de vie ou tombe du train. La partie recommence alors depuis le dernier wagon.

## Fonctionnalités

- Déplacement avec Rigidbody (marcher, courir, sauter entre les wagons) et caméra à la troisième personne
- Tir au pistolet avec munitions limitées
- Collecte de bandages (vie) et de munitions avec la touche E
- Deux types d'ennemis : un tireur et un ennemi au corps à corps, avec patrouille, poursuite et retour
- Progression : chaque wagon contient plus d'ennemis et d'obstacles que le précédent
- Animations du joueur : Idle, Walk, Run, Jump, Shoot et Die
- Effets de particules : fumée au tir, sang à l'impact, poussière à la collecte
- Sons de tir, de pas, de dégâts, de collecte et de porte, avec une ambiance de train et de vent
- Interface : HUD (vie, munitions, ennemis tués, bandages), menu principal, pause, écrans de victoire et de défaite

## Développement

| Livrable | Date | Contenu |
|---|---|---|
| L1 | 30 octobre | Prototype jouable : train, décor, personnage contrôlable, caméra |
| L2 | 6 novembre | Interactions, collecte, tir, animations et effets |
| L3 | 12 novembre | Ennemis, dangers, vies et progression |
| L4 | 20 et 27 novembre | Interface, sons, effets finaux, tests et compilation |

## Aspects techniques

- **Moteur :** Unity 6000.2.2f1
- **Plateforme cible :** Windows
- **Organisation des scripts :** les scripts de mouvement, de tir, de vie, de collecte et d'attaque des ennemis avertissent le `GameManager`, qui met à jour l'interface et l'audio.
- **Composants utilisés :** Rigidbody, Collider et triggers, Animator, Particle System, AudioSource, Canvas, TextMeshPro, SceneManager, Terrain et prefabs
- **Prefabs :** ennemis, balles, bandages, munitions, wagons, obstacles et effets

## Installation

1. Cloner le dépôt :
   ```bash
   git clone https://github.com/Milleboy2007/Golden_Train.git
   ```
2. Ouvrir le dossier avec Unity Hub, version **6000.2.2f1**.
3. Ouvrir la scène du menu principal dans `Assets/Scenes`, puis lancer le jeu avec Play.

Pour générer une version jouable : `File > Build Profiles`, choisir Windows, puis `Build`.

## Équipe A.J.E.N

| Membre | Rôle | GitHub |
|---|---|---|
| Ellyn Saint-Firmin | Programmation, Scrum Master | [el24s](https://github.com/el24s) |
| Aïcha-Rym Souane | Programmation, documentation | [rym31](https://github.com/rym31) |
| Nathan Lussier | Programmation | [Milleboy2007](https://github.com/Milleboy2007) |
| Tuan-Luong Dien | Modélisation 3D (Blender) | [NiceJohnny1](https://github.com/NiceJohnny1) |

## Améliorations possibles

- Cinématiques de début et de fin
- Caméra qui suit la balle sur le dernier ennemi d'un wagon
- Barre de progression dans le train
- D'autres niveaux

## Crédits

Les modèles 3D ont été faits par l'équipe dans Blender, avec en plus des assets trouvés en ligne pour la locomotive, les wagons, les personnages et le décor.
