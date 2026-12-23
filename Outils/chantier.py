"""Journal local d’un essai. L’assistant consigne les décisions reçues dans le dialogue."""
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
        require(sep and key in NEEDED[stage] and key not in result, "Pièce inconnue ou répétée.")
        path = (directory / rel).resolve()
        require(not Path(rel).is_absolute() and path.is_relative_to(directory)
                and not path.is_relative_to(directory / "journal")
                and path.is_file() and path.stat().st_size, "Pièce absente ou hors de l’essai.")
        result[key] = dict(fichier=path.relative_to(directory).as_posix(), sha256=fingerprint(path))
    require(set(result) == set(NEEDED[stage]), "Pièces attendues " + ", ".join(NEEDED[stage]))
    return result

def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cmds = cli.add_subparsers(dest="operation", required=True)
    for action in ("ouvrir", "etat", "montrer", "repondre", "livrer"):
        p = cmds.add_parser(action)
        p.add_argument("nom")
        if action != "etat":
            p.add_argument("--note", required=True, help="Idée, observations ou réponse reçue")
        if action not in ("ouvrir", "etat"):
            p.add_argument("--revision", required=True, type=int)
        if action == "repondre":
            p.add_argument("--decision", required=True, choices=("valider", "corriger"))
        if action in ("montrer", "livrer"):
            p.add_argument("--piece", action="append", required=True, metavar="role=fichier")
    a = cli.parse_args()
    require(re.fullmatch("[a-z][a-z0-9-]{0,55}", a.nom) and
            not re.fullmatch("con|prn|aux|nul|com[0-9]|lpt[0-9]", a.nom), "Nom d’essai invalide.")
    folder = BASE / a.nom
    journal = folder / "journal"
    require(journal.resolve() == journal, "Le journal doit rester dans l’essai.")
    files = sorted(journal.glob("*.json"))
    op = a.operation
    if op == "ouvrir":
        require(not folder.exists() or (journal.is_dir() and not files), "Essai existant. Consulter etat.")
        journal.mkdir(parents=True, exist_ok=True)
        state = dict(nom=a.nom, revision=0, etape="plan", statut="preparer")
    else:
        require(files, "Journal vide. Relancer ouvrir avec le même nom.")
        require(files[-1].name == f"{len(files):06d}.json", "Journal incomplet.")
        try:
            state = json.loads(files[-1].read_text(encoding="utf-8"))
        except ValueError:
            state = None
        require(isinstance(state, dict) and {"nom", "revision", "etape", "statut"} <= state.keys(),
                "Journal illisible : " + files[-1].name + ". Conserver ce fichier et relire le précédent.")
        require(state["nom"] == a.nom and state["revision"] == len(files), "Journal incohérent.")
    stage = state["etape"]
    if op != "etat":
        require(a.note.strip(), "Note vide.")
        if op != "ouvrir":
            require(state["revision"] == a.revision, "Révision périmée. Consulter etat.")
        status = state["statut"]
        if op in ("montrer", "livrer"):
            require(status == "preparer" and (op == "livrer") == (stage == "livraison"),
                    "Étape incompatible ou réponse attendue.")
            state["pieces"] = evidence(folder, stage, a.piece)
            state["statut"] = "livre" if op == "livrer" else "attendre"
        if op == "repondre":
            require(status == "attendre", "Aucune proposition en attente.")
            if a.decision == "valider":
                pieces = state["pieces"]
                check = evidence(folder, stage, [k+"="+v["fichier"] for k,v in pieces.items()])
                require(check == pieces, "Présentation modifiée. Présenter la correction.")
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
