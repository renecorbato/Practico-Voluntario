# Tareas: Contrato OpenAPI v1

**Entrada**: especificación en `specs/008-open-api/spec.md` y plan en
`specs/008-open-api/plan.md`.

**Prerrequisitos**: `spec.md` y `plan.md`.

**Pruebas**: las tareas incluyen pruebas xUnit específicas de contrato y drift
porque la especificación las exige explícitamente.

**Organización**: las tareas se agrupan por historia de usuario para permitir entregas
incrementales verificables.

## Formato

Cada tarea usa formato checklist con ID secuencial, marcador `[P]` cuando puede ejecutarse
en paralelo y etiqueta de historia para las fases de usuario.

## Fase 1: Preparación

**Propósito**: verificar herramientas y dejar preparados los artefactos de configuración
requeridos antes de implementar generación y validación.

- [X] T001 Verificar prerequisitos Node.js 20+, npm y npx mediante
  `node --version`, `npm --version` y `npx @redocly/cli --version` en el entorno de desarrollo.
- [X] T002 Registrar NSwag.ConsoleCore en `dotnet-tools.json` y comprobar que
  `dotnet tool restore` y `dotnet tool list` dejan disponible NSwag en el repositorio.
- [X] T003 [P] Crear `.redocly.yaml` en la raíz con las reglas `security-defined`
  deshabilitada y `operation-4xx-response` degradada a `warning`.
- [X] T004 [P] Crear `support/scripts/openapi-v1.nswag.json` con generación desde
  `app/backend/src/RealtorApi/wwwroot/openapi/v1.json` hacia
  `artifacts/openapi-client-smoke/RealtorApiClient.cs`.

**Punto de control**: las herramientas externas, la configuración Redocly y la
configuración NSwag están disponibles antes de integrar el build OpenAPI.

## Fase 2: Fundamentos

**Propósito**: habilitar la generación nativa v1 y preparar metadata y schemas compartidos
sin crear una UI o una ruta runtime interactiva.

- [X] T005 Añadir la generación de documentos OpenAPI en
  `app/backend/src/RealtorApi/RealtorApi.csproj`, incluyendo `OpenApiGenerateDocuments`,
  el nombre de documento `v1` y `OpenApiDocumentsDirectory=wwwroot/openapi`.
- [X] T006 Registrar `AddOpenApi("v1")` en
  `app/backend/src/RealtorApi/Program.cs` sin registrar `MapOpenApi` ni Swagger UI.
- [X] T007 [P] Crear el contrato público compartido `PropertyStatus` como enum de strings
  en `app/backend/src/RealtorApi/Features/Properties/PropertyStatus.cs`,
  sin exponer la entidad persistida `Domain.Properties.PropertyStatus`.
- [X] T008 [P] Configurar metadata de respuestas y tipos públicos en los slices de
  `app/backend/src/RealtorApi/Features/Health/HealthEndpoint.cs`,
  `app/backend/src/RealtorApi/Features/Properties/ListProperties/ListPropertiesSlice.cs`,
  `app/backend/src/RealtorApi/Features/Properties/GetPropertyById/GetPropertyByIdSlice.cs`,
  `app/backend/src/RealtorApi/Features/Properties/CreateProperty/CreatePropertySlice.cs` y
  `app/backend/src/RealtorApi/Features/Properties/UpdateProperty/UpdatePropertySlice.cs`.
- [X] T009 Actualizar los responses de propiedad existentes para usar `PropertyStatus`
  en lugar de exponer la entidad de dominio persistida,
  manteniendo los campos públicos aprobados.
- [X] T010 Verificar que `ProblemDetails` y `HttpValidationProblemDetails` quedan definidos
  como schemas reutilizados por la generación nativa y referenciados mediante `$ref`.

**Punto de control**: el build debe producir el documento base v1 y las estructuras
compartidas deben resolver sin reemplazar tipos ni comportamiento HTTP existente.

## Fase 3: Historia de usuario 1 — Consumir el contrato público versionado (Prioridad: P1)

**Objetivo**: publicar `GET /openapi/v1.json` con el 100 % de las operaciones implementadas
y el formato OpenAPI versionado.

**Prueba independiente**: compilar, iniciar RealtorApi y verificar 200, JSON,
los cinco endpoints y ausencia de Swagger UI o rutas interactivas.

### Pruebas

- [X] T011 [P] [US1] Agregar una prueba xUnit para comprobar que
  `GET /openapi/v1.json` responde 200 con `Content-Type: application/json` en
  `app/backend/tests/RealtorApiTests/OpenApi/OpenApiPublicationTests.cs`.
