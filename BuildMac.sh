#!/bin/bash
# Run with bash BuildMac.sh from Terminal on the Mac.
set -euo pipefail
cd "$(dirname "$0")"
project="$PWD/MosquitoMan.uproject"
engine="${UE58:-/Users/Shared/Epic Games/UE_5.8}/Engine"
builder="$engine/Build/BatchFiles/Mac/Build.sh"
editor="$engine/Binaries/Mac/UnrealEditor.app/Contents/MacOS/UnrealEditor"
if [[ ! -f "$builder" || ! -x "$editor" ]]; then
  echo "Unreal Engine 5.8 for Mac is required. Set UE58 to the path containing Engine." >&2
  exit 1
fi
xcrun --find clang >/dev/null
xcrun --find metal >/dev/null
/bin/bash "$builder" MosquitoManEditor Mac Development "-Project=$project" -WaitMutex
exec "$editor" "$project" -game -windowed -ResX=1600 -ResY=1000
