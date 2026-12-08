# Tareas: Referencias compartidas para componentes de funcionalidades

**Entrada**: documentos de diseño en `specs/014-feature-razor-imports/`.

**Prerrequisitos**: `spec.md` y `plan.md`.

**Pruebas**: La compilación de `RealtorWeb` y las pruebas unitarias xUnit existentes se
ejecutaron y aprobaron. La persona solicitante confirma que completó satisfactoriamente
la regresión manual de listado y detalle y recopiló evidencia; esa evidencia no se
adjuntó a estos documentos ni fue inspeccionada de forma independiente. No se añadieron
pruebas nuevas: la spec limita el alcance a documentar el hotfix existente y el plan
señala que la suite no contiene una prueba específica para el alcance de las
importaciones.

**Organización**: Lista retrospectiva. Los estados reflejan la evidencia disponible;
los identificadores y dependencias no afirman el orden histórico de implementación.
Esta lista no modifica el estado `Borrador` de la spec ni autoriza cambios de código.

## Fase 1: Preparación

**Propósito**: confirmar el alcance de las importaciones y del cambio observado.

- [X] T001 Revisar el alcance de `app/frontend/src/RealtorWeb/Components/_Imports.razor`
  y compararlo con `app/frontend/src/RealtorWeb/Features/_Imports.razor`; verificar que
  los archivos corresponden a subárboles distintos y contienen las mismas
  importaciones.

## Fase 2: Fundamentos

**Propósito**: no hay infraestructura, dependencias o fundamentos adicionales en esta
iniciativa.

No aplica.

---

## Fase 3: Historia de usuario 1 — Mantener componentes de funcionalidades (Prioridad: P1)

**Objetivo**: proporcionar a los componentes existentes bajo `Features` el contexto
compartido que necesitan al compilarse.

**Prueba independiente**: compilar `app/frontend/src/RealtorWeb/RealtorWeb.csproj` y
confirmar que termina sin errores.

### Implementación verificada

- [X] T002 [US1] Añadir el ámbito de importaciones compartidas para los componentes de
  funcionalidades en `app/frontend/src/RealtorWeb/Features/_Imports.razor`.

### Validación

- [X] T003 [US1] Compilar `app/frontend/src/RealtorWeb/RealtorWeb.csproj` con
  `dotnet build app/frontend/src/RealtorWeb/RealtorWeb.csproj --no-restore`; resultado
  registrado: 0 advertencias y 0 errores.

**Punto de control**: la compilación se verificó con el archivo de importaciones
presente. No hay evidencia de una compilación del estado anterior al hotfix.

---

## Fase 4: Historia de usuario 2 — Conservar el comportamiento de la aplicación (Prioridad: P1)

**Objetivo**: comprobar que el soporte compartido no altera el listado ni el detalle.

**Prueba independiente**: ejecutar la regresión unitaria y recorrer el listado y el
detalle en navegador; verificar que sus acciones y estados existentes se conservan.

- [X] T004 [US2] Ejecutar las pruebas unitarias de
  `app/frontend/test/RealtorWeb/RealtorWebTests.csproj` con
  `dotnet test app/frontend/test/RealtorWeb/RealtorWebTests.csproj --no-restore`;
  resultado registrado: 11 aprobadas, 0 fallidas. El comando emitió NU1902 para
  `Microsoft.AspNetCore.Components` 7.0.3.
- [X] T005 [US2] Validar en un navegador el listado y el detalle de
  `app/frontend/src/RealtorWeb/Components/Pages/Home.razor` y
  `app/frontend/src/RealtorWeb/Components/Pages/PropertyDetail.razor`; confirmar que se
  conservan el contenido, la paginación, la navegación y los estados visibles. La
  persona solicitante confirma que la validación se completó satisfactoriamente y que
  recopiló evidencia; el artefacto no se adjuntó ni se inspeccionó independientemente.

**Punto de control**: las pruebas unitarias existentes pasaron; la comprobación visual
en navegador se registra como satisfactoria según la confirmación de la persona
solicitante, sin evidencia adjunta para revisión independiente.

