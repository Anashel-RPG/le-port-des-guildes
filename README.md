<div align="center">

**English** · [Français](Documentation/fr/README.md) · [Español](Documentation/es/README.md) · [Português](Documentation/pt/README.md) · [Deutsch](Documentation/de/README.md) · [한국어](Documentation/ko/README.md) · [日本語](Documentation/ja/README.md) · [简体中文](Documentation/zh/README.md)

</div>

# The Harbor of the Guilds

We turned a painting into a harbor you can explore. You can use the same Unity project to turn **your own picture or idea into a playable scene**. Describe what you want in your own words. A coding assistant builds it with you.

**[Play on Mac](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Mac.zip)** · **[Play on Windows](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Windows.zip)** · **[Make a scene](#make-your-own-scene)**

<table>
<tr>
<td width="50%"><img src="Documentation/Images/briefing.jpg" alt="The original painting of Maëlle running toward the ship"></td>
<td width="50%"><img src="Documentation/Images/meme-angle-en.jpg" alt="The same view in Unity with the working map and action bar"></td>
</tr>
</table>

*The original painting and the same view in Unity.* The [v1.1 demo](https://github.com/Anashel-RPG/le-port-des-guildes/releases/tag/v1.1) includes the curved roofs, new lanterns and cliffside castle shown here.

## Play the demo

Unzip the game and open **The Harbor of the Guilds**. Choose your language and press **Enter**. You can play without installing Unity or using an AI assistant.

Click near the ship to run. At the winch, press <kbd>E</kbd> to unfurl the sail. The objective then goes from 2/3 to 3/3.

<details>
<summary>Controls, first launch and demo limits</summary>

The game opens in full screen. Press **Cmd + Q** on Mac or **Alt + F4** on Windows to quit. Your computer may show a publisher warning on first launch. We tested the Mac version. The Windows build still needs a test on a Windows PC.

The portraits of Bram and Lise, the health bars and level 12 come from the painting. The stats stay fixed. Maëlle explores the quay on her own.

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

**Mouse and keyboard**

| Key | Action |
|:---|:---|
| Click, arrows, <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> or <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | Move. <kbd>Shift</kbd> makes her run. |
| Right click and wheel | Turn the camera and change the distance |
| <kbd>E</kbd> | Use the winch |
| <kbd>G</kbd> | Open the wardrobe |
| <kbd>B</kbd> | Enter build mode, then click to place a crate |
| <kbd>V</kbd> | See through Maëlle’s eyes |
| <kbd>L</kbd> and <kbd>P</kbd> | Switch to sunset, make it rain |
| <kbd>F2</kbd> and <kbd>F6</kbd> | Browse the views of the harbor and its details |
| <kbd>M</kbd> | Toggle sound |
| <kbd>T</kbd> | Return to the title while exploring. Switch outfits in the wardrobe. |
| <kbd>Esc</kbd> | Return to walking |

</details>

## Make your own scene

The door beside the tomatoes is closed in the demo. What would you put behind it?

<img src="Documentation/Images/porte.jpg" width="480" alt="A wooden door between a fruit stall and a pottery stall">

1. [Download the editable Unity project](https://github.com/Anashel-RPG/le-port-des-guildes/archive/refs/heads/main.zip) and unzip it. This ZIP includes the source files and instructions for your assistant.
2. Open the **le-port-des-guildes-main** folder in **Codex** or **Claude Code**. Type **Hello** in your language. Your assistant checks your computer and helps you set up Unity. You won’t need to write code.
3. Attach a picture, describe your idea or try the example below.

> Build the ferryman’s house behind the door beside the tomatoes. Let me walk inside, light a lantern and come back out. I want to see the light in the window from the quay.

You approve the **plan**, try a **playable mock-up** and compare the **finished scene** with your reference. After your final approval, your assistant checks the original harbor and gives you a playable copy. [See the full starter prompt](START.txt).

<details>
<summary>What you need to build a scene</summary>

Use a Mac or Windows PC. A fresh Unity installation needs about 20 GB of free space. Your assistant runs Unity in the background. You sign in to Unity and accept the terms yourself. Some modeling work also needs Blender.

Your assistant works in a separate scene. The local journal in `Atelier/Essais` stays out of Git. Scenes in `Jeu/Projet/Assets/MonJeu` are tracked, so check them before you share your copy.

</details>

## How we built the harbor

We built the harbor with Astra in Codex. Claude added the game interface. The illustrated book follows the project from the first painting to the playable quay, including the experiments, mistakes and costs.

**[Read the book in English](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/The-Harbor-of-the-Guilds.pdf)** · **[Lire le livre en français](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Le-port-des-guildes.pdf)** · PDF, 39 pages each

<details>
<summary>More views of the harbor</summary>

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

</details>

## Explore the project

[Code guide](Documentation/en/code.md) · [Unity project](Jeu/Projet) · [Reference art](Atelier) · [Build tools](Outils) · [Assistant instructions](AGENTS.md)

The game starts in English and supports eight languages. The folder names and code comments are in French. You can edit the translations in [Langues.txt](Jeu/Projet/Assets/Resources/Langues.txt).

The [code uses the MIT license](LICENSE). The [art, models, textures and sounds use CC BY 4.0](LICENCE-ART.md).
