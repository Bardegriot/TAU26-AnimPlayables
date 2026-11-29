# TAU26 – Animation procédurale, Animation Rigging et Playables dans Unity

Atelier pratique : ajouter quatre fonctionnalités d'animation à un chevalier en vue troisième personne **sans modifier son Animator Controller**, en les superposant à l'exécution avec l'API **Playables** et le package **Animation Rigging**.

## Objectifs pédagogiques

- Construire un `PlayableGraph` qui encapsule l'`AnimatorController` existant et y mélange des clips.
- Piloter les poids de mélange dans le temps et détecter la fin d'un clip.
- Laisser les objets de la scène injecter leurs propres animations dans le joueur.
- Écrire un `PlayableBehaviour` personnalisé pour piloter l'enchaînement de clips.
- Utiliser les contraintes d'Animation Rigging (Multi-Parent, Two Bone IK) pour changer le parent d'un accessoire à l'exécution.

## Prérequis

- Unity **6000.6** (URP)
- C# et MonoBehaviours, fenêtre Animator, avatars Humanoid, Avatar Masks
- Aucune expérience préalable des Playables ou d'Animation Rigging n'est nécessaire

## Contenu du projet

| Élément | Emplacement |
| --- | --- |
| Third Person Controller (Starter Assets, Input System, Cinemachine) | `Assets/Starter Assets` |
| Modèle du chevalier (Paladin) | `Assets/_Project/Graphics` |
| Animations (idle, fouille, dégainage/rengainage, combo) | `Assets/_Project/Animations` |
| Scène de l'atelier | `Assets/_Project/Scenes/Demo.unity` |

## Les défis

Chaque défi réutilise ce que le précédent a construit.

### Défi 1 – Smart Idle

Si le joueur reste inactif trop longtemps, le chevalier joue une animation d'attente choisie au hasard, puis revient en douceur à l'idle standard. Le moindre mouvement interrompt l'animation.

- **Notions :** `PlayableGraph`, `AnimatorControllerPlayable`, `AnimationClipPlayable`, `AnimationMixerPlayable`, `AnimationPlayableOutput`, fondus de poids, détection de fin de clip.
- **Bonus :** limiter l'animation au haut du corps avec un Avatar Mask et un `AnimationLayerMixerPlayable`.

### Défi 2 – Objets interactifs

Chaque objet interactif (coffre, caisse, levier) porte son propre clip. Quand le joueur est à portée et appuie sur la touche d'interaction, le chevalier s'aligne sur l'objet et joue cette animation, injectée dans son graphe. Ajouter une interaction revient à ajouter un prefab.

- **Notions :** composant d'injection réutilisable (`AnimationInjector`), callback de fin de clip, détection de proximité, blocage du déplacement, root motion.
- **Bonus :** Animation Event au milieu du clip, interaction en boucle annulable.

### Défi 3 – Dégainer et rengainer l'épée

L'épée reste à la hanche jusqu'à ce que la main la saisisse, suit la main une fois dégainée, puis revient à la hanche au rengainage. Le transfert est procédural : une **Multi-Parent Constraint** bascule entre un point d'attache à la hanche et un à la main, à l'image exacte de la prise.

- **Notions :** `RigBuilder`, `Rig`, Multi-Parent Constraint, points d'attache, synchronisation des poids avec les clips, gestion des interruptions.
- **Bonus :** le bouclier, du dos à l'avant-bras, avec une **Two Bone IK** pour la main secondaire.

### Défi 4 – Système de combo d'attaque

L'animation d'attaque fournie est découpée en trois coups. Une classe de Playable personnalisée (`ScriptPlayable<ComboBehaviour>`) vérifie à la fin de chaque coup si le joueur a validé l'entrée pendant la fenêtre prévue. Si oui, le coup suivant s'enchaîne. Sinon, le combo s'arrête et le contrôleur reprend la main.

- **Notions :** découpage de clips à l'import, `PlayableBehaviour`, `PrepareFrame`, fenêtre de validation et mémorisation de l'entrée.
- **Bonus :** fondu entre les coups, fenêtre réglable par coup, coup final différent si la touche est maintenue.

## Branches

| Branche | Contenu |
| --- | --- |
| `main` | Projet de départ des étudiants |
| `solution/defi-1` | Solution du défi 1 (`Assets/_Project/Scripts/Solutions/Defi1_SmartIdle`) |

## Outils utiles

- **PlayableGraph Visualizer** (package `com.unity.playablegraph-visualizer`) pour inspecter les graphes construits.
- **Bone Renderer** (Animation Rigging) pour afficher le squelette pendant la mise en place du rig.
