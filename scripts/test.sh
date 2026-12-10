#!/usr/bin/env bash
# Batería de pruebas funcionales para las versiones .NET y Java.
set -uo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

PASS=0
FAIL=0
FAILED=()

ok()   { PASS=$((PASS+1)); printf "  \033[32mOK\033[0m   %s\n" "$1"; }
bad()  { FAIL=$((FAIL+1)); FAILED+=("$1"); printf "  \033[31mFAIL\033[0m %s\n" "$1"; }

check_contains() { # desc, output, needle
  if grep -qF -- "$3" <<<"$2"; then ok "$1"; else bad "$1 (no contiene: $3)"; fi
}
check_not_contains() {
  if grep -qF -- "$3" <<<"$2"; then bad "$1 (contiene: $3)"; else ok "$1"; fi
}
check_eq() {
  if [ "$2" = "$3" ]; then ok "$1"; else bad "$1 (esperado '$3', obtenido '$2')"; fi
}

echo "==> Compilando Java"
./java/build.sh >/dev/null || { echo "No se pudo compilar Java"; exit 1; }
echo "==> Compilando .NET (local)"
dotnet build dotnet/aytovalContactos.csproj -c Release >/dev/null 2>&1 || { echo "No se pudo compilar .NET"; exit 1; }

run_net()  { dotnet dotnet/bin/Release/net10.0/aytovalContactos.dll "$@" 2>/dev/null; }
run_java() { java -jar java/build/aytovalContactos.jar "$@" 2>/dev/null; }

for impl in net java; do
  echo ""
  echo "===== Implementación: $impl ====="
  if [ "$impl" = net ]; then RUN=run_net; else RUN=run_java; fi

  out=$($RUN search sac)
  check_contains "$impl: search sac" "$out" "sac-ayuntamiento"

  out=$($RUN search malaga)
  check_contains "$impl: búsqueda sin acentos (malaga)" "$out" "casa-mujer"

  out=$($RUN search zzzz)
  check_contains "$impl: resultado vacío" "$out" "No se han encontrado resultados."

  out=$($RUN search cultura --district Norte)
  check_contains "$impl: filtro por distrito" "$out" "concejalia-cultura"

  out=$($RUN people --party PSOE)
  check_contains "$impl: people PSOE" "$out" "angel-sanchez"
  check_contains "$impl: people PSOE (9)" "$out" "edith-cervantes"

  out=$($RUN person rocio-garcia)
  check_contains "$impl: person alcaldesa email" "$out" "rgarciaa@aytoval.org"
  check_contains "$impl: person alcaldesa alcaldia" "$out" "alcaldia@aytoval.org"

  out=$($RUN show policia-central)
  check_contains "$impl: show policía teléfono" "$out" "+34 91 654 41 00"

  out=$($RUN stats)
  check_contains "$impl: stats contactos" "$out" "82 contactos"
  check_contains "$impl: stats personas" "$out" "27 personas"

  out=$($RUN sources)
  check_contains "$impl: sources url" "$out" "https://www.aytoval.org"

  out=$($RUN search atencion --lang en)
  check_contains "$impl: idioma inglés" "$out" "Name"

  out=$($RUN search cultura --lang eu)
  check_contains "$impl: idioma euskera" "$out" "Izena"

  out=$($RUN search cultura --lang ast)
  check_contains "$impl: idioma asturiano" "$out" "Nome"

  # JSON válido y número de resultados
  json=$($RUN search sac --json)
  n=$(python3 -c 'import json,sys; print(len(json.load(sys.stdin)))' <<<"$json" 2>/dev/null || echo err)
  check_eq "$impl: JSON válido (4 resultados)" "$n" "4"

  json=$($RUN list --limit 3 --json)
  n=$(python3 -c 'import json,sys; print(len(json.load(sys.stdin)))' <<<"$json" 2>/dev/null || echo err)
  check_eq "$impl: --limit en JSON" "$n" "3"

  json=$($RUN list --district Urbanizaciones --json)
  n=$(python3 -c 'import json,sys; d=json.load(sys.stdin); print(sum(1 for x in d if x["district"]!="Urbanizaciones"))' <<<"$json" 2>/dev/null || echo err)
  check_eq "$impl: filtro distrito Urbanizaciones" "$n" "0"

  # CSV
  csv=$($RUN list --category Seguridad --csv)
  header=$(head -1 <<<"$csv")
  check_eq "$impl: cabecera CSV" "$header" "id,name,category,district,address,postal_code,city,phone,phone2,email,email2,web,hours,responsible,description,source"
  lines=$(wc -l <<<"$csv")
  check_eq "$impl: CSV 10 contactos de Seguridad" "$lines" "11"

  # ID inexistente
  $RUN show no-existe >/dev/null
  rc=$?
  check_eq "$impl: ID inexistente devuelve error" "$rc" "3"
done

echo ""
echo "=================================================="
echo "  Resultado: $PASS correctas, $FAIL fallidas"
echo "=================================================="
if [ "$FAIL" -ne 0 ]; then
  printf 'Fallidas:\n'
  printf '  - %s\n' "${FAILED[@]}"
  exit 1
fi
