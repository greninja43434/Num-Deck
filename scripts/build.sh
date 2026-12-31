#!/usr/bin/env bash
# Builds NumDeck.exe (self-contained, single file) and "Num Deck Setup.exe".
# Requires: .NET 8 SDK (or newer with .NET 8 targeting packs) and NSIS 3 (makensis).
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
DOTNET="${DOTNET:-dotnet}"
MAKENSIS="${MAKENSIS:-makensis}"

PUBLISH_DIR="$ROOT/dist/publish"
OUT_FILE="$ROOT/dist/Num Deck Setup.exe"

echo "==> Publishing Num Deck for Windows (win-x64, self-contained)"
rm -rf "$PUBLISH_DIR"
mkdir -p "$ROOT/dist"
"$DOTNET" publish "$ROOT/src/NumDeck/NumDeck.csproj" \
  -c Release \
  -r win-x64 \
  --self-contained true \
  -p:EnableWindowsTargeting=true \
  -p:PublishSingleFile=true \
  -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:DebugType=none \
  -p:DebugSymbols=false \
  -o "$PUBLISH_DIR"

echo "==> Building installer"
rm -f "$OUT_FILE"
"$MAKENSIS" -V2 \
  -DSOURCE_EXE="$PUBLISH_DIR/NumDeck.exe" \
  -DICON_PATH="$ROOT/installer/NumDeck.ico" \
  -DOUTFILE="$OUT_FILE" \
  "$ROOT/installer/NumDeck.nsi"

echo "==> Done"
ls -lh "$OUT_FILE" "$PUBLISH_DIR/NumDeck.exe"
