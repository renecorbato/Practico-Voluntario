# Plan de implementación: Persistencia y carga inicial de propiedades

**Rama**: `feat/003-properties-persistence-seeding` | **Fecha**: 2026-11-16 | **Spec**: [spec.md](./spec.md)

**Entrada**: Especificación aprobada en `specs/003-properties-persistence-seeding/spec.md`.

## Resumen

La iniciativa incorpora persistencia para `Property` y `PropertyStatus` en `RealtorApi` mediante EF Core y PostgreSQL. Incluye configuraciones `IEntityTypeConfiguration<T>`, una migración coherente, carga inicial idempotente mediante `UseSeeding` y `UseAsyncSeeding`, y resolución centralizada de fuentes desde `support/seed-data/seed-manifest.json`. La aplicación ejecuta `app.MigrateAsync()` antes de `app.Run()`. La falta de fuentes críticas detiene el arranque; la falta de una imagen o un estado desconocido omite solo el registro afectado y se registra. `ImageUrl` usa la ruta pública `/assets/properties/{fileName}`.

## Contexto técnico

**Lenguaje y versión**: C# con .NET SDK `11.0.100-preview.5.26302.115` (`net11.0`).

**Dependencias principales**: ASP.NET Core Minimal APIs, EF Core 11 y `Npgsql.EntityFrameworkCore.PostgreSQL`.

**Almacenamiento**: PostgreSQL y archivos JSON e imágenes iniciales bajo `support/seed-data`.

**Pruebas**: xUnit y pruebas unitarias en `app/backend/tests/RealtorApiTests`. No se agregan pruebas de integración ni infraestructura de pruebas no aprobadas explícitamente por la spec.

**Plataforma objetivo**: Backend ASP.NET Core ejecutable localmente y en CI.

**Tipo de proyecto**: Backend existente en `app/backend/src/RealtorApi`, con pruebas en `app/backend/tests/RealtorApiTests`.

**Objetivos de rendimiento**: Arranque consistente sin duplicación y costo estable de inicialización en reinicios.

**Restricciones**: Sin controllers ni `HasData`; no invocar el seeder fuera de `UseSeeding` y `UseAsyncSeeding`; no condicionar `MigrateAsync`; generar una sola migración coherente.

**Escala y alcance**: Catálogo inicial de tres estados y propiedades desde archivos externos, con imágenes disponibles para consultas futuras.

## Verificación de la constitución

**Punto de control inicial y reevaluación posterior al diseño**:

- Solución única: cumple; los cambios se realizan en el backend existente.
- Desarrollo guiado por especificación: cumple; alcance limitado a FR-001–FR-012 y sus criterios de aceptación.
- Arquitectura: cumple; no se agregan controllers ni endpoints de negocio y la persistencia se ubica en `Infrastructure/Persistence`.
- Stack: cumple; se usan .NET 11, EF Core, Npgsql y PostgreSQL.
- Persistencia: cumple; se contemplan configuraciones separadas, migración única y seeding nativo.
- Pruebas: cumple; se planifican pruebas unitarias, sin añadir pruebas de integración no aprobadas por la spec.
- Artefactos e idioma: cumple; esta iniciativa usa `spec.md`, `plan.md` y `tasks.md`, escritos en español. Los documentos auxiliares preexistentes no son fuente de verdad ni se modifican como parte de esta iniciativa.

**Excepciones y justificación**: La creación de `tasks.md` es retrospectiva y documental conforme a la excepción aprobada en la constitución. No cambia el estado de la iniciativa ni representa el orden histórico de ejecución.

## Estructura del proyecto

### Artefactos canónicos de la iniciativa

La iniciativa se rige únicamente por `spec.md`, `plan.md` y `tasks.md`. No se crean ni se requieren documentos independientes de investigación, modelo de datos, contratos o guía de inicio. Los documentos auxiliares preexistentes se conservan, pero no son fuente de verdad ni se modifican como parte de esta iniciativa.

### Código fuente (raíz del repositorio)

