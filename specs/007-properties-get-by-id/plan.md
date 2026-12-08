# Plan de implementación: Consulta de propiedad por identificador

**Rama**: `007-properties-get-by-id` | **Fecha**: 2026-11-22 | **Spec**: [spec.md](./spec.md)

**Entrada**: Especificación ubicada en `specs/007-properties-get-by-id/spec.md`.

## Resumen

La iniciativa añade `GET /api/properties/{id}` como un corte vertical independiente bajo
`Features/Properties/GetPropertyById`. El slice registrará el endpoint, validará el
identificador, delegará la consulta en un handler y mapeará un contrato público unitario.

El handler consultará `AppDbContext.Properties` sin tracking, resolverá el identificador
como Guid y traducirá ausencia, invalidación y fallos internos a resultados HTTP consistentes.
El mapping reutilizará el criterio aprobado por la especificación 004 para convertir
`ImageUrl` en una URL absoluta con `Request.Scheme`, `Request.Host` y
`/assets/properties/{fileName}`. No se modificará el modelo persistente ni se crearán migraciones.

## Contexto técnico

**Lenguaje y versión**: .NET 11

**Dependencias principales**: ASP.NET Core Minimal APIs, EF Core, Npgsql,
FluentValidation y el sistema existente de archivos estáticos.

**Persistencia**: PostgreSQL con Npgsql. No aplica cambio de esquema ni migración:
se reutiliza `AppDbContext`, `Property` y las imágenes persistidas por iniciativas previas.

**Pruebas**: xUnit. Solo pruebas unitarias para validación, consulta, errores, mapping
de imagen y propagación de cancelación, conforme a la constitución.

**Plataforma objetivo**: Backend ASP.NET Core local y publicado.

**Tipo de proyecto**: Backend dentro de la solución web fullstack existente.

**Objetivos de rendimiento**: Una consulta individual sin seguimiento de EF y sin consultas
adicionales por imagen. La respuesta válida debe quedar disponible en menos de 500 ms
para el percentil 95 de 100 solicitudes funcionales en el entorno de prueba.

**Restricciones**:

- Sin controllers, repositorios triviales ni MediatR.
- Sin entidades EF Core en los contratos públicos.
- Sin cambios persistentes ni migraciones.
- Sin paginación ni metadatos unitarios.
- `id` inválido devuelve 400; Guid válido inexistente devuelve 404.
- La ruta no debe usar una restricción `:guid`, ya que esa restricción produciría 404
  automático para identificadores con formato inválido.
- Las operaciones de lectura deben aceptar y propagar `CancellationToken`.
- `imageUrl` debe construirse a partir de la solicitud actual y nunca exponerse desde
  una ruta física o URL relativa persistida sin completar.

**Escala y alcance**: Consulta individual sobre el catálogo existente. Una propiedad por
solicitud y como máximo una URL pública derivada de su imagen asociada.

## Decisiones de diseño

### Validación del identificador

`GetPropertyByIdRequest` representará el valor de ruta como `string` para permitir que
el endpoint capture formatos inválidos y devuelva el 400 exigido por la especificación.
`GetPropertyByIdValidator` exigirá que el valor sea no vacío y que `Guid.TryParse` pueda
convertirlo. Así se evita que una restricción de ruta termine con 404 sin validación.

El slice usará `/api/properties/{id}` sin `:guid`, resolverá el handler mediante
`[FromServices]`, aplicará `ValidationFilterFactory.Create()` y delegará el resultado.
El contrato público seguirá estando separado de `Property`.

### Consulta y resultado

`GetPropertyByIdHandler` implementará `IHandler` y recibirá `AppDbContext`.
Convertirá el identificador validado a Guid y consultará
`context.Properties.AsNoTracking().Where(property => property.Id == id).Select(...)`.

La proyección incluirá exactamente `id`, `title`, `description`, `address`, `price`,
`status`, `bedroomCount`, `bathroomCount`, `areaSquareMeters` e `imageUrl`.
No se consultarán colecciones ni propiedades de navegación.

Ante ausencia, el handler devolverá `404` mediante `Result<GetPropertyByIdResponse>` con
`ProblemDetails`. Ante una excepción de lectura distinta de cancelación, registrará el
error estructuradamente y devolverá `500` con un detalle interno seguro. Ante cancelación,
propagará `OperationCanceledException` y no producirá una respuesta parcial.

### Mapping y URL pública

`GetPropertyByIdMapping` copiará una proyección explícita a
`GetPropertyByIdResponse`. Si la propiedad tiene `ImageUrl`, extraerá solo el nombre final
del archivo y construirá con `UriHelper.BuildAbsolute`:

