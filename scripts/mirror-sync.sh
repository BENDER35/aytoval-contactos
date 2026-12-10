#!/usr/bin/env bash
# Sincronización bidireccional entre GitHub (origin) y GitLab (gitlab).
# Uso: ./scripts/mirror-sync.sh
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

GITHUB_REMOTE="${GITHUB_REMOTE:-origin}"
GITLAB_REMOTE="${GITLAB_REMOTE:-gitlab}"
BRANCH="${BRANCH:-master}"

echo "==============================================="
echo "  aytoval Contactos — sincronización espejo"
echo "==============================================="

for r in "$GITHUB_REMOTE" "$GITLAB_REMOTE"; do
  if ! git remote get-url "$r" >/dev/null 2>&1; then
    echo "ERROR: no existe el remoto '$r'." >&2
    exit 1
  fi
done

echo "-> Descargando referencias..."
git fetch --prune "$GITHUB_REMOTE" "$BRANCH" || { echo "ERROR: fallo al descargar de $GITHUB_REMOTE"; exit 1; }
git fetch --prune "$GITLAB_REMOTE" "$BRANCH" || { echo "ERROR: fallo al descargar de $GITLAB_REMOTE"; exit 1; }

GH="$(git rev-parse "$GITHUB_REMOTE/$BRANCH")"
GL="$(git rev-parse "$GITLAB_REMOTE/$BRANCH")"
LOCAL="$(git rev-parse HEAD)"

echo "  GitHub ($GITHUB_REMOTE): $GH"
echo "  GitLab ($GITLAB_REMOTE): $GL"
echo "  Local:                   $LOCAL"

# Integra cualquier cambio remoto que aún no esté en local.
for remote in "$GITLAB_REMOTE" "$GITHUB_REMOTE"; do
  ref="$remote/$BRANCH"
  if ! git merge-base --is-ancestor "$ref" HEAD; then
    echo "-> Integrando cambios de $remote..."
    if ! git merge --no-edit "$ref"; then
      echo "ERROR: conflicto al integrar $remote. Resuélvelo y vuelve a ejecutar." >&2
      exit 1
    fi
  fi
done

echo "-> Publicando en GitHub..."
git push "$GITHUB_REMOTE" "$BRANCH"

echo "-> Publicando en GitLab..."
git push "$GITLAB_REMOTE" "$BRANCH"

echo ""
echo "Sincronización completada."
git log --oneline -3