```text
app/
├── Realtor.sln
├── backend/
│   ├── src/
│   │   └── RealtorApi/
│   │       ├── Program.cs
│   │       ├── RealtorApi.csproj
│   │       ├── Domain/
│   │       │   └── Properties/
│   │       │       ├── Property.cs
│   │       │       └── PropertyStatus.cs
│   │       └── Infrastructure/
│   │           ├── Persistence/
│   │           │   ├── AppDbContext.cs
│   │           │   ├── AppDbContextFactory.cs
│   │           │   ├── DatabaseSeeder.cs
│   │           │   ├── MigrationExtensions.cs
│   │           │   ├── PersistenceServiceCollectionExtensions.cs
│   │           │   ├── Configurations/
│   │           │   │   ├── PropertyConfiguration.cs
│   │           │   │   └── PropertyStatusConfiguration.cs
│   │           │   └── Migrations/
│   │           └── Endpoints/
│   └── tests/
│       └── RealtorApiTests/
│           └── Infrastructure/
└── frontend/
    └── ...

support/
└── seed-data/
    ├── seed-manifest.json
    ├── properties.json
    ├── properties-statuses.json
    └── images/properties/
```

**Decisión de estructura**: Se conserva la arquitectura existente. El dominio se ubica en `app/backend/src/RealtorApi/Domain/Properties` y la persistencia en `app/backend/src/RealtorApi/Infrastructure/Persistence`. Los futuros casos de uso continúan bajo `Features/Properties`.

## Decisiones de diseño

### Modelo persistente y migración

`PropertyStatus` es un catálogo persistente con los valores `Available`, `Rented` y `Maintenance`, sus descripciones y los límites definidos en FR-004. `Property` conserva los campos y restricciones indicados en la spec. Las configuraciones EF Core se ubican en `Infrastructure/Persistence/Configurations` y se descubren con `ApplyConfigurationsFromAssembly`.

El modelo completo se entrega en una sola migración versionada. La migración y su snapshot se revisan; `Down` elimina únicamente el esquema nuevo de esta iniciativa y no modifica datos preexistentes.

### Fuentes y carga inicial

El manifiesto `support/seed-data/seed-manifest.json` identifica `properties.json`, `properties-statuses.json` e `images/properties`. La ausencia del manifiesto o de los JSON críticos detiene la inicialización con un error explícito. Una imagen faltante o un estado desconocido hace que se omita únicamente la propiedad afectada y se registre un error estructurado.

`DatabaseSeeder` implementa las versiones síncrona y asíncrona con reglas equivalentes. Las propiedades existentes se actualizan por su identificador, preservándolo; las nuevas se insertan. La versión asíncrona propaga `CancellationToken`. Los archivos JSON, el manifiesto y las imágenes se mantienen disponibles durante build y publish.

### Arranque y recursos públicos

El registro de `AppDbContext` configura Npgsql, `UseSeeding` y `UseAsyncSeeding`; ambos delegan en `DatabaseSeeder`. `MigrationExtensions` aplica `Database.MigrateAsync()` a proveedores relacionales y limita `EnsureCreatedAsync()` al fallback no relacional autorizado. `Program.cs` invoca siempre `await app.MigrateAsync()` antes de `app.Run()`.

Los archivos de imagen se publican como archivos estáticos bajo `/assets/properties/{fileName}`. `ImageUrl` contiene esa ruta pública y nunca una ruta física del proyecto.

## Validación y pruebas

- `dotnet build app/backend/src/RealtorApi/RealtorApi.csproj`: compila el backend y verifica la inclusión de recursos.
- `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`: ejecuta pruebas unitarias del modelo, reglas de integridad, lectura del manifiesto, idempotencia, actualización e inserción, errores y cancelación.
- `dotnet publish app/backend/src/RealtorApi/RealtorApi.csproj -c Release -o <directorio-temporal>`: confirma que el manifiesto, los JSON y las imágenes se conservan en las rutas de publicación requeridas.

Las pruebas usan únicamente el tipo permitido por la constitución. La validación no requiere `dotnet ef database update` ni una base de datos PostgreSQL externa.

## Archivos de implementación previstos

- Crear `AppDbContext` con `ApplyConfigurationsFromAssembly`.
- Crear la factoría de diseño de `AppDbContext` para que las herramientas EF Core usen `ConnectionStrings__DefaultConnection` y, si no está definida, una cadena local de desarrollo sin credenciales.
- Agregar configuraciones `PropertyConfiguration` y `PropertyStatusConfiguration` en `Infrastructure/Persistence/Configurations`.
- Generar una única migración EF Core para todo el cambio funcional de la spec 003.
- Implementar `DatabaseSeeder` síncrono y asíncrono con reglas equivalentes, idempotencia y upsert.
- Registrar la configuración del proveedor y los callbacks de seeding mediante una extensión de servicios.
- Integrar `support/seed-data` y manifiesto al `RealtorApi.csproj` para build/publish.
- Servir las imágenes en `/assets/properties/{fileName}` y guardar esa ruta pública en `ImageUrl`.
