# Alcobendas Contactos

Buscador de contactos y personas de referencia del **Ayuntamiento de Alcobendas**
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
Alcobendas.

Incluye:

- **82 contactos** organizados por categoría y distrito: Ayuntamiento, SAC,
  concejalías, departamentos, policía, protección civil, bomberos, cultura,
  deporte, juventud, mujer, bienestar social, empleo, consumo, participación,
  urbanismo, hacienda y más.
- **27 concejales** de la corporación 2023–2027, con partido, cargo, área y
  correo electrónico.
- **38 fuentes oficiales** enlazadas a `alcobendas.org` para poder verificar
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
| Windows | Ninguno. `AlcobendasContactos.exe` es autocontenido (win-x64). |
| Linux / macOS | Java 17 o superior (`java -version`). |

---

## Instalación y uso rápido

### Windows

```bat
AlcobendasContactos.exe --help
AlcobendasContactos.exe search sac
```

También puedes usar el lanzador `alcobendas.bat`.

### Linux / macOS

```bash
chmod +x alcobendas
./alcobendas --help
./alcobendas search sac
```

También puedes ejecutar el JAR directamente:

```bash
java -jar AlcobendasContactos.jar search sac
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
alcobendas search sac

# Buscar cultura solo en el Distrito Norte
alcobendas search cultura --district Norte

# Ver la policía local en JSON
alcobendas list --category Seguridad --json

# Consultar la ficha de la Policía Local (sede central)
alcobendas show policia-central

# Concejales del PSOE
alcobendas people --party PSOE

# Ficha de la alcaldesa
alcobendas person rocio-garcia

# Estadísticas
alcobendas stats

# Comprobar las fuentes oficiales (requiere internet)
alcobendas check-sources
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
alcobendas search sac --json
```

Ejemplo de CSV:

```bash
alcobendas list --category Seguridad --csv > seguridad.csv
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
alcobendas list --data-dir ./data
```

La información se ha contrastado con las páginas oficiales de
`alcobendas.org` (consulta: 10 de diciembre de 2026). Cada contacto indica su
URL de origen en el campo `source`.

> Este proyecto **no es oficial** del Ayuntamiento de Alcobendas. Es una
> herramienta independiente que reutiliza información pública. Ante cualquier
> duda, confirma siempre con la fuente oficial enlazada.

---

## Estructura del proyecto

```
.
├── data/                  # CSV de contactos, personas y fuentes
├── dotnet/                # Implementación Windows (.NET 10)
│   ├── AlcobendasContactos.csproj
│   └── Program.cs
├── java/                  # Implementación Linux (Java 17+)
│   ├── src/AlcobendasContactos.java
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

- GitHub: `BENDER35/alcobendas-contact-finder`
- GitLab: `BENDER_5000/alcobendas-contact-finder`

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
