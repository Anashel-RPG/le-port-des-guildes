# Installing or repairing Unity

This sheet is for the assistant. First run `python3 Outils/preparer.py`, or `py -3 Outils/preparer.py` on Windows. Do only the steps the result asks for. Run the same command again after each step.

## Before you start

Tell the person what you are going to install, where the download comes from and how much space it takes. The editor downloads as one file of about 5 GB. Plan for 20 GB of free space. Wait for their approval. They enter their password, their Unity sign-in and the system permissions themselves. They read and accept Unity's terms themselves.

Use only unity.com addresses for Unity and python.org addresses for Python. If a step fails, give the exact message and the next useful action. Don't uninstall any other version of Unity.

## 1. The unity tool

It replaces the old Unity Hub commands. If it is missing:

Mac and Linux

~~~sh
curl -fsSL https://unity.com/install.sh | bash
~~~

Windows, in PowerShell

~~~powershell
irm https://unity.com/install.ps1 | iex
~~~

If the `unity` command still can't be found, open a new terminal or use the path given by preparer.py. The person can also install Unity Hub from https://unity.com/download and choose version 6000.7.1f1 there.

## 2. The editor

~~~sh
unity install 6000.7.1f1 --dry-run
unity install 6000.7.1f1
~~~

The first command shows the size without installing anything. Keep exactly this version, because the project was checked with it. If preparer.py reports an incomplete installation, close Unity and repair it with:

~~~sh
unity install 6000.7.1f1 --force
~~~

## 3. Sign-in and license

~~~sh
unity auth login
unity license status
~~~

The first command opens the browser. The person signs in or creates their account. Unity Personal is free for people who qualify. Once they have read the terms and given you their approval:

~~~sh
unity license activate --personal --accept-eula
~~~

On first opening, Unity may also ask to accept the editor's terms. Let the person answer.

## 4. First opening

~~~sh
unity open Jeu/Projet
~~~

The import takes a few minutes. Then open Assets/Depart/Quai.unity and press Play.

## Starting again from a clean import

If the project shows errors although its files are complete, close Unity. The folder Jeu/Projet/Library only contains data that Unity recalculates. With the person's approval, rename it, open the project again and check that it works. They can then delete the old folder. Don't touch Assets, Packages, ProjectSettings or Atelier/Essais.

## Without Python

preparer.py and the journal need Python 3.10 or later. If it is missing, check the editor and the license yourself with `unity editors --installed` and `unity license status`. Offer Python from https://www.python.org/downloads/. On a new Mac, the python3 command may open an Apple window that offers developer tools. The person can cancel it and install Python from that address. The game works without Python.
