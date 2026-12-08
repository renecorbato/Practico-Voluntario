# Especificación: Contrato OpenAPI v1

**Rama**: `008-open-api`

**Creada**: 2026-11-23

**Estado**: Implementada
**Transición del flujo**: Borrador → Aprobada → En implementación → Implementada → En implementación → Implementada
**Reapertura excepcional**: Autorizada explícitamente para corregir el cierre incorrecto: `Redocly_Lints_V1_Document` fija rutas Windows para Node/npx-cli.js; CI Linux falla al intentar iniciar `C:\nvm4w\nodejs\node.exe`, mientras que el suite pasa localmente en Windows.
**Cierre de reapertura**: T021 validada con la prueba Redocly dirigida y `dotnet test app/Realtor.sln --tl:off` (85 pruebas aprobadas); las 37 tareas continúan completadas.

**Entrada**: Descripción de la persona solicitante: «Crear una nueva especificación 008-open-api para publicar el contrato HTTP público de RealtorApi como OpenAPI v1, generado desde la implementación real y verificado contra endpoints, validadores y clientes tipados.»

## Escenarios de usuario y pruebas

### Historia de usuario 1 — Consumir el contrato público versionado (Prioridad: P1)

Como desarrolladora o desarrollador integrador, quiero obtener un único documento OpenAPI
v1 estable para conocer todas las operaciones públicas de RealtorApi sin consultar el
código fuente ni una interfaz interactiva.

**Prioridad**: Es el recorrido principal porque convierte la implementación HTTP real en
un artefacto consumible y versionado.

**Prueba independiente**: Solicitar `GET /openapi/v1.json` y comprobar el código 200,
el tipo JSON y la presencia de los cinco endpoints implementados.

**Criterios de aceptación**:

1. **Dado** que RealtorApi está iniciado, **cuando** se solicita
   `GET /openapi/v1.json`, **entonces** la API responde 200 con
   `Content-Type: application/json`.
2. **Dado** que el documento está disponible, **cuando** se inspecciona su contenido,
   **entonces** describe una única versión v1 y el 100 % de las operaciones implementadas:
   `GET /health`, `GET /api/properties`, `GET /api/properties/{id}`,
   `POST /api/properties` y `PUT /api/properties/{id}`.
3. **Dado** que existe una ruta con una constraint del router, por ejemplo `{id:guid}`,
   **cuando** se compara con el contrato y con el resultado de drift,
   **entonces** se normaliza a la forma canónica `{id}`.

### Historia de usuario 2 — Generar y validar sin corrección manual (Prioridad: P1)

Como responsable de integración, quiero regenerar el contrato desde las Minimal APIs y
validarlo con herramientas reproducibles para detectar cambios no documentados.

**Prioridad**: Evita que el documento se vuelva obsoleto o que un contrato válido en
texto no pueda consumirse por herramientas externas.

**Prueba independiente**: Ejecutar el script reproducible y comprobar generación,
linting y generación de cliente tipado.

**Criterios de aceptación**:

1. **Dado** que las herramientas externas requeridas están instaladas, **cuando** se
   ejecuta `support/scripts/generate-openapi-v1.ps1`, **entonces** el script compila
   RealtorApi, genera `wwwroot/openapi/v1.json`, valida el documento y genera el cliente
   de prueba sin errores.
2. **Dado** que falta el documento generado o falla cualquier paso posterior,
   **cuando** se ejecuta el script, **entonces** finaliza con un error explícito y no
   presenta un reporte falso de éxito.
3. **Dado** que la implementación cambia una ruta o operación, **cuando** se ejecutan las
   pruebas de drift, **entonces** la prueba falla hasta que el contrato vuelva a alinearse.

### Historia de usuario 3 — Generar un cliente tipado de humo (Prioridad: P2)

Como consumidor de la API, quiero transformar el documento mediante NSwag sin editar
manualmente tipos o rutas.

**Prioridad**: Comprueba que el contrato puede ser consumido por un generador real y
mantiene tipos compartidos reutilizables.

**Prueba independiente**: Ejecutar NSwag hacia `artifacts/openapi-client-smoke/` y
compilar o inspeccionar el resultado generado.

**Criterios de aceptación**:

