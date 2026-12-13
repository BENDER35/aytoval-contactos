# aytoval Contactos

**aytovalko Udaleko** (Madril) kontaktuak eta erreferentziazko pertsonak
bilatzeko tresna. Konexiorik gabe funtzionatzen du, egiaztatutako datu
ofizialekin, eta **Windows (.NET)** eta **Linux (Java)** bertsioak ditu.

> **Dokumentazioaren hizkuntzak:** [Español](../README.md) ·
> [English](README.en.md) · [Euskera](README.eu.md) · [Asturianu/Bable](README.ast.md)

---

## Zer da?

Komando-lerroko tresna bat da, herritarrei, elkarteei, kazetariei, enpresei eta
udal langileei aytovalko Udaleko telefono, posta elektroniko, helbide edo
arduradun bat azkar aurkitzeko pentsatua.

Hona hemen edukia:

- **82 kontaktu**, kategoria eta barrutiaren arabera antolatuta: Udala, HAZ
  (Herritarrentzako Arreta Zerbitzua), zinegotzigintzak, sailak, polizia, babes
  zibila, suhiltzaileak, kultura, kirola, gazteria, emakumea, gizarte
  ongizatea, enplegua, kontsumoa, parte-hartzea, hirigintza, ogasuna eta gehiago.
- **27 zinegotzi** 2023–2027 legealdiko korporaziokoak, alderdia, kargua, arloa
  eta posta elektronikoa barne.
- **38 iturri ofizial** `aytoval.org`-era lotuta, datu bakoitza egiaztatu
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
| Windows | Bat ere ez. `aytovalContactos.exe` burujabea da (win-x64). |
| Linux / macOS | Java 17 edo berriagoa (`java -version`). |

---

## Instalazioa eta hasiera azkarra

### Windows

```bat
aytovalContactos.exe --help
aytovalContactos.exe search sac
```

`aytoval.bat` abiarazlea ere erabil dezakezu.

### Linux / macOS

```bash
chmod +x aytoval
./aytoval --help
./aytoval search sac
```

JAR fitxategia zuzenean ere exekuta dezakezu:

```bash
java -jar aytovalContactos.jar search sac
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
aytoval search sac

# Kultura Norte barrutian soilik
aytoval search cultura --district Norte

# Tokiko polizia JSON formatuan
aytoval list --category Seguridad --json

# Tokiko poliziaren fitxa (egoitza nagusia)
aytoval show policia-central

# PSOEko zinegotziak
aytoval people --party PSOE

# Alkatearen fitxa
aytoval person rocio-garcia

# Estatistikak
aytoval stats

# Iturri ofizialak egiaztatu (interneta behar da)
aytoval check-sources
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
aytoval search sac --json
```

CSV adibidea:

```bash
aytoval list --category Seguridad --csv > seguridad.csv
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
aytoval list --data-dir ./data
```

Informazioa `aytoval.org`-eko orri ofizialekin egiaztatu da (kontsulta:
2026ko abenduaren 10ean). Kontaktu bakoitzak bere iturriaren URLa erakusten du
`source` eremuan.

> Proiektu hau **ez da ofiziala** aytovalko Udalarena. Informazio publikoa
> berrerabiltzen duen tresna independentea da. Zalantzarik izanez gero,
> egiaztatu beti estekatutako iturri ofizialarekin.

---

## Proiektuaren egitura

```
.
├── data/                  # Kontaktuen, pertsonen eta iturrien CSVak
├── dotnet/                # Windows bertsioa (.NET 10)
│   ├── aytovalContactos.csproj
│   └── Program.cs
├── java/                  # Linux bertsioa (Java 17+)
│   ├── src/aytovalContactos.java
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

- GitHub: `BENDER35/aytoval-contact-finder`
- GitLab: `BENDER_5000/aytoval-contact-finder`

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

---

## Lege-oharra

- **Izaki ez-ofiziala:** Proiektu hau herritarren ekimen informatiboa da, eta ez du loturarik datuak biltzen diren administrazio, erakunde edo enpresarekin. Ez da arreta edo tramiteetarako bide ofizial bat.
- **Egiazintasuna eta eguneratzea:** Datuak iturri publiko eta ofizialetatik datoz, hala adierazita dagoenean, baina akatsak izan ditzakete edo eguneratu gabe gelditu daitezke aurretiko abisurik gabe. Egiaztatu informazioa beti iturri ofizialean, erabilera ofizial edo garrantzitsuren aurretik.
- **Datu pertsonalak:** Harremanetarako datu publikoak bakarrik sartzen dira (kargu publikoak, zentralitako eta zerbitzuetako telefonoak, eta erakunde-webguneak). Kaltetutako pertsona bazara eta zure datuen zuzenketa, eguneratzea edo ezabatzea eskatu nahi baduzu, ireki *issue* bat biltegi honetan edo jarri harremanetan proiektuaren titularrarekin. Tratamendua (EB) 2016/679 Erregelamenduaren (DBEO/GDPR) eta 3/2018 Lege Organikoaren (LOPDGDD) arabera egiten da.
- **Jabetza intelektuala eta berrerabilpena:** Kodea `LICENSE` fitxategian adierazitako lizentziaren babesean banatzen da, halakorik badago. Hirugarrenen datuak eta edukiak dagozkien titularrenak dira, eta iturri bakoitzak argitaratutako baldintzak errespetatuz berrerabili behar dira (adibidez, open data baldintzak edo ODbL lizentzia, hala dagokionean).
- **Erantzukizuna:** Egilea ez da informazioaren erabileraz, horretan oinarritutako erabakietatik sortutako kalteez, ezta estekatutako guneetako edukiez ere erantzule egiten. Proiektu hau erabiltzeak lege-oharra onartzea dakar.
- **Larrialdiak eta curriculumak bidaltzea:** Ez erabili direktorio honetako telefonoak, helbide elektronikoak ezta helbideak ere larrialdietarako edo erakunderen edo enpresaren giza baliabideen sailera zure curriculuma bidaltzeko. Larrialdi-kasu batean deitu 112 zenbakira edo jarri harremanetan zuzenean dagokion zerbitzu ofizialarekin, eta zure curriculuma bidaltzeko erabili erakunde edo enpresa bakoitzaren lan-kanal ofizialak bakarrik. Proiektu hau informazio-direktorio bat baino ez da, eta ez da arreta, izapide edo langileen hautaketarako bide ofizial bat.

<!-- email-linkedin-v1.1.0 -->
## Posta elektronikoaren eta LinkedInen bidezko bilaketa (v1.1.0, 2026-12-13)

Serie honetako datu-base guztiek posta elektronikoaren eta LinkedIn kontuaren bidezko bilaketa onartzen dute. Mendekotasunik gabeko tresna komun:

```bash
python3 buscar_contactos.py --email testua
python3 buscar_contactos.py --linkedin enpresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

`email_verificacion` zutabeak posta bakoitzaren egoera erakusten du (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) eta `linkedin` zutabeak egiaztatutako enpresa orria dauka existitzen bada. Xehetasunak: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
