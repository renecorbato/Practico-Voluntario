# Tareas: Consulta de propiedad por identificador

**Entrada**: especificación en `specs/007-properties-get-by-id/spec.md` y plan en
`specs/007-properties-get-by-id/plan.md`.

**Prerrequisitos**: `spec.md` y `plan.md`.

**Pruebas**: las tareas incluyen pruebas unitarias de los comportamientos descritos.
No se requieren pruebas de integración externas porque la constitución permite únicamente
pruebas unitarias salvo aprobación específica.

**Organización**: las tareas se agrupan por historia de usuario para permitir entregas
incrementales verificables.

## Formato

Cada tarea usa formato checklist con ID secuencial, marcador `[P]` cuando puede ejecutarse
en paralelo y etiqueta de historia para las fases de usuario.

## Fase 1: Preparación

**Propósito**: confirmar la infraestructura existente que reutiliza la iniciativa.

- [X] T001 Verificar que `AppDbContext.Properties` y el patrón `ISlice`/`IHandler`
  existentes soportan el corte de consulta descrito en
  `specs/007-properties-get-by-id/plan.md`.
- [X] T002 Revisar el patrón de respuesta, mapping de imágenes y registro automático
  utilizados por `ListProperties` y `UpdateProperty` en
  `app/backend/src/RealtorApi/Features/Properties/`.

**Punto de control**: la preparación confirma que no se necesitan cambios persistentes,
controllers, repositorios ni migraciones.

## Fase 2: Fundamentos

**Propósito**: crear los contratos compartidos del corte vertical que utilizan todas las
historias.

- [X] T003 [P] Crear `GetPropertyByIdRequest` con el identificador de ruta como string
  en `app/backend/src/RealtorApi/Features/Properties/GetPropertyById/GetPropertyByIdRequest.cs`.
- [X] T004 [P] Crear `GetPropertyByIdResponse` con los diez campos públicos de la propiedad
  en `app/backend/src/RealtorApi/Features/Properties/GetPropertyById/GetPropertyByIdResponse.cs`.
- [X] T005 [P] Crear la proyección y el mapping explícito de `Property` a la respuesta,
  incluida la construcción absoluta de `imageUrl`, en
  `app/backend/src/RealtorApi/Features/Properties/GetPropertyById/GetPropertyByIdMapping.cs`.
- [X] T006 Crear `GetPropertyByIdValidator` con validación no vacía y Guid válido para
  `id` en
  `app/backend/src/RealtorApi/Features/Properties/GetPropertyById/GetPropertyByIdValidator.cs`.

**Punto de control**: los contratos y el validator quedan disponibles antes de implementar
el handler y el endpoint.

## Fase 3: Historia de usuario 1 — Consultar una propiedad existente (Prioridad: P1)

**Objetivo**: devolver la propiedad completa mediante `GET /api/properties/{id}` con una
URL absoluta pública de imagen.

**Prueba independiente**: consultar un Guid existente y verificar 200, los campos públicos,
la ausencia de metadatos unitarios y el origen correcto de `imageUrl`.

### Pruebas

- [X] T007 [P] [US1] Agregar pruebas unitarias para propiedad existente, respuesta completa,
  URL absoluta con esquema y host efectivos y propiedad sin imagen en
  `app/backend/tests/RealtorApiTests/Features/Properties/GetPropertyById/GetPropertyByIdHandlerTests.cs`.
- [X] T008 [P] [US1] Agregar pruebas unitarias para validar propiedades públicas sin rutas
  físicas ni entidades EF en
  `app/backend/tests/RealtorApiTests/Features/Properties/GetPropertyById/GetPropertyByIdMappingTests.cs`.

### Implementación

- [X] T009 [US1] Implementar `GetPropertyByIdHandler` con consulta `AsNoTracking`,
  proyección explícita y propagación de `CancellationToken` en
  `app/backend/src/RealtorApi/Features/Properties/GetPropertyById/GetPropertyByIdHandler.cs`.
- [X] T010 [US1] Implementar `GetPropertyByIdSlice` con
  `GET /api/properties/{id}`, validación y respuesta `200` en
  `app/backend/src/RealtorApi/Features/Properties/GetPropertyById/GetPropertyByIdSlice.cs`.
- [X] T011 [US1] Ejecutar las pruebas específicas de éxito y mapping de la historia con
  `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`.

**Punto de control**: una propiedad existente devuelve 200 con todos los campos públicos
y `imageUrl` absoluto o nulo según corresponda.

## Fase 4: Historia de usuario 2 — Informar que una propiedad no existe (Prioridad: P1)

**Objetivo**: distinguir un Guid válido inexistente mediante 404 con ProblemDetails.

**Prueba independiente**: consultar un Guid válido ausente y verificar 404, detalle seguro
sin metadatos de paginación ni datos parciales.

### Pruebas

- [X] T012 [P] [US2] Agregar pruebas unitarias para Guid válido inexistente y para fallos
  internos seguros en
  `app/backend/tests/RealtorApiTests/Features/Properties/GetPropertyById/GetPropertyByIdHandlerTests.cs`.
