# Plan de implementación: 002-foundation-backend

**Rama**: `[002-foundation-backend]` | **Fecha**: 2026-11-12 | **Spec**: [spec.md](./spec.md)

**Entrada**: Especificación ubicada en `specs/002-foundation-backend/spec.md`

## Resumen

Se prepara la infraestructura transversal del backend `RealtorApi` para soportar un patrón de Vertical Slice Architecture sin introducir dominio, entidades, DB ni casos de uso funcionales. La solución ya existe y se reutiliza la estructura actual; la iniciativa se centra en el descubrimiento de endpoints, la carga automática de handlers, la validación mínima de requests con `FluentValidation`, la conversión centralizada `Result -> ProblemDetails` y la migración del endpoint `/health` al patrón `ISlice`.

## Contexto técnico

**Lenguaje y versión**: .NET 11

**Dependencias principales**: ASP.NET Core Minimal APIs, FluentValidation, ProblemDetails, logging estructurado con `ILogger`, xUnit para pruebas unitarias y la solución existente en `app/backend`.

**Persistencia**: No aplica. La iniciativa excluye explícitamente `AppDbContext`, migraciones, seeders y cualquier acceso a PostgreSQL.

**Pruebas**: xUnit con `Microsoft.NET.Test.Sdk`, `coverlet.collector` y pruebas unitarias del comportamiento de infraestructura en `app/backend/tests/RealtorApiTests`.

**Plataforma objetivo**: Aplicación web ASP.NET Core ejecutándose localmente y en entorno de desarrollo según la solución actual.

**Tipo de proyecto**: Solución web fullstack .NET con backend `RealtorApi` y pruebas unitarias de infraestructura.

**Objetivos de rendimiento**: No se requieren métricas específicas; el foco está en claridad de diseño, extensibilidad y validación automática sin sobrecarga manual.

**Restricciones**: La constitución prohíbe controllers, entidades de dominio, migraciones, database context y features de negocio en esta iniciativa. El stack debe mantenerse en .NET 11 y Minimal APIs.

**Escala y alcance**: Un backend de infraestructura base, sin dominio operativo aún, preparado para futuras features por slices y handlers auto-descubiertos.

## Verificación de la constitución

**Punto de control**: validar antes de la investigación y volver a validar después del diseño.

- [x] La iniciativa deriva de una spec aprobada y sus cambios son trazables a tareas.
- [x] El backend usa Minimal APIs y cortes verticales cuando forma parte del alcance.
- [ ] La UI usa Blazor y consume el backend mediante contratos tipados y Refit cuando aplica.
- [ ] Los cambios de persistencia siguen el flujo aprobado de EF Core y migraciones.
- [x] Se definen pruebas y validaciones proporcionales al comportamiento modificado.
- [x] No se introducen dependencias o patrones prohibidos por la constitución.

**Excepciones y justificación**: Ninguna. Esta iniciativa no incluye UI ni persistencia; por tanto, no aplica Blazor ni EF Core.

## Estructura del proyecto

### Documentación de la iniciativa

```text
specs/002-foundation-backend/
├── spec.md
├── plan.md
└── tasks.md
```

No se crean documentos adicionales en la iniciativa.

### Código fuente

```text
app/
├── backend/
│   ├── src/
│   │   └── RealtorApi/
│   │       ├── Program.cs
│   │       ├── Infrastructure/
│   │       │   ├── Endpoints/
│   │       │   ├── Validation/
│   │       │   ├── Handlers/
│   │       │   └── Results/
│   │       └── Features/
│   │           └── Health/
│   └── tests/
│       └── RealtorApiTests/
│           └── Infrastructure/
└── frontend/
```

**Decisión de estructura**: El backend se organiza en Vertical Slice Architecture con carpetas de feature y un conjunto de infraestructuras transversales compartidas. Los endpoints se auto-descubren sin registro individual en `Program.cs`, y los validators y handlers se registran por assembly scanning. La sonda `/health` queda como un slice de infraestructura, no como feature de negocio.

## Decisiones de diseño

### Decisión: descubrimiento de endpoints mediante `ISlice`

**Decision**: Se define un contrato `ISlice` con `AddEndpoint(IEndpointRouteBuilder app)` y un `RegisterSlices` que recorre el assembly para localizar clases que implementan la interfaz.

**Rationale**: Evita registros manuales en `Program.cs` y cumple la necesidad de auto-descubrimiento sin introducir lógica de negocio.

**Alternativas consideradas**: Registro individual por endpoint, registries manuales por nombre y listas estáticas de endpoints. Se descartan porque rompen la extensibilidad y requieren tocar `Program.cs` en cada cambio.

### Decisión: validación automática basada en `IValidator<T>`

**Decision**: Se implementa una `ValidationFilterFactory` que detecta `IValidator<T>` por reflexión y ejecuta la validación cuando el validator existe; si no existe, se hace pass-through sin error.

**Rationale**: Permite validación automática con mínima configuración, y la ausencia de validator se maneja como un caso válido para futuras features.

**Alternativas consideradas**: Validación declarativa individual por endpoint o registro manual de filtros. Se descarta porque crea acoplamiento y duplicación.

### Decisión: `Result` + `ProblemDetails` centralizados

**Decision**: Crear una capa transversa para error esperados con `Result<T>` y una conversión centralizada a `ProblemDetails` usando `ILogger` para logging estructurado.

**Rationale**: Estándariza errores esperados en el backend y prepara la base para futuras features sin duplicar lógica de conversión.

**Alternativas consideradas**: Excepciones de dominio directo y respuestas ad hoc. Se descarta porque produce inconsistencia y acoplamiento.

### Decisión: `/health` como slice de infraestructura

**Decision**: El endpoint `/health` se mueve al patrón `ISlice`, pero como sonda de infraestructura básica y no como caso de uso de producto.

**Rationale**: Demuestra que el mapeo automático funciona y evita incluir lógica de negocio o persistencia en esta iniciativa.

**Alternativas consideradas**: Mantener `/health` en `Program.cs` o crear un endpoint manual. Se descarta porque no valida el mecanismo centralizado.

## Validación y pruebas

Se asume una verificación basada en las siguientes comprobaciones:

1. `dotnet build app/backend/src/RealtorApi/RealtorApi.csproj`
   - Resultado esperado: compilación exitosa del backend con la infraestructura base registrada.
2. `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`
   - Resultado esperado: pruebas unitarias de slices, validación y `Result`/`ProblemDetails` pasan.
3. Ejecución local del endpoint `/health`
   - Resultado esperado: respuesta correcta sin presencia de lógica funcional ni entidades de dominio.

## Complejidad

Ninguna.
