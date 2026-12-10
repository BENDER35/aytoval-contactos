# Alcobendas Contactos

Buscador de contactos y persones de referencia del **Ayuntamientu d'Alcobendas**
(Madrid). Funciona ensin conexón, con datos oficiales verificaos, y ta
disponible pa **Windows (.NET)** y **Linux (Java)**.

> **Llingües de la documentación:** [Español](../README.md) ·
> [English](README.en.md) · [Euskera](README.eu.md) · [Asturianu/Bable](README.ast.md)

---

## ¿Qué ye?

Una ferramienta de llinia de comandos pensada pa ciudadanía, asociaciones,
periodistes, empreses y personal municipal que necesiten alcontrar aína un
teléfonu, un corréu, una direición o un responsable del Ayuntamientu
d'Alcobendas.

Inclúi:

- **82 contactos** entamaos por categoría y distritu: Ayuntamientu, SAC,
  conceyalíes, departamentos, policía, proteición civil, bomberos, cultura,
  deporte, mocedá, muyer, bienestar social, emplegu, consumu, participación,
  urbanismu, facienda y más.
- **27 conceyales** de la corporación 2023–2027, con partíu, cargu, área y
  corréu electrónicu.
- **38 fontes oficiales** enllazaes a `alcobendas.org` pa poder verificar cada
  datu.
- Gueta **ensin distinguir mayúscules nin acentos**.
- Salida en **tabla**, **JSON** y **CSV**.
- Interfaz en **castellán, inglés, eusquera y asturianu (bable)**.
- Funcionamientu **100 % offline** (los datos van incrustaos), con un comandu
  opcional pa comprobar les fontes en llinia.

---

## Requisitos

| Plataforma | Requisitu |
|---|---|
| Windows | Nengunu. `AlcobendasContactos.exe` ye autoconteníu (win-x64). |
| Linux / macOS | Java 17 o superior (`java -version`). |

---

## Instalación y usu rápidu

### Windows

```bat
AlcobendasContactos.exe --help
AlcobendasContactos.exe search sac
```

Tamién pues usar el llanzador `alcobendas.bat`.

### Linux / macOS

```bash
chmod +x alcobendas
./alcobendas --help
./alcobendas search sac
```

Tamién pues executar el JAR directamente:

```bash
java -jar AlcobendasContactos.jar search sac
```

---

## Comandos

| Comandu | Descripción |
|---|---|
| `search <términu>` (`guetar`) | Gueta de testu completu en contactos. |
| `list` (`contactos`) | Llista tolos contactos. |
| `show <id>` (`ver`) | Ficha detallada d'un contactu. |
| `people` (`persones`) | Llista los 27 conceyales. |
| `person <id>` (`persona`) | Ficha d'un conceyal. |
| `sources` (`fontes`) | Fontes oficiales usaes. |
| `stats` (`estadístiques`) | Estadístiques del direutoriu. |
| `check-sources` | Comprueba en llinia les URLs oficiales. |
| `help` (`ayuda`) | Ayuda. |
| `version` | Versión. |

### Opciones

| Opción | Descripción |
|---|---|
| `--lang es\|en\|eu\|ast` | Llingua de la interfaz (por defeutu `es`). |
| `--json` / `--csv` / `--table` | Formatu de salida (por defeutu `table`). |
| `--category <testu>` | Filtra contactos por categoría. |
| `--district <testu>` | Filtra contactos por distritu. |
| `--party <testu>` | Filtra persones por partíu. |
| `--area <testu>` | Filtra persones por área. |
| `--limit <n>` | Llenda'l númberu de resultaos. |
| `--data-dir <camín>` | Carga CSV esternos (contacts, people, sources). |
| `-h, --help` / `-V, --version` | Ayuda / versión. |

---

## Exemplos

```bash
# Too lo rellacionao col SAC
alcobendas search sac

# Cultura namás nel Distritu Norte
alcobendas search cultura --district Norte

# Policía llocal en JSON
alcobendas list --category Seguridad --json

# Ficha de la Policía Llocal (sede central)
alcobendas show policia-central

# Conceyales del PSOE
alcobendas people --party PSOE

# Ficha de l'alcaldesa
alcobendas person rocio-garcia

# Estadístiques
alcobendas stats

# Comprobar les fontes oficiales (necesita internet)
alcobendas check-sources
```

