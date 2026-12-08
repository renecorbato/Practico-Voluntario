# Tareas: Eliminación de inmuebles en Realtor

**Entrada**: documentos de diseño en `specs/017-blazor-delete-property/`.

**Prerrequisitos**: `spec.md` y `plan.md`.

**Tipo de iniciativa**: Ordinaria; no es retrospectiva.

**Pruebas y validación**: incluir pruebas unitarias xUnit para reglas backend,
validadores, estados frontend y prevención de solicitudes duplicadas. No planificar
pruebas de integración o navegador porque la spec y el plan limitan la verificación
automatizada a unitarias sin aprobación adicional.

**Organización**: agrupar tareas por historia de usuario para entregar incrementos
independientes verificables y mantener trazabilidad con los RF y CE de la spec.

## Fase 1: Preparación

**Propósito**: confirmar los proyectos, puntos de integración y convenciones existentes
sin crear infraestructura paralela.

- [X] T001 Revisar en `app/backend/src/RealtorApi/RealtorApi.csproj`,
  `app/backend/tests/RealtorApiTests/RealtorApiTests.csproj` y
  `app/frontend/test/RealtorWeb/RealtorWeb.Tests.csproj` los proyectos unitarios y el
  SDK .NET 11 existentes; mantener dependencias y rutas actuales sin crear proyectos
  nuevos, con trazabilidad a la entrada y al plan.
- [X] T002 Confirmar en
  `app/backend/src/RealtorApi/Features/Properties/` los cortes verticales existentes y
  en `app/frontend/src/RealtorWeb/Services/Api/Properties/IPropertiesApi.cs` el cliente
  Refit único que se ampliará; no crear registries manuales ni clientes paralelos,
  trazabilidad: RF-016 y arquitectura de la spec.

## Fase 2: Fundamentos

**Propósito**: establecer los contratos compartidos mínimos necesarios para las
historias backend y frontend.

- [X] T003 [P] Crear el modelo de entrada interno mínimo del caso de uso en
  `app/backend/src/RealtorApi/Features/Properties/DeleteProperty/DeletePropertyQuery.cs`
  con el id bruto y su Guid parseado; mantener fuera de la entidad persistida y
  entidades compartidas, trazabilidad: RF-001 y RF-004.
- [X] T004 [P] Extender
  `app/frontend/src/RealtorWeb/Services/Api/Properties/IPropertiesApi.cs` con el
  método tipado Refit `Task DeletePropertyAsync(string id, CancellationToken
  cancellationToken = default)` mediante `DELETE /api/properties/{id}`; eliminar solo
  mediante este contrato, trazabilidad: RF-016 y decisión «Contrato frontend» del plan.

**Punto de control**: las historias pueden comenzar después de que existan el contrato
de consulta interno backend y el método Refit compartido.

## Fase 3: Historia de usuario 1 — Eliminar una propiedad existente (Prioridad: P1)

**Objetivo**: permitir eliminar físicamente una propiedad existente y garantizar que
desaparezca del catálogo sin afectar otras propiedades.

**Prueba independiente**: ejecutar pruebas unitarias para el handler, verificar que
eliminación existente remueve solo su entidad, id válido inexistente devuelve 404 y
id inválido devuelve 400; comprobar el contrato OpenAPI con 204, 400 y 404.

### Pruebas

- [X] T005 [P] [US1] Crear
  `app/backend/tests/RealtorApiTests/Features/Properties/DeleteProperty/DeletePropertyHandlerTests.cs`
  con pruebas unitarias de Guid existente, Guid inexistente, propiedad con `imageUrl`,
  conservación de otra propiedad y ausencia de efectos secundarios, trazabilidad:
  RF-001, RF-003, RF-005, RF-006, RF-017, RF-018, CE-002 y CE-004.
- [X] T006 [P] [US1] Crear
  `app/backend/tests/RealtorApiTests/Features/Properties/DeleteProperty/DeletePropertyValidatorTests.cs`
  con casos de Guid canónico válido e id inválido o vacío, trazabilidad: RF-004 y
  CE-007.
- [X] T007 [P] [US1] Añadir en
  `app/backend/tests/RealtorApiTests/Infrastructure/Endpoints/` pruebas unitarias que
  inspeccionen el contrato HTTP o el endpoint para confirmar `204` sin cuerpo, `400`
  con campo `id` y `404` con ProblemDetails, trazabilidad: RF-002, RF-003 y RF-004.

### Implementación

- [X] T008 [US1] Crear
  `app/backend/src/RealtorApi/Features/Properties/DeleteProperty/DeletePropertyValidator.cs`
  con las reglas de id obligatorio y Guid canónico vigente, sin lógica de dominio
  adicional, trazabilidad: RF-004.
