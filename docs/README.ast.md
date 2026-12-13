# aytoval Contactos

Buscador de contactos y persones de referencia del **Ayuntamientu d'aytoval**
(Madrid). Funciona ensin conexón, con datos oficiales verificaos, y ta
disponible pa **Windows (.NET)** y **Linux (Java)**.

> **Llingües de la documentación:** [Español](../README.md) ·
> [English](README.en.md) · [Euskera](README.eu.md) · [Asturianu/Bable](README.ast.md)

---

## ¿Qué ye?

Una ferramienta de llinia de comandos pensada pa ciudadanía, asociaciones,
periodistes, empreses y personal municipal que necesiten alcontrar aína un
teléfonu, un corréu, una direición o un responsable del Ayuntamientu
d'aytoval.

Inclúi:

- **82 contactos** entamaos por categoría y distritu: Ayuntamientu, SAC,
  conceyalíes, departamentos, policía, proteición civil, bomberos, cultura,
  deporte, mocedá, muyer, bienestar social, emplegu, consumu, participación,
  urbanismu, facienda y más.
- **27 conceyales** de la corporación 2023–2027, con partíu, cargu, área y
  corréu electrónicu.
- **38 fontes oficiales** enllazaes a `aytoval.org` pa poder verificar cada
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
| Windows | Nengunu. `aytovalContactos.exe` ye autoconteníu (win-x64). |
| Linux / macOS | Java 17 o superior (`java -version`). |

---

## Instalación y usu rápidu

### Windows

```bat
aytovalContactos.exe --help
aytovalContactos.exe search sac
```

Tamién pues usar el llanzador `aytoval.bat`.

### Linux / macOS

```bash
chmod +x aytoval
./aytoval --help
./aytoval search sac
```

Tamién pues executar el JAR directamente:

```bash
java -jar aytovalContactos.jar search sac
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
aytoval search sac

# Cultura namás nel Distritu Norte
aytoval search cultura --district Norte

# Policía llocal en JSON
aytoval list --category Seguridad --json

# Ficha de la Policía Llocal (sede central)
aytoval show policia-central

# Conceyales del PSOE
aytoval people --party PSOE

# Ficha de l'alcaldesa
aytoval person rocio-garcia

# Estadístiques
aytoval stats

# Comprobar les fontes oficiales (necesita internet)
aytoval check-sources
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
aytoval search sac --json
```

Exemplu de CSV:

```bash
aytoval list --category Seguridad --csv > seguridad.csv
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
aytoval list --data-dir ./data
```

La información contrastóse coles páxines oficiales de `aytoval.org`
(consulta: 10 d'avientu de 2026). Cada contactu indica la so URL d'orixe nel
campu `source`.

> Esti proyectu **nun ye oficial** del Ayuntamientu d'aytoval. Ye una
> ferramienta independiente que reutiliza información público. Ante cualquier
> dulda, confirma siempre cola fonte oficial enllazada.

---

## Estructura del proyectu

```
.
├── data/                  # CSV de contactos, persones y fontes
├── dotnet/                # Implementación Windows (.NET 10)
│   ├── aytovalContactos.csproj
│   └── Program.cs
├── java/                  # Implementación Linux (Java 17+)
│   ├── src/aytovalContactos.java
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

- GitHub: `BENDER35/aytoval-contact-finder`
- GitLab: `BENDER_5000/aytoval-contact-finder`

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

---

## Avisu llegal

- **Carácter non oficial:** Esti proyeutu ye una iniciativa ciudadana ya informativa, ensin vinculación cola alministración, organismu o empresa de la que se recueyen los datos. Nun ye un canal oficial d'atención nin de tramitación.
- **Veracidá y actualización:** Los datos vienen de fontes públiques y oficiales cuando asina s'indica, pero pueden contener fallos o quedar desactualizaos ensin preavisu. Verifica siempre la información na fonte oficial enantes de cualquier usu oficial o relevante.
- **Datos personales:** Solo s'inclúin datos de contautu públicos (cargos, teléfonos de centralina/servicios y webs institucionales). Si yes una persona afeutada y quies solicitar la correición, actualización o eliminación de los tos datos, abre un *issue* nesti repositoriu o contauta cola persona titular del proyeutu. El tratamientu realízase conforme al Reglamentu (UE) 2016/679 (RGPD) y la Llei Orgánica 3/2018 (LOPDGDD).
- **Propiedá intelectual y reutilización:** El códigu distribúise baxo la llicencia indicada en `LICENSE`, si esiste. Los datos y conteníos de terceros pertenecen a los sos correspondientes titulares y tienen que reutilizase respetando les condiciones publicaes por cada fonte (por exemplu, términos d'*open data* o llicencia ODbL cuando proceda).
- **Responsabilidá:** La persona autora nun responde del usu que se faiga de la información nin de los daños derivaos de decisiones tomaes basándose nella, nin de los conteníos de los sitios enllazaos. L'usu d'esti proyeutu implica aceptar esti avisu.
- **Emerxencies y unviu de currículums:** Nun uses los teléfonos, correos electrónicos nin direiciones d'esti direutoriu pa casos d'emerxencia nin pa unviar el tos currículum al departamentu de recursos humanos de nengún organismu nin empresa. Nuna emerxencia llama al 112 o contauta direutamente col serviciu oficial correspondiente, y pa unviar el tos currículum usa namái los canales oficiales d'emplegu de cada organismu o empresa. Esti proyeutu ye namái un direutoriu informativu y nun ye un canal oficial d'atención, tramitación nin selección de personal.

<!-- email-linkedin-v1.1.0 -->
## Busca por corréu electrónicu y LinkedIn (v1.1.0, 2026-12-13)

Toles les bases de datos d'esta serie acepten busca por corréu electrónicu y por cuenta de LinkedIn. Ferramienta común ensin dependencies:

```bash
python3 buscar_contactos.py --email testu
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

La columna `email_verificacion` amuesa l'estáu de cada corréu (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) y la columna `linkedin` contién la páxina corporativa verificada cuando esiste. Detalle por repositoriu: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
