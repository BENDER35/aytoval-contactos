# Guía didáutica — Alcobendas Contactos

Esta guía esplica, pasu a pasu y ensin conocimientos previos de programación,
cómo instalar, usar, anovar y compilar **Alcobendas Contactos**, el buscador de
contactos y persones de referencia del Ayuntamientu d'Alcobendas.

> Documentación rellacionada: [README n'asturianu](README.ast.md) ·
> [Español](../README.md) · [English](README.en.md) · [Euskera](README.eu.md)

---

## 1. ¿Pa qué sirve esta ferramienta?

Imaxina que necesites llamar al Serviciu d'Atención Ciudadana (SAC) pero nun
recuerdes el so horariu, o que quies escribir a la conceyala de Cultura y nun
sabes cuál ye'l so corréu. Con Alcobendas Contactos basta un comandu:

```bash
alcobendas search sac
alcobendas people --party PSOE
```

La ferramienta respuende al intre, ensin abrir el navegador y ensin conexón a
internet, porque los datos oficiales van guardaos dientro del propiu programa.

### A quién va dirixida

- **Ciudadanía**: pa llocalizar teléfonos, correos, direiciones y horarios.
- **Asociaciones y colectivos**: pa contactar con árees municipales.
- **Periodistes**: pa verificar cargos y fontes oficiales.
- **Empreses**: pa llocalizar los departamentos de llicencies, emplegu o
  consumu.
- **Personal municipal y docentes**: como material d'exemplu y de consulta.

### ¿Qué contién?

| Bloque | Cantidá | Exemplu |
|---|---|---|
| Contactos municipales | 82 | SAC, Policía Llocal, Casa de la Muyer, OMIC |
| Conceyales (2023–2027) | 27 | Alcaldesa, conceyalíes, portavoces |
| Fontes oficiales | 38 | Páxines de `alcobendas.org` |

---

## 2. Cómo ta construyida

El proyectu tien dos implementaciones independientes que dan el mesmu
resultáu:

```
                 ┌─────────────────────────┐
                 │   data/*.csv (oficial)  │
                 └────────────┬────────────┘
                              │ incrustaos al compilar
              ┌───────────────┴───────────────┐
              │                               │
    ┌─────────▼─────────┐          ┌──────────▼──────────┐
    │  .NET 10 (Windows)│          │  Java 17 (Linux)    │
    │ AlcobendasContactos│         │ AlcobendasContactos │
    │      .exe         │          │       .jar          │
    └───────────────────┘          └─────────────────────┘
```

- Los **datos** son tres ficheros CSV: `contacts.csv`, `people.csv` y
  `sources.csv`.
- La versión **Windows** compílase con .NET 10 nun únicu `.exe` autoconteníu:
  nun hai qu'instalar nada.
- La versión **Linux/macOS** compílase con Java 17 y empaquétase nun `.jar`
  executable.
- Al compilar, los CSV **incrústense** nel binariu. Por eso funciona ensin
  internet y ensin ficheros esternos.

---

## 3. Instalación en Windows

1. Descarga'l ZIP de la última versión y descomprímelu.
2. Abre la carpeta `windows`.
3. Fai clic derechu nuna zona balera y escueyi **Abrir en Terminal** (o
   **Abrir ventana de PowerShell equí**).
4. Comprueba que funciona:

```bat
AlcobendasContactos.exe --help
```

Deberíes ver la llista de comandos. Si apaecen caráuteres raros en llugar
d'acentos, executa primero:

```bat
chcp 65001
```

> **Conseyu:** pues copiar `AlcobendasContactos.exe` a cualquier carpeta o
> inclusive a un llápiz USB. Ye un únicu ficheru autosuficiente.

---

## 4. Instalación en Linux o macOS

1. Comprueba que tienes Java 17 o superior:

```bash
java -version
```

Si nun lu tienes:

```bash
# Debian / Ubuntu
sudo apt install openjdk-17-jre

# Fedora
sudo dnf install java-17-openjdk

# macOS con Homebrew
brew install openjdk@17
```

2. Entra na carpeta `linux` y da permisos al llanzador:

```bash
chmod +x alcobendas
```

3. Pruébalo:

```bash
./alcobendas --help
```

Tamién pues executar el JAR directamente:

```bash
java -jar AlcobendasContactos.jar --help
```

---

## 5. Primeros pasos

### 5.1 Ver l'ayuda

```bash
alcobendas --help
```

L'ayuda ta disponible en cuatro llingües:

```bash
alcobendas --help --lang es
alcobendas --help --lang en
alcobendas --help --lang eu
alcobendas --help --lang ast
```

### 5.2 Guetar

La gueta percuerre **tolos campos** (nome, categoría, distritu, direición,
teléfonos, correos, horariu, responsable y descripción):

```bash
alcobendas search sac
alcobendas search cultura
alcobendas search "bienestar social"
```

Pues combinar delles pallabres: amuésense los contactos que les contienen
**toes**.

```bash
alcobendas search cultura norte
```

### 5.3 Llistar y filtrar

```bash
alcobendas list
alcobendas list --category Seguridad
alcobendas list --district Urbanizaciones
alcobendas list --category Cultura --district Norte
```

### 5.4 Ver una ficha completa

Cada contactu tien un identificador (`id`) qu'apaez na primer columna:

```bash
alcobendas show policia-central
alcobendas show casa-mujer
```

### 5.5 Persones de la corporación

```bash
alcobendas people
alcobendas people --party PSOE
alcobendas people --area Personas
alcobendas person rocio-garcia
```

### 5.6 Fontes y estadístiques

```bash
alcobendas sources
alcobendas stats
```

### 5.7 Comprobar les fontes en llinia

Si tienes internet, esti comandu visita cada URL oficial y avisa si dalguna
dexó de responder:

```bash
alcobendas check-sources
```

> Puede tardar unos segundos: comprueba 38 páxines con 4 peticiones en
> paralelu.

---

## 6. La gueta nun distingue acentos

Esto ye perútil cuando s'escribe aína:

```bash
alcobendas search malaga     # alcuentra "Málaga"
alcobendas search atencion   # alcuentra "Atención"
alcobendas search policia    # alcuentra "Policía"
```

Funciona igual con mayúscules y minúscules. Prueba:

```bash
alcobendas search MÁLAGA
alcobendas search mAlAgA
```

Los tres comandos devuelven exactamente lo mesmo.

---

## 7. Formatos de salida

### Tabla (por defeutu)

Pensada pa lleer na consola. Namás amuesa les columnes esenciales.

### JSON

Ideal pa programar o integrar n'otra aplicación:

```bash
alcobendas search sac --json
alcobendas people --party PSOE --json
alcobendas stats --json
```

Exemplu d'usu con `jq` pa quedate namás colos nomes:

```bash
alcobendas list --json | jq -r '.[].name'
```

### CSV

Perfeutu pa Excel o LibreOffice:

```bash
alcobendas list --csv > contactos.csv
alcobendas list --category Seguridad --csv > seguridad.csv
```

N'Excel: **Datos → Obtener datos → Dende testu/CSV** y escueyi UTF-8 pa que
los acentos se vean bien.

---

## 8. Llendar resultaos

```bash
alcobendas list --limit 5
alcobendas search cultura --limit 3
```

Mui útil dientro de scripts o cuando namás quies una güeyada rápida.

---

## 9. Usar datos anovaos ensin recompilar

Los datos van incrustaos, pero pues sustituilos por otros CSV esternos con
`--data-dir`:

```bash
alcobendas list --data-dir ./data
```

Debes tener nesa carpeta los tres ficheros col mesmu nome y columnes:

- `contacts.csv`
- `people.csv`
- `sources.csv`

Asina pues correxir un teléfonu o amestar un contactu ensin tocar el códigu.

---

## 10. Compilar dende'l códigu fonte

### Requisitos

- .NET SDK 10 (pa Windows)
- JDK 17 o superior (pa Java)
- `zip` (pal paquete de publicación)

### Compilar too

```bash
./scripts/build.sh
```

El script fai tres coses:

1. Compila Java y xenera `dist/linux/AlcobendasContactos.jar`.
2. Publica la versión Windows autocontenida en `dist/windows/`.
3. Compila .NET pa pruebes llocales en `dist/dotnet-local/`.

### Executar les pruebes

```bash
./scripts/test.sh
```

La batería compara dambes implementaciones y comprueba guetes, filtros,
acentos, llingües, JSON, CSV y códigos d'error. Debe terminar con
`0 fallidas`.

### Xenerar el ZIP de publicación

```bash
./scripts/package.sh
```

Crea `dist/release/alcobendas-contactos-v1.0.0.zip` coles versiones Windows y
Linux, los datos, la documentación y los checksums SHA-256.

---

## 11. Anovar los datos oficiales

1. Abre la páxina oficial del serviciu n'`alcobendas.org`.
2. Llocaliza el teléfonu, corréu o responsable.
3. Edita'l CSV correspondiente en `data/`.
4. Anova la columna `source` cola URL exacta.
5. Vuelve compilar y executar les pruebes.

> **Importante:** respeta les mayúscules y acentos orixinales; la gueta yá
> s'encarga de normalizalos. Si un campu contién comes, arrodialu con
> comines dobles (`"..."`).

---

## 12. Publicación y espeyu GitHub ↔ GitLab

El proyectu publica en GitHub y replícase en GitLab:

- GitHub: `BENDER35/alcobendas-contact-finder`
- GitLab: `BENDER_5000/alcobendas-contact-finder`

### Espeyu automáticu (GitHub → GitLab)

Cada push a `master` dispara `.github/workflows/mirror.yml`, qu'unvia'l códigu
a GitLab usando'l secretu `GITLAB_TOKEN`.

### Espeyu manual bidireccional

```bash
./scripts/mirror-sync.sh
```

El script descarga dambos remotos, integra los cambios que falten y publica en
los dos. Si hai conflictu, detiénse y pídete resolvelu a mano.

---

## 13. Solución de problemes

| Síntoma | Causa probable | Solución |
|---|---|---|
| `java: command not found` | Nun hai JRE instaláu | Instala OpenJDK 17+ |
| `Permission denied` en Linux | Falta permisu d'execución | `chmod +x alcobendas` |
| Acentos raros en Windows | Consola ensin UTF-8 | `chcp 65001` |
| `Nun s'atoparon resultaos` | Términu inexistente | Prueba otra pallabra o `list` |
| `check-sources` falla | Ensin internet o web cayida | Revisa la conexón o la URL |
| JSON inválidu tres editar CSV | Comines mal zarraes | Revisa'l CSV y vuelve compilar |

---

## 14. Glosariu

- **SAC**: Serviciu d'Atención Ciudadana.
- **OMIC**: Oficina Municipal d'Información al Consumidor.
- **SAV**: Serviciu d'Asistencia a la Víctima.
- **CSV**: ficheru de testu con valores separtaos por comes.
- **JSON**: formatu de datos estructuráu, mui usáu en programación.
- **JAR**: paquete executable de Java.
- **Autoconteníu**: que nun necesita instalar nada más pa funcionar.

---

## 15. Exercicios propuestos

1. Llocaliza'l teléfonu de la Casa de la Muyer.
2. Averigua cuántos conceyales tien el PSOE.
3. Esporta tolos contactos de Seguridá a CSV y ábrelos n'Excel.
4. Gueta `policia` y comprueba qu'apaecen les tres sedes.
5. Amuesa la ficha de l'alcaldesa en JSON.
6. Camuda la llingua de l'ayuda a eusquera y a asturianu.
7. Executa `stats` y llocaliza la categoría con más contactos.
8. Comprueba les fontes con `check-sources` y anota cuántes respuenden.

---

## 16. Bones práctiques y privacidá

- Usa los datos namás pa fines llexítimos d'información y contautu.
- Nun faigas unvíos masivos de corréu non solicitaos.
- Cita la fonte oficial cuando publiques un datu.
- Si detects un error, correxi'l CSV y anova la URL d'orixe.
- Esti proyectu **nun ye oficial** del Ayuntamientu: ye una ferramienta
  independiente sobre información público.

---

## 17. Llicencia

MIT. Pues usar, copiar, modificar y distribuir el proyectu citando la
llicencia orixinal. Consulta [LICENSE](../LICENSE).
