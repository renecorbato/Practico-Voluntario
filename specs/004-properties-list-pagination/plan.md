# Plan de implementación: Paginación del listado de propiedades

**Rama**: `feat/004-properties-list-pagination` | **Fecha**: 2026-11-17 | **Spec**: [spec.md](./spec.md)

**Entrada**: Especificación aprobada en `specs/004-properties-list-pagination/spec.md`.

## Resumen

La iniciativa incorpora al backend el caso de uso `GET /api/properties` mediante un slice
auto-descubierto basado en `ISlice`. El handler aceptará paginación opcional, consultará
EF Core sin tracking, proyectará explícitamente contratos de respuesta y construirá URLs
absolutas de imagen a partir del esquema y host de la solicitud. No modifica el modelo
persistente ni genera migraciones.

## Contexto técnico

**Lenguaje y versión**: C# sobre .NET 11.

**Dependencias principales**: ASP.NET Core Minimal APIs, EF Core 11, Npgsql, FluentValidation
y las infraestructuras existentes de slices, handlers y validation.

**Persistencia**: PostgreSQL con Npgsql. Se reutiliza `AppDbContext` y las entidades
`Property` y `PropertyStatus`; no se requieren cambios de esquema.

**Pruebas**: xUnit en `app/backend/tests/RealtorApiTests`. Se permiten únicamente pruebas
unitarias conforme a la constitución.

**Plataforma objetivo**: Backend ASP.NET Core local y publicación de la API.

**Tipo de proyecto**: Backend dentro de la solución web fullstack existente.

**Objetivos de rendimiento**:

- Una consulta cuenta el total y otra consulta obtiene como máximo `pageSize` elementos.
- `pageSize` máximo aceptado: 100.
- La lectura usa `AsNoTracking` y proyección directa.

**Restricciones**:

- Sin controllers.
- Sin repositorios triviales ni MediatR.
- Sin entidades EF Core en los contratos de respuesta.
- Sin cambios persistentes ni migraciones.
- Sin filtros individuales; usar `ValidationFilterFactory.Create`.
- El `id` debe usarse como criterio secundario estable.

**Escala y alcance**: Catálogo pequeño o mediano de propiedades; una consulta GET sin filtros.

## Decisiones de diseño

### Solicitud y validación

La solicitud del slice tendrá valores predeterminados `Page = 1` y `PageSize = 6`.
`ListPropertiesValidator` exigirá enteros positivos y limitará `PageSize` a 100.
Los parámetros inválidos producirán `ValidationProblemDetails` con estado 400 mediante
la infraestructura existente. Los valores numéricos no válidos para el binding ya se
consideran errores de entrada del mismo tipo.

### Handler y consulta

`ListPropertiesHandler` coordinará el caso de uso y propagará `CancellationToken`.
La consulta contará `AppDbContext.Properties` antes de aplicar paginación. Luego proyectará
directamente a un contrato de respuesta explícito con `AsNoTracking`,
`OrderBy(property => property.Title).ThenBy(property => property.Id)`,
`Skip((page - 1) * pageSize)` y `Take(pageSize)`.

La lógica calculará:

- `totalPages = totalItems == 0 ? 0 : (totalItems + pageSize - 1) / pageSize`;
- `hasNext = page < totalPages`;
- `hasPrevious = page > 1 && totalPages > 0`.

Una página fuera de rango devolverá éxito 200 con una colección vacía y esos metadatos.

### Respuesta y URL pública

El contrato de salida incluirá `id`, `title`, `description`, `address`, `price`, `status`,
`bedroomCount`, `bathroomCount`, `areaSquareMeters` e `imageUrl`. La respuesta paginada
incluirá `items`, `page`, `pageSize`, `totalItems`, `totalPages`, `hasNext` y `hasPrevious`.

El mapping convertirá `Property.ImageUrl`, que representa `/assets/properties/{fileName}`,
en una URL absoluta usando `Request.Scheme`, `Request.Host` y el nombre final del archivo.
No devolverá rutas físicas ni la URL relativa persistida sin completar.

La base absoluta se construirá mediante la composición compatible con ASP.NET Core para
conservar el esquema y host efectivos de la solicitud actual.

### Endpoint ISlice

