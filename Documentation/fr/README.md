<div align="center">

[English](../../README.md) · **Français** · [Español](../es/README.md) · [Português](../pt/README.md) · [Deutsch](../de/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [简体中文](../zh/README.md)

</div>

# Le port des guildes

Nous avons transformé une illustration en un port que tu peux explorer. Avec le même projet Unity, tu peux faire de **ton image ou de ton idée une scène jouable**. Décris ce que tu imagines avec tes mots. Un assistant de programmation construit la scène avec toi.

**[Jouer sur Mac](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Mac.zip)** · **[Jouer sur Windows](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Windows.zip)** · **[Créer une scène](#créer-ta-scène)**

<table>
<tr>
<td width="50%"><img src="../Images/briefing.jpg" alt="Briefing : l’illustration de départ, avec Maëlle qui court vers le navire"></td>
<td width="50%"><img src="../Images/meme-angle-fr.jpg" alt="Le jeu dans Unity : Maëlle court sur le quai, sous le même angle et avec la même interface"></td>
</tr>
</table>

*L’illustration d’origine et la même vue dans Unity.* Tu retrouveras les toits courbes, les nouvelles lanternes et le château sur la falaise dans la [démo 1.1](https://github.com/Anashel-RPG/le-port-des-guildes/releases/tag/v1.1).

## Jouer à la démo

Décompresse le jeu et ouvre **The Harbor of the Guilds**. Choisis ta langue et appuie sur **Entrée**. Tu peux jouer sans installer Unity et sans assistant IA.

Clique près du navire pour courir. Au treuil, appuie sur <kbd>E</kbd> pour déployer la voile. L’objectif passe alors de 2/3 à 3/3.

<details>
<summary>Commandes, premier lancement et limites de la démo</summary>

Le jeu s’ouvre en plein écran. Pour quitter, appuie sur **Cmd + Q** sur Mac ou **Alt + F4** sous Windows. Au premier lancement, ton ordinateur peut afficher un avertissement sur l’éditeur du jeu. Nous avons essayé la version Mac. La version Windows reste à tester sur PC.

Les portraits de Bram et de Lise, les barres de vie et le niveau 12 viennent de l’illustration. Les valeurs restent fixes. Maëlle explore le quai toute seule.

| Case | Action |
|:---|:---|
| <kbd>1</kbd> Marteau | Construire |
| <kbd>2</kbd> Botte | Ouvrir la garde-robe |
| <kbd>3</kbd> Corde | Aller au treuil |
| <kbd>4</kbd> Planches | Visiter les détails du port |
| <kbd>5</kbd> Voile | Aller au treuil et hisser la voile, ou l’affaler |
| <kbd>6</kbd> Sifflet | Couper ou remettre le son |
| <kbd>7</kbd> Pomme | Voir le marché |
| <kbd>8</kbd> Cheval | Voir la rade |

**Souris et clavier**

| Touche | Action |
|:---|:---|
| Clic, flèches, <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> ou <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | Se déplacer. <kbd>Maj</kbd> fait courir. |
| Clic droit et molette | Tourner la caméra et changer la distance |
| <kbd>E</kbd> | Utiliser le treuil |
| <kbd>G</kbd> | Ouvrir la garde-robe |
| <kbd>B</kbd> | Passer en mode construction puis cliquer pour poser une caisse |
| <kbd>V</kbd> | Voir par les yeux de Maëlle |
| <kbd>L</kbd> et <kbd>P</kbd> | Passer au couchant, faire pleuvoir |
| <kbd>F2</kbd> et <kbd>F6</kbd> | Parcourir les vues du port et ses détails |
| <kbd>M</kbd> | Activer ou couper le son |
| <kbd>T</kbd> | Revenir au titre pendant la promenade. Changer de tenue dans la garde-robe. |
| <kbd>Échap</kbd> | Revenir à la marche |

</details>

## Créer ta scène

Dans la démo, la porte près des tomates est fermée. Qu’aimerais-tu trouver derrière ?

<img src="../Images/porte.jpg" width="480" alt="Une porte de bois entre deux étals de fruits et de poteries">

1. [Télécharge le projet Unity modifiable](https://github.com/Anashel-RPG/le-port-des-guildes/archive/refs/heads/main.zip) et décompresse-le. Il contient les fichiers sources et les instructions pour ton assistant.
2. Ouvre le dossier **le-port-des-guildes-main** dans **Codex** ou **Claude Code**. Écris **Allô** dans ta langue. Ton assistant vérifie ton ordinateur et t’aide à installer Unity. Tu n’as pas besoin de savoir programmer.
3. Joins une image, décris ton idée ou essaie cette demande.

> Construis la maison du passeur derrière la porte près des tomates. Je veux entrer, allumer une lanterne et ressortir. Depuis le quai, je veux voir la lumière à la fenêtre.

Tu approuves le **plan**, tu essaies la **maquette jouable** et tu compares la **scène terminée** avec ta référence. Après ton dernier accord, ton assistant vérifie le port d’origine et te remet une copie jouable. [Voir la demande complète](start.txt).

<details>
<summary>Ce qu’il te faut pour créer une scène</summary>

Sur Mac ou PC Windows, prévois environ 20 Go d’espace libre pour installer Unity. Ton assistant utilise Unity en arrière-plan. Tu te connectes à ton compte Unity et tu acceptes les conditions toi-même. Certains travaux de modélisation demandent aussi Blender.

Ton assistant travaille dans une scène distincte. Git ignore le journal local dans `Atelier/Essais`. Il suit les scènes dans `Jeu/Projet/Assets/MonJeu`. Vérifie leur contenu avant de publier ta copie.

</details>

## Comment nous avons construit le port

Nous avons construit le port avec Astra dans Codex. Claude a ajouté l’interface du jeu. Le livre illustré raconte le passage de la première image au quai jouable, les essais, les erreurs et les coûts.

**[Read the book in English](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/The-Harbor-of-the-Guilds.pdf)** · **[Lire le livre en français](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Le-port-des-guildes.pdf)** · PDF de 39 pages par langue

<details>
<summary>D’autres vues du port</summary>

<table>
<tr>
<td width="50%"><img src="../Images/port.jpg" alt="Le quai, le marché, la citadelle et le navire vus de la mer"><br>Le quai longe le marché jusqu’au navire et à sa grue.</td>
<td width="50%"><img src="../Images/maelle.jpg" alt="Portrait de Maëlle en armure devant le marché"><br>Maëlle change de tenue, de coiffure et de bijoux.</td>
</tr>
<tr>
<td><img src="../Images/couchant.jpg" alt="Maëlle court vers le navire au coucher du soleil"><br>Tu passes du jour au couchant avec une touche.</td>
<td><img src="../Images/porte.jpg" alt="Une porte de bois entre deux étals de fruits et de poteries"><br>La maison du passeur reste à construire derrière cette porte.</td>
</tr>
</table>

</details>

## Explorer le projet

[Guide du code](code.md) · [Projet Unity](../../Jeu/Projet) · [Références visuelles](../../Atelier) · [Outils de création](../../Outils) · [Instructions pour l’assistant](../../AGENTS.md)

Le jeu démarre en anglais et propose huit langues. Les noms des dossiers et les commentaires du code sont en français. Tu peux corriger les traductions dans [Langues.txt](../../Jeu/Projet/Assets/Resources/Langues.txt).

Le [code est sous licence MIT](../../LICENSE). Les [images, les modèles, les textures et les sons sont sous licence CC BY 4.0](../../LICENCE-ART.md).
