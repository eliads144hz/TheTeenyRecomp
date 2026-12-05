"""Setup recipe inventory (PLANO 10.4a): compares a clean AssetRipper export with our Unity project.
usage: python scripts/recipe_diff.py <raw ExportedProject> <our ExportedProject> <out.tsv>
Writes one row per difference: kind (added/removed/changed), area, path. Folder .meta files are
skipped (Unity regenerates them). AssetRipper picks new GUIDs and timeCreated on every export, so raw
GUIDs are mapped to ours by asset path before comparing (the setup must apply the same map)."""
import os, re, sys
from collections import Counter

GUID = re.compile(rb"[0-9a-f]{32}")
TIME = re.compile(rb"^timeCreated: [0-9]+\r?\n", re.M)

def files(root):
    out = {}
    for top in ("Assets", "ProjectSettings"):
        for d, _, fs in os.walk(os.path.join(root, top)):
            for f in fs:
                p = os.path.relpath(os.path.join(d, f), root).replace("\\", "/")
                if p.endswith(".meta") and os.path.isdir(os.path.join(root, p[:-5])):
                    continue
                out[p] = os.path.join(d, f)
    return out

def guid_of(meta):
    m = re.search(rb"^guid: ([0-9a-f]{32})", open(meta, "rb").read(), re.M)
    return m.group(1) if m else None

def norm(data, gmap):
    return GUID.sub(lambda m: gmap.get(m.group(0), m.group(0)), TIME.sub(b"", data))

def same(a, b, gmap):
    da, db = open(a, "rb").read(), open(b, "rb").read()
    if da == db:
        return True
    if b"\x00" in da[:8000]:
        return False
    return norm(da, gmap) == norm(db, {})

def area(p):
    if "/Scripts/" in p or p.startswith("Assets/Plugins/") or p.startswith("Assets/Editor/"):
        return "code"
    if p.startswith("ProjectSettings/"):
        return "settings"
    meta = p.endswith(".meta")
    return os.path.splitext(p[:-5] if meta else p)[1].lstrip(".") + (".meta" if meta else "")

if __name__ == "__main__":
    raw, ours, out = sys.argv[1:4]
    R, O = files(raw), files(ours)
    rows = [("removed", p) for p in R if p not in O] + [("added", p) for p in O if p not in R]
    gmap = {}
    for p in R:
        if p.endswith(".meta") and p in O:
            g1, g2 = guid_of(R[p]), guid_of(O[p])
            if g1 and g2:
                gmap[g1] = g2
    rows += [("changed", p) for p in R if p in O and not same(R[p], O[p], gmap)]
    rows.sort(key=lambda r: (area(r[1]), r[0], r[1]))
    with open(out, "w", encoding="utf-8") as f:
        f.write("kind\tarea\tpath\n")
        for k, p in rows:
            f.write("%s\t%s\t%s\n" % (k, area(p), p))
    for (k, a), n in sorted(Counter((k, area(p)) for k, p in rows).items(), key=lambda x: -x[1]):
        print(n, k, a)
    assert norm(b"guid: " + b"a" * 32 + b"\ntimeCreated: 5\n", {b"a" * 32: b"b" * 32}) == b"guid: " + b"b" * 32 + b"\n"
