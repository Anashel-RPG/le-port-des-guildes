"""Local journal of a trial. The assistant records the decisions received in the conversation."""
import argparse
import hashlib
import json
import re
from datetime import datetime, timezone
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
BASE = ROOT / "Atelier" / "Essais"
PHASES = ("plan", "maquette", "finition", "livraison")
NEEDED = {
    "plan": ("reference", "plan"),
    "maquette": ("scene", "parcours"),
    "finition": ("comparaison", "retour", "mouvement"),
    "livraison": ("jeu", "notice", "controles"),
}

def require(ok, message):
    if not ok:
        raise SystemExit(message)

def fingerprint(path):
    with path.open("rb") as f:
        h = hashlib.sha256()
        for block in iter(lambda: f.read(1 << 20), b""):
            h.update(block)
        return h.hexdigest()

def evidence(directory, stage, pairs):
    result = {}
    for pair in pairs:
        key, sep, rel = pair.partition("=")
        require(sep and key in NEEDED[stage] and key not in result, "Unknown or repeated piece.")
        path = (directory / rel).resolve()
        require(not Path(rel).is_absolute() and path.is_relative_to(directory)
                and not path.is_relative_to(directory / "journal")
                and path.is_file() and path.stat().st_size, "Piece missing or outside the trial.")
        result[key] = dict(fichier=path.relative_to(directory).as_posix(), sha256=fingerprint(path))
    require(set(result) == set(NEEDED[stage]), "Expected pieces " + ", ".join(NEEDED[stage]))
    return result

def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cmds = cli.add_subparsers(dest="operation", required=True)
    for action in ("ouvrir", "etat", "montrer", "repondre", "livrer"):
        p = cmds.add_parser(action)
        p.add_argument("nom")
        if action != "etat":
            p.add_argument("--note", required=True, help="Idea, observations or answer received")
        if action not in ("ouvrir", "etat"):
            p.add_argument("--revision", required=True, type=int)
        if action == "repondre":
            p.add_argument("--decision", required=True, choices=("valider", "corriger"))
        if action in ("montrer", "livrer"):
            p.add_argument("--piece", action="append", required=True, metavar="role=file")
    a = cli.parse_args()
    require(re.fullmatch("[a-z][a-z0-9-]{0,55}", a.nom) and
            not re.fullmatch("con|prn|aux|nul|com[0-9]|lpt[0-9]", a.nom), "Invalid trial name.")
    folder = BASE / a.nom
    journal = folder / "journal"
    require(journal.resolve() == journal, "The journal must stay inside the trial.")
    files = sorted(journal.glob("*.json"))
    op = a.operation
    if op == "ouvrir":
        require(not folder.exists() or (journal.is_dir() and not files), "This trial exists. Run etat.")
        journal.mkdir(parents=True, exist_ok=True)
        state = dict(nom=a.nom, revision=0, etape="plan", statut="preparer")
    else:
        require(files, "Empty journal. Run ouvrir again with the same name.")
        require(files[-1].name == f"{len(files):06d}.json", "Incomplete journal.")
        try:
            state = json.loads(files[-1].read_text(encoding="utf-8"))
        except ValueError:
            state = None
        require(isinstance(state, dict) and {"nom", "revision", "etape", "statut"} <= state.keys(),
                "Unreadable journal: " + files[-1].name + ". Keep this file and read the previous one.")
        require(state["nom"] == a.nom and state["revision"] == len(files), "Inconsistent journal.")
    stage = state["etape"]
    if op != "etat":
        require(a.note.strip(), "Empty note.")
        if op != "ouvrir":
            require(state["revision"] == a.revision, "Outdated revision. Run etat.")
        status = state["statut"]
        if op in ("montrer", "livrer"):
            require(status == "preparer" and (op == "livrer") == (stage == "livraison"),
                    "Wrong step, or an answer is expected.")
            state["pieces"] = evidence(folder, stage, a.piece)
            state["statut"] = "livre" if op == "livrer" else "attendre"
        if op == "repondre":
            require(status == "attendre", "No proposal is waiting.")
            if a.decision == "valider":
                pieces = state["pieces"]
                check = evidence(folder, stage, [k+"="+v["fichier"] for k,v in pieces.items()])
                require(check == pieces, "The presentation has changed. Present the corrected version.")
                state["etape"] = PHASES[PHASES.index(stage)+1]
            state["statut"] = "preparer"
            state.pop("pieces")
        state.update(revision=state["revision"]+1, date=datetime.now(timezone.utc).isoformat(),
                     operation=op, note=a.note.strip(), concerne=stage)
        state.pop("decision", None)
        if op == "repondre":
            state["decision"] = a.decision
        target = journal / f"{state['revision']:06d}.json"
        with target.open("x", encoding="utf-8") as f:
            json.dump(state, f, ensure_ascii=False, indent=2)
            f.write("\n")
    print(json.dumps({**state, "attendus": NEEDED[state["etape"]] if state["statut"]=="preparer" else []},
                     indent=2, ensure_ascii=False))

if __name__ == "__main__":
    main()
