# Alcobendas Contacts

Search tool for contacts and reference people of the **Alcobendas City Council**
(Madrid, Spain). It works offline, with verified official data, and is available
for **Windows (.NET)** and **Linux (Java)**.

> **Documentation languages:** [Español](../README.md) ·
> [English](README.en.md) · [Euskera](README.eu.md) · [Asturianu/Bable](README.ast.md)

---

## What is it?

A command-line tool aimed at citizens, associations, journalists, companies and
municipal staff who need to quickly find a phone number, an email address, a
postal address or a responsible person at the Alcobendas City Council.

It includes:

- **82 contacts** organised by category and district: City Council, SAC
  (citizen service office), council departments, police, civil protection, fire
  brigade, culture, sports, youth, women, social welfare, employment, consumer
  affairs, participation, urban planning, finance and more.
- **27 councillors** of the 2023–2027 corporation, with party, role, area and
  email address.
- **38 official sources** linked to `alcobendas.org` so every record can be
  verified.
- **Case- and accent-insensitive** search.
- **Table**, **JSON** and **CSV** output.
- Interface in **Spanish, English, Basque and Asturian (Bable)**.
- **100% offline** operation (data is embedded), plus an optional command to
  check the sources online.

---

## Requirements

| Platform | Requirement |
|---|---|
| Windows | None. `AlcobendasContactos.exe` is self-contained (win-x64). |
| Linux / macOS | Java 17 or later (`java -version`). |

---

## Installation and quick start

### Windows

```bat
AlcobendasContactos.exe --help
AlcobendasContactos.exe search sac
```

You can also use the `alcobendas.bat` launcher.

### Linux / macOS

```bash
chmod +x alcobendas
./alcobendas --help
./alcobendas search sac
```

You can also run the JAR directly:

```bash
java -jar AlcobendasContactos.jar search sac
```

---

## Commands

| Command | Description |
|---|---|
| `search <term>` | Full-text search in contacts. |
| `list` (`contacts`) | List all contacts. |
| `show <id>` (`contact`) | Detailed record of one contact. |
| `people` (`personas`) | List the 27 councillors. |
| `person <id>` | Record of one councillor. |
| `sources` (`fuentes`) | Official sources used. |
| `stats` | Directory statistics. |
| `check-sources` | Check the official URLs online. |
| `help` | Help. |
| `version` | Version. |

### Options

| Option | Description |
|---|---|
| `--lang es\|en\|eu\|ast` | Interface language (default `es`). |
| `--json` / `--csv` / `--table` | Output format (default `table`). |
| `--category <text>` | Filter contacts by category. |
| `--district <text>` | Filter contacts by district. |
| `--party <text>` | Filter people by party. |
| `--area <text>` | Filter people by area. |
| `--limit <n>` | Limit the number of results. |
| `--data-dir <path>` | Load external CSV files (contacts, people, sources). |
| `-h, --help` / `-V, --version` | Help / version. |

---

## Examples

```bash
# Everything related to the SAC
alcobendas search sac

# Culture only in the Norte district
alcobendas search cultura --district Norte

# Local police in JSON
alcobendas list --category Seguridad --json

# Local police headquarters record
alcobendas show policia-central

# PSOE councillors
alcobendas people --party PSOE

# Mayor's record
alcobendas person rocio-garcia

# Statistics
alcobendas stats

# Check the official sources (requires internet)
alcobendas check-sources
```

Search ignores accents and case: `malaga`, `Málaga` and `MÁLAGA` return the
same results.

---

## Output formats

- **table** (default): readable in the console.
- **JSON**: ideal for integrating with other applications.
- **CSV**: to open in Excel, LibreOffice or databases.

JSON example:

```bash
alcobendas search sac --json
```

CSV example:

```bash
alcobendas list --category Seguridad --csv > seguridad.csv
```

---

## Data and updates

The data lives in `data/`:

| File | Content |
|---|---|
| `contacts.csv` | Municipal contacts (82 records). |
| `people.csv` | Councillors of the corporation (27 records). |
| `sources.csv` | Official sources (38 records). |

In the published package the CSV files are **embedded** in the executable and
in the JAR. To update them without recompiling:

```bash
alcobendas list --data-dir ./data
```

The information has been checked against the official pages of
`alcobendas.org` (consulted on 10 December 2026). Each contact shows its source
URL in the `source` field.

> This project is **not official** from the Alcobendas City Council. It is an
> independent tool that reuses public information. When in doubt, always
> confirm with the linked official source.

---

## Project structure

```
.
├── data/                  # Contacts, people and sources CSV files
├── dotnet/                # Windows implementation (.NET 10)
│   ├── AlcobendasContactos.csproj
│   └── Program.cs
├── java/                  # Linux implementation (Java 17+)
│   ├── src/AlcobendasContactos.java
│   ├── build.sh
│   └── run.sh
├── linux/                 # Linux launcher and README
├── windows/               # Windows launcher and README
├── scripts/
│   ├── build.sh           # Build both versions
│   ├── test.sh            # Functional tests
│   ├── package.sh         # Create the release ZIP
│   └── mirror-sync.sh     # GitHub <-> GitLab mirror
├── docs/                  # README and didactic guide in 4 languages
├── .github/workflows/     # Automatic GitHub -> GitLab mirror
├── dist/                  # Generated artifacts
├── README.md
├── CHANGELOG.md
└── LICENSE
```

---

## Build and test

```bash
# Build Java + publish Windows + local .NET build
./scripts/build.sh

# Run the test suite (.NET and Java)
./scripts/test.sh

# Create the release ZIP
./scripts/package.sh
```

Build requirements: .NET SDK 10, JDK 17+, `zip`.

---

## Publishing and mirroring

The repository is published on GitHub and mirrored on GitLab:

- GitHub: `BENDER35/alcobendas-contact-finder`
- GitLab: `BENDER_5000/alcobendas-contact-finder`

The `.github/workflows/mirror.yml` workflow mirrors every push to `master` to
GitLab. The `scripts/mirror-sync.sh` script allows manual synchronisation in
both directions.

---

## Privacy and responsible use

- No personal data is collected and no telemetry is sent.
- Emails and roles correspond to public information of the municipal
  corporation.
- Use this data in compliance with data protection regulations and avoid
  unsolicited bulk communications.

---

## License

MIT. See [LICENSE](../LICENSE).

## Didactic documentation

- [Guía didáctica (español)](GUIA_DIDACTICA.es.md)
- [Didactic guide (English)](GUIA_DIDACTICA.en.md)
- [Gida didaktikoa (euskera)](GUIA_DIDACTICA.eu.md)
- [Guía didáutica (asturianu)](GUIA_DIDACTICA.ast.md)
