# aytoval Contacts

Search tool for contacts and reference people of the **aytoval City Council**
(Madrid, Spain). It works offline, with verified official data, and is available
for **Windows (.NET)** and **Linux (Java)**.

> **Documentation languages:** [Español](../README.md) ·
> [English](README.en.md) · [Euskera](README.eu.md) · [Asturianu/Bable](README.ast.md)

---

## What is it?

A command-line tool aimed at citizens, associations, journalists, companies and
municipal staff who need to quickly find a phone number, an email address, a
postal address or a responsible person at the aytoval City Council.

It includes:

- **82 contacts** organised by category and district: City Council, SAC
  (citizen service office), council departments, police, civil protection, fire
  brigade, culture, sports, youth, women, social welfare, employment, consumer
  affairs, participation, urban planning, finance and more.
- **27 councillors** of the 2023–2027 corporation, with party, role, area and
  email address.
- **38 official sources** linked to `aytoval.org` so every record can be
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
| Windows | None. `aytovalContactos.exe` is self-contained (win-x64). |
| Linux / macOS | Java 17 or later (`java -version`). |

---

## Installation and quick start

### Windows

```bat
aytovalContactos.exe --help
aytovalContactos.exe search sac
```

You can also use the `aytoval.bat` launcher.

### Linux / macOS

```bash
chmod +x aytoval
./aytoval --help
./aytoval search sac
```

You can also run the JAR directly:

```bash
java -jar aytovalContactos.jar search sac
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
aytoval search sac

# Culture only in the Norte district
aytoval search cultura --district Norte

# Local police in JSON
aytoval list --category Seguridad --json

# Local police headquarters record
aytoval show policia-central

# PSOE councillors
aytoval people --party PSOE

# Mayor's record
aytoval person rocio-garcia

# Statistics
aytoval stats

# Check the official sources (requires internet)
aytoval check-sources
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
aytoval search sac --json
```

CSV example:

```bash
aytoval list --category Seguridad --csv > seguridad.csv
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
aytoval list --data-dir ./data
```

The information has been checked against the official pages of
`aytoval.org` (consulted on 10 December 2026). Each contact shows its source
URL in the `source` field.

> This project is **not official** from the aytoval City Council. It is an
> independent tool that reuses public information. When in doubt, always
> confirm with the linked official source.

---

## Project structure

```
.
├── data/                  # Contacts, people and sources CSV files
├── dotnet/                # Windows implementation (.NET 10)
│   ├── aytovalContactos.csproj
│   └── Program.cs
├── java/                  # Linux implementation (Java 17+)
│   ├── src/aytovalContactos.java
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

- GitHub: `BENDER35/aytoval-contact-finder`
- GitLab: `BENDER_5000/aytoval-contact-finder`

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

---

## Legal notice

- **Unofficial nature:** This is a citizen, information-only initiative, with no affiliation to the administration, body or company whose data are collected here. It is not an official service or processing channel.
- **Accuracy and updates:** The data come from public, official sources where stated, but may contain errors or become outdated without prior notice. Always verify the information at the official source before any official or relevant use.
- **Personal data:** Only public contact data are included (public offices, switchboard/service phone numbers and institutional websites). If you are an affected person and wish to request correction, updating or deletion of your data, please open an issue in this repository or contact the project owner. Processing complies with Regulation (EU) 2016/679 (GDPR) and Spanish Organic Law 3/2018 (LOPDGDD).
- **Intellectual property and reuse:** The code is distributed under the licence stated in `LICENSE`, if any. Third-party data and content belong to their respective owners and must be reused in accordance with the terms published by each source (for example, open data terms or the ODbL licence where applicable).
- **Liability:** The author is not liable for how the information is used, for damage arising from decisions based on it, or for the content of linked sites. Using this project implies acceptance of this notice.
- **Emergencies and submitting CVs:** Do not use the phone numbers, email addresses or postal addresses in this directory for emergencies or to send your CV to the human resources department of any body or company listed here. In an emergency call 112 or contact the relevant official service directly, and to submit your CV use only the official employment channels of each body or company. This project is only an information directory and is not an official channel for assistance, processing or staff recruitment.

<!-- email-linkedin-v1.1.0 -->
## Search by email and LinkedIn (v1.1.0, 2026-12-13)

Every database in this series supports searching by email address and by LinkedIn account. Common dependency-free tool:

```bash
python3 buscar_contactos.py --email text
python3 buscar_contactos.py --linkedin company
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

The `email_verificacion` column shows each email's status (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) and the `linkedin` column holds the verified corporate page when one exists. Per-repository detail: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
