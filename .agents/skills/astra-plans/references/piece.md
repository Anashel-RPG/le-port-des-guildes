# De la demande à la copie jouable

Avec COMMENCER.txt, prends en charge la réalisation. Le créateur décrit son idée une fois. Tu lui montres successivement le plan, la maquette et la finition. Tu attends son choix à chaque présentation. Une réponse claire à la version en attente suffit. Reprends le travail dès cette réponse, dans le même échange si possible. Un compliment, le silence ou une capture ne valent jamais accord. Une demande de modification garde la même étape ouverte. Si le créateur change son idée après un accord, conserve l’ancien essai et repars du dernier choix encore valable. Une approbation artistique ne permet ni dépense, ni publication, ni transfert.

## Retrouver le travail

Avant toute modification, retrouve le bon essai sous Atelier/Essais, son idée, les réponses et les pièces présentées. Relis les consignes et la dernière réponse du créateur. Si plusieurs essais existent, suis celui du dialogue. Ne mélange jamais leurs choix. Le livre et les exemples décrivent la démarche. Seul le créateur approuve sa scène.

Avec Python 3.10 ou plus récent, lance toi-même Outils/chantier.py depuis la racine. Windows accepte aussi py -3. Sans Python, conserve dans un journal local daté le même historique, les pièces, l’étape et la réponse attendue. Les commandes et le rangement sont ton travail. La personne reste dans la conversation.

- Pour un nouvel essai, choisis un nom libre comme passeur-01. Lance `python3 Outils/chantier.py ouvrir passeur-01 --note "…"` avec la demande précise, sans information sensible. Range les pièces dans Atelier/Essais/passeur-01, dans un dossier neuf par présentation. Ne touche jamais aux versions précédentes.
- `python3 Outils/chantier.py etat passeur-01` donne la révision, l’étape, le statut et les rôles attendus. Les fichiers numérotés de journal gardent aussi l’idée d’origine et les réponses. Si le statut est attendre, montre la proposition en cours et attends. Si la réponse vient d’arriver, traite-la. Si le statut est livre, donne les liens de la livraison.
- En préparation, réalise les travaux de l’étape. À la fin, utilise `montrer passeur-01 --revision N --note "…"` avec une option `--piece role=chemin` pour chaque rôle. N désigne la dernière révision. Donne des chemins relatifs au dossier de cet essai. Pour le plan, par exemple, `--piece reference=01/porte.jpg --piece plan=01/plan.svg`. Les fichiers doivent exister. Montre-les réellement dans la conversation, explique le choix à faire, puis arrête cette étape.
- Seulement après une réponse explicite à cette présentation, appelle `repondre passeur-01 --revision N --decision valider --note "…"` en consignant fidèlement la décision. Pour une retouche, remplace valider par corriger et représente la même étape après correction. Si la réponse est ambiguë, clarifie uniquement le choix en suspens. En cas de conflit de révision, relis le journal avant de continuer. Une réponse à une ancienne version ne valide jamais sa remplaçante.
- À la fin, utilise `livrer` à la place de `montrer` et donne les liens. Le journal vérifie les étapes, les fichiers et leur contenu au moment de la validation. Il ne vérifie ni l’identité du créateur ni le fonctionnement de Unity. Consigne les observations réelles. Garde distincts les résultats obtenus et les essais à faire.

## Première décision · Le plan

Lis le projet et inspecte les images avant de proposer. Travaille à partir de l’idée reçue. Si elle concerne un autre lieu, remplace tous les repères, l’action et les tests qui suivent par ceux de cette scène. Avec une image seule, choisis une action plausible et réversible, puis fais valider cette hypothèse dans le plan. Pour une idée sans image, prépare un croquis local.

À défaut d’autre idée, ouvre Atelier/Images/porte2.jpg et Atelier/Exemples/style.jpg. Identifie la porte près des tomates, le chemin depuis le quai et la fenêtre visible de la rue. Repère le vantail, la baie et les bacs dans Marche.cs. Les vues « Le seuil » et « Les pentures » de PortTest.cs donnent des repères de caméra. Mesure le passage dans la scène avant de placer une pièce. Dessine un plan vu du dessus avec le couloir de la caméra, l’ouverture de la porte, la lanterne, la fenêtre et le retour sur le quai. Montre la référence et le plan. Attends le choix avant tout travail de construction.

## Deuxième décision · La maquette jouable

Travaille dans une copie isolée, en conservant les .meta. L’option Atelier → Nouvelle variante du quai crée un fichier distinct. Les scripts sont partagés. Active la nouvelle règle uniquement sur la variante. Garde le quai témoin intact.

1. Le clic dans Trajet.cs passe par SurPaves et Tracer. Le clavier dans PortTest.cs passe par Avance. Les limites actuelles sont de 3,74 m et 5,53 m de part et d’autre du centre. La porte est au-delà. Construis le passage à partir de la zone accessible. Relie la rue, le seuil et le sol intérieur pour les deux commandes. Élargir le rectangle entier laisserait marcher sur l’eau. Vérifie aussi les segments en diagonale et le détour autour de la caisse.
2. Ouvre réellement le passage dans la façade de la variante. Teste la largeur et la hauteur avec Maëlle, puis avec la caméra. Garde le mur opaque de côté. Place une lanterne commandée dans la pièce. Fais suivre au vitrage son état pour que l’effet se lise de la rue. FeuDuQuai.cs est un autre exemple, lié à la voile.
3. Essaie entrée, allumage, sortie, visibilité depuis la rue, retour, extinction et nouvelle sortie. Vérifie la marche au clavier, le clic, la vue subjective, le recul de la caméra et une tentative contre le mur. Le treuil doit toujours fonctionner. Répare ce qui échoue et rejoue le trajet. Montre comment lancer la maquette. Une image fixe ne suffit pas à valider la jouabilité.

Fournis la scène de la variante (scene) et le compte rendu du trajet avec commandes, preuves, version et limites (parcours). Si Unity est indisponible, indique ce qui bloque l’essai. Garde cette étape en cours.

## Troisième décision · La finition

Reprends la porte avec le même cadre, la même lumière et la même pose. Travaille les contacts du bois et de la pierre, les ombres au seuil et le reflet de la lanterne. Vérifie la vue inverse depuis la pièce et la continuité du passage en mouvement. Montre la comparaison à l’angle de départ (comparaison), la vue inverse (retour) et une courte séquence ou une planche de captures successives (mouvement). Si la référence est peinte, indique quelles images viennent de Unity.

## Livraison après le troisième accord

Vérifie le quai témoin et la variante. Compile la variante en premier dans une sortie neuve. Relance la copie produite, rejoue le passage et note les résultats. Livre une archive jouable (jeu), les commandes et le lancement (notice) et le relevé des vérifications (controles). Si un essai ou une compilation manque, précise la limite et l’étape encore ouverte. Ne remplace jamais une copie jouable par le seul dossier de sources.
