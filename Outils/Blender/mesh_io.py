"""Portable reader for the MAL1/MAO1 rigid-piece interchange. Python 3.10+."""
import argparse
import hashlib
import json
import math
import os
from pathlib import Path
import struct


def sha(path):
    with Path(path).open("rb") as f:
        digest = hashlib.sha256()
        for b in iter(lambda: f.read(1048576), b""):
            digest.update(b)
        return digest.hexdigest()


def require(ok, message):
    if not ok:
        raise ValueError(message)


def block(f, size):
    require(0 <= size <= os.fstat(f.fileno()).st_size - f.tell(), "Truncated data")
    b = f.read(size)
    require(len(b) == size, "Truncated data")
    return b


def parts(path):
    with Path(path).open("rb") as f:
        require(block(f, 4) == b"MAL1", "Expected geometry MAL1")
        index = 0
        while h := f.read(12):
            require(len(h) == 12, "Truncated piece header")
            key, n, ni = struct.unpack("<iii", h)
            index += 1
            require(n > 2 and ni > 0 and ni % 3 == 0, f"Piece {index} has invalid counts")
            vertices = list(struct.iter_unpack("<6f", block(f, n * 24)))
            require(all(math.isfinite(t) for v in vertices for t in v), "Nonfinite vertex")
            triangles = list(struct.iter_unpack("<3i", block(f, ni * 4)))
            require(all(0 <= i < n for tri in triangles for i in tri), "Index outside mesh")
            yield index, key, vertices, triangles
        require(index > 0, "Missing pieces")


def verify(geometry, ao, receipt=None):
    table = []
    with Path(ao).open("rb") as f:
        require(block(f, 4) == b"MAO1", "Expected occlusion MAO1")
        for index, key, verts, tris in parts(geometry):
            k, size = struct.unpack("<ii", block(f, 8))
            require((k, size) == (key, len(verts)), f"Piece {index} mismatch")
            values = block(f, size)
            table.append(dict(part=index, key=key, vertices=size, triangles=len(tris),
                              minimum=min(values), maximum=max(values),
                              mean=round(sum(values) / size, 3)))
        require(not f.read(1), "Trailing AO data")
    result = dict(geometry_sha256=sha(geometry), ao_sha256=sha(ao),
                  vertex_count=sum(p["vertices"] for p in table), parts=table)
    if receipt:
        saved = json.loads(Path(receipt).read_text(encoding="utf-8"))
        for key in ("geometry_sha256", "ao_sha256"):
            require(saved[key] == result[key], f"Stale bake or different input ({key})")
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("geometry", type=Path)
    parser.add_argument("occlusion", type=Path)
    parser.add_argument("--receipt", type=Path, help="Original receipt written at bake time")
    args = parser.parse_args()
    result = verify(args.geometry, args.occlusion, args.receipt)
    result["check"] = "bake hashes and table" if args.receipt else "table only"
    print(json.dumps(result, indent=2))
