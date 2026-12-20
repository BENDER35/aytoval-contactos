# aytoval Contactos

Buscador de contactos y personas de referencia del **Ayuntamiento de Valle de la Serena**
(Madrid). Funciona sin conexión, con datos oficiales verificados, y está
disponible para **Windows (.NET)** y **Linux (Java)**.

> **Idiomas de la documentación:** [Español](README.md) ·
> [English](docs/README.en.md) · [Euskera](docs/README.eu.md) ·
> [Asturianu/Bable](docs/README.ast.md)

---

## ¿Qué es?

Una herramienta de línea de comandos pensada para ciudadanía, asociaciones,
periodistas, empresas y personal municipal que necesitan localizar rápido un
teléfono, un correo, una dirección o un responsable del Ayuntamiento de
aytoval.

Incluye:

- **82 contactos** organizados por categoría y distrito: Ayuntamiento, SAC,
  concejalías, departamentos, policía, protección civil, bomberos, cultura,
  deporte, juventud, mujer, bienestar social, empleo, consumo, participación,
  urbanismo, hacienda y más.
- **27 concejales** de la corporación 2023–2027, con partido, cargo, área y
  correo electrónico.
- **38 fuentes oficiales** enlazadas a `aytoval.org` para poder verificar
  cada dato.
- Búsqueda **sin distinguir mayúsculas ni acentos**.
- Salida en **tabla**, **JSON** y **CSV**.
- Interfaz en **español, inglés, euskera y asturiano (bable)**.
- Funcionamiento **100 % offline** (los datos van incrustados), con un comando
  opcional para comprobar las fuentes en línea.

---

## Requisitos

| Plataforma | Requisito |
|---|---|
| Windows | Ninguno. `aytovalContactos.exe` es autocontenido (win-x64). |
| Linux / macOS | Java 17 o superior (`java -version`). |

---

## Instalación y uso rápido

### Windows

```bat
aytovalContactos.exe --help
aytovalContactos.exe search sac
```

También puedes usar el lanzador `aytoval.bat`.

### Linux / macOS

```bash
chmod +x aytoval
./aytoval --help
./aytoval search sac
```

También puedes ejecutar el JAR directamente:

```bash
java -jar aytovalContactos.jar search sac
```

---

## Comandos

| Comando | Descripción |
|---|---|
| `search <término>` | Búsqueda de texto completo en contactos. |
| `list` (`contacts`, `contactos`) | Lista todos los contactos. |
| `show <id>` (`contact`, `ver`) | Ficha detallada de un contacto. |
| `people` (`personas`) | Lista los 27 concejales. |
| `person <id>` (`persona`) | Ficha de un concejal. |
| `sources` (`fuentes`) | Fuentes oficiales utilizadas. |
| `stats` (`estadisticas`) | Estadísticas del directorio. |
| `check-sources` | Comprueba en línea las URLs oficiales. |
| `help` | Ayuda. |
| `version` | Versión. |

### Opciones

| Opción | Descripción |
|---|---|
| `--lang, --idioma es\|en\|eu\|ast` | Idioma de la interfaz (por defecto `es`). |
| `--json` / `--csv` / `--table` | Formato de salida (por defecto `table`). |
| `--category, --categoria <texto>` | Filtra contactos por categoría. |
| `--district, --distrito <texto>` | Filtra contactos por distrito. |
| `--party, --partido <texto>` | Filtra personas por partido. |
| `--area <texto>` | Filtra personas por área. |
| `--limit <n>` | Limita el número de resultados. |
| `--data-dir <ruta>` | Carga CSV externos (contacts, people, sources). |
| `-h, --help` / `-V, --version` | Ayuda / versión. |

---

## Ejemplos

```bash
# Buscar todo lo relacionado con el SAC
aytoval search sac

# Buscar cultura solo en el Distrito Norte
aytoval search cultura --district Norte

# Ver la policía local en JSON
aytoval list --category Seguridad --json

# Consultar la ficha de la Policía Local (sede central)
aytoval show policia-central

# Concejales del PSOE
aytoval people --party PSOE

# Ficha de la alcaldesa
aytoval person rocio-garcia

# Estadísticas
aytoval stats

# Comprobar las fuentes oficiales (requiere internet)
aytoval check-sources
```

