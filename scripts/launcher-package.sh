#!/bin/sh
# RecompLauncher release zip (1.5.6+): TheTeenyRecomp-v<ver>-Windows-x64.zip with recomplauncher.json at the top.
# Holds no game files: the prepare step (TheTeenyRecomp.exe --prepare) builds them from the player's APK/OBB.
# usage: sh scripts/launcher-package.sh <version>   (after setup/build-setup.sh and scripts/github-package.sh)
set -e
cd "$(dirname "$0")/.."
V=${1:?version}; OUT=dist/launcher-v$V; R=$OUT/root
rm -rf "$OUT"; mkdir -p "$R"
cp setup/TheTeenyRecomp.exe setup/recomplauncher.json dist/github-release/shell.zip "$R/"
# start.program must be in the release: the player exe and UnityPlayer.dll from shell.zip's player/ (ours, no game data)
unzip -q -j dist/github-release/shell.zip player/TeenyTitans.exe player/UnityPlayer.dll -d "$R"
python -c "import json,sys; json.load(open(sys.argv[1],encoding='utf8'))" "$R/recomplauncher.json"
powershell -NoProfile -Command "Compress-Archive -Path '$(cygpath -w "$R")\\*' -DestinationPath '$(cygpath -w "$OUT")\\TheTeenyRecomp-v$V-Windows-x64.zip' -Force"
ls -la "$OUT"/*.zip; unzip -l "$OUT"/*.zip
