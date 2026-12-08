# Especificación: Fundación de la Solución Realtor

**Rama**: `001-realtor-solution-foundation`

**Creada**: 2026-11-10

**Estado**: Borrador

**Entrada**: Descripción de la persona solicitante: «Crear la base de la solución Realtor para la iniciativa 001, sin lógica de negocio ni funcionalidades de producto».

## Escenarios de usuario y pruebas

Ordenados por prioridad. Cada escenario puede verificarse de forma independiente.

### Historia de usuario 1 — Crear la solución compartida (Prioridad: P1)

Como equipo de desarrollo, necesitamos una solución única que contenga los proyectos iniciales de backend, frontend y pruebas, para iniciar las siguientes iniciativas sin crear estructuras paralelas.

**Prioridad**: Es el punto de partida común requerido para construir el producto Realtor.

**Prueba independiente**: Verificar que la solución principal contiene los cuatro proyectos requeridos en las rutas indicadas y que la solución compila.

**Criterios de aceptación**:

1. **Dado** el repositorio con `global.json`, **cuando** se completa la fundación, **entonces** existe una solución principal en `app/Realtor.sln`.
2. **Dada** la solución principal, **cuando** se revisan sus proyectos, **entonces** incluye el backend en `app/backend/src/RealtorApi/`, sus pruebas en `app/backend/tests/RealtorApiTests/`, el frontend en `app/frontend/src/RealtorWeb/` y sus pruebas en `app/frontend/test/RealtorWeb/`.
3. **Dada** la solución fundacional, **cuando** se ejecuta la verificación de compilación, **entonces** la solución compila correctamente.

### Historia de usuario 2 — Establecer los límites técnicos de la base (Prioridad: P2)

Como responsable técnico, necesito que cada capa parta de la arquitectura indicada y que el arranque del backend se limite a configuración de plataforma, para evitar decisiones estructurales contradictorias en iniciativas posteriores.

**Prioridad**: Los límites explícitos permiten que las siguientes iniciativas evolucionen dentro de una arquitectura compartida.

**Prueba independiente**: Revisar los proyectos iniciales y la configuración de arranque del backend frente a los requisitos de esta especificación.

**Criterios de aceptación**:

1. **Dado** el proyecto de backend, **cuando** se revisa su arquitectura, **entonces** utiliza ASP.NET Core Minimal APIs y no contiene controllers.
2. **Dado** el proyecto de frontend, **cuando** se revisa su estructura, **entonces** utiliza Blazor Web App con Razor Components.
3. **Dado** el arranque del backend, **cuando** se inspecciona `Program.cs`, **entonces** contiene únicamente configuración base de servicios, middleware y mapeo inicial de endpoints.

### Historia de usuario 3 — Mantener la fundación libre de funcionalidades (Prioridad: P3)

Como equipo de producto y arquitectura, necesitamos que la solución inicial no anticipe comportamiento de producto, para que cada funcionalidad se apruebe y desarrolle en su propia iniciativa.

**Prioridad**: Evita incluir alcance no aprobado y conserva la trazabilidad de las iniciativas futuras.

**Prueba independiente**: Inspeccionar el código inicial y confirmar que no contiene lógica de negocio, funcionalidades de producto ni entidades de dominio.

**Criterios de aceptación**:

1. **Dado** el contenido de la iniciativa fundacional, **cuando** se revisa el código generado, **entonces** no hay lógica de negocio, funcionalidades de producto ni entidades de dominio.
2. **Dado** el repositorio, **cuando** se determina la versión de .NET para esta iniciativa, **entonces** coincide con el SDK definido en el `global.json` existente, sin modificar ese archivo.

### Casos límite

- Si no existe `global.json` en la raíz, el trabajo se bloquea y no se generan artefactos nuevos. Se informa: `ERROR: No se encontró global.json en la raíz del repositorio. Debes crear primero ese archivo para determinar la versión de .NET que usarán los proyectos .NET futuros de la app.`
- Si ya existe parte o toda la estructura esperada, se conserva lo existente y se evita cualquier sobreescritura destructiva.
- Si la versión indicada en `global.json` no está disponible para validar la solución, se informa el impedimento y no se cambia `global.json` como alternativa.

## Requisitos

### Requisitos funcionales

- **RF-001**: La solución principal DEBE estar en `app/Realtor.sln`.
- **RF-002**: El proyecto backend DEBE estar en `app/backend/src/RealtorApi/` y usar ASP.NET Core Minimal APIs; no DEBE incluir controllers.
- **RF-003**: El proyecto de pruebas backend DEBE estar en `app/backend/tests/RealtorApiTests/`.
- **RF-004**: El proyecto frontend DEBE estar en `app/frontend/src/RealtorWeb/` y usar Blazor Web App con Razor Components.
- **RF-005**: El proyecto de pruebas frontend DEBE estar en `app/frontend/test/RealtorWeb/`.
- **RF-006**: `Program.cs` del backend DEBE limitarse a la configuración base de servicios, middleware y mapeo inicial de endpoints.
- **RF-007**: La fundación NO DEBE implementar lógica de negocio.
- **RF-008**: La fundación NO DEBE implementar funcionalidades de producto.
- **RF-009**: La fundación NO DEBE crear entidades de dominio.
- **RF-010**: La versión de SDK utilizada DEBE derivarse del `global.json` existente en la raíz, que actualmente especifica `11.0.100-preview.5.26302.115`.
- **RF-011**: Esta iniciativa NO DEBE crear ni modificar `global.json`.
- **RF-012**: La solución fundacional DEBE compilar correctamente.

## Criterios de éxito

- **CE-001**: El 100 % de los cuatro proyectos requeridos existe en su ruta prevista y está incluido en la solución principal.
- **CE-002**: La solución completa compila correctamente en una ejecución de verificación.
- **CE-003**: No se encuentra lógica de negocio, funcionalidades de producto ni entidades de dominio en el código fundacional.
- **CE-004**: El 100 % de las decisiones de versión de SDK de esta iniciativa coincide con el valor de `global.json`, y ese archivo permanece sin cambios.

## Supuestos y dependencias

- `global.json` existe en la raíz y es la fuente de verdad para la versión del SDK; al redactar esta especificación establece `11.0.100-preview.5.26302.115`.
- Las rutas requeridas son canónicas y se mantienen estables para iniciativas posteriores.
- Los proyectos de pruebas se limitan a la estructura base necesaria; el alcance no define pruebas de comportamiento de producto.
- Las funcionalidades de producto y las entidades de dominio se abordarán en iniciativas posteriores aprobadas.

## Fuera de alcance

- Implementar lógica de negocio o funcionalidades de producto.
- Crear entidades de dominio.
- Crear o modificar `global.json`.
- Crear una solución alternativa o reestructurar las rutas aprobadas.
