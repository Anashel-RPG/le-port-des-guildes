"""État du poste avant une séance. Lecture seule. Python 3.10 ou ultérieur, bibliothèque standard."""
import json
import os
import shutil
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
PROJET = ROOT / "Jeu" / "Projet"
ESSAIS = ROOT / "Atelier" / "Essais"
VERSION = "6000.7.1f1"
ESPACE_INSTALLATION = 20
ESPACE_PROJET = 3


def lancer(commande, delai=30):
    """Sortie standard de la commande, ou None si elle échoue."""
    try:
        r = subprocess.run([str(c) for c in commande], capture_output=True, text=True,
                           encoding="utf-8", errors="replace", timeout=delai, stdin=subprocess.DEVNULL)
    except (OSError, subprocess.TimeoutExpired):
        return None
    return r.stdout if r.returncode == 0 else None


def outil_unity():
    trouve = shutil.which("unity")
    local = Path(os.getenv("LOCALAPPDATA", "")) / "Unity/bin/unity.exe"
    for p in [trouve, Path.home() / ".unity/bin/unity", Path.home() / ".local/bin/unity", local]:
        if p and Path(p).is_file():
            return Path(p)
    return None


def reponse(cli, *mots):
    texte = lancer([cli, *mots, "--json", "--non-interactive"]) if cli else None
    try:
        donnees = json.loads(texte)["data"] if texte else None
        return donnees if isinstance(donnees, dict) else None
    except (ValueError, KeyError, TypeError):
        return None


def executable(lieu):
    lieu = Path(lieu)
    if lieu.suffix == ".app":
        return lieu / "Contents/MacOS/Unity"
    if lieu.is_dir():
        return lieu / ("Editor/Unity.exe" if os.name == "nt" else "Editor/Unity")
    return lieu


def editeur(cli):
    """Exécutable de la version attendue et son état : pret, abime ou absent."""
    lieux = []
    for e in (reponse(cli, "editors", "--installed") or {}).get("items", []):
        if e.get("version") == VERSION and e.get("location"):
            lieux.append(executable(e["location"]))
    programmes = Path(os.getenv("ProgramFiles", "C:/Program Files"))
    lieux += [Path("/Applications/Unity/Hub/Editor") / VERSION / "Unity.app/Contents/MacOS/Unity",
              programmes / "Unity/Hub/Editor" / VERSION / "Editor/Unity.exe",
              Path.home() / "Unity/Hub/Editor" / VERSION / "Editor/Unity"]
    vu = None
    for p in lieux:
        if p.is_file():
            if os.name == "nt" or VERSION in (lancer([p, "-version"]) or ""):
                return p, "pret"
            vu = vu or p
        elif p.parent.is_dir():
            vu = vu or p
    return vu, "abime" if vu else "absent"


def licence(cli):
    donnees = reponse(cli, "license", "status")
    if donnees is None:
        return "inconnue"
    if donnees.get("active"):
        return "active"
    return "a activer" if donnees.get("signedIn") else "connexion requise"


def sources():
    r = subprocess.run([sys.executable, "-B", str(ROOT / "Outils/atelier.py"), "sources"],
                       capture_output=True, text=True, encoding="utf-8", errors="replace",
                       env={**os.environ, "PYTHONIOENCODING": "utf-8"})
    return r.returncode == 0, (r.stdout if r.returncode == 0 else r.stderr).strip()


def essais():
    ouverts = []
    for dossier in sorted(ESSAIS.glob("*/journal")):
        fichiers = sorted(dossier.glob("*.json"))
        if fichiers:
            try:
                e = json.loads(fichiers[-1].read_text(encoding="utf-8"))
                ouverts.append((fichiers[-1].stat().st_mtime, e["nom"], e["etape"], e["statut"]))
            except (ValueError, KeyError, TypeError):
                ouverts.append((0, dossier.parent.name, "journal illisible", "à relire"))
        else:
            ouverts.append((0, dossier.parent.name, "journal vide", "à rouvrir"))
    return [e[1:] for e in sorted(ouverts, reverse=True)]


def court(chemin):
    """Chemin affiché sans le nom du compte."""
    return str(chemin).replace(str(Path.home()), "~", 1)


def main():
    for flux in (sys.stdout, sys.stderr):
        flux.reconfigure(encoding="utf-8", errors="replace")
    cli = outil_unity()
    propre, detail = sources()
    chemin, etat = editeur(cli)
    droit = licence(cli)
    libre = shutil.disk_usage(ROOT).free // 10**9
    besoin = ESPACE_PROJET if etat == "pret" else ESPACE_INSTALLATION
    importe = (PROJET / "Library/ArtifactDB").is_file()
    ouvert = (PROJET / "Temp/UnityLockfile").exists()
    liste = essais()

    print("Projet          ", "fichiers essentiels présents" if propre else detail)
    print("Unity " + VERSION, {"pret": "prêt", "abime": "installation incomplète", "absent": "absent"}[etat],
          f"({court(chemin)})" if chemin else "")
    print("Outil unity     ", court(cli) if cli else "absent")
    print("Licence Unity   ", droit)
    print("Espace libre    ", f"{libre} Go, {besoin} Go conseillés")
    print("Premier import  ", "déjà fait" if importe else "à faire, quelques minutes à la première ouverture")
    print("Projet ouvert   ", "verrou présent, vérifier si l’éditeur est ouvert" if ouvert else "non")
    print("Essais          ", ", ".join(f"{n} ({e}, {s})" for n, e, s in liste) or "aucun")

    suite = []
    if not propre:
        suite.append("Remettre les fichiers manquants à partir d’une copie neuve du projet.")
    if etat != "pret":
        if libre < besoin:
            suite.append("Libérer de l’espace avant l’installation.")
        suite.append(("Réparer" if etat == "abime" else "Installer") + f" Unity {VERSION}. Voir Outils/INSTALLER.md.")
    if droit in ("a activer", "connexion requise"):
        suite.append("Activer la licence Unity avec la personne. Voir Outils/INSTALLER.md.")
    elif droit == "inconnue" and etat == "pret":
        suite.append("Confirmer la licence à la première ouverture de Unity.")
    if not suite:
        suite.append("Reprendre l’essai le plus récent." if liste and liste[0][2] != "livre"
                     else "Le poste est prêt. Accueillir la personne et commencer.")
    print("\nSuite")
    for i, s in enumerate(suite, 1):
        print(f"{i}. {s}")


if __name__ == "__main__":
    main()
