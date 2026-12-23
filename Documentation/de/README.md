<div align="center">

[English](../../README.md) · [Français](../fr/README.md) · [Español](../es/README.md) · [Português](../pt/README.md) · **Deutsch** · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [简体中文](../zh/README.md)

<p><img src="../Images/banniere-de.jpg" alt="Der Hafen der Gilden, ein mittelalterlicher Hafen zum Erkunden und der Anfang deines eigenen Spiels" width="100%"></p>

**[Loslegen](#loslegen)** · **[Deine Szene erstellen](#deine-szene-erstellen)** · **[Spielen](#spielen)** · **[Das Buch](#das-buch)** · **[Den Code verstehen](code.md)**

</div>

Der Hafen der Gilden ist ein kleines Unity-Spiel, das mit der KI Astra entstanden ist. Claude hat die Spieloberfläche ergänzt. Du kannst darin spazieren gehen und danach mit Claude oder Astra deine eigene spielbare Szene daraus machen. Du musst nicht programmieren können.

## Von der Vorlage zum Spiel

Das Projekt begann mit der Illustration links. Rechts siehst du denselben Blickwinkel im Spiel.

<table>
<tr>
<td width="50%"><img src="../Images/briefing.jpg" alt="Vorlage: die ursprüngliche Illustration, auf der Maëlle zum Schiff läuft"></td>
<td width="50%"><img src="../Images/meme-angle-de.jpg" alt="Das Spiel in Unity: Maëlle läuft über den Kai, aus demselben Blickwinkel und mit derselben Oberfläche"></td>
</tr>
</table>

Das rechte Bild ist ein Screenshot aus Unity. Wir haben nur das Schild hinzugefügt. Die Kamera wurde so platziert, dass sie dem Bildausschnitt der Illustration entspricht. Die Oberfläche folgt der Vorlage, an derselben Stelle und in derselben Größe. Bram und Lise haben dort ihr Porträt, stehen aber noch nicht auf dem Kai. Auch die Menschenmenge fehlt. In beiden Bildern sind die Texte auf Französisch.

## Loslegen

1. Lade das Projekt mit **Code → Download ZIP** herunter und entpacke es in einen eigenen Ordner.
2. Öffne diesen Ordner in Claude Code oder in Astra.
3. Schreibe „Hallo“.

<p><img src="../Images/allo-de.jpg" alt="Beispiel für ein erstes Gespräch. Du schreibst Hallo und dein Assistent schlägt einen Spaziergang, eine Szene aus deiner Idee oder das Haus des Fährmanns vor." width="100%"></p>

Du kannst in deiner Sprache schreiben. Dein Assistent prüft deinen Computer und hilft dir, Unity zu installieren, falls es fehlt. Seine Antwort kann etwas von diesem Beispiel abweichen.

> [!NOTE]
> Du brauchst einen Mac oder PC, etwa 20 GB freien Speicher für Unity und ein Unity-Konto. Die Lizenz Unity Personal ist für berechtigte Personen kostenlos.

## Deine Szene erstellen

Du beschreibst deine Idee einmal und kannst ein Bild anhängen. Dein Assistent hält dreimal an, um deine Zustimmung einzuholen. Am Ende übergibt er dir eine spielbare Kopie.

| 1. Der Plan | 2. Das Modell | 3. Der Feinschliff |
|:---|:---|:---|
| Du siehst den Ort und den Weg, bevor gebaut wird. | Du probierst die Szene in Unity aus. | Du vergleichst Licht und Materialien mit deiner Vorlage. |

Claude und Astra führen dasselbe Tagebuch. Du kannst also mit dem einen beginnen und mit dem anderen weitermachen. Für eine ausführlichere Anfrage fügst du den Text aus [start.txt](start.txt) ein.

## Im Hafen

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

## Spielen

1. Installiere **Unity 6000.7.1f1** und aktiviere deine Lizenz. Füge den Ordner **Jeu/Projet** in Unity Hub hinzu. Warte, bis der Import fertig ist.
2. Öffne **Assets/Depart/Quai.unity**. Klicke auf Play. Wähle unter dem Titel deine Sprache und drücke die Eingabetaste. Das Spiel startet auf Englisch und merkt sich deine Wahl.
3. Klicke in die Nähe des Schiffs, um zu laufen. Drücke an der Winde <kbd>E</kbd>, um das Segel zu setzen. Das Ziel springt dann von 2/3 auf 3/3.

Die untere Leiste reagiert auf Klicks und auf die Tasten <kbd>1</kbd> bis <kbd>8</kbd>.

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

Alles Weitere steuerst du mit Maus und Tastatur.

| Taste | Aktion |
|:---|:---|
| Klick, Pfeile, <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> oder <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | Bewegen. Mit <kbd>Umschalt</kbd> läuft sie. |
| Rechtsklick und Mausrad | Kamera drehen und Abstand ändern |
| <kbd>E</kbd> | Winde benutzen |
| <kbd>G</kbd> | Garderobe öffnen |
| <kbd>B</kbd> | Eine Kiste abstellen |
| <kbd>V</kbd> | Mit Maëlles Augen sehen |
| <kbd>L</kbd> und <kbd>P</kbd> | Zum Sonnenuntergang wechseln, Regen einschalten |
| <kbd>F2</kbd> und <kbd>F6</kbd> | Ansichten und Details des Hafens durchgehen |
| <kbd>M</kbd> | Ton ausschalten |
| <kbd>T</kbd> | Zum Titel zurückkehren und die Sprache ändern |
| <kbd>Échap</kbd> | Zurück zum Gehen |

**Assets/MonJeu/Atelier.unity** ist eine Variante zum Bearbeiten. Das Menü **Atelier → New quay variant** erstellt weitere.

## Das Buch

Ein Buch mit 39 Seiten erzählt, wie der Hafen entstanden ist, vom ersten Bild bis zum Spiel. Es ist auf Französisch. Lade es mit [der neuesten Version](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest) herunter.

## Inhalt des Ordners

| Ordner | Was du dort findest |
|:---|:---|
| [Jeu/Projet](../../Jeu/Projet) | Das Unity-Projekt mit zwei Szenen, den Skripten und den Ressourcen |
| [Atelier](../../Atelier) | Die Referenzbilder, die Illustrationen und ein Rezept für eine Laterne |
| [Documentation](..) | Der Leitfaden zum Code, die übersetzten Seiten und die Bilder dieser Seite |
| [Outils](../../Outils) | Die Prüfung des Computers, die Installation von Unity, die Kontrollen und das Tagebuch |
| [AGENTS.md](../../AGENTS.md) und [.agents](../../.agents) | Die Anweisungen und die Arbeitsweise des Assistenten |
| [CLAUDE.md](../../CLAUDE.md) und [.claude](../../.claude) | Claudes Zugang zu denselben Anweisungen |

> [!IMPORTANT]
> Dein Tagebuch und deine Versuche bleiben in Atelier/Essais, das Git ignoriert. Deine Szenen liegen in Jeu/Projet/Assets/MonJeu. Git verfolgt sie, und sie werden sichtbar, wenn du deine Kopie des Repositorys veröffentlichst.

## Bekannte Grenzen

Die Lebensbalken und Stufe 12 stammen aus der Illustration. Sie ändern sich während des Spiels nicht.

Das Projekt wurde auf einem Mac mit Unity 6000.7.1f1 kompiliert. Der Windows-Build dieser bearbeitbaren Version muss noch geprüft werden.

Die Übersetzungen stammen von einer KI. Maßgeblich ist die englische Fassung. Den Spieltext kannst du in [Langues.txt](../../Jeu/Projet/Assets/Resources/Langues.txt) korrigieren. Die Kommentare im Code und die Ordnernamen sind auf Französisch.

## Lizenz

Der Code steht unter der [MIT-Lizenz](../../LICENSE). Bilder, Modelle, Texturen und Klänge stehen unter der Lizenz [Creative Commons Attribution 4.0](../../LICENCE-ART.md). Du kannst sie für dein eigenes Spiel verwenden, auch für ein kommerzielles.