`{Request.Scheme}://{Request.Host}/assets/properties/{fileName}`

Si `ImageUrl` es nulo o vacío, `imageUrl` será nulo. Se usará `Uri.EscapeDataString`
para mantener el nombre como segmento público. La mapping no consultará archivos ni
persistencia y no devolverá directorios físicos.

### Contratos HTTP

El slice devolverá:

- `200` con `GetPropertyByIdResponse` cuando exista la propiedad.
- `400` con ProblemDetails cuando `id` esté vacío o no sea Guid.
- `404` con ProblemDetails cuando el Guid válido no exista.
- `500` con ProblemDetails ante fallos internos.

No se devolverá colección ni metadatos de paginación.

## Modelo de datos y contratos

No existen cambios persistentes. La consulta reutiliza los campos aprobados de `Property`:

- `Id`
- `Title`
- `Description`
- `Address`
- `Price`
- `Status`
- `BedroomCount`
- `BathroomCount`
- `AreaSquareMeters`
- `ImageUrl`

`GetPropertyByIdRequest` contiene el identificador público de ruta como texto antes de la
validación. `GetPropertyByIdResponse` es el contrato explícito de salida descrito en el
OpenAPI de la iniciativa. `GetPropertyByIdMapping` realiza la transformación y construcción
de URL pública sin exponer `Property`.

## Decisiones de errores

- Id vacío o con formato distinto de Guid: `400` con detalle asociado a `id`.
- Guid válido sin propiedad: `404` con detalle de recurso no encontrado.
- `ImageUrl` nulo o vacío: éxito `200` con `imageUrl: null`.
- Excepción EF o de lectura: `500` con título y detalle seguros, sin rutas físicas ni
  excepciones internas.
- Cancelación del cliente: propagación de cancelación y ausencia de resultado parcial.

No se invoca manualmente seeding ni migración. No se usa `GetPendingMigrationsAsync`,
`EnsureCreatedAsync` ni SQL manual.

## Pruebas y validación

Pruebas unitarias previstas:

- Propiedad existente devuelve `200` y todos los campos públicos.
- Guid inexistente devuelve `404` con ProblemDetails.
- Texto vacío o no Guid devuelve `400` asociado a `id`.
- `ImageUrl` válido genera una URL absoluta con el esquema y host efectivos.
- URL de imagen no devuelve rutas físicas ni rutas relativas persistidas.
- Propiedad sin imagen devuelve `imageUrl = null`.
- La consulta recibe y propaga `CancellationToken`.
- Excepción de EF produce `500` con ProblemDetails seguro.
- La respuesta no contiene metadatos de paginación ni entidades EF.

Comandos de verificación:

- `dotnet build app/backend/src/RealtorApi/RealtorApi.csproj`
- `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`

Revisión manual posterior:

- Estado 200 con propiedad existente.
- Estado 404 con Guid válido inexistente.
- Estado 400 con texto inválido.
- URL absoluta coherente con HTTP/HTTPS y host efectivo.
- Valor nulo para propiedad sin imagen.
- Log estructurado ante excepciones.

## Verificación de la constitución

**Punto de control**: validar antes de la investigación y volver a validar después del
diseño. Para cada principio aplicable, indicar cómo lo satisface el plan. Toda excepción
requiere justificación explícita y aprobación en la spec.

- [x] La iniciativa deriva de una spec aprobada y sus cambios serán trazables a tasks.
- [x] El backend usa Minimal APIs y un corte vertical ISlice/IHandler.
- [x] No aplica frontend, Blazor ni Refit en esta consulta backend.
- [x] No hay cambios persistentes ni migraciones; se reutiliza el modelo aprobado.
- [x] Las pruebas unitarias cubren éxito, ausencia, validación, imagen, cancelación y fallos.
- [x] No se introducen dependencias ni patrones prohibidos por la constitución.

**Excepciones y justificación**: Ninguna.

## Estructura del proyecto

### Documentación de la iniciativa

```text
specs/007-properties-get-by-id/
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
│           └── Features/
│               └── Properties/
│                   └── GetPropertyById/
└── backend/
    └── tests/
        └── RealtorApiTests/
            └── Features/
                └── Properties/
                    └── GetPropertyById/
```

**Decisión de estructura**: El caso de uso completo vivirá bajo
`Features/Properties/GetPropertyById` con slice, solicitud, validación, handler, respuesta
y mapping. Las pruebas unitarias correspondientes estarán bajo el mismo vertical slice.
No se modificarán `Program.cs`, `AppDbContext`, entidades, configuraciones EF ni migraciones,
porque la infraestructura ISlice/IHandler, el modelo persistente y el registro compartido
ya existen.

## Complejidad

Ninguna.