- [X] T013 [P] [US2] Agregar una prueba unitaria de propagación de `CancellationToken`
  durante la consulta EF en
  `app/backend/tests/RealtorApiTests/Features/Properties/GetPropertyById/GetPropertyByIdHandlerTests.cs`.

### Implementación

- [X] T014 [US2] Completar el manejo de ausencia y excepción en
  `GetPropertyByIdHandler` con 404 y 500 ProblemDetails, logging estructurado y propagación
  de cancelación en
  `app/backend/src/RealtorApi/Features/Properties/GetPropertyById/GetPropertyByIdHandler.cs`.
- [X] T015 [US2] Ejecutar las pruebas específicas de ausencia, cancelación y error interno
  con `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`.

**Punto de control**: el recurso inexistente devuelve 404 y los fallos internos o cancelados
no producen respuestas parciales ni exponen detalles.

## Fase 5: Historia de usuario 3 — Rechazar identificadores inválidos (Prioridad: P2)

**Objetivo**: devolver 400 con ProblemDetails cuando `id` está vacío o no es Guid.

**Prueba independiente**: enviar texto inválido y verificar que el detalle identifica
el parámetro `id` y no se produce una consulta persistida.

### Pruebas

- [X] T016 [P] [US3] Agregar pruebas unitarias para ids vacíos y con formato no Guid en
  `app/backend/tests/RealtorApiTests/Features/Properties/GetPropertyById/GetPropertyByIdValidatorTests.cs`.

### Implementación

- [X] T017 [US3] Integrar el filtro de validación existente en
  `GetPropertyByIdSlice` para traducir ids inválidos a 400 con el detalle de `id` en
  `app/backend/src/RealtorApi/Features/Properties/GetPropertyById/GetPropertyByIdSlice.cs`.
- [X] T018 [US3] Ejecutar las pruebas específicas de validación con
  `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`.

**Punto de control**: formato inválido devuelve 400 antes de que el handler consulte
persistencia.

## Fase 6: Verificación final

**Propósito**: validar el contrato, la documentación manual y el backend completo.

- [X] T019 [P] Actualizar `app/backend/src/RealtorApi/RealtorApi.http` con consultas de
  propiedad existente, Guid inexistente e identificador inválido.
- [X] T020 [P] Revisar que el contrato OpenAPI de
  `specs/007-properties-get-by-id/contracts/backend-properties-get-by-id.openapi.yaml`
  coincide con 200, 400, 404 y 500 y con el contrato público unitario.
- [X] T021 Compilar el proyecto backend con
  `dotnet build app/backend/src/RealtorApi/RealtorApi.csproj`.
- [X] T022 Ejecutar toda la suite unitaria con
  `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`.
- [X] T023 Validar manualmente los escenarios documentados en
  `specs/007-properties-get-by-id/quickstart.md`, incluyendo esquema, host e `imageUrl`.
- [X] T024 Confirmar trazabilidad completa de archivos y resultados contra RF-001 a RF-016
  y CE-001 a CE-007 en `specs/007-properties-get-by-id/spec.md`.

**Punto de control**: compilación y pruebas pasan; el contrato manual y el OpenAPI son
consistentes; no existen cambios de persistencia ni migraciones.

## Dependencias y orden de ejecución

### Dependencias entre fases

- Preparación: no depende de otras fases.
- Fundamentos: depende de la preparación y bloquea el handler, slice y pruebas.
- Historia 1: depende de los fundamentos.
- Historia 2: depende de la Historia 1 porque reutiliza el handler y el resultado HTTP.
- Historia 3: depende de los fundamentos y del slice de la Historia 1.
- Verificación final: depende de las tres historias.

### Dependencias entre historias

- **US1 (P1)**: consulta exitosa y contrato unitario; depende de los fundamentos.
- **US2 (P1)**: ausencia y fallos; depende del handler implementado por US1.
- **US3 (P2)**: validación de id; depende del slice y validación de fundamentos.

### Dentro de cada historia

- Las pruebas deben preceder o acompañar la implementación verificable.
- El handler no expone entidades EF ni consultas de paginación.
- El mapping construye `imageUrl` desde el esquema y host efectivos.
- Cada tarea completada debe marcarse `[X]` solo después de validarla.

## Oportunidades de paralelismo

- T003, T004 y T005 pueden ejecutarse en paralelo porque crean archivos distintos.
- T007 y T008 pueden ejecutarse en paralelo dentro de US1.
- T012 y T013 pueden ejecutarse en paralelo dentro de US2.
- T019 y T020 pueden ejecutarse en paralelo en la verificación final.
- Las historias US1 y US3 pueden compartir fundamentos, pero no deben ejecutarse sobre
  el mismo archivo simultáneamente: el slice y el handler requieren integración final.

## Estrategia de implementación

1. Completar preparación y fundamentos.
2. Implementar y verificar primero US1 como MVP.
3. Implementar US2 y US3.
4. Ejecutar compilación, suite unitaria y validación manual final.
5. Actualizar el estado de la spec únicamente mediante el flujo de implementación posterior.
