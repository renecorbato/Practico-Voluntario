# Especificación: 002-foundation-backend

**Rama**: `[002-foundation-backend]`

**Creada**: 2026-11-12

**Estado**: Borrador
**Transición del flujo**: Borrador → Aprobada → En implementación → Implementada

**Entrada**: Descripción de la persona solicitante: «Crear la especificación 002-foundation-backend. Objetivo: establecer la estructura base interna del backend RealtorApi y los cross-cutting concerns transversales, sin crear entidades de dominio ni features funcionales de producto. Esta iniciativa parte de la base ya creada en la spec 001 (solución app/Realtor.sln y proyecto app/backend/src/RealtorApi ya existen) y NO debe recrear la solución ni los proyectos.»

## Escenarios de usuario y pruebas

### Historia de usuario 1 — Estructura base del backend (Prioridad: P1)

El equipo de backend requiere una organización interna clara y extensible para crecer sin duplicar lógica ni depender de registries manuales. La solución ya existe y solo necesita su base transversal preparada para futuras features.

**Prioridad**: Es crítica porque cualquier nueva funcionalidad depende de que la infraestructura base esté correctamente descubierta, registrada y verificable sin tocar la configuración principal.

**Prueba independiente**: Se valida que el proyecto compila con la infraestructura base activa y que la adición de un nuevo slice no requiere cambios en `Program.cs`.

**Criterios de aceptación**:

1. **Dado** que la solución backend ya existe, **cuando** se inicializa la aplicación, **entonces** la infraestructura base se registra automáticamente para soportar el patrón de slices y handlers transversales.
2. **Dado** que un slice nuevo se añade al assembly del backend, **cuando** se inicia la aplicación, **entonces** su endpoint es descubierto y mapeado sin edición manual de `Program.cs`.

### Historia de usuario 2 — Validación centralizada para Minimal APIs (Prioridad: P1)

Los equipos necesitan validar entradas de manera consistente sin repetir lógica en cada endpoint y sin depender de registros declarados uno a uno.

**Prioridad**: Es crítica para asegurar que las features futuras puedan validar requests con comportamiento consistente y predecible sin duplicación ni errores de integración.

**Prueba independiente**: Se comprueba que una request con `IValidator<T>` registrado se valida automáticamente, mientras que una request sin validator pasa sin error y los errores devuelven `ValidationProblemDetails` con HTTP 400.

**Criterios de aceptación**:

1. **Dado** que un endpoint usa un tipo validado, **cuando** llega una request inválida, **entonces** la validación se ejecuta de forma automática y devuelve `ValidationProblemDetails` con estado HTTP 400.
2. **Dado** que un endpoint no tiene validator asociado, **cuando** recibe una request válida, **entonces** la ejecución continúa sin producir un error ni una validación forzada.

### Historia de usuario 3 — Salud del sistema e infraestructura de diagnóstico (Prioridad: P1)

La operación del backend necesita una sonda mínima de infraestructura para comprobar que el descubrimiento y el mapeo centralizado funcionan sin introducir un caso de uso de negocio.

**Prioridad**: Es crítica porque permite verificar de extremo a extremo que la nueva infraestructura base funciona antes de que se añadan features funcionales adicionales.

**Prueba independiente**: Se realiza una request al endpoint `/health` migrado al patrón `ISlice` y se valida el resultado esperado del servicio de diagnóstico.

**Criterios de aceptación**:

1. **Dado** que la infraestructura de slices está activa, **cuando** se ejecuta el endpoint `/health`, **entonces** responde correctamente el estado del sistema sin requerir registros manuales en `Program.cs`.
2. **Dado** que el backend se despliega con las infraestructuras base registradas, **cuando** se realiza la comprobación de salud, **entonces** no se introduce lógica de negocio ni entidad del dominio.

### Casos límite

