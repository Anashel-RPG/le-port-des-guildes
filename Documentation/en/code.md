# Understanding the code

<p><img src="../Images/port.jpg" alt="The Harbor of the Guilds seen from the sea" width="100%"></p>

This guide is for people who want to modify the harbor themselves. With an assistant, you can skip it and simply describe the change you want.

[Back to the main page](../../README.md)

## A scene built at launch

The Unity scene contains few objects. At launch, the C# scripts build most of the harbor’s shapes. To change a storefront or the ship, you therefore edit a script. The textures and shaders are in **Assets/Resources**.

The scripts are in **Jeu/Projet/Assets**. Their measurements are in meters, except for the face and a few pieces of armor, which are in millimeters.

## Where to make a change

| You want to change | Open |
|:---|:---|
| The keys, the cameras and the player’s actions | PortTest.cs |
| The title screen and the arrival in the harbor | Ouverture.cs, Enseigne.cs |
| Click movement and detours | Trajet.cs |
| The whole harbor, the sea, the light and the rain | Rade.cs |
| The market and the door with the tomatoes | Marche.cs |
| The market roofs and lanterns | [ToitsEtLanternes.cs](../../Jeu/Projet/Assets/ToitsEtLanternes.cs), [Editor/FanalPrimeurs.cs](../../Jeu/Projet/Assets/Editor/FanalPrimeurs.cs) |
| The quay’s storefronts and the street across from it | Logis.cs, ContreQuai.cs |
| The citadel and its cliff | Citadelle.cs, Corniche.cs |
| Maëlle’s body, walk and face | Maelle.cs, Visage.cs |
| The hairstyles | Coiffure.cs, Coiffe.cs |
| The armor and the cape | Harnais.cs, PlastronGarde.cs, CapeGarde.cs |
| The game interface, with the map, the objective and the bottom bar | Tableau.cs |
| The bar’s actions and the path to the winch | Conduite.cs |
| The wardrobe and the other panels | Panneau.cs |
| The sounds | Sons.cs |
| The game text and its translations | Langue.cs, Resources/Langues.txt |

## Working without damaging the original

**Assets/Depart/Quai.unity** is the reference scene. Keep it intact so you can compare. Create your own with the menu **Atelier → New quay variant**. It will be saved in **Assets/MonJeu**.

Both scenes share the same scripts. After you edit a shared script, try the reference scene too. Keep each .meta file next to its file, because Unity uses it to find the resources.

The recipe [FeuDuQuai.cs](../../Atelier/Recettes/FeuDuQuai.cs) shows a small complete rule, with a lantern that depends on the sail.

## Adding or correcting a language

The file **Resources/Langues.txt** has one column per language. The fr column is the key. A new language needs one more column in this file and an entry in Langue.cs. The title and the objective are images, stored in **Resources/Langues**.

## Checking the project

Close the project in Unity and run these commands from the root of the folder. On Windows, replace python3 with py -3.

| Command | What it checks |
|:---|:---|
| `python3 Outils/preparer.py` | The state of the computer, without changing anything |
| `python3 Outils/atelier.py sources` | That the project files are present |
| `python3 Outils/atelier.py verifier` | Both scenes in Unity |
| `python3 Outils/atelier.py broche` | The rendering of the gem |

The [Blender sheet](../../Outils/BLENDER.md) explains how to recalculate the shadows after a change to the shapes.

## Building an application

Run `python3 Outils/atelier.py construire --scene Assets/MonJeu/Atelier.unity --lancer`. Unity works in the background, then the game opens. Add `--pour windows` or `--pour mac` to choose the platform. The playable copy is in Jeu/Sorties.
