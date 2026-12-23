# Den Code verstehen

<p><img src="../Images/port.jpg" alt="Der Hafen der Gilden vom Meer aus gesehen" width="100%"></p>

Dieser Leitfaden ist für alle, die den Hafen selbst verändern möchten. Mit einem Assistenten kannst du ihn überspringen und einfach die gewünschte Änderung beschreiben.

[Zurück zur Startseite](README.md)

## Eine Szene, die beim Start gebaut wird

Die Unity-Szene enthält nur wenige Objekte. Beim Start bauen die C#-Skripte die meisten Formen des Hafens. Um eine Fassade oder das Schiff zu ändern, bearbeitest du deshalb ein Skript. Texturen und Shader liegen in **Assets/Resources**.

Die Skripte liegen in **Jeu/Projet/Assets**. Ihre Maße sind in Metern, außer beim Gesicht und bei einigen Rüstungsteilen, die in Millimetern angegeben sind.

## Wo du etwas änderst

| Du möchtest ändern | Öffne |
|:---|:---|
| Tasten, Kameras und Aktionen der Spielfigur | PortTest.cs |
| Titelbildschirm und Ankunft im Hafen | Ouverture.cs, Enseigne.cs |
| Bewegung per Klick und Umwege | Trajet.cs |
| Der ganze Hafen, das Meer, das Licht und der Regen | Rade.cs |
| Der Markt und die Tür mit den Tomaten | Marche.cs |
| Marktdächer und Laternen | [ToitsEtLanternes.cs](../../Jeu/Projet/Assets/ToitsEtLanternes.cs), [Editor/FanalPrimeurs.cs](../../Jeu/Projet/Assets/Editor/FanalPrimeurs.cs) |
| Die Fassaden am Kai und die Straße gegenüber | Logis.cs, ContreQuai.cs |
| Die Zitadelle und ihre Klippe | Citadelle.cs, Corniche.cs |
| Maëlles Körper, Gang und Gesicht | Maelle.cs, Visage.cs |
| Die Frisuren | Coiffure.cs, Coiffe.cs |
| Rüstung und Umhang | Harnais.cs, PlastronGarde.cs, CapeGarde.cs |
| Die Spieloberfläche mit Karte, Ziel und unterer Leiste | Tableau.cs |
| Die Aktionen der Leiste und der Weg zur Winde | Conduite.cs |
| Die Garderobe und die anderen Fenster | Panneau.cs |
| Die Klänge | Sons.cs |
| Die Spieltexte und ihre Übersetzungen | Langue.cs, Resources/Langues.txt |

## Arbeiten, ohne das Original zu beschädigen

**Assets/Depart/Quai.unity** ist die Referenzszene. Lass sie unverändert, damit du vergleichen kannst. Erstelle deine eigene mit dem Menü **Atelier → New quay variant**. Sie wird in **Assets/MonJeu** gespeichert.

Beide Szenen verwenden dieselben Skripte. Wenn du ein gemeinsames Skript geändert hast, probiere auch die Referenzszene aus. Lass jede .meta-Datei neben ihrer Datei, weil Unity damit die Ressourcen findet.

Das Rezept [FeuDuQuai.cs](../../Atelier/Recettes/FeuDuQuai.cs) zeigt eine kleine vollständige Regel mit einer Laterne, die vom Segel abhängt.

## Eine Sprache hinzufügen oder korrigieren

Die Datei **Resources/Langues.txt** hat eine Spalte pro Sprache. Die Spalte fr dient als Schlüssel. Eine neue Sprache braucht eine weitere Spalte in dieser Datei und einen Eintrag in Langue.cs. Titel und Ziel sind Bilder und liegen in **Resources/Langues**.

## Das Projekt prüfen

Schließe das Projekt in Unity und führe diese Befehle im Stammordner aus. Unter Windows ersetzt du python3 durch py -3.

| Befehl | Was er prüft |
|:---|:---|
| `python3 Outils/preparer.py` | Den Zustand des Computers, ohne etwas zu ändern |
| `python3 Outils/atelier.py sources` | Ob die Projektdateien vorhanden sind |
| `python3 Outils/atelier.py verifier` | Beide Szenen in Unity |
| `python3 Outils/atelier.py broche` | Die Darstellung des Edelsteins |

Das [Blender-Blatt](../../Outils/BLENDER.md) erklärt, wie du die Schatten nach einer Änderung der Formen neu berechnest.

## Eine Anwendung erstellen

Führe `python3 Outils/atelier.py construire --scene Assets/MonJeu/Atelier.unity --lancer` aus. Unity arbeitet im Hintergrund, danach öffnet sich das Spiel. Mit `--pour windows` oder `--pour mac` wählst du die Plattform. Die spielbare Kopie liegt in Jeu/Sorties.
