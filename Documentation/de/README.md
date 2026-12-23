<div align="center">

[English](../../README.md) · [Français](../fr/README.md) · [Español](../es/README.md) · [Português](../pt/README.md) · **Deutsch** · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [简体中文](../zh/README.md)

</div>

# Der Hafen der Gilden

Aus einem Bild haben wir einen Hafen gebaut, den du erkunden kannst. Mit demselben Unity-Projekt kannst du **aus deinem eigenen Bild oder deiner Idee eine spielbare Szene machen**. Beschreibe in deinen Worten, was passieren soll. Ein Programmierassistent setzt die Idee mit dir um.

**[Auf dem Mac spielen](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Mac.zip)** · **[Unter Windows spielen](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Windows.zip)** · **[Szene erstellen](#deine-szene-erstellen)**

<table>
<tr>
<td width="50%"><img src="../Images/briefing.jpg" alt="Vorlage: die ursprüngliche Illustration, auf der Maëlle zum Schiff läuft"></td>
<td width="50%"><img src="../Images/meme-angle-de.jpg" alt="Das Spiel in Unity: Maëlle läuft über den Kai, aus demselben Blickwinkel und mit derselben Oberfläche"></td>
</tr>
</table>

*Das Originalbild und derselbe Blickwinkel in Unity.* In der [Demo 1.1](https://github.com/Anashel-RPG/le-port-des-guildes/releases/tag/v1.1) siehst du die geschwungenen Dächer, die neuen Laternen und die Burg auf den Klippen wie auf dem Bild.

## Die Demo spielen

Entpacke das Spiel und öffne **The Harbor of the Guilds**. Wähle deine Sprache und drücke die **Eingabetaste**. Zum Spielen brauchst du weder Unity noch einen KI-Assistenten.

Klicke in die Nähe des Schiffs, um zu laufen. Drücke an der Winde <kbd>E</kbd>, um das Segel zu setzen. Das Ziel springt dann von 2/3 auf 3/3.

<details>
<summary>Steuerung, erster Start und Grenzen der Demo</summary>

Das Spiel startet im Vollbildmodus. Mit **Cmd + Q** auf dem Mac oder **Alt + F4** unter Windows beendest du es. Beim ersten Start kann ein Hinweis zum Herausgeber erscheinen. Wir haben die Mac-Version getestet. Der Test auf einem Windows-PC steht noch aus.

Die Porträts von Bram und Lise, die Lebensbalken und Stufe 12 stammen aus dem Bild. Die Werte bleiben gleich. Maëlle erkundet den Kai allein.

| Feld | Aktion |
|:---|:---|
| <kbd>1</kbd> Hammer | Bauen |
| <kbd>2</kbd> Stiefel | Garderobe öffnen |
| <kbd>3</kbd> Seil | Zur Winde gehen |
| <kbd>4</kbd> Bretter | Details des Hafens ansehen |
| <kbd>5</kbd> Segel | Zur Winde gehen und das Segel setzen oder einholen |
| <kbd>6</kbd> Pfeife | Ton aus- oder einschalten |
| <kbd>7</kbd> Apfel | Markt ansehen |
| <kbd>8</kbd> Pferd | Bucht ansehen |

**Maus und Tastatur**

| Taste | Aktion |
|:---|:---|
| Klick, Pfeile, <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> oder <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | Bewegen. Mit <kbd>Umschalt</kbd> läuft sie. |
| Rechtsklick und Mausrad | Kamera drehen und Abstand ändern |
| <kbd>E</kbd> | Winde benutzen |
| <kbd>G</kbd> | Garderobe öffnen |
| <kbd>B</kbd> | Baumodus öffnen und mit einem Klick eine Kiste platzieren |
| <kbd>V</kbd> | Mit Maëlles Augen sehen |
| <kbd>L</kbd> und <kbd>P</kbd> | Zum Sonnenuntergang wechseln, Regen einschalten |
| <kbd>F2</kbd> und <kbd>F6</kbd> | Ansichten und Details des Hafens durchgehen |
| <kbd>M</kbd> | Ton ein- oder ausschalten |
| <kbd>T</kbd> | Beim Erkunden zum Titel zurückkehren. In der Garderobe das Outfit wechseln. |
| <kbd>Esc</kbd> | Zurück zum Gehen |

</details>

## Deine Szene erstellen

Die Tür neben den Tomaten bleibt in der Demo geschlossen. Was soll dahinter liegen?

<img src="../Images/porte.jpg" width="480" alt="Eine Holztür zwischen einem Obststand und einem Töpferstand">

1. [Lade das bearbeitbare Unity-Projekt herunter](https://github.com/Anashel-RPG/le-port-des-guildes/archive/refs/heads/main.zip) und entpacke es. Es enthält die Quelldateien und die Anweisungen für deinen Assistenten.
2. Öffne den Ordner **le-port-des-guildes-main** in **Codex** oder **Claude Code**. Schreibe **Hallo** in deiner Sprache. Dein Assistent prüft den Rechner und hilft dir, Unity einzurichten. Programmierkenntnisse brauchst du dafür keine.
3. Füge ein Bild hinzu, beschreibe deine Idee oder probiere diese Anfrage aus.

> Baue hinter der Tür neben den Tomaten das Haus des Fährmanns. Ich möchte hineingehen, eine Laterne anzünden und wieder hinausgehen. Vom Kai aus möchte ich das Licht im Fenster sehen.

Du bestätigst den **Plan**, probierst den **spielbaren Entwurf** aus und vergleichst die **fertige Szene** mit deiner Vorlage. Nach deiner letzten Freigabe prüft der Assistent den ursprünglichen Hafen und gibt dir eine spielbare Kopie. [Vollständige Anfrage ansehen](start.txt).

<details>
<summary>Was du zum Bauen brauchst</summary>

Du brauchst einen Mac oder Windows-PC. Plane für eine neue Unity-Installation etwa 20 GB freien Platz ein. Dein Assistent nutzt Unity im Hintergrund. Du meldest dich selbst bei Unity an und akzeptierst die Bedingungen. Für manche Modellierarbeiten ist auch Blender nötig.

Dein Assistent arbeitet in einer eigenen Szene. Git ignoriert das lokale Protokoll in `Atelier/Essais`. Die Szenen in `Jeu/Projet/Assets/MonJeu` erfasst Git. Prüfe sie, bevor du deine Kopie veröffentlichst.

</details>

## Wie wir den Hafen gebaut haben

Wir haben den Hafen mit Astra in Codex gebaut. Claude hat die Spieloberfläche gestaltet. Das illustrierte Buch zeigt den Weg vom ersten Bild zum spielbaren Kai und beschreibt die Versuche, Fehler und Kosten.

**[Buch auf Englisch](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/The-Harbor-of-the-Guilds.pdf)** · **[Buch auf Französisch](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Le-port-des-guildes.pdf)** · PDF mit je 39 Seiten

<details>
<summary>Weitere Ansichten des Hafens</summary>

<table>
<tr>
<td width="50%"><img src="../Images/port.jpg" alt="Kai, Markt, Zitadelle und Schiff vom Meer aus gesehen"><br>Der Kai führt am Markt entlang bis zum Schiff und seinem Kran.</td>
<td width="50%"><img src="../Images/maelle.jpg" alt="Porträt von Maëlle in Rüstung vor dem Markt"><br>Maëlle wechselt Kleidung, Frisur und Schmuck.</td>
</tr>
<tr>
<td><img src="../Images/couchant.jpg" alt="Maëlle läuft bei Sonnenuntergang zum Schiff"><br>Mit einer Taste wechselst du vom Tag zum Sonnenuntergang.</td>
<td><img src="../Images/porte.jpg" alt="Eine Holztür zwischen einem Obststand und einem Töpferstand"><br>Das Haus des Fährmanns hinter dieser Tür muss noch gebaut werden.</td>
</tr>
</table>

</details>

## Das Projekt erkunden

[Codeleitfaden](code.md) · [Unity-Projekt](../../Jeu/Projet) · [Bildvorlagen](../../Atelier) · [Build-Werkzeuge](../../Outils) · [Anweisungen für den Assistenten](../../AGENTS.md)

Das Spiel startet auf Englisch und bietet acht Sprachen. Die Ordnernamen und die Kommentare im Code sind auf Französisch. Übersetzungen kannst du in [Langues.txt](../../Jeu/Projet/Assets/Resources/Langues.txt) korrigieren.

Der [Code steht unter der MIT-Lizenz](../../LICENSE). Für [Bilder, Modelle, Texturen und Klänge gilt CC BY 4.0](../../LICENCE-ART.md).