- [X] T009 [US1] Crear
  `app/backend/src/RealtorApi/Features/Properties/DeleteProperty/DeletePropertyHandler.cs`
  implementando `IHandler`, búsqueda por Guid, eliminación física con `Remove`,
  `SaveChangesAsync` y propagación de `CancellationToken`; no tocar `imageUrl` ni
  eliminar recursos asociados, trazabilidad: RF-001, RF-003, RF-005, RF-006,
  RF-017 y RF-018.
- [X] T010 [US1] Crear
  `app/backend/src/RealtorApi/Features/Properties/DeleteProperty/DeletePropertySlice.cs`
  implementando `ISlice` y el mapeo público `DELETE /api/properties/{id}` con
  respuestas 204, 400 y 404; delegar validación y resultado al validator y handler sin
  registrarlo manualmente en `Program.cs`, trazabilidad: RF-001–RF-007.
- [X] T011 [US1] Ejecutar las pruebas unitarias específicas de la carpeta
  `app/backend/tests/RealtorApiTests/Features/Properties/DeleteProperty/` y
  `app/backend/tests/RealtorApiTests/Infrastructure/Endpoints/` para comprobar que la
  eliminación existente, inexistente e inválida satisface RF-001–RF-007 y CE-002,
  CE-004, CE-007.

**Punto de control**: US1 queda comprobada cuando el endpoint elimina solo el registro
existente, devuelve 204 sin cuerpo, devuelve 400/404 con ProblemDetails y la propiedad
deja de resolverse en listado/detalle.

## Fase 4: Historia de usuario 2 — Confirmar y eliminar desde las vistas (Prioridad: P2)

**Objetivo**: ofrecer confirmación explícita en listado y detalle, evitar cancelaciones
involuntarias y actualizar la vista solo después de una respuesta exitosa.

**Prueba independiente**: probar el componente de reglas para confirmar/cancelar,
solicitud única, 204 desde tarjeta y navegación desde detalle; cancelar no puede
activar el cliente Refit ni modificar la propiedad visible.

### Pruebas

- [X] T012 [P] [US2] Crear
  `app/frontend/test/RealtorWeb/PropertyDeleteRulesTests.cs` con pruebas unitarias de
  cancelación sin operación, confirmación que inicia una única operación, bloqueo
  repetido, respuesta 204 exitosa y navegación consistente desde detalle,
  trazabilidad: RF-008, RF-013, RF-014, RF-021, CE-003 y CE-009.
- [X] T013 [P] [US2] Ampliar
  `app/frontend/test/RealtorWeb/PropertyDetailRulesTests.cs` con reglas puras para
  invalidar una eliminación obsoleta y evitar navegación posterior después de abandonar
  la vista, trazabilidad: RF-020 y RF-021.

### Implementación

- [X] T014 [P] [US2] Crear
  `app/frontend/src/RealtorWeb/Features/Properties/Delete/PropertyDeleteModels.cs`
  con estados de confirmación, progreso, éxito y error, además de reglas puras para
  impedir solicitudes duplicadas y invalidar operaciones obsoletas, trazabilidad:
  RF-014, RF-015, RF-020 y RF-021.
- [X] T015 [US2] Crear
  `app/frontend/src/RealtorWeb/Features/Properties/Delete/PropertyDeleteConfirmation.razor`
  y su code-behind si fuera necesario, reutilizando Lucide Icons y estilos propios,
  mostrando nombre o id y acciones Confirmar/Cancelar con estado de progreso,
  trazabilidad: RF-008, RF-009 y RF-014.
- [X] T016 [US2] Actualizar
  `app/frontend/src/RealtorWeb/Features/Properties/List/PropertyCard.razor` para
  mostrar la acción Eliminar y abrir el diálogo compartido con los datos de esa tarjeta;
  no enviar solicitudes al cancelar, trazabilidad: RF-010 y RF-013.
- [X] T017 [US2] Actualizar
  `app/frontend/src/RealtorWeb/Features/Properties/List/PropertyList.razor` y
  `PropertyList.razor.cs` para retirar la tarjeta solo cuando Refit confirme `204`,
  mostrar mensaje de éxito y mantener el estado de paginación consistente, trazabilidad:
  RF-011, RF-015 y RF-021.
