# Tareas: 002-foundation-backend

**Entrada**: documentos de diseño en `specs/002-foundation-backend/`.

**Prerrequisitos**: `spec.md` y `plan.md`.

**Pruebas**: incluir tareas de prueba para los cambios de comportamiento; la infraestructura base requiere cobertura unitaria de auto-descubrimiento, validación y manejo de errores.

## Formato

`[ID] [P?] [Historia] Descripción`

- **[P]**: la tarea puede ejecutarse en paralelo porque no depende de otras tareas ni modifica los mismos archivos.
- **[Historia]**: identifica la historia de usuario relacionada, por ejemplo `[US1]`.
- Cada descripción indica rutas concretas y mantiene trazabilidad con la spec aprobada.

## Fase 1: Preparación

**Propósito**: preparar únicamente la estructura y herramientas requeridas por el plan, sin introducir lógica funcional ni dominio.

- [X] T001 Crear y verificar la estructura base del backend en `app/backend/src/RealtorApi/Infrastructure/`, `app/backend/src/RealtorApi/Features/` y `app/backend/tests/RealtorApiTests/Infrastructure/`.
- [X] T002 Configurar las dependencias necesarias para `FluentValidation` y pruebas unitarias en `app/backend/src/RealtorApi/RealtorApi.csproj` y `app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`.
- [X] T003 [P] Validar que la versión de SDK y la solución base se mantengan en `.NET 11` y sin tocar `global.json` ni recrear proyectos ya existentes.

---

## Fase 2: Fundamentos

**Propósito**: implementar la infraestructura transversal que bloquea la ejecución de las historias y que se reutilizará por futuras features.

- [X] T004 Implementar el contrato `ISlice` y la infraestructura de auto-descubrimiento en `app/backend/src/RealtorApi/Infrastructure/Endpoints/`:
  - `ISlice.cs`
  - `RegisterSlices.cs`
  - `MapSliceEndpoints.cs`
- [X] T005 [P] Implementar el marker interface `IHandler` y el auto-registro por assembly scanning en `app/backend/src/RealtorApi/Infrastructure/Handlers/`.
- [X] T006 [P] Implementar los tipos base para `Result`, `ProblemDetails` y logging estructurado en `app/backend/src/RealtorApi/Infrastructure/Results/` y `app/backend/src/RealtorApi/Infrastructure/Validation/`.

**Punto de control**: verificar que todos los beneficios transversales existen antes de comenzar con las historias específicas de negocio de infraestructura.

---

## Fase 3: Historia de usuario 1 — Infraestructura base y descubrimiento de slices (Prioridad: P1)

**Objetivo**: dejar la estructura interna del backend lista para futuras features sin depender de registros manuales ni feature funcionales.

**Prueba independiente**: un slice de prueba definido en el proyecto de tests debe descubrirse automáticamente y mapearse sin edición de `Program.cs`, sin duplicados y sin registro manual.

### Pruebas

- [X] T007 [P] [US1] Agregar pruebas de descubrimiento de slices en `app/backend/tests/RealtorApiTests/Infrastructure/RegisterSlicesTests.cs`.
- [X] T008 [P] [US1] Agregar pruebas de registro sin duplicados y validación de assembly scanning en `app/backend/tests/RealtorApiTests/Infrastructure/AssemblyDiscoveryTests.cs`.

### Implementación

- [X] T009 [US1] Implementar el registro centralizado de slices y el mapeo de endpoints en `app/backend/src/RealtorApi/Infrastructure/Endpoints/`.
- [X] T010 [US1] Ajustar `app/backend/src/RealtorApi/Program.cs` para usar la infraestructura centralizada y no registrar endpoints manualmente.
- [X] T011 [US1] Ejecutar la compilación y las pruebas asociadas a la historia 1.

**Punto de control**: confirmar que el backend puede descubrir un slice sin tocar `Program.cs` y que el aislamiento de esta infraestructura sigue sin introducir dominio ni persistencia.

---

## Fase 4: Historia de usuario 2 — Validación automática para Minimal APIs (Prioridad: P1)

**Objetivo**: habilitar validación automática por `IValidator<T>` sin registrar filtros ni validators individualmente.

**Prueba independiente**: el sistema debe ejecutar la validación cuando existe un validator y hacer pass-through cuando no existe; además, los errores deben devolver `ValidationProblemDetails` con HTTP 400.

### Pruebas

- [X] T012 [P] [US2] Agregar pruebas para `ValidationFilterFactory` en `app/backend/tests/RealtorApiTests/Infrastructure/ValidationFilterFactoryTests.cs`.
- [X] T013 [P] [US2] Agregar pruebas de error de validación con `ValidationProblemDetails` en `app/backend/tests/RealtorApiTests/Infrastructure/ValidationProblemDetailsTests.cs`.

