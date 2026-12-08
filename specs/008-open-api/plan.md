---
description: "Plantilla del plan de implementación"
---

# Plan de implementación: Contrato OpenAPI v1

**Rama**: `008-open-api` | **Fecha**: 2026-11-23 | **Spec**: [spec.md](./spec.md)

**Entrada**: Especificación ubicada en `specs/008-open-api/spec.md`

## Resumen

La iniciativa añade un documento OpenAPI versionado v1 generado automáticamente desde
las Minimal APIs de RealtorApi. El documento se produce durante `dotnet build`,
se almacena en `wwwroot/openapi/v1.json` y se publica como archivo estático mediante
`GET /openapi/v1.json`. No se expondrá una interfaz interactiva.

La verificación combina tres fuentes: inventario runtime de `EndpointDataSource`,
validación Redocly del archivo generado y generación smoke de un cliente C# con NSwag.
No se modificará el modelo persistente ni se aplicarán migraciones.

## Contexto técnico

**Lenguaje y versión**: .NET 11

**Dependencias principales**: ASP.NET Core Minimal APIs, OpenAPI nativo de ASP.NET Core,
Redocly CLI, NSwag.ConsoleCore y xUnit.

**Persistencia**: No aplica. La iniciativa reutiliza el modelo y persistencia existentes
sin cambios de EF Core ni migraciones.

**Pruebas**: xUnit para pruebas específicas de contrato y drift, conforme a la aprobación
explícita de esta especificación. Se mantiene la suite unitaria existente.

**Plataforma objetivo**: Desarrollo local y publicación del backend ASP.NET Core.

**Tipo de proyecto**: Backend de la solución web fullstack existente.

**Objetivos de rendimiento**: Sin objetivo adicional de latencia. La generación debe
completarse durante el build; el documento debe servirse como archivo estático sin
procesamiento HTTP adicional.

**Restricciones**:

- Sin controllers ni cambios arquitectónicos fuera de la infraestructura de contratos.
- Sin Swagger UI, ReDoc UI ni endpoint interactivo.
- Sin edición manual de `v1.json`.
- Sin cambios funcionales en los cinco endpoints existentes.
- Normalizar todas las constraints de ruta antes de comparar drift.
- Redocly debe usar `.redocly.yaml` con `security-defined` deshabilitado y
  `operation-4xx-response` como warning.
- NSwag solo genera artefactos de prueba fuera de runtime.

**Escala y alcance**: Un documento v1 que cubre cinco operaciones HTTP implementadas,
sus parámetros y cuerpos, respuestas ProblemDetails y esquemas reutilizables.

## Decisiones de diseño

### Generación del documento

Se registrará un documento OpenAPI llamado `v1` mediante `builder.Services.AddOpenApi("v1")`.
El proyecto habilitará `OpenApiGenerateDocuments` y fijará
`OpenApiDocumentsDirectory` sobre `wwwroot/openapi` para que `dotnet build` genere
`v1.json` a partir de los endpoints y metadata reales.

`Program.cs` continuará usando `MapSlices()` como registro único de Minimal APIs.
No se registrará `MapOpenApi`, para evitar una superficie runtime adicional.
`UseStaticFiles()` existente servirá el archivo generado mediante la ruta estable
`/openapi/v1.json`.

### Contratos y esquemas compartidos

Los slices existentes serán enriquecidos con metadata OpenAPI mediante `Produces`,
tipos de request/response y metadata de parámetros. La transformación no sustituirá
tipos ni reglas existentes.

Se expondrá un tipo público de contrato `PropertyStatus` como enum de strings para
representar los estados compartidos. Los responses que actualmente devuelven `Status`
como string recibirán el schema reutilizable sin exponer la entidad EF
`Domain.Properties.PropertyStatus`.

`ProblemDetails` y `HttpValidationProblemDetails` serán referenciados desde las respuestas
mediante las primitivas nativas de ASP.NET Core. Sus schemas se resolverán bajo
`components/schemas` por el generador, sin duplicación manual.

### Respuestas HTTP

La metadata OpenAPI conservará las respuestas reales:

- `GET /health`: 200.
- `GET /api/properties`: 200 y 400 para parámetros de consulta inválidos.
- `GET /api/properties/{id}`: 200, 400, 404 y 500.
- `POST /api/properties`: 201 y 400.
- `PUT /api/properties/{id}`: 200, 400, 404 y 500.

Las operaciones PUT o GET por identificador normalizarán cualquier constraint existente
a `/api/properties/{id}` en el documento y en drift.

### Publicación estática

No habrá respuesta generada dinámicamente para `/openapi/v1.json`. El archivo escrito
en `wwwroot/openapi/v1.json` será publicado por el middleware `UseStaticFiles()` existente.
Los archivos y rutas de documentación interactiva no se agregarán.