1. **Dado** que `openapi/v1.json` es válido, **cuando** se ejecuta el generador con
   NSwag, **entonces** se crea un cliente C# tipado sin correcciones manuales del contrato.
2. **Dado** que existen tipos compartidos, **cuando** se genera el documento,
   **entonces** `PropertyStatus`, `ProblemDetails` y
   `HttpValidationProblemDetails` están definidos en `components/schemas` y se referencian
   mediante `$ref`.

### Casos límite

- Un endpoint real no documentado debe provocar fallo de drift.
- Un path documentado pero sin endpoint real debe provocar fallo de drift.
- Las constraints de rutas no deben provocar diferencias falsas en la comparación.
- Los errores 400 de validación deben representar `HttpValidationProblemDetails`.
- Los errores 404 y 500 deben representar `ProblemDetails`.
- El documento no debe incluir Swagger UI, ReDoc UI ni ningún endpoint interactivo de
  documentación.

## Requisitos

### Requisitos funcionales

- **RF-001**: El sistema DEBE generar un único documento OpenAPI de la versión v1 desde
  la implementación real de las Minimal APIs de RealtorApi.
- **RF-002**: El documento DEBE ubicarse versionado en
  `app/backend/src/RealtorApi/wwwroot/openapi/v1.json`.
- **RF-003**: `GET /openapi/v1.json` DEBE publicar el documento estático y responder 200
  con `Content-Type: application/json`.
- **RF-004**: El documento DEBE representar `GET /health`.
- **RF-005**: El documento DEBE representar `GET /api/properties`.
- **RF-006**: El documento DEBE representar `GET /api/properties/{id}`.
- **RF-007**: El documento DEBE representar `POST /api/properties`.
- **RF-008**: El documento DEBE representar `PUT /api/properties/{id}`.
- **RF-009**: Cada operación DEBE incluir método, ruta, parámetros aplicables,
  request body cuando corresponda y responses de éxito y error.
- **RF-010**: Las constraints del router DEBEN normalizarse a su forma canónica sin
  constraint al construir el inventario y al comprobar drift.
- **RF-011**: Las respuestas ProblemDetails DEBEN representarse de forma consistente.
- **RF-012**: `PropertyStatus`, `ProblemDetails` y `HttpValidationProblemDetails` DEBEN
  estar definidos en `components/schemas` y ser reutilizados mediante `$ref`.
- **RF-013**: El documento DEBE generarse mediante mecanismos de generación de ASP.NET
  Core a partir de la implementación real y no mediante edición manual.
- **RF-014**: La solución NO DEBE incluir Swagger UI, ReDoc UI ni superficies visuales o
  endpoints interactivos de exploración.
- **RF-015**: DEBE existir `.redocly.yaml` en la raíz del repositorio para configurar la
  validación del contrato público.
- **RF-016**: DEBE existir `support/scripts/generate-openapi-v1.ps1`, reproducible y con
  fallo explícito ante generación o validación fallida.
- **RF-017**: El script DEBE ejecutar, en orden, compilación del backend, validación
  Redocly y generación de cliente NSwag.
- **RF-018**: El script DEBE informar la ruta del documento y confirmar las validaciones
  completadas únicamente al finalizar sin errores.
- **RF-019**: Las pruebas xUnit DEBEN comparar `EndpointDataSource` con los paths
  documentados aplicando normalización de constraints.
- **RF-020**: Las pruebas xUnit DEBEN invocar Redocly lint contra el documento generado.
- **RF-021**: Las pruebas xUnit DEBEN invocar NSwag para generar un cliente tipado real
  como smoke test.
- **RF-022**: Una diferencia inducida en endpoints o paths DEBE provocar fallo al 100 %
  de las ejecuciones de drift.

## Requisitos técnicos y herramientas externas

Esta sección define lo que debe estar disponible en la máquina de desarrollo antes de
implementar o validar la característica.

### Requisitos de sistema

- Node.js 20 o superior instalado y disponible en `PATH`.
- npm disponible junto con Node.js.
- `npx` disponible para ejecutar herramientas npm sin instalación global.

### Herramientas NPM

- `@redocly/cli` debe poder ejecutarse mediante
  `npx @redocly/cli --version`.
- Redocly se usa exclusivamente como validador CLI offline durante desarrollo y pruebas.
- `@redocly/cli` no forma parte de la aplicación en runtime ni expone una interfaz
  interactiva.

