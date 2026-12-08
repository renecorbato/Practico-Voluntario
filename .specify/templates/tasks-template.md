---
description: "Plantilla de tareas para implementar una iniciativa"
---

# Tareas: [NOMBRE DE LA INICIATIVA]

**Entrada**: documentos de diseño en `specs/[###-nombre-de-iniciativa]/`

**Prerrequisitos**: `spec.md` y `plan.md`.

**Pruebas y validación**: incluir tareas de prueba para cambios de comportamiento.
Para tareas exclusivamente documentales, separar análisis/documentación de validaciones
documentales observables y justificar por qué no aplican pruebas de comportamiento.

**Iniciativa retrospectiva**: [Sí/No, según spec.md. Si es Sí, no planificar cambios de
código de aplicación; incluir tareas separadas de análisis/documentación y validación,
además de quickstart.md con evidencia verificable.]

**Organización**: agrupar tareas de implementación por historia de usuario para permitir
entregas incrementales verificables.

En iniciativas retrospectivas, separar explícitamente las tareas de análisis y
documentación de las tareas de validación documental; toda validación debe apuntar a
criterios de aceptación observables y evidencia concreta.
En esta modalidad, sustituir las fases de implementación de código por la fase
retrospectiva siguiente; las tareas genéricas de implementación de las fases anteriores
son ejemplos y no deben incluirse.

## Formato

`[ID] [P?] [Historia] Descripción`

- **[P]**: puede ejecutarse en paralelo porque no depende de otra tarea ni modifica los
  mismos archivos.
- **[Historia]**: identifica la historia de usuario relacionada, por ejemplo `[US1]`.
- Cada descripción debe indicar rutas concretas y mantener trazabilidad con `spec.md`.

## Convenciones de rutas

- Backend: `app/backend/src/[ProyectoApi]/`
- Frontend: `app/frontend/[ProyectoBlazor]/`
- Pruebas: `app/tests/` o las rutas reales establecidas en `plan.md`
- Ajustar estas convenciones a la estructura existente y aprobada en `plan.md`.

> Las tareas siguientes son ejemplos de formato. Deben sustituirse por tareas concretas
> derivadas de la spec, el plan y las historias aprobadas; no deben copiarse sin validar
> su pertinencia.

## Fase 1: Preparación

**Propósito**: preparar únicamente la estructura y herramientas requeridas por el plan.

- [ ] T001 Crear o ajustar la estructura de proyectos descrita en `plan.md`.
- [ ] T002 Configurar las dependencias .NET aprobadas para esta iniciativa.
- [ ] T003 [P] Configurar formato y analizadores si la spec o el plan lo requieren.

---

## Fase 2: Fundamentos

**Propósito**: implementar los requisitos compartidos que bloquean las historias.

- [ ] T004 Implementar la configuración transversal necesaria en [ruta concreta].
- [ ] T005 [P] Configurar manejo de errores y registro estructurado en [ruta concreta],
  si corresponde al alcance.
- [ ] T006 [P] Configurar persistencia y migraciones aprobadas en [rutas concretas],
  únicamente si la spec requiere cambios persistentes.

**Punto de control**: validar los fundamentos antes de comenzar las historias dependientes.

---

## Fase 3: Historia de usuario 1 — [Título] (Prioridad: P1)

**Objetivo**: [resultado que entrega esta historia.]

**Prueba independiente**: [pasos y resultado esperado.]

### Pruebas

- [ ] T007 [P] [US1] Agregar pruebas para el caso de uso en
  `app/tests/backend/[ruta-de-prueba].cs`.
- [ ] T008 [P] [US1] Agregar pruebas de UI para el flujo descrito en
  `app/tests/frontend/[ruta-de-prueba].cs`.

### Implementación

- [ ] T009 [US1] Implementar el corte vertical del caso de uso en
  `app/backend/src/[ProyectoApi]/Features/[Feature]/[CasoDeUso]/`.
- [ ] T010 [US1] Implementar o actualizar el contrato tipado y la integración Refit en
  `app/frontend/[ProyectoBlazor]/`.
- [ ] T011 [US1] Implementar la UI Blazor y los estados requeridos en
  `app/frontend/[ProyectoBlazor]/`.
- [ ] T012 [US1] Ejecutar las pruebas y validaciones aplicables a esta historia.

**Punto de control**: confirmar que la historia funciona de forma independiente según sus
criterios de aceptación.

---

## Fase 4: Historia de usuario 2 — [Título] (Prioridad: P2)

**Objetivo**: [resultado que entrega esta historia.]

**Prueba independiente**: [pasos y resultado esperado.]

