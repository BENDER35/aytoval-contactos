# Alcobendas Contactos

**Alcobendasko Udaleko** (Madril) kontaktuak eta erreferentziazko pertsonak
bilatzeko tresna. Konexiorik gabe funtzionatzen du, egiaztatutako datu
ofizialekin, eta **Windows (.NET)** eta **Linux (Java)** bertsioak ditu.

> **Dokumentazioaren hizkuntzak:** [Español](../README.md) ·
> [English](README.en.md) · [Euskera](README.eu.md) · [Asturianu/Bable](README.ast.md)

---

## Zer da?

Komando-lerroko tresna bat da, herritarrei, elkarteei, kazetariei, enpresei eta
udal langileei Alcobendasko Udaleko telefono, posta elektroniko, helbide edo
arduradun bat azkar aurkitzeko pentsatua.

Hona hemen edukia:

- **82 kontaktu**, kategoria eta barrutiaren arabera antolatuta: Udala, HAZ
  (Herritarrentzako Arreta Zerbitzua), zinegotzigintzak, sailak, polizia, babes
  zibila, suhiltzaileak, kultura, kirola, gazteria, emakumea, gizarte
  ongizatea, enplegua, kontsumoa, parte-hartzea, hirigintza, ogasuna eta gehiago.
- **27 zinegotzi** 2023–2027 legealdiko korporaziokoak, alderdia, kargua, arloa
  eta posta elektronikoa barne.
- **38 iturri ofizial** `alcobendas.org`-era lotuta, datu bakoitza egiaztatu
  ahal izateko.
- Bilaketa **maiuskulak eta azentuak bereizi gabe**.
- Irteera **taula**, **JSON** eta **CSV** formatuetan.
- Interfazea **gaztelaniaz, ingelesez, euskaraz eta asturieraz (bable)**.
- **Lineaz kanpo** funtzionatzen du % 100ean (datuak txertatuta daude), eta
  aukerako komando bat iturriak sarean egiaztatzeko.

---

## Baldintzak

| Plataforma | Baldintza |
|---|---|
| Windows | Bat ere ez. `AlcobendasContactos.exe` burujabea da (win-x64). |
| Linux / macOS | Java 17 edo berriagoa (`java -version`). |

---

## Instalazioa eta hasiera azkarra

### Windows

```bat
AlcobendasContactos.exe --help
AlcobendasContactos.exe search sac
```

`alcobendas.bat` abiarazlea ere erabil dezakezu.

### Linux / macOS

```bash
chmod +x alcobendas
./alcobendas --help
./alcobendas search sac
```

JAR fitxategia zuzenean ere exekuta dezakezu:

```bash
java -jar AlcobendasContactos.jar search sac
```

---

## Komandoak

| Komandoa | Deskribapena |
|---|---|
| `search <terminoa>` (`bilatu`) | Testu osoan bilaketa kontaktuetan. |
| `list` (`kontaktuak`) | Kontaktu guztiak zerrendatu. |
| `show <id>` (`fitxa`) | Kontaktu baten fitxa zehaztua. |
| `people` (`pertsonak`) | 27 zinegotziak zerrendatu. |
| `person <id>` | Zinegotzi baten fitxa. |
| `sources` (`iturriak`) | Erabilitako iturri ofizialak. |
| `stats` (`estatistikak`) | Direktorioaren estatistikak. |
| `check-sources` (`egiaztatu`) | Iturri ofizialen URLak sarean egiaztatu. |
| `help` (`laguntza`) | Laguntza. |
| `version` (`bertsioa`) | Bertsioa. |

### Aukerak

| Aukera | Deskribapena |
|---|---|
| `--lang es\|en\|eu\|ast` | Interfazearen hizkuntza (lehenetsia `es`). |
| `--json` / `--csv` / `--table` | Irteeraren formatua (lehenetsia `table`). |
| `--category <testua>` | Kontaktuak kategoriaren arabera iragazi. |
| `--district <testua>` | Kontaktuak barrutiaren arabera iragazi. |
| `--party <testua>` | Pertsonak alderdiaren arabera iragazi. |
| `--area <testua>` | Pertsonak arloaren arabera iragazi. |
| `--limit <n>` | Emaitzen kopurua mugatu. |
| `--data-dir <bidea>` | Kanpoko CSVak kargatu (contacts, people, sources). |
| `-h, --help` / `-V, --version` | Laguntza / bertsioa. |

---

## Adibideak

