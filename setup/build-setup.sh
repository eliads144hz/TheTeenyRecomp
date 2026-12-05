#!/bin/sh
# Builds setup/Setup.exe with the csc of .NET Framework 4.8 (no SDK needed); then self-checks the identification.
# usage: sh setup/build-setup.sh [<file to identify> ...]
cd "$(dirname "$0")"
CSC=/c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe
REFS="-r:System.IO.Compression.dll -r:System.IO.Compression.FileSystem.dll -r:System.Web.Extensions.dll -r:System.Windows.Forms.dll -r:System.Drawing.dll"
"$CSC" -nologo -optimize -target:winexe -win32icon:setup.ico -win32manifest:setup.manifest -resource:markers.json,markers.json -resource:logo.png,logo.png $REFS -out:Setup.exe Setup.cs || exit 1
"$CSC" -nologo -target:exe -win32icon:setup.ico -win32manifest:setup.manifest -resource:markers.json,markers.json -resource:logo.png,logo.png $REFS -out:"${TMP:-/tmp}/SetupCheck.exe" Setup.cs >/dev/null || exit 1
for f in "$@"; do printf '%s: ' "$(basename "$f")"; "${TMP:-/tmp}/SetupCheck.exe" --identify "$(cygpath -w "$f")"; done
ls -la Setup.exe
