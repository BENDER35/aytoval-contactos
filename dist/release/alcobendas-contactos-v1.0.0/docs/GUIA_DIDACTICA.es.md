# Guía didáctica — Alcobendas Contactos

Esta guía explica, paso a paso y sin conocimientos previos de programación, cómo
instalar, usar, actualizar y compilar **Alcobendas Contactos**, el buscador de
contactos y personas de referencia del Ayuntamiento de Alcobendas.

> Documentación relacionada: [README en español](../README.md) ·
> [English](README.en.md) · [Euskera](README.eu.md) ·
> [Asturianu/Bable](README.ast.md)

---

## 1. ¿Para qué sirve esta herramienta?

Imagina que necesitas llamar al Servicio de Atención Ciudadana (SAC) pero no
recuerdas su horario, o que quieres escribir a la concejala de Cultura y no
sabes cuál es su correo. Con Alcobendas Contactos basta un comando:

```bash
alcobendas search sac
alcobendas people --party PSOE
```

La herramienta responde al instante, sin abrir el navegador y sin conexión a
internet, porque los datos oficiales van guardados dentro del propio programa.

### A quién va dirigida

- **Ciudadanía**: para localizar teléfonos, correos, direcciones y horarios.
- **Asociaciones y colectivos**: para contactar con áreas municipales.
- **Periodistas**: para verificar cargos y fuentes oficiales.
- **Empresas**: para localizar los departamentos de licencias, empleo o consumo.
- **Personal municipal y docentes**: como material de ejemplo y de consulta.

### Qué contiene

| Bloque | Cantidad | Ejemplo |
|---|---|---|
| Contactos municipales | 82 | SAC, Policía Local, Casa de la Mujer, OMIC |
| Concejales (2023–2027) | 27 | Alcaldesa, concejalías, portavoces |
| Fuentes oficiales | 38 | Páginas de `alcobendas.org` |

---

## 2. Cómo está construida

El proyecto tiene dos implementaciones independientes que ofrecen el mismo
resultado:

```
                 ┌─────────────────────────┐
                 │   data/*.csv (oficial)   │
                 └────────────┬────────────┘
                              │ incrustados al compilar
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
- La versión **Windows** se compila con .NET 10 en un único `.exe`
  autocontenido: no hay que instalar nada.
- La versión **Linux/macOS** se compila con Java 17 y se empaqueta en un `.jar`
  ejecutable.
- Al compilar, los CSV se **incrustan** en el binario. Por eso funciona sin
  internet y sin ficheros externos.

---

## 3. Instalación en Windows

1. Descarga el ZIP de la última versión y descomprímelo.
2. Abre la carpeta `windows`.
3. Haz clic derecho en una zona vacía y elige **Abrir en Terminal** (o
   **Abrir ventana de PowerShell aquí**).
4. Comprueba que funciona:

```bat
AlcobendasContactos.exe --help
```

Deberías ver la lista de comandos. Si aparecen caracteres raros en lugar de
acentos, ejecuta antes:

```bat
chcp 65001
```

> **Consejo:** puedes copiar `AlcobendasContactos.exe` a cualquier carpeta o
> incluso a un lápiz USB. Es un único fichero autosuficiente.

---

## 4. Instalación en Linux o macOS

1. Comprueba que tienes Java 17 o superior:

```bash
java -version
```

Si no lo tienes:

```bash
# Debian / Ubuntu
sudo apt install openjdk-17-jre

# Fedora
sudo dnf install java-17-openjdk

