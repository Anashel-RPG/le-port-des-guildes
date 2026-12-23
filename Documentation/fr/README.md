<div align="center">

[English](../../README.md) · **Français** · [Español](../es/README.md) · [Português](../pt/README.md) · [Deutsch](../de/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [简体中文](../zh/README.md)

<p><img src="../Images/banniere-fr.jpg" alt="Le port des guildes, un port médiéval à explorer et le début de ton propre jeu" width="100%"></p>

**[Commencer](#commencer)** · **[Créer ta scène](#créer-ta-scène)** · **[Jouer](#jouer)** · **[Le livre](#le-livre)** · **[Comprendre le code](code.md)**

</div>

Le port des guildes est un petit jeu Unity fabriqué avec l’IA Astra. Claude a ajouté l’interface de jeu. Tu peux t’y promener, puis t’en servir pour créer ta propre scène jouable avec Claude ou Astra. Tu n’as pas besoin de savoir programmer.

## Du briefing au jeu

Le projet est parti de l’illustration de gauche. À droite, tu vois le même angle dans le jeu.

<table>
<tr>
<td width="50%"><img src="../Images/briefing.jpg" alt="Briefing : l’illustration de départ, avec Maëlle qui court vers le navire"></td>
<td width="50%"><img src="../Images/meme-angle-fr.jpg" alt="Le jeu dans Unity : Maëlle court sur le quai, sous le même angle et avec la même interface"></td>
</tr>
</table>

L’image de droite est une capture de Unity. Nous y avons seulement ajouté l’étiquette. La caméra a été placée pour reprendre le cadrage de l’illustration. L’interface reprend celle du briefing, à la même place et à la même taille. Bram et Lise y ont leur portrait, mais ils ne sont pas encore sur le quai. La foule n’y est pas non plus.

## Commencer

1. Télécharge le projet avec **Code → Download ZIP** et décompresse-le dans un dossier à toi.
2. Ouvre ce dossier dans Claude Code ou dans Astra.
3. Écris « Allô ».

<p><img src="../Images/allo-fr.jpg" alt="Exemple de premier échange. Tu écris Allô et ton assistant te propose une promenade, une scène à partir de ton idée ou la maison du passeur." width="100%"></p>

Tu peux écrire dans ta langue. Ton assistant vérifie ton ordinateur et t’aide à installer Unity s’il manque. Sa réponse peut varier un peu de cet exemple.

> [!NOTE]
> Il te faut un Mac ou un PC, environ 20 Go libres pour installer Unity, et un compte Unity. La licence Unity Personal est gratuite pour les personnes admissibles.

## Créer ta scène

Tu décris ton idée une fois et tu peux joindre une image. Ton assistant s’arrête trois fois pour avoir ton accord. À la fin, il te remet une copie jouable.

| 1. Le plan | 2. La maquette | 3. La finition |
|:---|:---|:---|
| Tu vois le lieu et le trajet avant la construction. | Tu essaies la scène dans Unity. | Tu compares la lumière et les matières à ta référence. |

Claude et Astra tiennent le même journal. Tu peux donc commencer avec l’un et continuer avec l’autre. Pour une demande plus détaillée, colle le texte de [start.txt](start.txt).

## Dans le port

<table>
<tr>
<td width="50%"><img src="../Images/port.jpg" alt="Le quai, le marché, la citadelle et le navire vus de la mer"><br>Le quai longe le marché jusqu’au navire et à sa grue.</td>
<td width="50%"><img src="../Images/maelle.jpg" alt="Portrait de Maëlle en armure devant le marché"><br>Maëlle change de tenue, de coiffure et de bijoux.</td>
</tr>
<tr>
<td><img src="../Images/couchant.jpg" alt="Maëlle court vers le navire au coucher du soleil"><br>Tu passes du jour au couchant avec une touche.</td>
<td><img src="../Images/porte.jpg" alt="Une porte de bois entre deux étals de fruits et de poteries"><br>La maison du passeur reste à construire derrière cette porte.</td>
</tr>
</table>

## Jouer

1. Installe **Unity 6000.7.1f1** et active ta licence. Ajoute le dossier **Jeu/Projet** dans Unity Hub. Attends la fin de l’import.
2. Ouvre **Assets/Depart/Quai.unity**. Clique sur Play. Choisis ta langue sous le titre, puis appuie sur Entrée. Le jeu commence en anglais et retient ton choix.
3. Clique près du navire pour courir. Au treuil, appuie sur <kbd>E</kbd> pour déployer la voile. L’objectif passe alors de 2/3 à 3/3.

La barre du bas répond au clic et aux touches <kbd>1</kbd> à <kbd>8</kbd>.

| Case | Action |
|:---|:---|
| <kbd>1</kbd> Marteau | Construire |
| <kbd>2</kbd> Botte | Ouvrir la garde-robe |
| <kbd>3</kbd> Corde | Aller au treuil |
| <kbd>4</kbd> Planches | Visiter les détails du port |
| <kbd>5</kbd> Voile | Aller au treuil et hisser la voile, ou l’affaler |
| <kbd>6</kbd> Sifflet | Couper ou remettre le son |
| <kbd>7</kbd> Pomme | Voir le marché |
| <kbd>8</kbd> Cheval | Voir la rade |

Les autres commandes passent par la souris et le clavier.

| Touche | Action |
|:---|:---|
| Clic, flèches, <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> ou <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | Se déplacer. <kbd>Maj</kbd> fait courir. |
| Clic droit et molette | Tourner la caméra et changer la distance |
| <kbd>E</kbd> | Utiliser le treuil |
| <kbd>G</kbd> | Ouvrir la garde-robe |
| <kbd>B</kbd> | Poser une caisse |
| <kbd>V</kbd> | Voir par les yeux de Maëlle |
| <kbd>L</kbd> et <kbd>P</kbd> | Passer au couchant, faire pleuvoir |
| <kbd>F2</kbd> et <kbd>F6</kbd> | Parcourir les vues du port et ses détails |
| <kbd>M</kbd> | Couper le son |
| <kbd>T</kbd> | Revenir au titre et changer de langue |
| <kbd>Échap</kbd> | Revenir à la marche |

**Assets/MonJeu/Atelier.unity** est une variante à modifier. Le menu **Atelier → New quay variant** en crée d’autres.

## Le livre

Un livre de 39 pages raconte la fabrication du port, de la première image au jeu. Il est en français. Télécharge-le avec [la dernière version](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest).

## Contenu du dossier

| Dossier | Ce que tu y trouveras |
|:---|:---|
| [Jeu/Projet](../../Jeu/Projet) | Le projet Unity, avec deux scènes, les scripts et les ressources |
| [Atelier](../../Atelier) | Les images de référence, les illustrations et une recette de lanterne |
| [Documentation](..) | Le guide du code et les images de cette page |
| [Outils](../../Outils) | La vérification du poste, l’installation de Unity, les contrôles et le journal |
| [AGENTS.md](../../AGENTS.md) et [.agents](../../.agents) | Les consignes et la méthode de travail de l’assistant |
| [CLAUDE.md](../../CLAUDE.md) et [.claude](../../.claude) | L’accès de Claude aux mêmes consignes |

> [!IMPORTANT]
> Ton journal et tes épreuves restent dans Atelier/Essais, que Git ignore. Tes scènes sont dans Jeu/Projet/Assets/MonJeu. Git les suit, et elles seront visibles si tu publies ta copie du dépôt.

## Limites connues

Les barres de vie et le niveau 12 viennent de l’illustration. Ils ne changent pas pendant la partie.

Le projet a compilé sur Mac avec Unity 6000.7.1f1. La compilation Windows de cette version modifiable reste à vérifier.

Les traductions ont été faites par une IA. La version anglaise fait foi. Le texte du jeu se corrige dans [Langues.txt](../../Jeu/Projet/Assets/Resources/Langues.txt). Les commentaires du code et les noms des dossiers sont en français.

## Licence

Le code suit la [licence MIT](../../LICENSE). Les images, les modèles, les textures et les sons suivent la licence [Creative Commons Attribution 4.0](../../LICENCE-ART.md). Tu peux t’en servir pour créer ton propre jeu, même commercial.
