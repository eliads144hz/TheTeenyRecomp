#!/bin/sh
# Builds setup/Setup.exe with the csc of .NET Framework 4.8 (no SDK needed); then self-checks the identification.
# usage: sh setup/build-setup.sh [<file to identify> ...]
cd "$(dirname "$0")"
CSC=/c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe
CONV='..\tools\converter\Convert.cs ..\tools\converter\TexDecode.cs' # the quick install runs the converter in-process
REFS="-r:System.IO.Compression.dll -r:System.IO.Compression.FileSystem.dll -r:System.Web.Extensions.dll -r:System.Windows.Forms.dll -r:System.Drawing.dll"
"$CSC" -nologo -optimize -target:winexe -win32icon:setup.ico -win32manifest:setup.manifest -resource:markers.json,markers.json -resource:logo.png,logo.png $REFS -main:Program -define:SETUP -out:Setup.exe Setup.cs $CONV || exit 1
# SetupRecipe.exe: the full Unity recipe (downloads AssetRipper + Unity); not shipped, it is the profile antivirus heuristics flag
"$CSC" -nologo -optimize -target:winexe -win32icon:setup.ico -win32manifest:setup.manifest -resource:markers.json,markers.json -resource:logo.png,logo.png $REFS -main:Program -define:"SETUP;RECIPE" -out:SetupRecipe.exe Setup.cs $CONV || exit 1
"$CSC" -nologo -target:exe -win32icon:setup.ico -win32manifest:setup.manifest -resource:markers.json,markers.json -resource:logo.png,logo.png $REFS -main:Program -define:SETUP -out:"${TMP:-/tmp}/SetupCheck.exe" Setup.cs $CONV >/dev/null || exit 1
for f in "$@"; do printf '%s: ' "$(basename "$f")"; "${TMP:-/tmp}/SetupCheck.exe" --identify "$(cygpath -w "$f")"; done
cp Setup.exe TheTeenyRecomp.exe # RecompLauncher build: same program, run as its prepare step (--prepare)
ls -la Setup.exe TheTeenyRecomp.exe