```bash
# HAZarekin zerikusia duen guztia
alcobendas search sac

# Kultura Norte barrutian soilik
alcobendas search cultura --district Norte

# Tokiko polizia JSON formatuan
alcobendas list --category Seguridad --json

# Tokiko poliziaren fitxa (egoitza nagusia)
alcobendas show policia-central

# PSOEko zinegotziak
alcobendas people --party PSOE

# Alkatearen fitxa
alcobendas person rocio-garcia

# Estatistikak
alcobendas stats

# Iturri ofizialak egiaztatu (interneta behar da)
alcobendas check-sources
```

Bilaketak azentuak eta maiuskulak ez ditu bereizten: `malaga`, `Málaga` eta
`MÁLAGA` emaitza berberak ematen dituzte.

---

## Irteera-formatak

- **taula** (lehenetsia): kontsolako irakurketa erraza.
- **JSON**: beste aplikazio batzuetan integratzeko egokia.
- **CSV**: Excel, LibreOffice edo datu-baseetan irekitzeko.

JSON adibidea:

```bash
alcobendas search sac --json
```

CSV adibidea:

```bash
alcobendas list --category Seguridad --csv > seguridad.csv
```

---

## Datuak eta eguneraketa

Datuak `data/` karpetan daude:

| Fitxategia | Edukia |
|---|---|
| `contacts.csv` | Udal kontaktuak (82 erregistro). |
| `people.csv` | Korporazioko zinegotziak (27 erregistro). |
| `sources.csv` | Iturri ofizialak (38 erregistro). |

Argitaratutako paketean CSVak exekutagarrian eta JARean **txertatuta** daude.
Hauek berriz konpilatu gabe eguneratzeko:

```bash
alcobendas list --data-dir ./data
```

Informazioa `alcobendas.org`-eko orri ofizialekin egiaztatu da (kontsulta:
2026ko abenduaren 10ean). Kontaktu bakoitzak bere iturriaren URLa erakusten du
`source` eremuan.

> Proiektu hau **ez da ofiziala** Alcobendasko Udalarena. Informazio publikoa
> berrerabiltzen duen tresna independentea da. Zalantzarik izanez gero,
> egiaztatu beti estekatutako iturri ofizialarekin.

---

## Proiektuaren egitura

```
.
├── data/                  # Kontaktuen, pertsonen eta iturrien CSVak
├── dotnet/                # Windows bertsioa (.NET 10)
│   ├── AlcobendasContactos.csproj
│   └── Program.cs
├── java/                  # Linux bertsioa (Java 17+)
│   ├── src/AlcobendasContactos.java
│   ├── build.sh
│   └── run.sh
├── linux/                 # Linux abiarazlea eta README
├── windows/               # Windows abiarazlea eta README
├── scripts/
│   ├── build.sh           # Bi bertsioak konpilatu
│   ├── test.sh            # Probak
│   ├── package.sh         # Argitalpen ZIPa sortu
│   └── mirror-sync.sh     # GitHub <-> GitLab ispilua
├── docs/                  # README eta gida didaktikoa 4 hizkuntzatan
├── .github/workflows/     # GitHub -> GitLab ispilu automatikoa
├── dist/                  # Sortutako artefaktuak
├── README.md
├── CHANGELOG.md
└── LICENSE
```

---

## Konpilazioa eta probak

```bash
# Java konpilatu + Windows argitaratu + .NET lokala eraiki
./scripts/build.sh

# Proba multzoa exekutatu (.NET eta Java)
./scripts/test.sh

# Argitalpen ZIPa sortu
./scripts/package.sh
```

Konpilatzeko baldintzak: .NET SDK 10, JDK 17+, `zip`.

---

## Argitalpena eta ispilua

Biltegia GitHub-en argitaratzen da eta GitLab-en islatzen da:

- GitHub: `BENDER35/alcobendas-contact-finder`
- GitLab: `BENDER_5000/alcobendas-contact-finder`

`.github/workflows/mirror.yml` lan-fluxuak `master` adarreko push bakoitza
GitLab-era islatzen du. `scripts/mirror-sync.sh` scriptak eskuzko sinkronizazioa
ahalbideratzen du norabide bietan.

---

## Pribatutasuna eta erabilera arduratsua

- Ez da datu pertsonalik biltzen eta ez da telemetriarik bidaltzen.
- Posta elektronikoak eta karguak udal korporazioaren informazio publikoa dira.
- Erabili datu hauek datu-babesaren araudia betez eta eskatu gabeko komunikazio
  masiboak saihestuz.

---

## Lizentzia

MIT. Ikusi [LICENSE](../LICENSE).

## Dokumentazio didaktikoa

- [Guía didáctica (español)](GUIA_DIDACTICA.es.md)
- [Didactic guide (English)](GUIA_DIDACTICA.en.md)
- [Gida didaktikoa (euskera)](GUIA_DIDACTICA.eu.md)
- [Guía didáutica (asturianu)](GUIA_DIDACTICA.ast.md)
