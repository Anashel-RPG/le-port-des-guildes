"""State of the computer before a session. Read only. Python 3.10 or later, standard library."""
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
    """Standard output of the command, or None if it fails."""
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
    """Executable of the expected version and its state: pret (ready), abime (incomplete) or absent (missing)."""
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
        return "unknown"
    if donnees.get("active"):
        return "active"
    return "to activate" if donnees.get("signedIn") else "sign-in required"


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
                ouverts.append((0, dossier.parent.name, "unreadable journal", "read it again"))
        else:
            ouverts.append((0, dossier.parent.name, "empty journal", "reopen it"))
    return [e[1:] for e in sorted(ouverts, reverse=True)]


def court(chemin):
    """Path shown without the account name."""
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

    print("Project         ", "essential files present" if propre else detail)
    print("Unity " + VERSION, {"pret": "ready", "abime": "incomplete installation", "absent": "missing"}[etat],
          f"({court(chemin)})" if chemin else "")
    print("unity tool      ", court(cli) if cli else "missing")
    print("Unity license   ", droit)
    print("Free space      ", f"{libre} GB, {besoin} GB recommended")
    print("First import    ", "already done" if importe else "to do, a few minutes on first opening")
    print("Project open    ", "lock present, check whether the editor is open" if ouvert else "no")
    print("Trials          ", ", ".join(f"{n} ({e}, {s})" for n, e, s in liste) or "none")

    suite = []
    if not propre:
        suite.append("Restore the missing files from a fresh copy of the project.")
    if etat != "pret":
        if libre < besoin:
            suite.append("Free some space before the installation.")
        suite.append(("Repair" if etat == "abime" else "Install") + f" Unity {VERSION}. See Outils/INSTALLER.md.")
    if droit in ("to activate", "sign-in required"):
        suite.append("Activate the Unity license with the person. See Outils/INSTALLER.md.")
    elif droit == "unknown" and etat == "pret":
        suite.append("Confirm the license when Unity first opens.")
    if not suite:
        suite.append("Resume the most recent trial." if liste and liste[0][2] != "livre"
                     else "The computer is ready. Welcome the person in their language and begin.")
    print("\nNext")
    for i, s in enumerate(suite, 1):
        print(f"{i}. {s}")


if __name__ == "__main__":
    main()
