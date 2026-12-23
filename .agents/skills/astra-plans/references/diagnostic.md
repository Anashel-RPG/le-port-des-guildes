# Diagnostic avant une dépense d’image

| Défaut visible | Test qui départage | Correction probable | Motif d’arrêt |
|---|---|---|---|
| Pot flottant, seuil sans profondeur | Profil du contact et lumière neutre | Ajuster l’appui, puis l’occlusion de proximité | Le pied du pot touche le bois sous deux angles sans auréole |
| Fenêtre sombre et mur plat | Passer en lumière neutre, lire les normales et la découpe | Corriger encastrement et biseau, puis variation de matière | Cadre et vitrage se lisent à distance de jeu |
| Gemme trop vive | Comparer broche, épaules et rune à exposition fixe | Inspecter la palette commune et le paramètre du matériau | Seules les pièces prévues changent |
| Mâchoire trop longue ou chignon détaché | Comparer le profil et la nuque en silhouette, perspective identique | Reprendre les volumes, puis les mèches | L’expression et le contour tiennent en rotation |
| Cape raide ou pied qui glisse | Vue de côté synchronisée sur deux appuis et un virage | Revoir phase, vitesse, points d’attache et retard de la cape | La semelle tient durant l’appui et la cape dégage les jambes |
| Texture instable ou bijou illisible | Même scène à distance réelle, sans flou, caméra mobile | Revoir fréquence du motif, filtrage, intensité et mise au point | Lecture stable à la taille de jeu |

Le port est en partie généré à l’exécution. Chercher le générateur responsable. Pour un problème de gemme, suivre le champ du profil dans PortTest, puis Parure.Gemmes et Joaillerie. Le plastron, les épaules et les runes partagent une teinte. Un changement censé être local exige un contrôle de ces trois zones.

Les ombres des personnages dépendent de la géométrie. En cas de géométrie modifiée, contrôler ordre des pièces, triangles, normales, unités et correspondance du calcul. Ne pas relancer Blender pour un simple changement de couleur. Comparer les images couleur et les ombres sous une lumière fixe.
