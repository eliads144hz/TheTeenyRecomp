"""Setup layer (PLANO 10.4a/10.4c).
make:  python scripts/recipe_layer.py make <our project> <camada dir> <imported base> [<imported base> ...]
apply: python scripts/recipe_layer.py apply <imported base copy> <camada dir>
The base is a clean AssetRipper export after one Unity 2017.4 import (Unity rewrites many assets on import,
so patches against the raw export would carry whole game files). The layer holds:
  guidmap.tsv  asset path -> our GUID (AssetRipper picks new GUIDs on each export)
  files/       files that are ours (code, shaders, settings, editor build script)
  patches/     <path>.json: line edits [[start, end, [new lines]]] over the base file, with sha256 of both sides
  layer.json   renames, deletions, copies from the APK, and the list of patches
Nothing of the game is copied whole; patches hold only the changed lines."""
import difflib, hashlib, json, os, re, shutil, sys

sys.path.insert(0, os.path.dirname(__file__))
from recipe_diff import files, guid_of, norm, GUID, TIME

OURS = ("code", "settings", "shader")  # whole files we wrote
RENAMES = {"_ABILS_CHIPS_ACHVS_LDBS": "_ABILS,CHIPS,ACHVS,LDBS", "_MENUS_GUI": "_MENUS,GUI", "_NPCS_FIGS": "_NPCS,FIGS"}
APK_COPIES = {"assets/Videos/" + v: "Assets/StreamingAssets/Videos/" + v
              for v in ("TTG_cinematic_intro.mp4", "loader_cartoonnetwork.mp4", "loader_grumpyface.mp4")}
APK_COPIES["res/drawable-xxxhdpi-v4/app_icon.png"] = "Assets/PortAssets/game-icon.png"  # the game's icon: never in the layer

def sha(b):
    return hashlib.sha256(b).hexdigest()

def area(p):
    from recipe_diff import area as a
    x = a(p)
    return "shader" if x.startswith("shader") else x

def renamed(p):
    for a, b in RENAMES.items():
        if "/languages/" in p and a in p:
            return p.replace(a, b)
    return p

