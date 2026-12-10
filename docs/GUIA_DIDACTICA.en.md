# Didactic guide — aytoval Contacts

This guide explains, step by step and with no prior programming knowledge, how
to install, use, update and build **aytoval Contacts**, the search tool for
contacts and reference people of the aytoval City Council.

> Related documentation: [README in English](README.en.md) ·
> [Español](../README.md) · [Euskera](README.eu.md) ·
> [Asturianu/Bable](README.ast.md)

---

## 1. What is it for?

Imagine you need to call the Citizen Service Office (SAC) but cannot remember
its opening hours, or you want to email the Culture councillor and do not know
her address. With aytoval Contacts a single command is enough:

```bash
aytoval search sac
aytoval people --party PSOE
```

The tool answers instantly, without opening a browser and without an internet
connection, because the official data is stored inside the program itself.

### Who is it for?

- **Citizens**: to find phone numbers, emails, addresses and opening hours.
- **Associations and groups**: to contact municipal departments.
- **Journalists**: to verify roles and official sources.
- **Companies**: to find licensing, employment or consumer departments.
- **Municipal staff and teachers**: as sample and reference material.

### What does it contain?

| Block | Count | Example |
|---|---|---|
| Municipal contacts | 82 | SAC, Local Police, Women's Centre, OMIC |
| Councillors (2023–2027) | 27 | Mayor, council areas, spokespeople |
| Official sources | 38 | `aytoval.org` pages |

---

## 2. How it is built

The project has two independent implementations that produce the same result:

```
                 ┌─────────────────────────┐
                 │   data/*.csv (official) │
                 └────────────┬────────────┘
                              │ embedded at build time
              ┌───────────────┴───────────────┐
              │                               │
    ┌─────────▼─────────┐          ┌──────────▼──────────┐
    │  .NET 10 (Windows)│          │  Java 17 (Linux)    │
    │ aytovalContactos│         │ aytovalContactos │
    │      .exe         │          │       .jar          │
    └───────────────────┘          └─────────────────────┘
```

- The **data** is three CSV files: `contacts.csv`, `people.csv` and
  `sources.csv`.
- The **Windows** version is built with .NET 10 into a single self-contained
  `.exe`: nothing needs to be installed.
- The **Linux/macOS** version is built with Java 17 and packaged as an
  executable `.jar`.
- At build time the CSV files are **embedded** in the binary. That is why it
  works offline and without external files.

---

## 3. Installing on Windows

1. Download the ZIP of the latest release and unzip it.
2. Open the `windows` folder.
3. Right-click on an empty area and choose **Open in Terminal** (or **Open
   PowerShell window here**).
4. Check that it works:

```bat
aytovalContactos.exe --help
```

You should see the list of commands. If strange characters appear instead of
accents, run this first:

```bat
chcp 65001
```

> **Tip:** you can copy `aytovalContactos.exe` to any folder or even a USB
> stick. It is a single self-sufficient file.

---

## 4. Installing on Linux or macOS

1. Check that you have Java 17 or later:

```bash
java -version
```

If not:

```bash
# Debian / Ubuntu
sudo apt install openjdk-17-jre

# Fedora
sudo dnf install java-17-openjdk

# macOS with Homebrew
brew install openjdk@17
```

2. Enter the `linux` folder and grant permission to the launcher:

```bash
chmod +x aytoval
```

3. Try it:

```bash
./aytoval --help
```

You can also run the JAR directly:

```bash
java -jar aytovalContactos.jar --help
```

---

## 5. First steps

### 5.1 Show the help

```bash
aytoval --help
```

Help is available in four languages:

```bash
aytoval --help --lang es
aytoval --help --lang en
aytoval --help --lang eu
aytoval --help --lang ast
```

### 5.2 Search

The search covers **all fields** (name, category, district, address, phones,
emails, hours, contact person and description):

```bash
aytoval search sac
aytoval search cultura
aytoval search "bienestar social"
```

You can combine several words: contacts containing **all** of them are shown.

```bash
aytoval search cultura norte
```

### 5.3 List and filter

```bash
aytoval list
aytoval list --category Seguridad
aytoval list --district Urbanizaciones
aytoval list --category Cultura --district Norte
```

### 5.4 Show a full record

Each contact has an identifier (`id`) shown in the first column:

```bash
aytoval show policia-central
aytoval show casa-mujer
```

### 5.5 Corporation members

```bash
aytoval people
aytoval people --party PSOE
aytoval people --area Personas
aytoval person rocio-garcia
```

### 5.6 Sources and statistics

```bash
aytoval sources
aytoval stats
```

### 5.7 Check the sources online

If you have internet, this command visits every official URL and warns you if
one stops responding:

```bash
aytoval check-sources
```

> It may take a few seconds: it checks 38 pages with 4 parallel requests.

---

## 6. Search ignores accents

This is very useful when typing quickly:

```bash
aytoval search malaga     # finds "Málaga"
aytoval search atencion   # finds "Atención"
aytoval search policia    # finds "Policía"
```