- La infraestructura debe ignorar silenciosamente la ausencia de validator para un tipo concreto sin provocar errores de ejecución.
- El descubrimiento de slices no debe producir duplicados ni depender de nombres de clase ni registries manuales.
- La conversión de errores esperados a `ProblemDetails` debe respetar el status code y el payload acorde al resultado del dominio, sin exponer lógica técnica innecesaria.
- La iniciativa no puede introducir endpoints funcionales, entidades persistentes, handlers concretos ni base de datos.

## Requisitos

### Requisitos funcionales

- **RF-001**: El backend DEBE organizarse con una estructura interna basada en Vertical Slice Architecture y preparada para futuras features sin crear casos de uso concretos.
- **RF-002**: El sistema DEBE descubrir y registrar endpoints Minimal API mediante `ISlice`, reflection y un mapeador centralizado, sin requerir cambios manuales en `Program.cs` para cada endpoint nuevo.
- **RF-003**: El backend DEBE auto-registrar handlers de casos de uso mediante un marker interface y assembly scanning, sin implementar handlers concretos en esta iniciativa.
- **RF-004**: La validación de Minimal APIs DEBE ejecutarse automáticamente por assembly scanning de validators, usando una `ValidationFilterFactory` basada en `IValidator<T>` y sin registros individuales.
- **RF-005**: Cuando existe un validator para un tipo de request, el sistema DEBE devolver `ValidationProblemDetails` con HTTP 400 ante errores de validación; cuando no existe validator, la ejecución DEBE continuar sin error.
- **RF-006**: El backend DEBE proporcionar un manejo centralizado de errores esperados con `Result` y conversión a `ProblemDetails`, así como logging estructurado con `ILogger` para futuras features.
- **RF-007**: El endpoint `/health` DEBE migrarse al patrón `ISlice` y mantenerse como la única sonda de infraestructura de extremo a extremo, sin introducir dominio ni negocio.
- **RF-008**: `Program.cs` DEBE limitarse a la configuración de servicios, middleware, registro de la infraestructura base y mapeo centralizado de endpoints.
- **RF-009**: La iniciativa DEBE incluir pruebas unitarias en `app/backend/tests/RealtorApiTests` para validar el descubrimiento de slices, la validación automática y la conversión de errores a `ProblemDetails`.
- **RF-010**: La infraestructura base DEBE evitar duplicados, registries manuales, entidades persistentes, migraciones, seeders, conexiones a base de datos y cualquier caso de uso funcional de producto.

## Criterios de éxito

- **CE-001**: El proyecto compila con la infraestructura transversal registrada y sin errores de integración.
- **CE-002**: El endpoint `/health` funciona a través del patrón `ISlice` y se despliega sin modificaciones manuales en `Program.cs`.
- **CE-003**: Un request con `IValidator<T>` registrado se valida automáticamente; un request sin validator continua sin error.
- **CE-004**: La colección de unit tests de infraestructura pasa y cubre los escenarios de descubrimiento, validación y mapeo de resultados.
- **CE-005**: No existe ninguna entidad de dominio, feature de negocio, base de datos ni caso de uso funcional en esta iniciativa.

## Supuestos y dependencias

- La solución y el proyecto backend ya existen en la base creada por la spec 001.
- El backend usa ASP.NET Core Minimal APIs, `.NET 11`, FluentValidation y Vertical Slice Architecture como referencia operativa.
- La plataforma y el SDK se derivan del `global.json` existente y no se modifican durante esta iniciativa.
- La infraestructura de slices, validación y manejo de errores será reutilizable por futuras features sin introducir lógica de negocio.

## Fuera de alcance

- La creación de entidades de dominio o persistentes.
- La creación de `AppDbContext`, configuraciones EF Core, migraciones, seeders o conexiones a base de datos.
- La implementación de casos de uso de negocio o features de producto.
- El uso de controllers.
- El registro individual de endpoints, handlers o validators.
- La introducción de cualquier feature funcional no relacionada con la infraestructura base del backend.
