# Le port des guildes

![Maëlle sur le quai du port](Atelier/Images/fin.jpg)

Un petit port médiéval à explorer, et un point de départ pour créer ta propre scène jouable avec Claude ou Astra. Tu n’as pas besoin de savoir programmer.

## Commencer

1. Télécharge le projet et décompresse-le dans un dossier à toi.
2. Ouvre ce dossier dans Claude Code ou dans Astra.
3. Écris « Allô ».

Ton assistant vérifie ton ordinateur et t’aide à installer Unity s’il manque. Il te propose ensuite de te promener dans le port, d’ouvrir la maison du passeur ou de partir de ton image.

Il te faut un Mac ou un PC, environ 20 Go libres pour installer Unity, et un compte Unity. La licence Unity Personal est gratuite pour les personnes admissibles.

## Créer ta scène

Tu décris ton idée une fois et tu peux joindre une image. Ton assistant s’arrête trois fois pour avoir ton accord :

1. **Le plan.** Tu vois le lieu et le trajet avant la construction.
2. **La maquette.** Tu essaies la scène dans Unity.
3. **La finition.** Tu compares la lumière et les matières à ta référence.

Il te remet ensuite une copie jouable. Claude et Astra tiennent le même journal. Tu peux donc commencer avec l’un et continuer avec l’autre.

Pour une demande plus détaillée, colle le texte de [COMMENCER.txt](COMMENCER.txt).

## Le livre

Un livre de 39 pages raconte la fabrication du port, de la première image au jeu. Télécharge-le avec [la dernière version](../../releases/latest).

## Jouer sans assistant

1. Installe **Unity 6000.7.1f1** et active ta licence. Ajoute le dossier **Jeu/Projet** dans Unity Hub. Attends la fin de l’import.
2. Ouvre **Assets/Depart/Quai.unity**. Clique sur Play puis appuie sur Entrée au titre.
3. Clique près du navire pour courir. Au treuil, appuie sur E pour déployer la voile. V change la vue. B permet de poser une caisse. G ouvre la garde-robe.

**Assets/MonJeu/Atelier.unity** est une variante à modifier. Le menu Atelier → Nouvelle variante du quai en crée d’autres.

## Contenu du dossier

| Dossier | Ce que tu y trouveras |
|---|---|
| Jeu/Projet | Le projet Unity, avec deux scènes, les scripts et les ressources |
| Atelier | Les images de référence, les illustrations et une recette de lanterne |
| Outils | La vérification du poste, l’installation de Unity, les contrôles et le journal |
| AGENTS.md et .agents | Les consignes et la méthode de travail de l’assistant |
| CLAUDE.md et .claude | L’accès de Claude aux mêmes consignes |

Ton journal et tes épreuves restent dans Atelier/Essais, que Git ignore. Tes scènes sont dans Jeu/Projet/Assets/MonJeu. Git les suit, et elles seront visibles si tu publies ta copie du dépôt.

## Vérifier le projet

Ferme le projet dans Unity. Sous Windows, remplace python3 par py -3.

~~~sh
python3 Outils/preparer.py
python3 Outils/atelier.py sources
python3 Outils/atelier.py verifier
python3 Outils/atelier.py broche
~~~

La première commande lit l’état de l’ordinateur. Les suivantes contrôlent les fichiers, les deux scènes et le rendu de la gemme. La [fiche Blender](Outils/BLENDER.md) explique comment recalculer les ombres après une modification des volumes.

## Fabriquer une application

Dans Unity, ouvre File → Build Profiles. Choisis ta plateforme, place ta scène en tête de la liste, puis clique sur Build et sélectionne un dossier vide. Tu peux aussi demander à ton assistant de s’en charger.

## Limites connues

Le projet a compilé sur Mac avec Unity 6000.7.1f1. La compilation Windows de cette version modifiable reste à vérifier.

## Licence

Le code suit la [licence MIT](LICENSE). Les images, les modèles, les textures et les sons suivent la licence [Creative Commons Attribution 4.0](LICENCE-ART.md). Tu peux t’en servir pour créer ton propre jeu, même commercial.