It works the same with uppercase and lowercase. Try:

```bash
aytoval search MÁLAGA
aytoval search mAlAgA
```

All three commands return exactly the same.

---

## 7. Output formats

### Table (default)

Designed to be read in the console. It only shows the essential columns.

### JSON

Ideal for programming or integrating into another application:

```bash
aytoval search sac --json
aytoval people --party PSOE --json
aytoval stats --json
```

Example with `jq` to keep only the names:

```bash
aytoval list --json | jq -r '.[].name'
```

### CSV

Perfect for Excel or LibreOffice:

```bash
aytoval list --csv > contacts.csv
aytoval list --category Seguridad --csv > security.csv
```

In Excel: **Data → Get Data → From Text/CSV** and choose UTF-8 so accents are
displayed correctly.

---

## 8. Limit results

```bash
aytoval list --limit 5
aytoval search cultura --limit 3
```

Very useful inside scripts or when you only want a quick glance.

---

## 9. Use updated data without recompiling

The data is embedded, but you can replace it with external CSV files using
`--data-dir`:

```bash
aytoval list --data-dir ./data
```

That folder must contain the three files with the same names and columns:

- `contacts.csv`
- `people.csv`
- `sources.csv`

This way you can fix a phone number or add a contact without touching the code.

---

## 10. Building from source

### Requirements

- .NET SDK 10 (for Windows)
- JDK 17 or later (for Java)
- `zip` (for the release package)

### Build everything

```bash
./scripts/build.sh
```

The script does three things:

1. Compiles Java and generates `dist/linux/aytovalContactos.jar`.
2. Publishes the self-contained Windows version to `dist/windows/`.
3. Builds .NET for local tests in `dist/dotnet-local/`.

### Run the tests

```bash
./scripts/test.sh
```

The suite compares both implementations and checks searches, filters,
accents, languages, JSON, CSV and error codes. It must end with `0 failed`.

### Create the release ZIP

```bash
./scripts/package.sh
```

It creates `dist/release/aytoval-contactos-v1.0.0.zip` with the Windows and
Linux versions, the data, the documentation and the SHA-256 checksums.

---

## 11. Updating the official data

1. Open the official service page on `aytoval.org`.
2. Find the phone, email or contact person.
3. Edit the corresponding CSV in `data/`.
4. Update the `source` column with the exact URL.
5. Rebuild and run the tests.

> **Important:** keep the original uppercase letters and accents; the search
> already normalises them. If a field contains commas, wrap it in double quotes
> (`"..."`).

---

## 12. Publishing and GitHub ↔ GitLab mirroring

The project is published on GitHub and mirrored on GitLab:

- GitHub: `BENDER35/aytoval-contact-finder`
- GitLab: `BENDER_5000/aytoval-contact-finder`

### Automatic mirror (GitHub → GitLab)

Every push to `master` triggers `.github/workflows/mirror.yml`, which sends the
code to GitLab using the `GITLAB_TOKEN` secret.

### Manual bidirectional mirror

```bash
./scripts/mirror-sync.sh
```

The script fetches both remotes, integrates any missing changes and publishes
to both. If there is a conflict, it stops and asks you to resolve it manually.

---

## 13. Troubleshooting

| Symptom | Likely cause | Solution |
|---|---|---|
| `java: command not found` | No JRE installed | Install OpenJDK 17+ |
| `Permission denied` on Linux | Missing execute permission | `chmod +x aytoval` |
| Strange accents on Windows | Console not using UTF-8 | `chcp 65001` |
| `No results found` | Non-existent term | Try another word or `list` |
| `check-sources` fails | No internet or site down | Check connection or URL |
| Invalid JSON after editing CSV | Unclosed quotes | Check the CSV and rebuild |

---

## 14. Glossary

- **SAC**: Citizen Service Office.
- **OMIC**: Municipal Consumer Information Office.
- **SAV**: Victim Assistance Service.
- **CSV**: text file with comma-separated values.
- **JSON**: structured data format widely used in programming.
- **JAR**: executable Java package.
- **Self-contained**: needs nothing else installed to run.

---

## 15. Suggested exercises

1. Find the phone number of the Women's Centre.
2. Find out how many PSOE councillors there are.
3. Export all Security contacts to CSV and open them in Excel.
4. Search for `policia` and check that the three stations appear.
5. Show the mayor's record in JSON.
6. Change the help language to Basque and Asturian.
7. Run `stats` and find the category with the most contacts.
8. Check the sources with `check-sources` and note how many respond.

---

## 16. Best practices and privacy

- Use the data only for legitimate information and contact purposes.
- Do not send unsolicited bulk email.
- Cite the official source when publishing a record.
- If you find an error, fix the CSV and update the source URL.
- This project is **not official** from the City Council: it is an independent
  tool built on public information.

---

## 17. License

MIT. You may use, copy, modify and distribute the project citing the original
license. See [LICENSE](../LICENSE).