La gueta ignora acentos y mayúscules: `malaga`, `Málaga` y `MÁLAGA` dan el
mesmu resultáu.

---

## Formatos de salida

- **tabla** (por defeutu): lleíble na consola.
- **JSON**: ideal pa integrar n'otres aplicaciones.
- **CSV**: p'abrir n'Excel, LibreOffice o bases de datos.

Exemplu de JSON:

```bash
alcobendas search sac --json
```

Exemplu de CSV:

```bash
alcobendas list --category Seguridad --csv > seguridad.csv
```

---

## Datos y anovación

Los datos tán en `data/`:

| Ficheru | Conteníu |
|---|---|
| `contacts.csv` | Contactos municipales (82 rexistros). |
| `people.csv` | Conceyales de la corporación (27 rexistros). |
| `sources.csv` | Fontes oficiales (38 rexistros). |

Nel paquete publicáu los CSV van **incrustaos** nel executable y nel JAR. Pa
anolos ensin recompilar:

```bash
alcobendas list --data-dir ./data
```

La información contrastóse coles páxines oficiales de `alcobendas.org`
(consulta: 10 d'avientu de 2026). Cada contactu indica la so URL d'orixe nel
campu `source`.

> Esti proyectu **nun ye oficial** del Ayuntamientu d'Alcobendas. Ye una
> ferramienta independiente que reutiliza información público. Ante cualquier
> dulda, confirma siempre cola fonte oficial enllazada.

---

## Estructura del proyectu

```
.
├── data/                  # CSV de contactos, persones y fontes
├── dotnet/                # Implementación Windows (.NET 10)
│   ├── AlcobendasContactos.csproj
│   └── Program.cs
├── java/                  # Implementación Linux (Java 17+)
│   ├── src/AlcobendasContactos.java
│   ├── build.sh
│   └── run.sh
├── linux/                 # Llanzador y README pa Linux
├── windows/               # Llanzador y README pa Windows
├── scripts/
│   ├── build.sh           # Compila dambes versiones
│   ├── test.sh            # Pruebes funcionales
│   ├── package.sh         # Xenera'l ZIP de publicación
│   └── mirror-sync.sh     # Espeyu GitHub <-> GitLab
├── docs/                  # README y guía didáutica en 4 llingües
├── .github/workflows/     # Espeyu automáticu GitHub -> GitLab
├── dist/                  # Artefactos xeneraos
├── README.md
├── CHANGELOG.md
└── LICENSE
```

---

## Compilación y pruebes

```bash
# Compilar Java + publicar Windows + build llocal .NET
./scripts/build.sh

# Executar la batería de pruebes (.NET y Java)
./scripts/test.sh

# Xenerar el ZIP de publicación
./scripts/package.sh
```

Requisitos pa compilar: .NET SDK 10, JDK 17+, `zip`.

---

## Publicación y espeyu

El repositoriu publícase en GitHub y replícase en GitLab:

- GitHub: `BENDER35/alcobendas-contact-finder`
- GitLab: `BENDER_5000/alcobendas-contact-finder`

El fluxu `.github/workflows/mirror.yml` replica cada push de `master` a GitLab.
El script `scripts/mirror-sync.sh` permite sincronizar manualmente en dambos
sentíos.

---

## Privacidá y usu responsable

- Nun se recueyen datos personales nin s'unvia telemetría.
- Los correos y cargos correspuenden a información público de la corporación
  municipal.
- Usa estos datos respetando la normativa de proteición de datos y evitando
  comunicaciones masives non solicitaes.

---

## Llicencia

MIT. Consulta [LICENSE](../LICENSE).

## Documentación didáutica

- [Guía didáctica (español)](GUIA_DIDACTICA.es.md)
- [Didactic guide (English)](GUIA_DIDACTICA.en.md)
- [Gida didaktikoa (euskera)](GUIA_DIDACTICA.eu.md)
- [Guía didáutica (asturianu)](GUIA_DIDACTICA.ast.md)