# macOS con Homebrew
brew install openjdk@17
```

2. Entra en la carpeta `linux` y da permisos al lanzador:

```bash
chmod +x alcobendas
```

3. Pruébalo:

```bash
./alcobendas --help
```

También puedes ejecutar el JAR directamente:

```bash
java -jar AlcobendasContactos.jar --help
```

---

## 5. Primeros pasos

### 5.1 Ver la ayuda

```bash
alcobendas --help
```

La ayuda está disponible en cuatro idiomas:

```bash
alcobendas --help --lang es
alcobendas --help --lang en
alcobendas --help --lang eu
alcobendas --help --lang ast
```

### 5.2 Buscar

La búsqueda recorre **todos los campos** (nombre, categoría, distrito,
dirección, teléfonos, correos, horario, responsable y descripción):

```bash
alcobendas search sac
alcobendas search cultura
alcobendas search "bienestar social"
```

Puedes combinar varias palabras: se muestran los contactos que contienen
**todas** ellas.

```bash
alcobendas search cultura norte
```

### 5.3 Listar y filtrar

```bash
alcobendas list
alcobendas list --category Seguridad
alcobendas list --district Urbanizaciones
alcobendas list --category Cultura --district Norte
```

### 5.4 Ver una ficha completa

Cada contacto tiene un identificador (`id`) que aparece en la primera columna:

```bash
alcobendas show policia-central
alcobendas show casa-mujer
```

### 5.5 Personas de la corporación

```bash
alcobendas people
alcobendas people --party PSOE
alcobendas people --area Personas
alcobendas person rocio-garcia
```

### 5.6 Fuentes y estadísticas

```bash
alcobendas sources
alcobendas stats
```

### 5.7 Comprobar las fuentes en línea

Si tienes internet, este comando visita cada URL oficial y avisa si alguna ha
dejado de responder:

```bash
alcobendas check-sources
```

> Puede tardar unos segundos: comprueba 38 páginas con 4 peticiones en paralelo.

---

## 6. La búsqueda no distingue acentos

Esto es muy útil cuando se escribe rápido:

```bash
alcobendas search malaga     # encuentra "Málaga"
alcobendas search atencion   # encuentra "Atención"
alcobendas search policia    # encuentra "Policía"
```

Funciona igual con mayúsculas y minúsculas. Prueba:

```bash
alcobendas search MÁLAGA
alcobendas search mAlAgA
```

Los tres comandos devuelven exactamente lo mismo.

---

## 7. Formatos de salida

### Tabla (por defecto)

Pensada para leer en la consola. Solo muestra las columnas esenciales.

### JSON

Ideal para programar o integrar en otra aplicación:

```bash
alcobendas search sac --json
alcobendas people --party PSOE --json
alcobendas stats --json
```

Ejemplo de uso con `jq` para quedarte solo con los nombres:

```bash
alcobendas list --json | jq -r '.[].name'
```

### CSV

Perfecto para Excel o LibreOffice:

```bash
alcobendas list --csv > contactos.csv
alcobendas list --category Seguridad --csv > seguridad.csv
```

En Excel: **Datos → Obtener datos → Desde texto/CSV** y elige UTF-8 para que
los acentos se vean bien.

---

## 8. Limitar resultados

```bash
alcobendas list --limit 5
alcobendas search cultura --limit 3
```

Muy útil dentro de scripts o cuando solo quieres un vistazo rápido.

---

## 9. Usar datos actualizados sin recompilar

Los datos van incrustados, pero puedes sustituirlos por otros CSV externos con
`--data-dir`:

```bash
alcobendas list --data-dir ./data
```

Debes tener en esa carpeta los tres ficheros con el mismo nombre y columnas:

- `contacts.csv`
- `people.csv`
- `sources.csv`

Así puedes corregir un teléfono o añadir un contacto sin tocar el código.

---

## 10. Compilar desde el código fuente

### Requisitos

- .NET SDK 10 (para Windows)
- JDK 17 o superior (para Java)
- `zip` (para el paquete de publicación)

### Compilar todo

```bash
./scripts/build.sh
```

El script hace tres cosas:

1. Compila Java y genera `dist/linux/AlcobendasContactos.jar`.
2. Publica la versión Windows autocontenida en `dist/windows/`.
3. Compila .NET para pruebas locales en `dist/dotnet-local/`.

### Ejecutar las pruebas

```bash
./scripts/test.sh
```

La batería compara ambas implementaciones y comprueba búsquedas, filtros,
acentos, idiomas, JSON, CSV y códigos de error. Debe terminar con
`0 fallidas`.

### Generar el ZIP de publicación

```bash
./scripts/package.sh
```

Crea `dist/release/alcobendas-contactos-v1.0.0.zip` con las versiones Windows y
Linux, los datos, la documentación y los checksums SHA-256.

---

## 11. Actualizar los datos oficiales

1. Abre la página oficial del servicio en `alcobendas.org`.
2. Localiza el teléfono, correo o responsable.
3. Edita el CSV correspondiente en `data/`.
4. Actualiza la columna `source` con la URL exacta.
5. Vuelve a compilar y ejecutar las pruebas.

> **Importante:** respeta las mayúsculas y acentos originales; la búsqueda ya
> se encarga de normalizarlos. Si un campo contiene comas, enciérralo entre
> comillas dobles (`"..."`).

---

## 12. Publicación y espejo GitHub ↔ GitLab

El proyecto se publica en GitHub y se replica en GitLab:

- GitHub: `BENDER35/alcobendas-contact-finder`
- GitLab: `BENDER_5000/alcobendas-contact-finder`

### Espejo automático (GitHub → GitLab)

Cada push a `master` dispara `.github/workflows/mirror.yml`, que envía el
código a GitLab usando el secreto `GITLAB_TOKEN`.

### Espejo manual bidireccional

```bash
./scripts/mirror-sync.sh
```

El script descarga ambos remotos, integra los cambios que falten y publica en
los dos. Si hay conflicto, se detiene y te pide resolverlo a mano.

---

## 13. Solución de problemas

| Síntoma | Causa probable | Solución |
|---|---|---|
| `java: command not found` | No hay JRE instalado | Instala OpenJDK 17+ |
| `Permission denied` en Linux | Falta permiso de ejecución | `chmod +x alcobendas` |
| Acentos raros en Windows | Consola sin UTF-8 | `chcp 65001` |
| `No se han encontrado resultados` | Término inexistente | Prueba otra palabra o `list` |
| `check-sources` falla | Sin internet o web caída | Revisa la conexión o la URL |
| JSON inválido tras editar CSV | Comillas mal cerradas | Revisa el CSV y vuelve a compilar |

---

## 14. Glosario

- **SAC**: Servicio de Atención Ciudadana.
- **OMIC**: Oficina Municipal de Información al Consumidor.
- **SAV**: Servicio de Asistencia a la Víctima.
- **CSV**: fichero de texto con valores separados por comas.
- **JSON**: formato de datos estructurado, muy usado en programación.
- **JAR**: paquete ejecutable de Java.
- **Autocontenido**: que no necesita instalar nada más para funcionar.

---

## 15. Ejercicios propuestos

1. Localiza el teléfono de la Casa de la Mujer.
2. Averigua cuántos concejales tiene el PSOE.
3. Exporta todos los contactos de Seguridad a CSV y ábrelos en Excel.
4. Busca `policia` y comprueba que aparecen las tres sedes.
5. Muestra la ficha de la alcaldesa en JSON.
6. Cambia el idioma de la ayuda a euskera y a asturiano.
7. Ejecuta `stats` y localiza la categoría con más contactos.
8. Comprueba las fuentes con `check-sources` y anota cuántas responden.

---

## 16. Buenas prácticas y privacidad

- Usa los datos solo para fines legítimos de información y contacto.
- No hagas envíos masivos de correo no solicitados.
- Cita la fuente oficial cuando publiques un dato.
- Si detectas un error, corrige el CSV y actualiza la URL de origen.
- Este proyecto **no es oficial** del Ayuntamiento: es una herramienta
  independiente sobre información pública.

---

## 17. Licencia

MIT. Puedes usar, copiar, modificar y distribuir el proyecto citando la
licencia original. Consulta [LICENSE](../LICENSE).