### Herramientas externas y script

El repositorio tendrá `.redocly.yaml`, `.config/dotnet-tools.json` con
NSwag.ConsoleCore y `support/scripts/openapi-v1.nswag.json`.

`support/scripts/generate-openapi-v1.ps1` ejecutará:

1. `dotnet build` de `RealtorApi`.
2. `npx @redocly/cli lint --config .redocly.yaml app/backend/src/RealtorApi/wwwroot/openapi/v1.json`.
3. `dotnet tool restore`.
4. `dotnet tool run nswag run support/scripts/openapi-v1.nswag.json`.

El script verificará cada prerrequisito y la existencia del documento y del cliente.
Cualquier salida no cero o artefacto ausente finalizará con error explícito.

### Verificación de drift

Las pruebas xUnit construirán la aplicación en TestHost y leerán `EndpointDataSource`
desde el `WebApplication`. Obtendrán método y ruta y eliminarán constraints con el
patrón `:{constraint}`. La comparación será exacta después de normalizar: los cinco
endpoints públicos deberán coincidir con los métodos y paths documentados.

El documento se leerá desde `wwwroot/openapi/v1.json` y se comparará como conjuntos
normalizados de método-ruta. Una diferencia real deberá fallar la prueba.

Las pruebas invocarán Redocly mediante proceso externo y NSwag mediante herramienta local.
Los fallos de herramientas estarán relacionados con prerrequisitos, no ocultos detrás de
resultados exitosos.

## Modelo de datos y contratos

No existen cambios persistentes ni entidades nuevas.

Se reutilizarán:

- `ListPropertiesItemResponse`
- `ListPropertiesResponse`
- `CreatePropertyRequest` y `CreatePropertyResponse`
- `UpdatePropertyRequest` y `UpdatePropertyResponse`
- `GetPropertyByIdRequest` y `GetPropertyByIdResponse`
- `HealthResponse`
- `PropertyStatus` como enum público de contrato

El dominio EF `PropertyStatus` no se expondrá como entidad. Los modelos persistidos
seguirán separados de los contratos públicos.

## Validación

Comandos previstos:

- `dotnet build app/backend/src/RealtorApi/RealtorApi.csproj --tl:off`
- `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj --tl:off`
- `node --version`
- `npm --version`
- `npx @redocly/cli --version`
- `dotnet tool restore`
- `dotnet tool list`
- `npx @redocly/cli lint --config .redocly.yaml app/backend/src/RealtorApi/wwwroot/openapi/v1.json`
- `dotnet tool run nswag run support/scripts/openapi-v1.nswag.json`
- `powershell -ExecutionPolicy Bypass -File support/scripts/generate-openapi-v1.ps1`

Resultado esperado:

- La compilación genera `wwwroot/openapi/v1.json`.
- El lint Redocly termina sin errores.
- Las pruebas de drift detectan toda diferencia real.
- NSwag genera `artifacts/openapi-client-smoke/RealtorApiClient.cs`.
- El script finaliza con rutas y validaciones confirmadas.

## Verificación de la constitución

- [x] La iniciativa deriva de una spec aprobada y sus cambios serán trazables a tareas.
- [x] El backend continúa usando Minimal APIs y la infraestructura ISlice existente.
- [x] No aplica UI, Blazor ni Refit.
- [x] No hay cambios persistentes ni migraciones.
- [x] Las pruebas verifican contrato, drift, lint y consumo mediante NSwag.
- [x] No se agregan frameworks, controllers ni interfaces interactivas prohibidas.

**Excepciones y justificación**: Ninguna. Las pruebas externas están justificadas
explícitamente por la especificación y por los criterios de verificación de drift.

## Estructura del proyecto

### Documentación de la iniciativa

```text
specs/008-open-api/
├── spec.md
├── plan.md
└── tasks.md
```

No se deben crear documentos adicionales en la iniciativa salvo que la constitución y
una tarea aprobada lo permitan expresamente.

### Código fuente

```text
app/
├── backend/
│   └── src/
│       └── RealtorApi/
│           ├── Features/
│           │   └── Properties/
│           ├── Infrastructure/
│           └── wwwroot/openapi/v1.json
├── backend/
│   └── tests/
│       └── RealtorApiTests/
├── artifacts/
│   └── openapi-client-smoke/
└── support/
    └── scripts/
        ├── generate-openapi-v1.ps1
        └── openapi-v1.nswag.json
```

**Decisión de estructura**: El contrato se integra en los slices existentes sin crear
controllers ni nuevas carpetas técnicas globales. El archivo de salida permanece junto al
proyecto, los artefactos smoke bajo `artifacts/` y los scripts bajo `support/scripts/`.
Las pruebas de contrato estarán bajo `app/backend/tests/RealtorApiTests/`.

## Complejidad

Ninguna.