### Herramientas .NET locales

- NSwag Console Core debe registrarse como herramienta local mediante
  `dotnet-tools.json`.
- Debe ser restaurable con `dotnet tool restore`.
- Debe ejecutarse mediante `dotnet tool run nswag`.
- NSwag se usa exclusivamente para generar un cliente C# tipado de prueba; no sirve
  Swagger, no añade una UI y no participa en el runtime de RealtorApi.

### Archivo de configuración requerido

- `.redocly.yaml` debe existir en la raíz del repositorio.
- Debe deshabilitar la regla `security-defined`, ya que un API público sin autenticación
  no debe considerarse inválido por esta característica.
- Debe degradar `operation-4xx-response` a `warning`.
- Sin este archivo válido, el lint Redocly estricto puede rechazar el contrato público.

### Verificación previa de herramientas

Antes de implementar y validar, una máquina de desarrollo debe pasar estas comprobaciones:

1. `node --version` devuelve una versión mayor o igual a 20.
2. `npm --version` devuelve una versión válida.
3. `npx @redocly/cli --version` devuelve la versión disponible del CLI.
4. `dotnet tool restore` finaliza correctamente.
5. `dotnet tool list` muestra NSwag Console Core disponible.

### Consideración sobre herramientas CLI

Las herramientas `@redocly/cli` y NSwag NO son interfaces interactivas ni componentes
visuales. Ambas son herramientas CLI offline usadas durante desarrollo, generación y
validación. No forman parte de la superficie HTTP de la aplicación en runtime.
La única exclusión visual y interactiva es Swagger UI.

### Entidades principales

- **Documento OpenAPI v1**: Contrato versionado que describe las operaciones públicas,
  parámetros, cuerpos, respuestas y esquemas compartidos.
- **Inventario de endpoints**: Conjunto de pares método-ruta obtenidos de la ejecución
  real mediante `EndpointDataSource` y normalizados para comparación.
- **Esquema compartido**: Tipo reutilizable publicado bajo `components/schemas` y
  referenciado desde operaciones mediante `$ref`.

## Criterios de éxito

- **CE-001**: El 100 % de los endpoints implementados están representados en
  `openapi/v1.json`, incluidos los cinco endpoints en alcance.
- **CE-002**: `GET /openapi/v1.json` responde 200 con JSON en el 100 % de las validaciones
  funcionales.
- **CE-003**: Redocly lint finaliza sin errores al ejecutar
  `npx @redocly/cli lint openapi/v1.json` con `.redocly.yaml` en el 100 % de las
  ejecuciones válidas.
- **CE-004**: Una diferencia inducida entre endpoints reales y documento provoca fallo
  en el 100 % de las pruebas de drift.
- **CE-005**: NSwag genera un cliente C# consumible con
  `dotnet tool run nswag openapi2csclient` sin correcciones manuales del contrato.
- **CE-006**: `generate-openapi-v1.ps1` regenera y valida el documento sin errores.
- **CE-007**: `.redocly.yaml` existe, es válido y contiene la excepción apropiada para
  `security-defined` y la degradación de `operation-4xx-response` a `warning`.

## Supuestos y dependencias

- El desarrollador tiene Node.js 20 o superior y puede ejecutar npx.
- `dotnet-tools.json` incluye NSwag.ConsoleCore restaurable con `dotnet tool restore`.
- `.redocly.yaml` existe en la raíz del repositorio.
- El archivo estático `wwwroot/openapi/v1.json` es servible por la configuración existente
  de archivos estáticos.
- La implementación real del backend prevalece como fuente de verdad sobre contratos
  anteriores o manuales.
- La iniciativa se limita a una única versión de contrato, v1.
- No se modifica el comportamiento funcional de endpoints existentes.
- Las pruebas siguen permitidas como pruebas unitarias o pruebas específicas de contrato
  aprobadas por esta especificación.

## Fuera de alcance

- Swagger UI, ReDoc UI y cualquier interfaz visual de documentación.
- Exploración interactiva de endpoints en runtime.
- Versiones múltiples además de v1.
- Cambios funcionales a los endpoints existentes.
- Autenticación o autorización introducida únicamente por el contrato.
- Publicación de un contrato mantenido manualmente o independiente de la implementación.