- [X] T018 [US2] Actualizar
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor` y
  `PropertyDetailView.razor.cs` para ofrecer Eliminar, confirmar mediante el diálogo
  compartido y navegar al listado con mensaje de éxito únicamente tras `204`,
  trazabilidad: RF-010, RF-012 y RF-020.
- [X] T019 [US2] Añadir en
  `app/frontend/src/RealtorWeb/wwwroot/app.css` los estilos propios necesarios para el
  diálogo, botón peligroso, progreso, error y éxito, reutilizando variables y clases
  existentes sin frameworks CSS ni estilos inline, trazabilidad: RF-009, RF-014 y
  RF-015.
- [X] T020 [US2] Ejecutar las pruebas unitarias de
  `app/frontend/test/RealtorWeb/PropertyDeleteRulesTests.cs` y
  `app/frontend/test/RealtorWeb/PropertyDetailRulesTests.cs`, y compilar
  `app/frontend/src/RealtorWeb/RealtorWeb.csproj`; resolver cualquier fallo e
  verificar RF-008–RF-015, RF-020, RF-021, CE-003, CE-009 y CE-010.

**Punto de control**: US2 queda comprobada cuando cancelar no envía solicitudes, el
confirmar único bloquea duplicados y las vistas reaccionan solo a éxito confirmado.

## Fase 5: Historia de usuario 3 — Rechazos y errores (Prioridad: P3)

**Objetivo**: informar 404/400/fallos de comunicación sin eliminar la propiedad visible,
mostrar errores comprensibles y permitir reintentar en estado consistente.

**Prueba independiente**: probar respuestas 400, 404, transporte y respuestas
inesperadas; comprobar que no se presenta éxito ni se retira la propiedad y que el
estado permite reintentar.

### Pruebas

- [X] T021 [P] [US3] Ampliar
  `app/frontend/test/RealtorWeb/PropertyDeleteRulesTests.cs` con casos puros de 400,
  404, pérdida de conexión, respuesta inesperada y reintento, comprobando que la
  propiedad permanece visible y el estado no coincide con éxito, trazabilidad:
  RF-015, RF-019, RF-020, CE-008 y CE-011.
- [X] T022 [P] [US3] Añadir en
  `app/backend/tests/RealtorApiTests/Features/Properties/DeleteProperty/DeletePropertyHandlerTests.cs`
  casos de segunda eliminación concurrente o repetida que devuelven 404 sin cambios
  adicionales ni errores 500, trazabilidad: RF-003, RF-005 y CE-005, CE-006.

### Implementación

- [X] T023 [US3] Completar en
  `app/frontend/src/RealtorWeb/Features/Properties/Delete/PropertyDeleteModels.cs` y
  `PropertyDeleteConfirmation.razor` el mapeo de 400, 404, errores de transporte y
  respuestas inesperadas a mensajes comprensibles, sin confirmar éxito ni retirar el
  recurso ante cualquier respuesta distinta de 204, trazabilidad: RF-015, RF-019,
  RF-020 y CE-008.
- [X] T024 [US3] Completar en
  `app/frontend/src/RealtorWeb/Features/Properties/List/PropertyList.razor.cs` y
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor.cs`
  el restablecimiento del estado después de 400/404/error y la invalidación de
  operaciones obsoletas al abandonar la vista, conservando la propiedad visible cuando
  corresponda, trazabilidad: RF-019, RF-020 y RF-021.
- [X] T025 [US3] Ejecutar las pruebas unitarias frontend y backend relacionadas con
  rechazos, repetición, concurrencia lógica y errores de transporte; compilar ambos
  proyectos y resolver solo fallos introducidos por US3, trazabilidad: RF-003,
  RF-015, RF-019–RF-021 y CE-005, CE-006, CE-008.

**Punto de control**: US3 queda comprobada cuando 400/404/fallos nunca presentan éxito,
mantienen la propiedad visible y dejan disponible el reintento o el estado informado.

## Fase 6: Pulido y verificación final

**Propósito**: completar documentación de contrato, compilación, pruebas, calidad y
trazabilidad sin ampliar el alcance aprobado.

- [X] T026 [P] Actualizar
  `app/backend/src/RealtorApi/wwwroot/openapi/v1.json` mediante
  `support/scripts/generate-openapi-v1.ps1`, versionar el documento generado y validar
  que `DELETE /api/properties/{id}` aparece con 204, 400 y 404, trazabilidad:
  RF-002–RF-004 y obligación de contrato OpenAPI del proyecto.
- [X] T027 Ejecutar `dotnet test app/Realtor.sln --no-restore` o el filtro unitario
  definido por el skill `run-tests`; resolver fallos introducidos por la iniciativa y
  conservar la prueba de derivación OpenAPI verde si el proyecto la incluye,
  trazabilidad: todas las historias y criterios unitariamente comprobables.
- [X] T028 Ejecutar `dotnet build app/Realtor.sln --no-restore` y resolver errores de
  backend, frontend y pruebas introducidos por esta iniciativa, trazabilidad:
  requisitos técnicos compartidos y compatibilidad con specs 001–016.