- [X] T012 [P] [US1] Agregar una prueba xUnit para comprobar que los cinco paths y métodos
  están presentes en `app/backend/src/RealtorApi/wwwroot/openapi/v1.json` en
  `app/backend/tests/RealtorApiTests/OpenApi/OpenApiDocumentTests.cs`.
- [X] T013 [P] [US1] Agregar una prueba xUnit para rechazar referencias inline duplicadas
  y verificar que `PropertyStatus`, `ProblemDetails` y
  `HttpValidationProblemDetails` existen bajo `components/schemas` en
  `app/backend/tests/RealtorApiTests/OpenApi/OpenApiSchemaTests.cs`.

### Implementación

- [X] T014 [US1] Generar y versionar
  `app/backend/src/RealtorApi/wwwroot/openapi/v1.json` mediante el build nativo,
  sin edición manual del archivo.
- [X] T015 [US1] Completar metadata de método, ruta, parámetros, request body y responses
  de éxito/error en los slices existentes del alcance.
- [X] T016 [US1] Confirmar que `UseStaticFiles()` publica el JSON generado desde
  `app/backend/src/RealtorApi/Program.cs` y que no existen endpoints UI interactivos.
- [X] T017 [US1] Ejecutar las pruebas específicas de publicación y schemas con
  `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj --tl:off`.

**Punto de control**: el documento estático contiene los cinco endpoints, schemas
reutilizables y una respuesta HTTP 200 sin superficies interactivas.

## Fase 4: Historia de usuario 2 — Generar y validar sin corrección manual (Prioridad: P1)

**Objetivo**: disponer de un script reproducible y una prueba automática de drift que
compare `EndpointDataSource` con los paths documentados.

**Prueba independiente**: ejecutar drift válido e inducir una diferencia controlada;
validar que la diferencia produce fallo y la versión alineada pasa.

### Pruebas

- [X] T018 [P] [US2] Crear pruebas xUnit de normalización que eliminen constraints como
  `:guid` y comparen `/api/properties/{id}` en
  `app/backend/tests/RealtorApiTests/OpenApi/OpenApiRouteNormalizationTests.cs`.
- [X] T019 [P] [US2] Crear una prueba xUnit que compare el inventario runtime obtenido de
  `EndpointDataSource` contra los métodos y paths normalizados del documento en
  `app/backend/tests/RealtorApiTests/OpenApi/OpenApiDriftTests.cs`.
- [X] T020 [P] [US2] Crear una prueba xUnit que induzca drift entre el inventario y el
  documento y confirme que la comparación devuelve una diferencia detectable en
  `app/backend/tests/RealtorApiTests/OpenApi/OpenApiDriftTests.cs`.
- [X] T021 [P] [US2] Crear una prueba xUnit que invoque Redocly lint sobre
  `app/backend/src/RealtorApi/wwwroot/openapi/v1.json` mediante el CLI externo en
  `app/backend/tests/RealtorApiTests/OpenApi/OpenApiRedoclyTests.cs`.

### Implementación

- [X] T022 [US2] Crear `support/scripts/generate-openapi-v1.ps1` con compilación,
  comprobación de artefacto, lint Redocly, restauración, generación NSwag y fallos explícitos.
- [X] T023 [US2] Implementar las rutas de prueba y comparación normalizada del drift
  en `app/backend/tests/RealtorApiTests/OpenApi/`, manteniendo cada helper sin lógica
  duplicada.
- [X] T024 [US2] Ejecutar el script reproducible y corregir exclusivamente la generación
  o metadata necesaria hasta que build, Redocly y NSwag completen sin errores.
- [X] T025 [US2] Ejecutar las pruebas específicas de drift y Redocly con
  `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj --tl:off`.

**Punto de control**: una diferencia real produce fallo; el estado alineado pasa lint,
drift y generación sin correcciones manuales del JSON.

## Fase 5: Historia de usuario 3 — Generar un cliente tipado de humo (Prioridad: P2)

**Objetivo**: demostrar que NSwag puede consumir v1 y generar un cliente C# tipado
sin modificaciones manuales del contrato.

**Prueba independiente**: ejecutar NSwag y confirmar que existe el cliente generado
y contiene tipos y operaciones consumibles.

### Pruebas

