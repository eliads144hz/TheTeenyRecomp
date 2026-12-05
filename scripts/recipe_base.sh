#!/bin/sh
# Builds a setup base (PLANO 10.4b) from Android packages, the same way Setup.exe does: extract assets/ and lib/,
# AssetRipper export, one Unity 2017.4 import. The camada is then made against <out>/ExportedProject.
# usage: scripts/recipe_base.sh <out dir> <apk> [<obb or zip:inner.obb>]
P="$(cd "$(dirname "$0")/.." && pwd)"
OUT="$1"; APK="$2"; OBB="$3"
UNITY="/d/outras coisas/Programas/Unity/Editor/Unity.exe"
set -e
# the extraction lives beside OUT: the AssetRipper export wipes OUT, and audio .resource files are read during the export
X="$OUT-apk"; rm -rf "$OUT" "$X"; mkdir -p "$OUT" "$X/apk"
python -I - "$X/apk" "$APK" "$OBB" <<'EOF'
import io, sys, zipfile
out = sys.argv[1]
for spec in sys.argv[2:]:
    if not spec:
        continue
    if ".zip:" in spec:  # an OBB inside the archive.org zip
        outer, inner = spec.split(".zip:", 1)
        z = zipfile.ZipFile(io.BytesIO(zipfile.ZipFile(outer + ".zip").read(inner)))
    else:
        z = zipfile.ZipFile(spec)
    names = [n for n in z.namelist() if n.startswith(("assets/", "lib/")) and not n.endswith("/")]
    for n in names:
        z.extract(n, out)
    print(spec, len(names), "files")
EOF
PORT=8996
"$P/tools/assetripper/AssetRipper.GUI.Free.exe" --headless --port $PORT --log-path "$(cygpath -w "$X/assetripper.log")" &
RIP=$!
until curl -s -o /dev/null "http://127.0.0.1:$PORT/"; do sleep 2; done
curl -s -m 3600 -X POST --data-urlencode "Path=$(cygpath -w "$X/apk")" "http://127.0.0.1:$PORT/LoadFolder" -o /dev/null -w "load %{http_code}\n"
curl -s -m 7200 -X POST --data-urlencode "Path=$(cygpath -w "$OUT")" "http://127.0.0.1:$PORT/Export/UnityProject" -o /dev/null -w "export %{http_code}\n"
kill $RIP 2>/dev/null || true
powershell -NoProfile -Command "Get-Process AssetRipper.GUI.Free -EA 0 | ? { \$_.Path -like '*MiniTitas\\tools\\assetripper*' } | Stop-Process -Force" || true
test -d "$OUT/ExportedProject/Assets"
mv "$X/assetripper.log" "$OUT/"; rm -rf "$X"
grep -q "hasn.t been found" "$OUT/assetripper.log" && { echo "AssetRipper missed resource files (no audio)"; exit 1; }
set +e
"$UNITY" -batchmode -quit -projectPath "$(cygpath -w "$OUT/ExportedProject")" -logFile "$(cygpath -w "$OUT/unity-import.log")"
echo "unity import exit $? (1 is expected: the raw scripts do not compile)"