- [X] T029 Verificar en `app/frontend/src/RealtorWeb/wwwroot/app.css` que diálogo,
  progreso, errores y éxito utilizan clases propias coherentes con el sistema visual;
  confirmar que no se añadieron frameworks CSS ni estilos inline, trazabilidad: RF-009,
  RF-014 y RF-015.
- [X] T030 Verificar directamente que `DELETE /api/properties/{id}` permanece público
  sin autenticación ni autorización y que listado/detalle conservan compatibilidad con
  los datos existentes de las propiedades creadas o actualizadas anteriormente,
  trazabilidad: RF-007, RF-022 y CE-011.
- [ ] T031 Ejecutar una validación funcional manual local para CE-001 y CE-006: omitir
  10 solicitudes de calentamiento, registrar al menos 100 eliminaciones válidas y su
  latencia p95, y realizar al menos 10 pares de eliminaciones concurrentes sobre
  propiedades existentes distintas; confirmar 204/404 esperados y cero respuestas 500.
- [ ] T032 Revisar `specs/017-blazor-delete-property/spec.md`, `plan.md` y `tasks.md`
  contra RF-001–RF-022 y CE-001–CE-011; confirmar que toda tarea marcada `[X]` tiene
  evidencia verificable y que no quedó ninguna capacidad fuera de alcance implementada.

**Punto de control**: la iniciativa está lista cuando el contrato OpenAPI incluye el
nuevo DELETE, backend y frontend compilan, las pruebas unitarias pasan, CE-001 y
CE-006 tienen evidencia funcional registrada y la matriz de trazabilidad no revela
cambios ajenos al alcance.

## Dependencias y orden de ejecución

### Dependencias entre fases

- Preparación depende de que existan spec y plan.
- Fundamentos depende de Preparación y bloquea a las historias backend/frontend.
- US1 depende de Fundamentos y entrega el corte backend verificable.
- US2 depende de Fundamentos y puede desarrollarse junto a US1 en archivos distintos.
- US3 depende de los contratos backend de US1 y de los estados frontend de US2.
- Verificación final depende de US1, US2 y US3.

### Dependencias entre historias

- **US1 (P1)**: no tiene dependencias de otras historias; requiere T003 y T004.
- **US2 (P2)**: requiere el método Refit de T004 y puede avanzar antes de que US1 esté
  finalizada si se usan respuestas tipadas preparadas en el mock unitario.
- **US3 (P3)**: requiere los resultados HTTP de US1 y los estados de US2.

### Dentro de cada historia

- Las pruebas preceden a la implementación de sus reglas y respuestas.
- El endpoint delega validación y persistencia a sus componentes del slice.
- El frontend usa exclusivamente el contrato Refit y no navegación HTTP paralela.
- Cada tarea completada se marca `[X]` únicamente después de su validación.

## Oportunidades de paralelismo

- T003 y T004 pueden ejecutarse en paralelo por afectar archivos distintos.
- T005, T006 y T007 pueden ejecutarse en paralelo porque pertenecen a archivos de
  pruebas distintos.
- T008 y T012 pueden ejecutarse en paralelo dentro de sus proyectos cuando US1 y US2
  hayan recibido sus fundamentos.
- T014 puede avanzar junto a T008–T010 porque crea reglas frontend sin modificar los
  archivos backend.
- T015, T016 y T018 pueden ejecutarse después de T014, que define los estados comunes;
  T015, T016 y T019 pueden ejecutarse en paralelo una vez acordados esos estados,
  porque afectan componentes y estilos distintos.
- T021 y T022 pueden ejecutarse en paralelo para backend y frontend.
- T026 puede ejecutarse junto a revisión documental de T029, sin modificar los mismos
  archivos.
- T030 y T031 dependen de que el backend y el entorno local estén ejecutables; T033
  T032 debe ejecutarse después de ambas como revisión final.

## Estrategia de implementación

1. Completar Preparación y Fundamentos.
2. Implementar y validar primero US1 como MVP backend.
3. Continuar con US2 para entregar confirmación y actualización de las vistas.
4. Completar US3 para rechazos, repetición y errores de comunicación.
5. Ejecutar regeneración OpenAPI, compilación, pruebas y revisión final.

## Notas

- No implementar capacidades no descritas en `spec.md`.
- No crear migraciones ni modificar el modelo persistente.
- No eliminar archivos o recursos asociados a `imageUrl`.
- No crear archivos ni cambios sin una tarea trazable.
- Las etiquetas `[P]` representan independencia real de archivos y dependencias,
  no una preferencia visual de ejecución.
