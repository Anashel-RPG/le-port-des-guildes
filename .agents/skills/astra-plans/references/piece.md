# From the request to the playable copy

With START.txt, take charge of the whole job. The creator describes their idea once. You show them the plan, the mock-up and the finish in turn. You wait for their choice at each presentation. A clear answer to the version on hold is enough. Resume work as soon as it arrives, in the same exchange if possible. A compliment, silence or a screenshot is never an approval. A request for changes keeps the same step open. If the creator changes their idea after an approval, keep the old trial and start again from the last choice that is still valid. An artistic approval allows no spending, no publication and no transfer.

## Finding the work again

Before any change, find the right trial under Atelier/Essais, its idea, the answers and the pieces presented. Read the instructions and the creator's last answer again. If there are several trials, follow the one in the conversation. Never mix their choices. The book and the examples describe the approach. Only the creator approves their scene.

With Python 3.10 or later, run Outils/chantier.py yourself from the root. Windows also accepts py -3. Without Python, keep the same history, the pieces, the step and the expected answer in a dated local journal. The commands and the filing are your job. The person stays in the conversation.

The tool uses French words. The commands are ouvrir (open), etat (state), montrer (show), repondre (answer) and livrer (deliver). The steps are plan, maquette (mock-up), finition (finish) and livraison (delivery). The statuses are preparer (to prepare), attendre (waiting for the answer) and livre (delivered). Never ask the person to know them.

- For a new trial, choose a free name such as passeur-01. Run `python3 Outils/chantier.py ouvrir passeur-01 --note "…"` with the precise request, without sensitive information. Store the pieces in Atelier/Essais/passeur-01, in a new folder for each presentation. Never touch the previous versions.
- `python3 Outils/chantier.py etat passeur-01` gives the revision, the step, the status and the expected roles. The numbered journal files also keep the original idea and the answers. If the status is attendre, show the current proposal and wait. If the answer has just arrived, process it. If the status is livre, give the links of the delivery.
- While preparing, do the work of the step. At the end, use `montrer passeur-01 --revision N --note "…"` with a `--piece role=path` option for each role. N is the latest revision. Give paths relative to the folder of this trial. For the plan, for example, `--piece reference=01/porte.jpg --piece plan=01/plan.svg`. The files must exist. Really show them in the conversation, explain the choice to make, then stop this step.
- Only after an explicit answer to this presentation, call `repondre passeur-01 --revision N --decision valider --note "…"` and record the decision faithfully. For a change, replace valider (approve) with corriger (correct) and present the same step again after the fix. If the answer is ambiguous, clarify only the pending choice. If there is a revision conflict, read the journal again before continuing. An answer to an old version never approves its replacement.
- At the end, use `livrer` instead of `montrer` and give the links. The journal checks the steps, the files and their content at the time of approval. It checks neither the creator's identity nor whether Unity works. Record real observations. Keep the results obtained apart from the tests still to do.

## First decision · The plan

Read the project and inspect the images before you propose. Work from the idea you received. If it concerns another place, replace all the landmarks, the action and the tests below with those of that scene. With only an image, choose a plausible, reversible action, then have this assumption approved in the plan. For an idea without an image, prepare a local sketch.

Without another idea, open Atelier/Images/porte2.jpg and Atelier/Exemples/style.jpg. Identify the door near the tomatoes, the way from the quay and the window visible from the street. Find the door leaf, the opening and the crates in Marche.cs. The views named « Le seuil » and « Les pentures » in PortTest.cs give camera landmarks. Measure the passage in the scene before you place a room. Draw a plan seen from above with the camera corridor, the door opening, the lantern, the window and the way back to the quay. Show the reference and the plan. Wait for the choice before any construction.

## Second decision · The playable mock-up

Work in an isolated copy and keep the .meta files. The command `python3 Outils/atelier.py variante` creates a separate file. The scripts are shared. Activate the new rule only on the variant. Keep the reference quay intact.

1. The click in Trajet.cs goes through SurPaves and Tracer. The keyboard in PortTest.cs goes through Avance. The current limits are 3.74 m and 5.53 m on either side of the center. The door is beyond them. Build the passage from the reachable area. Connect the street, the threshold and the inside floor for both controls. Widening the whole rectangle would let the player walk on water. Check the diagonal segments and the detour around the crate too.
2. Really open the passage in the variant's façade. Test the width and the height with Maëlle, then with the camera. Keep the side wall opaque. Place a lantern in the room that the player can control. Make the window glass follow its state so that the effect can be read from the street. FeuDuQuai.cs is another example, tied to the sail.
3. Try entry, lighting, exit, visibility from the street, return, switching off and a second exit. Check walking with the keyboard, the click, the first-person view, the camera pulling back and an attempt against the wall. The winch must still work. Repair what fails and replay the path. Build the variant with `python3 Outils/atelier.py construire --scene … --lancer`, so the game opens in front of the person. They never open Unity. A still image is not enough to approve playability.

Provide the variant's scene (scene) and the report of the path with controls, proofs, version and limits (parcours). If Unity is unavailable, say what blocks the trial. Keep this step open.

## Third decision · The finish

Go back to the door with the same frame, the same light and the same pose. Work on the contacts of the wood and the stone, the shadows at the threshold and the reflection of the lantern. Check the reverse view from the room and the continuity of the passage in motion. Show the comparison at the starting angle (comparaison), the reverse view (retour) and a short sequence or a sheet of successive screenshots (mouvement). If the reference is painted, say which images come from Unity.

## Delivery after the third approval

Check the reference quay and the variant. Build the variant with `python3 Outils/atelier.py construire --scene … --nom "…"`, which creates a new output folder. Launch the resulting copy again, replay the passage and note the results. Deliver a playable archive (jeu), the controls and launch instructions (notice) and the record of the checks (controles). If a test or a build is missing, state the limit and the step that remains open. Never deliver the source folder alone in place of a playable copy.