---

## Fase 5: Verificación final y documentación

**Propósito**: conservar el registro retrospectivo y las referencias de contexto de la
iniciativa.

- [X] T006 Documentar el problema, el alcance observado, las decisiones y las
  validaciones en `specs/014-feature-razor-imports/spec.md`,
  `specs/014-feature-razor-imports/plan.md` y
  `specs/014-feature-razor-imports/checklists/requirements.md`; actualizar la referencia
  al plan activo en `.specify/feature.json` y `.github/copilot-instructions.md`.

## Dependencias y orden de verificación

### Dependencias entre fases

- Preparación: sin dependencias.
- Fundamentos: no aplica.
- Historias de usuario: las verificaciones requieren que la adición observada de T002
  esté presente.
- Documentación retrospectiva: se basa en los artefactos existentes y en la evidencia
  de las verificaciones disponibles.

### Dependencias entre historias

- **US1 (P1)**: no depende de otra historia.
- **US2 (P1)**: no depende de US1; la comprobación de regresión toma la misma versión
  existente de la aplicación.

### Dentro de cada historia

- La compilación confirma el estado actual, no demuestra por sí sola cuál era el error
  antes del hotfix.
- Las pruebas unitarias no verifican interacciones de navegador ni el ámbito de las
  importaciones de forma aislada.
- La validación manual T005 se completó según la confirmación de la persona solicitante;
  su evidencia no está adjunta a esta iniciativa.

## Oportunidades de paralelismo

- No se identifican tareas de implementación paralelizables en esta regularización.
- La compilación y la suite de pruebas no llevan `[P]` porque ambas generan artefactos
  del mismo proyecto y la evidencia histórica no establece que se ejecutaran en paralelo.

## Estrategia retrospectiva

1. Registrar el cambio de importaciones verificado en el árbol de trabajo.
2. Marcar como completadas únicamente la compilación y las pruebas que tienen
   resultados disponibles.
3. Registrar la regresión de navegador como completada según la confirmación de la
   persona solicitante, sin atribuirse una revisión independiente de su evidencia.
4. No usar esta lista para inferir el orden histórico ni para iniciar una nueva
   implementación.

## Notas

- `Features/_Imports.razor` aparece como archivo nuevo sin seguimiento en Git; no hay
  cambios versionados de código de aplicación.
- El aviso NU1902 proviene de una dependencia existente y no se modificó como parte de
  esta iniciativa.
- La spec permanece en estado `Borrador`.

## Fase 6: Convergencia

- [ ] T007 CRITICAL — Crear `specs/014-feature-razor-imports/quickstart.md` y registrar
  evidencia verificable de los criterios CE-001, CE-002 y CE-003, incluidos pasos,
  resultados y referencias a los artefactos. Completar esta tarea después de T008 y T009;
  no afirmar resultados cuya evidencia no esté disponible. per Constitution VIII
  (missing).
- [ ] T008 HIGH — Actualizar en `specs/014-feature-razor-imports/plan.md` la ruta de
  pruebas obsoleta, ejecutar la suite desde
  `app/frontend/test/RealtorWeb/RealtorWeb.Tests.csproj` y registrar el comando y
  resultado verificable en `quickstart.md`. per CE-002, plan: validación (partial).
- [ ] T009 HIGH — Verificar y registrar en `quickstart.md` evidencia del recorrido manual
  del listado y detalle para CE-003. Si la evidencia previamente recopilada no está
  disponible, repetir la regresión; mantener T005 sin verificar hasta contar con
  evidencia verificable. per CE-003, Constitution VIII (partial).
- [ ] T010 MEDIUM — Alinear en `specs/014-feature-razor-imports/plan.md` la nota de
  gobernanza retrospectiva con el flujo retrospectivo ordinario de la constitución,
  distinguiéndolo de la regularización de iniciativas ya `Implementada`. per Constitution
  VIII, plan: verificación de la constitución (partial).
