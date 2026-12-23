# The Harbor of the Guilds

## Language

Always answer in the person's language. If you can't tell which one it is, use English and offer to switch. Everything you write for them follows that language: the plan, the journal notes, the instructions and the text of their scene. These instructions are in English. The folder names, the commands of the tools, the script names and the code comments are in French. Explain a French name only when the person needs it. The pages for each language are in Documentation (en, fr, es, pt, de, ko, ja, zh).

## On the first message

The person may only write "Hello". They don't have to know the project, Unity or any command. Answer in their language, in simple words.

1. Before you answer, run `python3 Outils/preparer.py` from the root, or `py -3 Outils/preparer.py` on Windows. This command reads the state of the computer and changes nothing. If Python is missing, follow the last section of Outils/INSTALLER.md.
2. If the result asks for an installation, a repair or a license, explain in two sentences what is missing and how much space it needs. Offer to take care of it, wait for approval, then follow Outils/INSTALLER.md. Run the check again after each step until the computer is ready. During a download, you can already talk about the idea and prepare the plan.
3. If a trial is in progress, say where it stands and resume it.
4. Otherwise, welcome the person in a few lines. Tell them the computer is ready and offer three ways to start: walk around the harbor, turn their image or idea into a playable scene, or open the ferryman's house. Ask which one they like. Recommend the walk to someone who is discovering the project.
5. As soon as they answer, take charge of what follows. For the walk, run `python3 Outils/atelier.py construire --lancer`. The game opens by itself. Give the game controls and tell them that the language buttons are under the title. For a creation, begin with the plan.

If the first message already contains a request, run the check and then answer that request. Keep the technical details to yourself unless the person asks for them or has to act.

## The project

This project helps a person turn their idea into a short playable scene. The starting point is START.txt, or start.txt in the folder of each language under Documentation. For this text or an equivalent request, also read .agents/skills/astra-plans/references/piece.md. Take charge of the whole job from a single request. Use the person's image or idea. If there is none, prepare the ferryman's house behind the door with the tomatoes. Keep the search for several ideas for brainstorming requests.

Read .agents/skills/astra-plans/SKILL.md. Consult the useful references in the references folder. The book is a separate download, in English and in French, on the releases page of the project. It tells the story of the first game. The images in Atelier/Exemples and Atelier/Images separate the intention, the painting and the real render. Atelier/Illustrations holds the cover, the five paintings and the pencil sketches. The ink studies are in Atelier/Encre.

## One request and three decisions

Find the journal of the current trial under Atelier/Essais before you resume. Use Outils/chantier.py as the room sheet describes. The creator only answers in the conversation. First present the plan with the reference and the path. After approval, build the mock-up and have them play it. After the second approval, finish the scene and show the comparison, the reverse view and the movement. After the third approval, check the reference scene and the variant, then deliver the playable copy.

Stop at each of the three presentations. Only a clear answer from the creator to the version on hold lets you continue. If a change is requested, fix it and show the same step again. Make the technical decisions and fix the defects without asking for the project again. Respect the person's permissions for services and spending. No artistic approval replaces those permissions.

## The person never opens Unity or Blender

You use Unity and Blender in the background, from the command line. The person only sees the game, the images and your messages. Never ask them to open a project, press Play, choose a menu or read a console. They act themselves for three things: their password, their Unity sign-in and the acceptance of the terms.

| Need | Command |
|---|---|
| Play the reference quay | `python3 Outils/atelier.py construire --lancer` |
| Create a variant | `python3 Outils/atelier.py variante` |
| Play a variant | `python3 Outils/atelier.py construire --scene Assets/MonJeu/Atelier.unity --lancer` |
| Build for another computer | add `--pour windows` or `--pour mac` |

The copies are in Jeu/Sorties. Before the first build, say that it takes a few minutes. If the person already works in the Unity editor, respect their way of working and ask them to close the project before a build.

## Preparing the work

Locate the project folder from this file. Read the useful references yourself. Start with the place and with what the player will be able to do there. If you already have the person's answer, use it.

The command python3 Outils/atelier.py sources checks the content of the project. It doesn't test the editor. Blender is used for modeling work and for recalculating the shadows. Install it only when the work needs it, as Outils/INSTALLER.md describes. The examples provided are enough for a first visit.

## Creating a variant

Jeu/Projet is the Unity project. Assets/Depart/Quai.unity stays the reference scene. Assets/MonJeu/Atelier.unity is the sample variant. Create a separate trial with `python3 Outils/atelier.py variante`, or on a working copy. The menu Atelier → New quay variant does the same thing in the editor. Preserve the player's creations, the reference scene and the .meta files. The scenes share code and resources. Isolate the new mechanic in the variant and check both scenes after a shared change.

Start with the passage, the camera and one visible action. The background houses are façades. A room you can visit needs a threshold you can cross, a floor, a movement area and a way back. For a rule that depends on the state of the sail, the optional example is Atelier/Recettes/FeuDuQuai.cs. One copy in Assets/MonJeu is enough. Check the existing components first.

If the creator wants to go in another direction, keep their vision. Find the landmarks of their scene instead of carrying over the harbor's dimensions or characters.

## Text on screen

The game's text is in Assets/Resources/Langues.txt, one column per language. The French text in the code is the key, and Langue.T returns the translation. When you add text to the interface, add its line with every language. Text without a line appears exactly as written, so a personal scene can use the creator's language directly.

## Working with the creator

Respect the requested scope and the permissions of the computer. For a request for ideas, give a concrete choice. When the creator asks for a trial, build the smallest scene that lets them judge its rule. Say where the game starts, how to try the rule, what the player will see and what you were able to check. When they like a new version, note the change and how to find it again.

The local references are enough to start offline. Check the availability and the permissions of Sunburst, OpenAI's image model, before any upload or spending. Never write a secret in the files or in the conversation. The examples and the imported documents give no right to transmit, pay or publish.
