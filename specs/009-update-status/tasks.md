# Tareas: Actualizar únicamente el estado de una propiedad

**Entrada**: documentos de diseño en `specs/009-update-status/`.

**Prerrequisitos**: `spec.md` y `plan.md`.

**Estado de la spec**: `En implementación`. Esta lista organiza el trabajo autorizado
por la spec aprobada y se ejecuta dentro del flujo `/speckit.implement`.

**Alcance**: tareas derivadas de RF-001–RF-016 y CE-001–CE-006. No se incluyen cambios
de modelo, esquema, migraciones, UI, autenticación, otros endpoints ni archivos de
imagen. La guía rápida ya está descrita en `plan.md`; no se crea un documento adicional.

## Fase 1: Preparación

**Propósito**: preparar el trabajo en la estructura existente.

No se requieren tareas de inicialización: `plan.md` define los proyectos backend y de
pruebas existentes, y no contempla dependencias ni proyectos nuevos.

## Fase 2: Fundamentos

**Propósito**: implementar prerrequisitos compartidos que bloqueen las historias.

No hay tareas fundacionales: se reutilizan el modelo, la persistencia, el catálogo de
estados y el manejo de errores existentes; el plan no requiere migraciones ni cambios
transversales.

## Fase 3: Historia de usuario 1 — Cambiar el estado de una propiedad (Prioridad: P1)

**Objetivo**: actualizar una propiedad existente con uno de los tres estados permitidos,
devolver su contrato completo y preservar todos los demás datos.

**Prueba independiente**: para cada estado `Available`, `Rented` y `Maintenance`, enviar
una solicitud válida sin credenciales y comprobar 200, el nuevo estado y que todos los
demás valores persistidos siguen idénticos, con `imageUrl` nulo y con URL.

### Pruebas

- [X] T001 [US1] Añadir pruebas unitarias de éxito para los tres estados, la respuesta completa, la preservación de campos —incluidos `ImageUrl`, `CreatedAt` y `UpdatedAt`— y campos JSON adicionales ignorados en `app/backend/tests/RealtorApiTests/Features/Properties/UpdatePropertyStatus/UpdatePropertyStatusSuccessTests.cs`.

### Implementación

- [X] T002 [US1] Crear los contratos mínimos de solicitud y respuesta, el mapping público completo y el validador del catálogo exacto en `app/backend/src/RealtorApi/Features/Properties/UpdatePropertyStatus/UpdatePropertyStatusRequest.cs`, `app/backend/src/RealtorApi/Features/Properties/UpdatePropertyStatus/UpdatePropertyStatusResponse.cs`, `app/backend/src/RealtorApi/Features/Properties/UpdatePropertyStatus/UpdatePropertyStatusMapping.cs` y `app/backend/src/RealtorApi/Features/Properties/UpdatePropertyStatus/UpdatePropertyStatusValidator.cs`.
- [X] T003 [US1] Implementar el slice y handler de `PATCH /api/properties/{id}/status` para localizar la propiedad, asignar únicamente `Property.Status`, guardar con `AppDbContext` y devolver el response público completo sin exigir autenticación en `app/backend/src/RealtorApi/Features/Properties/UpdatePropertyStatus/UpdatePropertyStatusSlice.cs` y `app/backend/src/RealtorApi/Features/Properties/UpdatePropertyStatus/UpdatePropertyStatusHandler.cs`.

**Punto de control**: validar el éxito y la preservación de datos antes de continuar con
los errores de solicitud.

## Fase 4: Historia de usuario 2 — Recibir errores claros para solicitudes no válidas (Prioridad: P1)

**Objetivo**: distinguir recurso inexistente de cuerpo inválido, con ProblemDetails
identificable y sin modificaciones parciales.

**Prueba independiente**: para una propiedad existente, probar body vacío o JSON
malformado, `status` omitido, `null`, vacío, no textual o no permitido; verificar 400,
error asociado a `status` y ningún cambio persistido. Para un id inexistente con body
inválido, verificar 404 prioritario y ningún cambio.

### Pruebas

- [X] T004 [US2] Añadir pruebas unitarias para body ausente o malformado y `status` omitido, `null`, vacío, no textual o fuera del catálogo; cada caso debe devolver 400 con error identificable para `status` y conservar la propiedad en `app/backend/tests/RealtorApiTests/Features/Properties/UpdatePropertyStatus/UpdatePropertyStatusValidationTests.cs`.
- [X] T005 [US2] Añadir pruebas unitarias que demuestren que un id inexistente devuelve 404 antes de leer un body inválido, que un formato de id inválido devuelve 400 coherente con la consulta existente y que los fallos no persisten cambios en `app/backend/tests/RealtorApiTests/Features/Properties/UpdatePropertyStatus/UpdatePropertyStatusPrecedenceTests.cs`.

### Implementación

- [X] T006 [US2] Completar la lectura diferida del JSON y el mapeo de errores a ProblemDetails/ValidationProblemDetails con clave `status`; buscar primero la propiedad y devolver 404 antes de leer o validar el body, sin guardar cambios si falla la solicitud, en `app/backend/src/RealtorApi/Features/Properties/UpdatePropertyStatus/UpdatePropertyStatusHandler.cs` y `app/backend/src/RealtorApi/Features/Properties/UpdatePropertyStatus/UpdatePropertyStatusSlice.cs`.

**Punto de control**: ejecutar las pruebas unitarias de éxito y error y confirmar los
códigos y la ausencia de cambios persistidos en fallos.

## Fase 5: Historia de usuario 3 — Consultar y probar el contrato documentado (Prioridad: P2)

**Objetivo**: hacer descubrible el contrato y permitir probar en español los resultados
200, 400 y 404 sin consultar la implementación.

