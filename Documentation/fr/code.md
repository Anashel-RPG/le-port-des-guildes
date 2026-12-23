# Comprendre le code

<p><img src="../Images/port.jpg" alt="Le port des guildes vu de la mer" width="100%"></p>

Ce guide s’adresse aux personnes qui veulent modifier le port elles-mêmes. Avec un assistant, tu peux t’en passer et décrire simplement le changement que tu veux.

[Retour à l’accueil](README.md)

## Une scène construite au lancement

La scène Unity contient peu d’objets. Au lancement, les scripts C# construisent la plupart des volumes du port. Pour changer une façade ou le navire, tu modifies donc un script. Les textures et les shaders se trouvent dans **Assets/Resources**.

Les scripts sont dans **Jeu/Projet/Assets**. Leurs mesures sont en mètres, sauf pour le visage et quelques pièces d’armure, qui sont en millimètres.

## Où faire un changement

| Tu veux changer | Ouvre |
|:---|:---|
| Les touches, les caméras et les actions du joueur | PortTest.cs |
| L’écran titre et l’arrivée dans le port | Ouverture.cs, Enseigne.cs |
| Les déplacements au clic et les détours | Trajet.cs |
| L’ensemble du port, la mer, la lumière et la pluie | Rade.cs |
| Le marché et la porte aux tomates | Marche.cs |
| Les toits et les lanternes du marché | [ToitsEtLanternes.cs](../../Jeu/Projet/Assets/ToitsEtLanternes.cs), [Editor/FanalPrimeurs.cs](../../Jeu/Projet/Assets/Editor/FanalPrimeurs.cs) |
| Les façades du quai et la rue d’en face | Logis.cs, ContreQuai.cs |
| La citadelle et sa falaise | Citadelle.cs, Corniche.cs |
| Le corps, la marche et le visage de Maëlle | Maelle.cs, Visage.cs |
| Les coiffures | Coiffure.cs, Coiffe.cs |
| L’armure et la cape | Harnais.cs, PlastronGarde.cs, CapeGarde.cs |
| L’interface de jeu, avec la carte, l’objectif et la barre du bas | Tableau.cs |
| Les actions de la barre et le trajet vers le treuil | Conduite.cs |
| La garde-robe et les autres panneaux | Panneau.cs |
| Les sons | Sons.cs |
| Les textes du jeu et leurs traductions | Langue.cs, Resources/Langues.txt |

## Travailler sans abîmer l’original

**Assets/Depart/Quai.unity** est la scène témoin. Garde-la intacte pour pouvoir comparer. Crée la tienne avec le menu **Atelier → New quay variant**. Elle sera rangée dans **Assets/MonJeu**.

Les deux scènes partagent les mêmes scripts. Après avoir modifié un script commun, essaie aussi la scène témoin. Garde chaque fichier .meta à côté de son fichier, parce que Unity s’en sert pour retrouver les ressources.

La recette [FeuDuQuai.cs](../../Atelier/Recettes/FeuDuQuai.cs) montre une petite règle complète, avec une lanterne qui dépend de la voile.

## Ajouter ou corriger une langue

Le fichier **Resources/Langues.txt** contient une colonne par langue. La colonne fr sert de clé. Une nouvelle langue demande une colonne de plus dans ce fichier et une entrée dans Langue.cs. Le titre et l’objectif sont des images, rangées dans **Resources/Langues**.

## Vérifier le projet

Ferme le projet dans Unity et lance ces commandes depuis la racine du dossier. Sous Windows, remplace python3 par py -3.

| Commande | Ce qu’elle vérifie |
|:---|:---|
| `python3 Outils/preparer.py` | L’état de l’ordinateur, sans rien modifier |
| `python3 Outils/atelier.py sources` | La présence des fichiers du projet |
| `python3 Outils/atelier.py verifier` | Les deux scènes dans Unity |
| `python3 Outils/atelier.py broche` | Le rendu de la gemme |

La [fiche Blender](../../Outils/BLENDER.md) explique comment recalculer les ombres après une modification des volumes.

## Fabriquer une application

Lance `python3 Outils/atelier.py construire --scene Assets/MonJeu/Atelier.unity --lancer`. Unity travaille en arrière-plan, puis le jeu s’ouvre. Ajoute `--pour windows` ou `--pour mac` pour choisir la plateforme. La copie jouable est dans Jeu/Sorties.
