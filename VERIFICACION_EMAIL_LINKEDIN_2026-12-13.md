# Verificación email + LinkedIn — paginas_amarillas_aytovalvalle (v1.1.0, 2026-12-13)

Actualización masiva de la serie `paginas_amarillas_*`: búsqueda por correo y LinkedIn, verificación de correos e importación desde `sc_env_can (open)/enviados.json`.

- LinkedIn corporativo asignado: `https://www.linkedin.com/company/ayuntamiento-de-valle-de-la-serena`
- Filas con LinkedIn tras la actualización: 93
- Correos con MX correcto en esta pasada: 1
- Correos importados desde enviados.json: 0

## Corréos con sintaxis válida pero SIN registro MX (revisar)

- `aisotos@aytoval.org`
- `alcaldia@aytoval.org`
- `aretolaza@aytoval.org`
- `asanchezs@aytoval.org`
- `asistenciavictima@aytoval.org`
- `bfernandezs@aytoval.org`
- `bvirto@aytoval.org`
- `c.asociaciones@aytoval.org`
- `casamujer@aytoval.org`
- `ccapdevila@aytoval.org`
- `cecervantes@aytoval.org`
- `centrodearte@aytoval.org`
- `centrodeformacion@aytoval.org`
- `cggaitan@aytoval.org`
- `cmartinezc@aytoval.org`
- `compras@aytoval.org`
- `comunicacion@aytoval.org`
- `concejaliaeconomia@aytoval.org`
- `concejaliaeducacion@aytoval.org`
- `consultasconsumo@aytoval.org`
- `contratacion@aytoval.org`
- `cooperacion@aytoval.org`
- `crodrigom@aytoval.org`
- `cultura@aytoval.org`
- `cvillalon@aytoval.org`
- `departamentodeurbanismo@aytoval.org`
- `deportes@aytoval.org`
- `desarrolloeconomico@aytoval.org`
- `distritocentro@aytoval.org`
- `earranz@aytoval.org`
- `educacion@aytoval.org`
- `emusicaydanza@aytoval.org`
- `fcasanova@aytoval.org`
- `fmartinez@aytoval.org`
- `fmontenegro@aytoval.org`
- `infancia@aytoval.org`
- `info@aytoval.org`
- `informatica@aytoval.org`
- `innovaciontecnologica@aytoval.org`
- `japolo@aytoval.org`
- `jefaturapolicia@aytoval.org`
- `jmontero@aytoval.org`
- `jrodriguezb@aytoval.org`
- `juventud@aytoval.org`
- `ludoteca.pjc@aytoval.org`
- `m.ambiente@aytoval.org`
- `mayores@aytoval.org`
- `mcarcas@aytoval.org`
- `mespin@aytoval.org`
- `mgarciaa@aytoval.org`
- `mguadalfajara@aytoval.org`
- `mjortiz@aytoval.org`
- `mmartin@aytoval.org`
- `mmorales@aytoval.org`
- `movilidadytransportes@aytoval.org`
- `mrodriguez@aytoval.org`
- `oculebradas@aytoval.org`
- `oij@imagina.aytoval.org`
- `padron@aytoval.org`
- `participacion@aytoval.org`
- `piv@aytoval.org`
- `proteccioncivil@aytoval.org`
- `psico@aytoval.org`
- `puntopae@aytoval.org`
- `rentas@aytoval.org`
- `rgarciaa@aytoval.org`
- `sac@aytoval.org`
- `salud@aytoval.org`
- `seguridadciudadana@aytoval.org`
- `tesoreria@aytoval.org`
- `trafico@aytoval.org`
- `uac.sciudadana@aytoval.org`
- `urbanismoylicencias@aytoval.org`

## Correos con sintaxis inválida (revisar)

- `+34 91 659 76 00`
- `+34 924 00 00 00`
- `28100`
- `Valle de la Serena`
- `https://www.aytoval.org/es/ayuntamiento/gobierno-y-administracion/concejalias`

## Ficheros de datos

- CSV `data/contacts.csv`: 81 filas, 67 con LinkedIn
- CSV `data/people.csv`: 27 filas, 26 con LinkedIn

## Avisos

- CRITICO: plantilla clonada de Alcobendas; persona de referencia y dominio @aytoval.org inventados. Rehacer con datos reales de Valle de la Serena.

## Idiomas de documentación

- es: `README.md`
- en: `docs/README.en.md`
- eu: `docs/README.eu.md`
- ast: `docs/README.ast.md`

## Búsqueda por correo / LinkedIn

```bash
python3 buscar_contactos.py --email texto
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```


Nota: `email_verificacion` = `ok_mx` (sintaxis + MX), `sintaxis_ok_sin_mx`, `sintaxis_invalida` o `sin_correo_publicado`. La titularidad de los correos importados desde enviados.json se infiere del localpart/dominio y debe confirmarse en la fuente oficial. No se han añadido perfiles personales de LinkedIn sin verificación concluyente.