El slice se ubicará en `Features/Properties/ListProperties/` e implementará `ISlice`.
Su `AddEndpoint` mapeará `GET /api/properties` y resolverá el handler desde los servicios
de la solicitud. Se reutilizará el registro y descubrimiento existentes de `ISlice`;
`Program.cs` no se modificará para registrar este endpoint.

### Registro de infraestructura

El plan reutiliza `IHandler` y verifica que el registro automático de handlers exista
antes de implementarlo. Si no existe, se agregará una extensión compartida que descubra
y registre las implementaciones concretas de `IHandler` sin crear interfaces individuales.

Los validators se registrarán mediante `AddValidatorsFromAssembly(typeof(Program).Assembly)`
si todavía no están configurados. Esto permite que `ValidationFilterFactory` resuelva
`IValidator<ListPropertiesRequest>` automáticamente.

## Modelo de datos y contratos

No se crea ni modifica una entidad persistente. La lectura usa:

- `Property.Id`
- `Property.Title`
- `Property.Description`
- `Property.Address`
- `Property.Price`
- `Property.Status`
- `Property.BedroomCount`
- `Property.BathroomCount`
- `Property.AreaSquareMeters`
- `Property.ImageUrl`

La respuesta HTTP y la solicitud son contratos explícitos dentro del slice. No se exponen
entidades EF ni propiedades de navegación.

## Pruebas y validación

Pruebas unitarias previstas:

- Sin parámetros: página 1, tamaño 6 y orden estable por título e id.
- Página 2 con tamaño 6: elementos correctos y metadatos consistentes.
- Última página parcial: items restantes y flags correctos.
- Catálogo vacío: colección vacía y totales coherentes.
- Página fuera de rango: 200 con colección vacía.
- `page <= 0`: 400 con error de validación asociado a `page`.
- `pageSize <= 0`: 400 con error asociado a `pageSize`.
- `pageSize > 100`: 400 con error asociado a `pageSize`.
- URL absoluta: esquema y host efectivos más `/assets/properties/{fileName}`.
- CancellationToken: se propaga a las operaciones EF.

Comandos de verificación:

- `dotnet build app/backend/src/RealtorApi/RealtorApi.csproj`
- `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`

La prueba manual se agregará a `app/backend/src/RealtorApi/RealtorApi.http` para
`GET /api/properties` y `GET /api/properties?page=1&pageSize=6`.

## Verificación de la constitución

**Punto de control inicial y reevaluación posterior al diseño**:

- [x] La iniciativa deriva de una spec aprobada y sus cambios son trazables a tareas.
- [x] El backend usa Minimal APIs y cortes verticales.
- [x] No aplica frontend ni Refit en esta iniciativa.
- [x] No hay cambios de persistencia ni migraciones.
- [x] Las pruebas son unitarias y cubren los criterios medibles.
- [x] No se introducen dependencias, repositories, controllers ni MediatR prohibidos.

**Excepciones y justificación**: Ninguna.

## Estructura del proyecto

### Documentación de la iniciativa

```text
specs/004-properties-list-pagination/
├── spec.md
├── plan.md
└── tasks.md
```

No se crean contratos, modelos de datos ni informes separados.

### Código fuente

```text
app/backend/src/RealtorApi/
├── Features/
│   └── Properties/
│       └── ListProperties/
│           ├── ListPropertiesSlice.cs
│           ├── ListPropertiesRequest.cs
│           ├── ListPropertiesValidator.cs
│           ├── ListPropertiesHandler.cs
│           ├── ListPropertiesResponse.cs
│           └── ListPropertiesMapping.cs
├── Infrastructure/
│   ├── Endpoints/
│   ├── Handlers/
│   └── Validation/
└── RealtorApi.http

app/backend/tests/RealtorApiTests/
└── Features/
    └── Properties/
        └── ListProperties/
```

**Decisión de estructura**: El caso de uso completo vive bajo
`Features/Properties/ListProperties`. La infraestructura transversal existente se conserva
bajo `Infrastructure/Endpoints`, `Infrastructure/Handlers` y `Infrastructure/Validation`.

## Complejidad

Ninguna excepción a la constitución. No se requieren decisiones estructurales adicionales
ni dependencias nuevas.