La búsqueda ignora acentos y mayúsculas: `malaga`, `Málaga` y `MÁLAGA` dan el
mismo resultado.

---

## Formatos de salida

- **tabla** (por defecto): legible en consola.
- **JSON**: ideal para integrar en otras aplicaciones.
- **CSV**: para abrir en Excel, LibreOffice o bases de datos.

Ejemplo de JSON:

```bash
aytoval search sac --json
```

Ejemplo de CSV:

```bash
aytoval list --category Seguridad --csv > seguridad.csv
```

---

## Datos y actualización

Los datos están en `data/`:

| Fichero | Contenido |
|---|---|
| `contacts.csv` | Contactos municipales (82 registros). |
| `people.csv` | Concejales de la corporación (27 registros). |
| `sources.csv` | Fuentes oficiales (38 registros). |

En el paquete publicado los CSV van **incrustados** en el ejecutable y en el
JAR. Para actualizarlos sin recompilar:

```bash
aytoval list --data-dir ./data
```

La información se ha contrastado con las páginas oficiales de
`aytoval.org` (consulta: 10 de diciembre de 2026). Cada contacto indica su
URL de origen en el campo `source`.

> Este proyecto **no es oficial** del Ayuntamiento de Valle de la Serena. Es una
> herramienta independiente que reutiliza información pública. Ante cualquier
> duda, confirma siempre con la fuente oficial enlazada.

---

## Estructura del proyecto

```
.
├── data/                  # CSV de contactos, personas y fuentes
├── dotnet/                # Implementación Windows (.NET 10)
│   ├── aytovalContactos.csproj
│   └── Program.cs
├── java/                  # Implementación Linux (Java 17+)
│   ├── src/aytovalContactos.java
│   ├── build.sh
│   └── run.sh
├── linux/                 # Lanzador y LEEME para Linux
├── windows/               # Lanzador y LEEME para Windows
├── scripts/
│   ├── build.sh           # Compila ambas versiones
│   ├── test.sh            # Pruebas funcionales
│   ├── package.sh         # Genera el ZIP de publicación
│   └── mirror-sync.sh     # Espejo GitHub <-> GitLab
├── docs/                  # README y guía didáctica en 4 idiomas
├── .github/workflows/     # Espejo automático GitHub -> GitLab
├── dist/                  # Artefactos generados
├── README.md
├── CHANGELOG.md
└── LICENSE
```

---

## Compilación y pruebas

```bash
# Compilar Java + publicar Windows + build local .NET
./scripts/build.sh

# Ejecutar la batería de pruebas (.NET y Java)
./scripts/test.sh

# Generar el ZIP de publicación
./scripts/package.sh
```

Requisitos para compilar: .NET SDK 10, JDK 17+, `zip`.

---

## Publicación y espejo

El repositorio se publica en GitHub y se replica en GitLab:

- GitHub: `BENDER35/aytoval-contact-finder`
- GitLab: `BENDER_5000/aytoval-contact-finder`

El flujo `.github/workflows/mirror.yml` replica cada push de `master` a GitLab.
El script `scripts/mirror-sync.sh` permite sincronizar manualmente en ambos
sentidos.

---

## Privacidad y uso responsable

- No se recopilan datos personales ni se envía telemetría.
- Los correos y cargos corresponden a información pública de la corporación
  municipal.
- Usa estos datos respetando la normativa de protección de datos y evitando
  comunicaciones masivas no solicitadas.

---

## Licencia

MIT. Consulta [LICENSE](LICENSE).

## Documentación didáctica

- [Guía didáctica (español)](docs/GUIA_DIDACTICA.es.md)
- [Didactic guide (English)](docs/GUIA_DIDACTICA.en.md)
- [Gida didaktikoa (euskera)](docs/GUIA_DIDACTICA.eu.md)
- [Guía didáutica (asturianu)](docs/GUIA_DIDACTICA.ast.md)