### Implementación

- [X] T014 [US2] Implementar la factory de validación por reflection en `app/backend/src/RealtorApi/Infrastructure/Validation/`.
- [X] T015 [US2] Registrar el assembly scanning de validators y la convención de detección de `IValidator<T>` sin registro manual.
- [X] T016 [US2] Ejecutar las pruebas y validaciones aplicables a esta historia.

**Punto de control**: verificar que la validación se ejecuta automática y que la ausencia de validator no rompe el pipeline.

---

## Fase 5: Historia de usuario 3 — /health como slice y Result a ProblemDetails (Prioridad: P1)

**Objetivo**: mantener una sonda de infraestructura funcional y un manejo consistente de errores esperados para futuras features.

**Prueba independiente**: el endpoint `/health` migrado a `ISlice` responde correctamente, y un error esperado se convierte a `ProblemDetails` con el status y payload esperados.

### Pruebas

- [X] T017 [P] [US3] Agregar pruebas del endpoint `/health` en `app/backend/tests/RealtorApiTests/Infrastructure/HealthEndpointTests.cs`.
- [X] T018 [P] [US3] Agregar pruebas de conversión de `Result` a `ProblemDetails` en `app/backend/tests/RealtorApiTests/Infrastructure/ResultProblemDetailsTests.cs`.

### Implementación

- [X] T019 [US3] Migrar el endpoint `/health` al patrón `ISlice` en `app/backend/src/RealtorApi/Features/Health/`.
- [X] T020 [US3] Implementar la conversión centralizada de errores esperados a `ProblemDetails` y la integración con `ILogger` en `app/backend/src/RealtorApi/Infrastructure/Results/`.
- [X] T021 [US3] Ejecutar la validación end-to-end del endpoint `/health` y la capa de error transversa.

**Punto de control**: comprobar que `/health` funciona como sonda de infraestructura y que no se introducen entidades ni casos de negocio.

---

## Fase 6: Verificación final

**Propósito**: verificar que la iniciativa cumple los requisitos transversales y no introduce cambios no autorizados.

- [X] T022 [P] Revisar que no haya entidades de dominio, DB, migraciones, seeders ni endpoints funcionales fuera del alcance de la spec.
- [X] T023 Ejecutar la compilación completa del backend en `app/backend/src/RealtorApi/RealtorApi.csproj`.
- [X] T024 Ejecutar la suite de pruebas en `app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`.
- [X] T025 Confirmar que todos los cambios quedaron cubiertos por tareas y son trazables a la spec aprobada.

## Dependencias y orden de ejecución

### Dependencias entre fases

- Preparación: no depende de otras fases.
- Fundamentos: depende de la preparación y bloquea el resto de la iniciativa.
- Historias de usuario: dependen de los fundamentos; pueden ejecutarse en paralelo solo si no comparten archivos ni lógica crítica.
- Verificación final: depende de que todas las historias hayan sido validadas.

### Dependencias entre historias

- **US1 (P1)**: no depende de otras historias; es la base de auto-descubrimiento.
- **US2 (P1)**: depende del registro y del pipeline base de `ISlice`.
- **US3 (P1)**: depende de la infraestructura básica y de la capa de manejo de errores y validación.

### Dentro de cada historia

- Las pruebas relacionadas con un comportamiento deben ejecutarse antes de cerrar la tarea de implementación.
- La validación automática debe preceder a cualquier integración de endpoints que la consuman.
- El backend debe evitar un registro manual de endpoints, validators y handlers.
- Cada cambio debe mantenerse en archivos trazables y no crear artefactos fuera del alcance.

## Oportunidades de paralelismo

- La tarea T003 es paralelizable porque no modifica archivos de implementación del backend.
- Las tareas de pruebas de cada historia pueden desarrollarse en paralelo cuando usan archivos distintos y no comparten dependencias.
- La verificación final debe ejecutarse al cierre, no en paralelo con tareas de implementación.

## Estrategia de implementación

1. Completar preparación y fundamentos aprobados.
2. Implementar la historia de mayor prioridad y validarla sin tocar lógica funcional no autorizada.
3. Proseguir con las historias siguientes respetando dependencias y prioridad.
4. Ejecutar validaciones finales y revisar el alcance para evitar introducir comportamiento no contemplado en la spec.

## Notas

- No implementar capacidades que no estén descritas en `spec.md`.
- No crear archivos o cambios sin una tarea trazable.
- La etiqueta `[P]` representa independencia real, no una preferencia de planificación.
- Las pruebas de integración que requieran infraestructura externa no aplican a esta iniciativa y deben evitarse para mantener el alcance aprobado.