- [ ] T013 [P] [US2] Agregar las pruebas aplicables en [ruta concreta].
- [ ] T014 [US2] Implementar el corte vertical en [ruta concreta].
- [ ] T015 [US2] Integrar el contrato Refit y la UI Blazor en [ruta concreta], si aplica.
- [ ] T016 [US2] Ejecutar las pruebas y validaciones aplicables a esta historia.

---

## Fase N: Verificación final

**Propósito**: verificar requisitos transversales incluidos en la spec.

- [ ] TXXX [P] Actualizar documentación relacionada en [ruta concreta].
- [ ] TXXX Ejecutar las pruebas, el formato y la compilación definidos en `plan.md`.
- [ ] TXXX Verificar requisitos de seguridad, accesibilidad y rendimiento aplicables.
- [ ] TXXX Regenerar y validar contrato OpenAPI v1: ejecutar `support/scripts/generate-openapi-v1.ps1` y versionar `app/backend/src/RealtorApi/wwwroot/openapi/v1.json` (obligatorio si la spec crea o modifica endpoints).
- [ ] TXXX Confirmar que todos los cambios están cubiertos por tareas y criterios de
  aceptación.

> Esta tarea es obligatoria en toda spec que toque el backend. El cierre de la spec
> exige que `dotnet test` pase en verde, incluyendo `OpenApiDriftTests`, que actúa
> como red de seguridad contra desincronizaciones del contrato.

## Fase retrospectiva (solo si aplica)

**Propósito**: documentar mediante evidencia verificable el comportamiento existente,
sin introducir ni completar comportamiento de aplicación.

### Análisis y documentación

- [ ] TXXX [P] Analizar evidencia existente para el criterio [ID] en [ruta concreta].
- [ ] TXXX Documentar el resultado del análisis en [artefacto/ruta aprobada].

### Validación documental

- [ ] TXXX Verificar que la documentación satisface el criterio observable [ID] mediante
  [evidencia concreta].
- [ ] TXXX Crear o actualizar `quickstart.md` con los pasos y evidencias verificables
  para cada criterio de aceptación.

### Ejecución de verificaciones

- [ ] TXXX Ejecutar y registrar en `quickstart.md` la compilación aplicable y su resultado.
- [ ] TXXX Ejecutar y registrar en `quickstart.md` las pruebas automatizadas aplicables y
  su resultado.
- [ ] TXXX Registrar en `quickstart.md` la validación manual cuando aplique, indicando
  evidencia verificable; no afirmar pruebas no realizadas.

No añadir tareas de implementación de código a esta fase. Si se identifica una necesidad
de cambio funcional, detenerla y proponer una iniciativa ordinaria independiente.

## Dependencias y orden de ejecución

### Dependencias entre fases

- Preparación: no depende de otras fases.
- Fundamentos: depende de la preparación y bloquea las historias que los requieren.
- Historias de usuario: dependen de sus fundamentos; pueden ejecutarse en paralelo solo
  cuando no compartan dependencias ni archivos.
- Verificación final: depende de las tareas incluidas en el alcance aprobado.

### Dependencias entre historias

- **US1 (P1)**: [indicar dependencias reales o «ninguna»].
- **US2 (P2)**: [indicar dependencias reales o «ninguna»].

### Dentro de cada historia

- Las pruebas relacionadas con un comportamiento deben ejecutarse para verificarlo.
- Las configuraciones o modelos requeridos preceden a las operaciones que dependen de ellos.
- El backend implementa el caso de uso mediante un corte vertical.
- La UI consume contratos tipados; no accede directamente al backend desde componentes.
- Completar y verificar cada tarea antes de marcarla `[X]`.

## Oportunidades de paralelismo

- Marcar `[P]` solo cuando las tareas sean independientes y no editen los mismos archivos.
- Historias distintas pueden avanzar en paralelo únicamente si sus dependencias lo permiten.
- No inferir dependencias por el orden visual: declarar cada dependencia real en la
  descripción de la tarea.

## Estrategia de implementación

1. Completar preparación y fundamentos aprobados.
2. Implementar la historia de mayor prioridad y validar sus criterios.
3. Continuar con historias siguientes respetando dependencias y prioridad.
4. Ejecutar las validaciones finales especificadas en el plan.

## Notas

- No implementar capacidades que no estén descritas en `spec.md`.
- No crear archivos o cambios sin una tarea trazable.
- La etiqueta `[P]` representa independencia real, no una preferencia de planificación.
- Las pruebas de integración que requieran infraestructura externa deben estar justificadas
  explícitamente por la spec y el plan.