---

## Aviso legal

- **Carácter no oficial:** Este proyecto es una iniciativa ciudadana e informativa, sin vinculación con la administración, organismo o empresa cuyos datos se recopilan. No es un canal oficial de atención ni de tramitación.
- **Veracidad y actualización:** Los datos proceden de fuentes públicas y oficiales cuando así se indica, pero pueden contener errores o quedar desactualizados sin previo aviso. Verifica siempre la información en la fuente oficial antes de cualquier uso oficial o relevante.
- **Datos personales:** Solo se incluyen datos de contacto públicos (cargos, teléfonos de centralita/servicios y webs institucionales). Si eres una persona afectada y quieres solicitar la corrección, actualización o eliminación de tus datos, abre un *issue* en este repositorio o contacta con la persona titular del proyecto. El tratamiento se realiza conforme al Reglamento (UE) 2016/679 (RGPD) y la Ley Orgánica 3/2018 (LOPDGDD).
- **Propiedad intelectual y reutilización:** El código se distribuye bajo la licencia indicada en `LICENSE`, si existe. Los datos y contenidos de terceros pertenecen a sus respectivos titulares y deben reutilizarse respetando las condiciones publicadas por cada fuente (por ejemplo, términos de *open data* o licencia ODbL cuando proceda).
- **Responsabilidad:** La persona autora no responde del uso que se haga de la información ni de los daños derivados de decisiones tomadas basándose en ella, ni de los contenidos de los sitios enlazados. El uso de este proyecto implica aceptar este aviso.
- **Emergencias y envío de currículums:** No utilices los teléfonos, correos electrónicos ni direcciones de este directorio para casos de emergencia ni para enviar tu currículum al departamento de recursos humanos de ningún organismo o empresa. En caso de emergencia llama al 112 o contacta directamente con el servicio oficial correspondiente, y para enviar tu currículum utiliza únicamente los canales oficiales de empleo de cada organismo o empresa. Este proyecto es solo un directorio informativo y no es un canal oficial de atención, tramitación ni selección de personal.

<!-- email-linkedin-v1.1.0 -->
## Búsqueda por correo y LinkedIn (v1.1.0, 2026-12-13)

Todas las bases de datos de esta serie aceptan búsqueda por correo electrónico y por cuenta de LinkedIn. Herramienta común sin dependencias:

```bash
python3 buscar_contactos.py --email texto
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

La columna `email_verificacion` indica el estado de cada correo (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) y la columna `linkedin` contiene la página corporativa verificada cuando existe. Detalle por repositorio: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.

---

## Versión para Linux de bajos recursos / equipos antiguos (release aparte)

Se publica una release separada **`v2026.12.20-lowres`** pensada para equipos con pocos recursos o hardware antiguo.

### Qué incluye (cuando aplica)
- `*-lowres-linux-x86_64.zip` / `.tar.gz`: paquete portable para Linux (incluye scripts `.py`/`.sh`, `.jar` Java si existe, y datos). Funciona en PCs antiguos con Linux 32/64-bit y pocos recursos.
- `*_lowres_amd64.deb`: paquete Debian/Ubuntu (amd64) que instala el contenido en `/opt/<app>/` y un lanzador en `/usr/local/bin/`.
- Para repos con Java: se incluye JAR ejecutable (`java -jar ...`) compatible con JRE 8+ (apto para equipos antiguos).
- Para repos con Python: script ejecutable con Python 3 (sin dependencias pesadas).
- Para repos con .NET: se incluye código fuente y se recomienda la build framework-dependent para bajo consumo; binarios self-contained solo en arquitecturas soportadas.

### Recomendaciones para equipos antiguos / bajos recursos
- Linux: usar el `.deb` o el `.tar.gz` portable. Preferir el JAR/script (mínimo consumo de RAM).
- Windows antiguo: usar el `.jar` con JRE 8+ o el `.exe` si se incluye.
- Evitar ejecutar varias búsquedas en paralelo; usar `--help` para opciones de límite.
- No requiere GPU ni servicios en segundo plano.
