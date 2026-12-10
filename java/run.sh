#!/usr/bin/env bash
# Lanza la versión Java. Compila automáticamente si aún no existe el JAR.
set -euo pipefail
DIR="$(cd "$(dirname "$0")" && pwd)"
JAR="$DIR/build/AytovalContactos.jar"
if [ ! -f "$JAR" ]; then
  "$DIR/build.sh" >&2
fi
exec java -jar "$JAR" "$@"