def make(ours, out, bases):
    """One layer for several bases (original APK+OBB, recomp 12/11, recomp 24/11): a file that differs between
    bases gets one patch variant per base; apply picks the variant whose base SHA-256 matches."""
    O = files(ours)
    shutil.rmtree(out, ignore_errors=True)
    os.makedirs(out)
    with open(os.path.join(out, "guidmap.tsv"), "w", encoding="utf-8") as f:
        for p in sorted(O):
            if p.endswith(".meta"):
                g = guid_of(O[p])
                if g:
                    f.write("%s\t%s\n" % (p[:-5], g.decode()))
    layer = {"renames": RENAMES, "apk_copies": APK_COPIES, "delete": [], "patches": [], "files": []}
    variants, delete, absent = {}, set(), set()
    for base in bases:
        B = files(base)
        gmap = {}
        for p in B:
            q = renamed(p)
            if p.endswith(".meta") and q in O:
                g1, g2 = guid_of(B[p]), guid_of(O[q])
                if g1 and g2:
                    gmap[g1] = g2
        base_after = {renamed(p): p for p in B}
        delete |= {p for p in base_after if p not in O}
        for n, p in enumerate(sorted(O)):
            if n % 2000 == 0:  # progress: nothing else prints until the end
                print("base %d/%d: %d/%d files (%d%%)" % (bases.index(base) + 1, len(bases), n, len(O), 100 * n // len(O)), flush=True)
            if area(p) in OURS:
                continue
            if p not in base_after:
                absent.add(p)
                continue
            a = norm(open(B[base_after[p]], "rb").read(), gmap)
            b = TIME.sub(b"", open(O[p], "rb").read())
            if a == b:
                variants.setdefault(p, {})
                continue
            al, bl = a.splitlines(True), b.splitlines(True)
            ops = [[i1, i2, [l.decode("utf-8", "surrogateescape") for l in bl[j1:j2]]]
                   for tag, i1, i2, j1, j2 in difflib.SequenceMatcher(None, al, bl, autojunk=False).get_opcodes() if tag != "equal"]
            variants.setdefault(p, {})[sha(a)] = {"base": sha(a), "target": sha(b), "ops": ops}
    game_files = []
    for p in sorted(O):
        apk_copy = any(p == v for v in APK_COPIES.values())
        if (area(p) in OURS or p in absent) and not apk_copy:
            if area(p) not in OURS and p in variants:
                game_files.append(p)  # a game file in some base would ship whole in the layer (DMCA)
            dst = os.path.join(out, "files", p)
            os.makedirs(os.path.dirname(dst), exist_ok=True)
            shutil.copyfile(O[p], dst)
            layer["files"].append(p)
        elif variants.get(p):
            if len(variants[p]) < len(bases):  # identical to some base: keep that base as a no-op variant
                h = sha(TIME.sub(b"", open(O[p], "rb").read()))
                variants[p].setdefault(h, {"base": h, "target": h, "ops": []})
            dst = os.path.join(out, "patches", p + ".json")
            os.makedirs(os.path.dirname(dst), exist_ok=True)
            json.dump({"variants": list(variants[p].values())}, open(dst, "w", encoding="utf-8"), ensure_ascii=False)
            layer["patches"].append(p)
    if game_files:
        sys.exit("ERROR: %d game files would be copied whole (a base is missing them, e.g. audio not exported): %s"
                 % (len(game_files), game_files[:10]))
    layer["delete"] = sorted(delete)
    json.dump(layer, open(os.path.join(out, "layer.json"), "w", encoding="utf-8"), indent=1, ensure_ascii=False)
    print("bases", len(bases), "files", len(layer["files"]), "patches", len(layer["patches"]), "delete", len(layer["delete"]))

def apply(proj, layer_dir, apk_files):
    L = json.load(open(os.path.join(layer_dir, "layer.json"), encoding="utf-8"))
    ours = {}
    for line in open(os.path.join(layer_dir, "guidmap.tsv"), encoding="utf-8"):
        p, g = line.rstrip("\n").split("\t")
        ours[p] = g.encode()
    P = files(proj)
    for p in list(P):  # 1. renames
        q = renamed(p)
        if q != p:
            os.replace(P[p], os.path.join(proj, q))
    P = files(proj)
    gmap = {}
    for p in P:  # 2. GUID map raw -> ours, by path
        if p.endswith(".meta") and p[:-5] in ours:
            g = guid_of(P[p])
            if g:
                gmap[g] = ours[p[:-5]]
    for p in P:
        data = open(P[p], "rb").read()
        if b"\x00" not in data[:8000] and (GUID.search(data) or TIME.search(data)):
            n = norm(data, gmap)
            if n != data:
                open(P[p], "wb").write(n)
    for p in L["delete"]:  # 3. deletions
        if os.path.exists(os.path.join(proj, p)):
            os.remove(os.path.join(proj, p))
    for p in L["patches"]:  # 4. line patches, checked on both sides
        f = os.path.join(proj, p)
        a = open(f, "rb").read()
        vs = json.load(open(os.path.join(layer_dir, "patches", p + ".json"), encoding="utf-8"))["variants"]
        d = next((v for v in vs if v["base"] == sha(a)), None)
        assert d, "base differs: " + p
        lines = a.splitlines(True)
        for i1, i2, new in reversed(d["ops"]):
            lines[i1:i2] = [l.encode("utf-8", "surrogateescape") for l in new]
        b = b"".join(lines)
        assert sha(b) == d["target"], "patch result differs: " + p
        open(f, "wb").write(b)
    for p in L["files"]:  # 5. our own files
        dst = os.path.join(proj, p)
        os.makedirs(os.path.dirname(dst), exist_ok=True)
        shutil.copyfile(os.path.join(layer_dir, "files", p), dst)
    for src, dst in L["apk_copies"].items():  # 6. files AssetRipper does not export
        shutil.copyfile(os.path.join(apk_files, src), os.path.join(proj, dst))
    print("applied", len(L["patches"]), "patches,", len(L["files"]), "files")

if __name__ == "__main__":
    if sys.argv[1] == "make":
        make(sys.argv[2], sys.argv[3], sys.argv[4:])
    else:
        apply(*sys.argv[2:5])
