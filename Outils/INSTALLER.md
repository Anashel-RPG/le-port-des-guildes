# Installer ou réparer Unity

Cette fiche s’adresse à l’assistant. Lance d’abord `python3 Outils/preparer.py`, ou `py -3 Outils/preparer.py` sous Windows. Fais uniquement les étapes que le résultat demande. Relance la même commande après chaque étape.

## Avant de commencer

Dis à la personne ce que tu vas installer, d’où vient le téléchargement et l’espace qu’il prend. L’éditeur se télécharge en un fichier d’environ 5 Go. Prévois 20 Go libres. Attends son accord. Elle entre elle-même son mot de passe, sa connexion Unity et les autorisations du système. Elle lit et accepte elle-même les conditions de Unity.

Utilise seulement les adresses de unity.com pour Unity et celles de python.org pour Python. Si une étape échoue, donne le message exact et la prochaine action utile. Ne désinstalle aucune autre version de Unity.

## 1. L’outil unity

Il remplace les anciennes commandes de Unity Hub. S’il est absent :

Mac et Linux

~~~sh
curl -fsSL https://unity.com/install.sh | bash
~~~

Windows, dans PowerShell

~~~powershell
irm https://unity.com/install.ps1 | iex
~~~

Si la commande `unity` reste introuvable, ouvre un nouveau terminal ou utilise le chemin que donne preparer.py. La personne peut aussi installer Unity Hub depuis https://unity.com/download et y choisir la version 6000.7.1f1.

## 2. L’éditeur

~~~sh
unity install 6000.7.1f1 --dry-run
unity install 6000.7.1f1
~~~

La première commande affiche la taille sans rien installer. Garde exactement cette version, car le projet a été vérifié avec elle. Si preparer.py signale une installation incomplète, ferme Unity puis répare avec :

~~~sh
unity install 6000.7.1f1 --force
~~~

## 3. La connexion et la licence

~~~sh
unity auth login
unity license status
~~~

La première commande ouvre le navigateur. La personne se connecte ou crée son compte. Unity Personal est gratuit pour les personnes admissibles. Une fois qu’elle a lu les conditions et t’a donné son accord :

~~~sh
unity license activate --personal --accept-eula
~~~

À la première ouverture, Unity peut aussi demander d’accepter les conditions de l’éditeur. Laisse la personne répondre.

## 4. La première ouverture

~~~sh
unity open Jeu/Projet
~~~

L’import prend quelques minutes. Ouvre ensuite Assets/Depart/Quai.unity et lance Play.

## Repartir d’un import propre

Si le projet montre des erreurs alors que ses fichiers sont complets, ferme Unity. Le dossier Jeu/Projet/Library contient seulement des données que Unity recalcule. Avec l’accord de la personne, renomme-le, rouvre le projet et vérifie qu’il fonctionne. Elle pourra ensuite supprimer l’ancien dossier. Ne touche ni à Assets, ni à Packages, ni à ProjectSettings, ni à Atelier/Essais.

## Sans Python

preparer.py et le journal demandent Python 3.10 ou plus récent. S’il manque, vérifie toi-même la présence de l’éditeur et de la licence avec `unity editors --installed` et `unity license status`. Propose Python depuis https://www.python.org/downloads/. Sur un Mac neuf, la commande python3 peut ouvrir une fenêtre d’Apple qui propose des outils de développement. La personne peut l’annuler et installer Python depuis cette adresse. La partie fonctionne sans Python.
