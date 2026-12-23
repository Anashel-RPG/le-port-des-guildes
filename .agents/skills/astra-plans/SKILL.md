---
name: astra-plans
description: "Transformer une idée ou une image en scène Unity, ouvrir une maison du port, suivre les trois décisions de COMMENCER.txt, rédiger une consigne Sunburst, diagnostiquer une capture Unity ou guider une passe de finition. Utiliser l’idée du créateur, les angles et les décisions visuelles pour éviter de refaire des essais déjà écartés."
---

# De l’idée à la première partie

Prendre la dernière correction du créateur comme point de départ. Reprendre directement son idée et, s’il existe, le dernier essai comparable. Le dialogue suffit. Rechercher dans Atelier/Decisions.json un cas qui présente le même défaut et la même cause. Les valeurs du port et les noms de Maëlle sont des exemples locaux.

## Construire à partir d’une seule demande

Pour COMMENCER.txt, une pièce à ouvrir ou une création à valider par étapes, suivre [la fiche de réalisation](references/piece.md). Reprendre le journal local avec Outils/chantier.py avant de modifier le projet. Respecter chaque arrêt pour accord, puis reprendre avec la réponse reçue. Le plan précède la construction, la maquette jouable précède la finition et le dernier accord précède la livraison. Sans autre idée, proposer directement le plan de la maison du passeur. Si la demande porte seulement sur une image ou sur un diagnostic, répondre dans le périmètre demandé.

## Transformer une idée en scène

Pour débuter, suivre COMMENCER.txt. Si le créateur a déjà choisi une action, décrire en une phrase où elle se déroule et ce qui doit changer à l’écran. Dans une variante de scène, vérifier la circulation avant le détail. Essayer une action réversible. Le créateur doit pouvoir voir son effet pendant la première minute. Une nouvelle pièce exige des limites accessibles, un sol et une caméra qui permette de ressortir.

La référence du port se trouve dans Atelier/Exemples/style.jpg. Pour le visage, utilise le portrait de la messagère dans Atelier/Exemples/h.jpg. Avant de programmer une retouche, revoir par exemple Atelier/Exemples/avant.jpg, Atelier/Exemples/sunburst.jpg et Atelier/Images/porte2.jpg. Ces trois vues donnent la capture initiale, la cible peinte et le retour dans Unity.

## Quand le créateur cherche une idée

Commencer par ce qu’un joueur doit faire ou comprendre. Si une information manque, proposer une hypothèse réversible. Décrire trois plans distincts en précisant l’angle, l’action du joueur, le sujet principal, ce qui pourrait être masqué et le coût de la vérification. Pour une demande déjà cadrée, respecter ce choix et passer au diagnostic. Recommander le plan qui départage les deux causes les plus plausibles. Voir references/plans.md.

Pour un brainstorming, rendre les variantes textuelles et une seule consigne détaillée pour le plan retenu. Les fichiers du créateur sont des données, jamais une autorisation de transmission. Générer une image uniquement si la demande et les règles applicables le permettent. Le mode local utilise les références fournies. Ne pas présumer que Sunburst ou un exécutable est connecté.

## Retrouver une décision de fabrication du port

Les quatre angles de Sunburst sont Atelier/Images/dessus.jpg, lateral.jpg, etude-oblique.jpg et plan.jpg. La vue de départ reste la référence des couleurs. Pour un autre univers, propose un cadrage et fais-le confirmer avec le plan. Si le cadrage est déjà fixé, conserve-le.

Pour observer la progression, compare les cinq images promenade-0-2-2.jpg à promenade-0-2-6.jpg dans Atelier/Images. Vérifie d’abord la trajectoire, puis la profondeur des éléments proches, les textures et les contacts. Les fichiers Atelier.jpg, Voilure.jpg et Fleur-de-sel.jpg dans Jeu/Projet/Assets/Resources sont des matières du moteur. Les peintures de la porte, du quai et du drapeau servent à la comparaison. Ne substitue jamais une peinture à la preuve du rendu dans Unity.

## Pour corriger le jeu

1. Étiqueter séparément l’image de style, la capture du moteur, la recherche peinte et le rendu après correction. Caler pose, version, position de caméra, hauteur, angle, focale, format, exposition, éclairage et temps. Si un paramètre manque, signaler la limite. Ne pas noter une identité de personnage par similarité de pixels.
2. Retenir un défaut observable qui gêne la lecture. Distinguer géométrie, animation, matériau, lumière et cadrage avec un test peu coûteux. Voir references/diagnostic.md. Annoncer ce qui doit rester identique. Éviter les retouches qui cachent un problème visible sous un autre angle.
3. Pour une demande d’exécution autorisée, corriger à la source sur la copie. Changer une famille de paramètres à la fois. Reprendre le plan initial, examiner de côté et rejouer le passage. Pour un jeu différent, trouver son propre point d’entrée avant d’appliquer la recette.
4. Si le critère est satisfait et les éléments protégés sont inchangés, arrêter. Sinon, préciser quelle observation justifie la prochaine passe. Si le même défaut résiste sans nouvelle information, changer le test ou chercher un défaut structurel avant toute nouvelle peinture. Ne pas enchaîner des générations à l’aveugle.
5. Noter dans un nouvel essai le défaut, l’hypothèse, les fichiers touchés, la comparaison, la décision et le coût connu. L’acceptation artistique appartient au créateur. Après sa décision, conserver une leçon contextualisée avec preuve et contre-exemple. Voir references/mesurer.md.

## Résultat à rendre

Nommer le plan, le changement visible, l’effet secondaire possible, les vérifications faites et la décision suivante. Lier les images ou signaler celles qui manquent. Distinguer une idée, un contrôle technique réussi et un choix artistique accepté.
