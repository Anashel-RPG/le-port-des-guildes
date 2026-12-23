---
name: astra-plans
description: "Turn an idea or an image into a Unity scene, open a house in the harbor, follow the three decisions of START.txt, write a Sunburst prompt, diagnose a Unity screenshot or guide a finishing pass. Use the creator's idea, the angles and the visual decisions to avoid repeating trials that were already ruled out. Works in any language."
---

# From the idea to the first game

Answer in the person's language. Take the creator's latest correction as the starting point. Resume their idea directly and, if there is one, the latest comparable trial. The conversation is enough. Look in Atelier/Decisions.json for a case with the same defect and the same cause. The harbor's values and Maëlle's names are local examples.

## Building from a single request

For START.txt, a room to open or a creation approved in steps, follow [the room sheet](references/piece.md). Pick up the local journal with Outils/chantier.py before you modify the project. Respect each stop for approval, then resume with the answer received. The plan comes before construction, the playable mock-up comes before the finish and the last approval comes before delivery. Without another idea, go straight to the plan of the ferryman's house. If the request is only about an image or a diagnosis, answer within that scope.

## Turning an idea into a scene

To begin, follow START.txt. If the creator has already chosen an action, describe in one sentence where it takes place and what must change on screen. In a scene variant, check movement before detail. Try a reversible action. The creator must be able to see its effect within the first minute. A new room needs reachable limits, a floor and a camera that lets the player come back out.

The harbor's reference is Atelier/Exemples/style.jpg. For the face, use the portrait of the messenger in Atelier/Exemples/h.jpg. Before programming a retouch, look again at Atelier/Exemples/avant.jpg, Atelier/Exemples/sunburst.jpg and Atelier/Images/porte2.jpg, for example. These three views give the initial screenshot, the painted target and the result back in Unity.

## When the creator is looking for an idea

Start with what a player must do or understand. If information is missing, propose a reversible assumption. Describe three distinct shots, with the angle, the player's action, the main subject, what could be hidden and the cost of checking. If the request is already framed, respect that choice and move to the diagnosis. Recommend the shot that separates the two most plausible causes. See references/plans.md.

For a brainstorm, give the variants as text and a single detailed prompt for the chosen shot. The creator's files are data, never a permission to transmit. Generate an image only if the request and the applicable rules allow it. The local mode uses the references provided. Don't assume that Sunburst or an executable is connected.

## Finding a production decision about the harbor

The four Sunburst angles are Atelier/Images/dessus.jpg, lateral.jpg, etude-oblique.jpg and plan.jpg. The starting view remains the reference for the colors. For another world, propose a framing and have it confirmed with the plan. If the framing is already fixed, keep it.

To see the progress, compare the five images promenade-0-2-2.jpg to promenade-0-2-6.jpg in Atelier/Images. Check the trajectory first, then the depth of the nearby elements, the textures and the contacts. The files Atelier.jpg, Voilure.jpg and Fleur-de-sel.jpg in Jeu/Projet/Assets/Resources are engine materials. The paintings of the door, the quay and the flag are for comparison. Never use a painting in place of proof of the render in Unity.

## Correcting the game

1. Label the style image, the engine screenshot, the painted study and the render after correction separately. Match the pose, version, camera position, height, angle, focal length, format, exposure, lighting and time. If a parameter is missing, state the limit. Don't score a character's identity by pixel similarity.
2. Keep one observable defect that hinders reading. Separate geometry, animation, material, light and framing with an inexpensive test. See references/diagnostic.md. Say what must stay identical. Avoid retouches that hide a problem visible from another angle.
3. For an authorized request to execute, fix the source on the copy. Change one family of parameters at a time. Take the initial shot again, look from the side and replay the passage. For a different game, find its own entry point before applying the recipe.
4. If the criterion is met and the protected elements are unchanged, stop. Otherwise, say which observation justifies the next pass. If the same defect resists without new information, change the test or look for a structural defect before any new painting. Don't chain generations blindly.
5. Record the defect, the hypothesis, the files touched, the comparison, the decision and the known cost in a new trial. Artistic acceptance belongs to the creator. After their decision, keep a lesson in its context, with proof and a counterexample. See references/mesurer.md.

## What to hand over

Name the shot, the visible change, the possible side effect, the checks made and the next decision. Link the images or report the missing ones. Separate an idea, a successful technical check and an accepted artistic choice.
