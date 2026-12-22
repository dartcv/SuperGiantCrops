#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
MOD_NAME="SuperGiantCrops"
VERSION="1.0.0"
export DOTNET_ROOT="${DOTNET_ROOT:-/root/.dotnet}"
export PATH="$DOTNET_ROOT:$PATH"
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_NOLOGO=1
export DOTNET_ROLL_FORWARD=Major

cd "$ROOT/SuperGiantCrops"
dotnet build -c Release "$@"

mkdir -p "$ROOT/dist"
cp -f "$ROOT/SuperGiantCrops/bin/Release/net6.0/${MOD_NAME} ${VERSION}.zip" "$ROOT/dist/"
echo "Copied release zip to $ROOT/dist/${MOD_NAME} ${VERSION}.zip"
