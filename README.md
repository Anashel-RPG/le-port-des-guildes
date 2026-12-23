<div align="center">

**English** · [Français](Documentation/fr/README.md) · [Español](Documentation/es/README.md) · [Português](Documentation/pt/README.md) · [Deutsch](Documentation/de/README.md) · [한국어](Documentation/ko/README.md) · [日本語](Documentation/ja/README.md) · [简体中文](Documentation/zh/README.md)

<p><img src="Documentation/Images/banniere-en.jpg" alt="The Harbor of the Guilds, a medieval harbor to explore and the start of your own game" width="100%"></p>

**[Get started](#get-started)** · **[Create your scene](#create-your-scene)** · **[Play](#play)** · **[The book](#the-book)** · **[Understanding the code](Documentation/en/code.md)**

</div>

The Harbor of the Guilds is a small Unity game made with the AI Astra. Claude added the game interface. You can walk around in it, then use it to create your own playable scene with Claude or Astra. You don’t need to know how to code.

## From briefing to game

The project started from the illustration on the left. On the right, you see the same angle in the game.

<table>
<tr>
<td width="50%"><img src="Documentation/Images/briefing.jpg" alt="Briefing: the original illustration, with Maëlle running toward the ship"></td>
<td width="50%"><img src="Documentation/Images/meme-angle-en.jpg" alt="The game in Unity: Maëlle runs along the quay, from the same angle and with the same interface"></td>
</tr>
</table>

The image on the right is a Unity screenshot. We only added the label. The camera was placed to match the framing of the illustration. The interface follows the one in the briefing, in the same place and at the same size. Bram and Lise have their portraits there, but they are not on the quay yet. The crowd is missing too. Both images show the text in French.

## Get started

1. Download the project with **Code → Download ZIP** and unzip it into a folder of your own.
2. Open that folder in Claude Code or in Astra.
3. Type “Hello”.

<p><img src="Documentation/Images/allo-en.jpg" alt="Example of a first exchange. You type Hello and your assistant offers a walk, a scene made from your idea, or the ferryman’s house." width="100%"></p>

You can write in your own language. Your assistant checks your computer and helps you install Unity if it is missing. Its answer may differ a little from this example.

> [!NOTE]
> You need a Mac or a PC, about 20 GB of free space to install Unity, and a Unity account. The Unity Personal license is free for people who qualify.

## Create your scene

You describe your idea once, and you can attach an image. Your assistant stops three times to get your approval. At the end, it gives you a playable copy.

| 1. The plan | 2. The mock-up | 3. The finish |
|:---|:---|:---|
| You see the place and the path before anything is built. | You try the scene in Unity. | You compare the light and the materials with your reference. |

Claude and Astra keep the same journal, so you can start with one and continue with the other. For a more detailed request, paste the text from [START.txt](START.txt).

## In the harbor

<table>
<tr>
<td width="50%"><img src="Documentation/Images/port.jpg" alt="The quay, the market, the citadel and the ship seen from the sea"><br>The quay runs along the market to the ship and its crane.</td>
<td width="50%"><img src="Documentation/Images/maelle.jpg" alt="Portrait of Maëlle in armor in front of the market"><br>Maëlle can change her outfit, her hairstyle and her jewelry.</td>
</tr>
<tr>
<td><img src="Documentation/Images/couchant.jpg" alt="Maëlle runs toward the ship at sunset"><br>One key takes you from daylight to sunset.</td>
<td><img src="Documentation/Images/porte.jpg" alt="A wooden door between a fruit stall and a pottery stall"><br>The ferryman’s house is still to be built behind this door.</td>
</tr>
</table>

## Play

1. Install **Unity 6000.7.1f1** and activate your license. Add the **Jeu/Projet** folder in Unity Hub. Wait for the import to finish.
2. Open **Assets/Depart/Quai.unity**. Click Play. Choose your language under the title, then press Enter. The game starts in English and remembers your choice.
3. Click near the ship to run. At the winch, press <kbd>E</kbd> to unfurl the sail. The objective then goes from 2/3 to 3/3.

The bottom bar responds to clicks and to keys <kbd>1</kbd> to <kbd>8</kbd>.

| Slot | Action |
|:---|:---|
| <kbd>1</kbd> Hammer | Build |
| <kbd>2</kbd> Boot | Open the wardrobe |
| <kbd>3</kbd> Rope | Go to the winch |
| <kbd>4</kbd> Planks | Tour the harbor details |
| <kbd>5</kbd> Sail | Go to the winch and raise the sail, or lower it |
| <kbd>6</kbd> Whistle | Turn the sound off or on |
| <kbd>7</kbd> Apple | See the market |
| <kbd>8</kbd> Horse | See the bay |

The other controls use the mouse and the keyboard.

| Key | Action |
|:---|:---|
| Click, arrows, <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> or <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | Move. <kbd>Shift</kbd> makes her run. |
| Right click and wheel | Turn the camera and change the distance |
| <kbd>E</kbd> | Use the winch |
| <kbd>G</kbd> | Open the wardrobe |
| <kbd>B</kbd> | Place a crate |
| <kbd>V</kbd> | See through Maëlle’s eyes |
| <kbd>L</kbd> and <kbd>P</kbd> | Switch to sunset, make it rain |
| <kbd>F2</kbd> and <kbd>F6</kbd> | Browse the views of the harbor and its details |
| <kbd>M</kbd> | Turn the sound off |
| <kbd>T</kbd> | Return to the title and change the language |
| <kbd>Échap</kbd> | Go back to walking |

**Assets/MonJeu/Atelier.unity** is a variant for you to edit. The menu **Atelier → New quay variant** creates more.

## The book

A 39-page book tells how the harbor was made, from the first image to the game. It is in French. Download it with [the latest release](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest).

## What’s in the folder

| Folder | What you’ll find there |
|:---|:---|
| [Jeu/Projet](Jeu/Projet) | The Unity project, with two scenes, the scripts and the resources |
| [Atelier](Atelier) | The reference images, the illustrations and a lantern recipe |
| [Documentation](Documentation) | The code guide, the translated pages and the images on this page |
| [Outils](Outils) | The computer check, the Unity installation, the project checks and the journal |
| [AGENTS.md](AGENTS.md) and [.agents](.agents) | The assistant’s instructions and working method |
| [CLAUDE.md](CLAUDE.md) and [.claude](.claude) | Claude’s access to the same instructions |

> [!IMPORTANT]
> Your journal and your trials stay in Atelier/Essais, which Git ignores. Your scenes are in Jeu/Projet/Assets/MonJeu. Git tracks them, and they will be visible if you publish your copy of the repository.

## Known limits

The health bars and level 12 come from the illustration. They don’t change during the game.

The project was built on a Mac with Unity 6000.7.1f1. The Windows build of this editable version still has to be checked.

The translations were made by an AI. The English version is the reference. You can correct the game text in [Langues.txt](Jeu/Projet/Assets/Resources/Langues.txt). The code comments and the folder names are in French.

## License

The code is under the [MIT license](LICENSE). The images, models, textures and sounds are under the [Creative Commons Attribution 4.0](LICENCE-ART.md) license. You can use them to make your own game, even a commercial one.
