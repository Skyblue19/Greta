# GretaUnity (com.imta.gretaunity)

Partie Unity de la plateforme d'agents virtuels Greta, sous forme de package Unity (UPM).

## Contenu
| Dossier | Contenu |
|---|---|
| `Runtime/Scripts` | Connexion Thrift avec Greta (FAP, BAP, audio, commandes, environnement), animateurs `GretaCharacterAnimator` (personnages classiques) et `BlendShapeGretaCharacterAnimator` (personnages Character Creator 5), `GretaObjectTracker`, outils |
| `Runtime/Characters` | Les personnages classiques (Camille, Donatella, Eddy, Emma, Ingrid, Jack, John, Laura, Lena, Paul, Tom), modèles et prefabs. `GretaCharacter1/2` sont des prefabs prêts à l'emploi |
| `Runtime/Resources` | Matériaux, textures, cheveux et diffusion profiles chargés à l'exécution par les personnages classiques |
| `Runtime/Resources/GretaUnity` | Fichiers de configuration par défaut : mapping des blendshapes CC5 (`CC5BlendshapesMapping`), mapping des os CC5 (`CC5BoneMapping`), pose de repos de référence (`GretaReferenceRestPose`) |
| `Runtime/Shaders`, `Runtime/Animations` | Shaders des personnages classiques, animation d'attente |

Le contenu de `Runtime/Resources` est toujours inclus dans les builds, soit environ 360 Mo.

**Les personnages CC5 (Albert…) ne sont pas dans le package**, parce que leurs modèles sont sous licence. Voir plus bas.

## Utiliser le package dans un autre projet (ex. DECAFEIN)
Prérequis : Unity 6.6 (6000.6) avec HDRP. Le package installe HDRP 17.6.0 s'il manque.

1. Dans `Packages/manifest.json` du projet, ajouter :
   ```json
   "com.imta.gretaunity": "git@gitlab.imt-atlantique.fr:b26caria/GretaUnity.git?path=/Packages/com.imta.gretaunity#v1.0.0"
   ```
   `#v1.0.0` est un tag git : le projet reste sur cette version jusqu'à ce qu'on change le tag. Pour suivre une branche, mettre `#nom-de-branche`.
2. Les assets du package sont en lecture seule dans le projet. Pour s'en servir, glisser un prefab de `Packages/GretaUnity/Runtime/Characters/Prefabs` dans une scène.
3. Lancer Greta avec une configuration GretaUnity (Thrift) : les ports par défaut sont ceux de Greta (FAP 9700, BAP 9070, audio 9007).

### Personnages CC5
- Copier le dossier `Assets/CharacterCreator5BlendshapesModels` d'un projet qui les contient (avec leurs `.meta`) dans `Assets/` du nouveau projet.
- Ajouter ce dossier au `.gitignore` du projet : **ne jamais le commiter** (modèles sous licence).
- Les prefabs CC5 retrouvent seuls les scripts du package, car les GUID des scripts n'ont pas changé.
- Utiliser la configuration Greta « Blendshapes ».

### Remplacer un fichier de configuration
Les fichiers de mapping et la pose de référence sont cherchés dans cet ordre (`BlendShapes.ConfigFileReaders.LoadText`) :
1. `StreamingAssets/<nom>.ini` ou `<nom>.txt` du projet. Ça permet de modifier un mapping sans toucher au package, y compris dans un build.
2. Le `TextAsset` assigné dans l'inspecteur (`blendShapeProfile`, `boneMappingProfile`).
3. `Resources/GretaUnity/<nom>` du package.

## Modifier le package
- **Changement propre à un projet** : le faire dans le projet, de préférence en héritant des classes du package ou en ajoutant des composants, sans modifier le package.
- **Correction ou amélioration générale** : la faire dans le dépôt GretaUnity (projet de dev `gretaUnity6`), incrémenter `version` dans `package.json`, créer le tag (`git tag v1.0.1`, puis pousser le tag), et mettre à jour le tag dans les projets qui utilisent le package.
- **Changement du package propre à un projet** : créer une branche dédiée dans le dépôt GretaUnity (ex. `decafein`), et y faire référence avec `#decafein`.