- [X] T026 [P] [US3] Crear una prueba xUnit que invoque NSwag mediante herramienta local
  y confirme la generación de
  `artifacts/openapi-client-smoke/RealtorApiClient.cs` en
  `app/backend/tests/RealtorApiTests/OpenApi/OpenApiNswagSmokeTests.cs`.
- [X] T027 [P] [US3] Crear una prueba xUnit que inspeccione que el cliente generado
  referencia métodos y tipos correspondientes a los cinco endpoints en
  `app/backend/tests/RealtorApiTests/OpenApi/OpenApiNswagSmokeTests.cs`.

### Implementación

- [X] T028 [US3] Ajustar `support/scripts/openapi-v1.nswag.json` hasta que NSwag genere
  el cliente C# tipado sin correcciones manuales del documento.
- [X] T029 [US3] Verificar que el cliente smoke incluye clientes o métodos tipados para
  `GET /health`, propiedades, detalle, creación y actualización.
- [X] T030 [US3] Ejecutar las pruebas específicas de NSwag con
  `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj --tl:off`.

**Punto de control**: NSwag genera el artefacto C# esperado y los cinco endpoints son
consumibles sin cambiar el contrato manualmente.

## Fase 6: Verificación final

**Propósito**: validar el contrato completo, el script reproducible y todos los criterios
medibles de la especificación.

- [X] T031 [P] Ejecutar
  `npx @redocly/cli lint --config .redocly.yaml app/backend/src/RealtorApi/wwwroot/openapi/v1.json`
  y verificar ausencia de errores.
- [X] T032 [P] Ejecutar
  `dotnet tool restore` y
  `dotnet tool run nswag run support/scripts/openapi-v1.nswag.json`.
- [X] T033 Ejecutar `dotnet build app/backend/src/RealtorApi/RealtorApi.csproj --tl:off`
  y confirmar regeneración de `app/backend/src/RealtorApi/wwwroot/openapi/v1.json`.
- [X] T034 Ejecutar toda la suite con
  `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj --tl:off`.
- [X] T035 Ejecutar
  `powershell -ExecutionPolicy Bypass -File support/scripts/generate-openapi-v1.ps1`
  y verificar éxito completo, ruta del documento y artefacto NSwag.
- [X] T036 Confirmar manual o automáticamente que no existen Swagger UI, ReDoc UI,
  MapOpenApi ni endpoints interactivos en `app/backend/src/RealtorApi/`.
- [X] T037 Confirmar trazabilidad completa entre RF-001 a RF-022 y CE-001 a CE-007
  contra las tareas y resultados de `specs/008-open-api/spec.md`.

**Punto de control**: compilación, suite, lint, drift, NSwag y script reproducible pasan;
el contrato cubre el 100 % de los endpoints sin UI interactiva.

## Dependencias y orden de ejecución

### Dependencias entre fases

- Preparación: no depende de otras fases.
- Fundamentos: depende de preparación y bloquea todas las historias.
- Historia 1: depende de los fundamentos.
- Historia 2: depende de la generación y publicación de la Historia 1.
- Historia 3: depende del documento válido producido por la Historia 1.
- Verificación final: depende de las tres historias.

### Dependencias entre historias

- **US1 (P1)**: publicación y schemas; depende de los fundamentos.
- **US2 (P1)**: drift y validación reproducible; depende del documento producido por US1.
- **US3 (P2)**: smoke NSwag; depende del documento válido producido por US1.

### Dentro de cada historia

- Las pruebas preceden o acompañan la implementación verificable.
- No se modifica el modelo persistente ni se generan migraciones.
- Las constraints de rutas se normalizan antes de cada comparación.
- Las respuestas ProblemDetails se representan de forma consistente.
- Cada tarea completada se marca `[X]` únicamente después de verificarla.

## Oportunidades de paralelismo

- T002, T003 y T004 pueden avanzar en paralelo una vez que T001 confirme Node y npm.
- T007 y T008 pueden ejecutarse en paralelo porque editan archivos distintos.
- T011, T012 y T013 pueden ejecutarse en paralelo dentro de US1.
- T018, T019, T020 y T021 pueden ejecutarse en paralelo dentro de US2.
- T026 y T027 pueden ejecutarse en paralelo dentro de US3.
- T031 y T032 pueden ejecutarse en paralelo en la verificación final.

## Estrategia de implementación

1. Completar preparación y fundamentos aprobados.
2. Implementar y verificar primero US1 como MVP del documento público.
3. Implementar US2 para drift y regeneración reproducible.
4. Implementar US3 para consumo NSwag.
5. Ejecutar el script completo y toda la suite antes del cierre.
