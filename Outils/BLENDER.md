# Recalculer les petites ombres

Pour jouer ou changer une couleur, conserve les deux fichiers .bytes fournis. Pour changer la géométrie du personnage, travaille dans une copie. Le calcul mesure l’occlusion de proximité par pièce rigide. Les ombres portées au sol, le soleil et le mouvement de la cape restent gérés par Unity.

## Essai

1. Ferme ce projet dans Unity. Ouvre un terminal dans le dossier qui contient README.md.
2. Utilise Unity 6000.7.1f1, Blender 5.2 et Python 3.10 ou plus récent. La commande ci-dessous utilise le processeur. La vérification locale a utilisé Blender 5.2.2.
3. Commence avec quatre échantillons pour vérifier le chemin complet.

~~~sh
python3 Outils/atelier.py ombres --echantillons 4
~~~

Sous Windows, utilise py -3 pour la commande Python. Les paramètres --unity et --blender acceptent le chemin complet de chaque exécutable entre guillemets. Les installations de Hub et de Blender aux emplacements usuels sont détectées sur Mac et Windows.

## Comment lire le résultat

L’éditeur appelle Port.ReleverMaelle.ExporterGarde dans une session séparée. Le script transmet un dossier de sortie inédit. Blender ouvre un processus vide, sans exécution automatique des scripts de scène, pour chaque calcul. Les pièces et les triangles sont lus dans l’ordre de l’export.

| Tenue | Géométrie | Occlusion | Contrôle |
|---|---|---|---|
| Garde | Garde.bin | ReplisGarde.bytes | Garde.controle.json |
| Messagère | Maelle.bin | Replis.bytes | Maelle.controle.json |

Le lanceur vérifie le résultat par rapport au reçu du calcul. Chaque commande crée un dossier distinct dans Atelier/Essais. La sortie à quatre échantillons sert à détecter une erreur d’export. Pour examiner les ombres en détail, recommence avec plus d’échantillons. La valeur par défaut de l’outil est 96.

Les fichiers du jeu restent intacts. Dans une copie de travail, conserve la version de référence et installe uniquement les nouvelles données compatibles dans Jeu/Projet/Assets/Resources en gardant les .meta. Relance et contrôle les deux tenues, le contour du visage, les dessous d’armure et le profil à éclairage fixe. Si l’ordre ou le nombre des sommets change, refais l’export et le calcul pour la géométrie courante.