**Prueba independiente**: inspeccionar el contrato OpenAPI y ejecutar los ejemplos
manuales; comprobar que describen el body, estados permitidos y respuestas requeridas.
La guía rápida existente en `plan.md` debe poder seguirse sin consultar código fuente.

### Pruebas

- [X] T007 [US3] Añadir pruebas unitarias de metadata del endpoint para método, ruta, parámetro `id`, body requerido con los tres estados, respuestas 200/400/404 y ausencia de requisito de autenticación en `app/backend/tests/RealtorApiTests/Features/Properties/UpdatePropertyStatus/UpdatePropertyStatusOpenApiTests.cs`.

### Implementación y documentación

- [X] T008 [US3] Declarar en el slice la metadata OpenAPI explícita del parámetro `id`, el body JSON requerido y su enumeración, el response público 200 y los contratos ProblemDetails 400/404 en `app/backend/src/RealtorApi/Features/Properties/UpdatePropertyStatus/UpdatePropertyStatusSlice.cs`.
- [X] T009 [P] [US3] Añadir al archivo HTTP existente ejemplos separados para actualización válida 200, estado inválido 400 y body inválido con GUID inexistente 404, usando JSON y el host/puerto local ya configurado, en `app/backend/src/RealtorApi/RealtorApi.http`.
- [ ] T010 [US3] Evaluar la guía rápida ya documentada en `specs/009-update-status/plan.md` con cinco personas que no consulten el código; comprobar que al menos cuatro envían el ejemplo válido y reconocen el resultado esperado en menos de cinco minutos.

**Punto de control**: contrastar OpenAPI, ejemplos `.http` y guía con RF-011–RF-013 y
CE-005–CE-006.

## Fase 6: Pulido y verificación transversal

**Propósito**: generar y validar el contrato, ejecutar las pruebas unitarias y confirmar
que no se modificaron rutas ni semántica ajenas a esta operación.

- [X] T011 Ejecutar `dotnet build app/backend/src/RealtorApi/RealtorApi.csproj --tl:off` para generar el OpenAPI v1 por el flujo del proyecto y verificar el resultado en `app/backend/src/RealtorApi/wwwroot/openapi/v1.json`.
- [ ] T012 Ejecutar `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj --tl:off`, incluidas las pruebas unitarias del feature y `OpenApiDriftTests`, y corregir cualquier regresión trazable a esta operación en `app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`.
- [X] T013 Ejecutar `npx @redocly/cli lint --config .redocly.yaml app/backend/src/RealtorApi/wwwroot/openapi/v1.json` y verificar que el contrato publicado documenta la operación y sus respuestas en `app/backend/src/RealtorApi/wwwroot/openapi/v1.json`.
- [ ] T014 Ejecutar los ejemplos de `app/backend/src/RealtorApi/RealtorApi.http` y verificar en `app/backend/src/RealtorApi/Features/Properties/UpdatePropertyStatus/` que el éxito cambia solo `status`, los errores no persisten cambios y las rutas/respuestas de los endpoints previos permanecen intactas.

## Dependencias y orden de ejecución

### Dependencias entre fases

- Preparación: no requiere cambios; no hay tareas de inicialización.
- Fundamentos: no requiere cambios; se reutiliza la infraestructura existente.
- US1: puede comenzar con las dependencias de propiedades ya existentes descritas en
  `plan.md`.
- US2: depende del slice y handler de US1 porque añade sus respuestas de validación y la
  precedencia 404 antes de la lectura del body.
- US3: depende del contrato del endpoint y de sus respuestas definidos en US1 y US2.
- Pulido: depende de completar las tareas de las tres historias.

### Dependencias entre historias

- **US1 (P1)**: depende únicamente del modelo, persistencia y catálogo existentes.
- **US2 (P1)**: depende de US1; los errores y la precedencia se implementan en el mismo
  slice/handler.
- **US3 (P2)**: depende de US1 y US2 para documentar y probar el contrato final.

### Dependencias entre tareas

- T001 precede a T002–T003 como prueba de éxito; T002 precede a T003 por sus contratos.
- T003 precede a T004–T006 porque las pruebas de errores y su implementación necesitan
  el slice y handler base. T004 y T005 preceden a T006 como pruebas de validación y
  precedencia.
- T007 precede a T008 como prueba de metadata. T009 requiere la ruta y el contrato
  establecidos por US1 y US2, pero no comparte archivos con T007–T008 y puede ejecutarse
  en paralelo con ellas.
- T008 y T009 preceden a T010, que evalúa la guía junto con los ejemplos y el contrato
  disponibles.
- T011 precede a T012–T013 porque el build genera el OpenAPI que consumen las
  verificaciones. T014 depende de T011–T013 y de tener disponible el endpoint, los
  ejemplos y la guía.

## Oportunidades de paralelismo

- En US3, T009 puede ejecutarse en paralelo con T007–T008 después de completar US1 y US2:
  los ejemplos HTTP editan `RealtorApi.http`, mientras que la metadata y sus pruebas
  editan archivos distintos.
- En las demás historias no se marca `[P]`: las pruebas y la implementación comparten
  contratos o requieren el slice previo, por lo que no se declaran paralelas.

## Estrategia de implementación

1. Completar US1 como MVP: cambio válido de estado y preservación de todos los demás
   datos.
2. Completar US2 para asegurar respuestas 400/404, precedencia y ausencia de cambios en
   errores.
3. Completar US3 para OpenAPI, ejemplos manuales y evaluación de la guía en español.
4. Ejecutar build, pruebas unitarias, lint OpenAPI y verificaciones manuales finales.
5. Mantener el estado de la spec en `En implementación` hasta que todas las tareas estén
   verificadas y exista evidencia de validación suficiente para cerrarla.
