# Especificación: [NOMBRE DE LA INICIATIVA]

**Rama**: `[###-nombre-de-iniciativa]`

**Creada**: [FECHA]

**Estado**: Borrador
**Transición del flujo**: Borrador → Aprobada → En implementación → Implementada

**Entrada**: Descripción de la persona solicitante: «$ARGUMENTS». Si es retrospectiva,
declararlo explícitamente aquí o en el Resumen.

**Tipo de iniciativa**: [Ordinaria / Retrospectiva]

**Declaración retrospectiva**: [Si aplica, describir comportamiento existente, evidencia,
límites del análisis y confirmar que no se incorpora comportamiento nuevo. Si no aplica,
indicar «No aplica».]

## Escenarios de usuario y pruebas

Ordenar los escenarios por prioridad. Cada escenario debe poder probarse de forma
independiente y aportar valor por sí mismo. En una iniciativa retrospectiva, describir
comportamiento existente y su verificación, no comportamiento nuevo.

### Historia de usuario 1 — [Título breve] (Prioridad: P1)

[Describe el recorrido de la persona usuaria en lenguaje claro.]

**Prioridad**: [Explica su valor y prioridad.]

**Prueba independiente**: [Describe cómo verificar esta historia sin depender de otras.]

**Criterios de aceptación**:

1. **Dado** [estado inicial], **cuando** [acción o verificación], **entonces** [resultado observable y evidencia].
2. **Dado** [estado inicial], **cuando** [acción o verificación], **entonces** [resultado observable y evidencia].

### Historia de usuario 2 — [Título breve] (Prioridad: P2)

[Describe el recorrido de la persona usuaria.]

**Prioridad**: [Explica su valor y prioridad.]

**Prueba independiente**: [Describe cómo verificar esta historia.]

**Criterios de aceptación**:

1. **Dado** [estado inicial], **cuando** [acción o verificación], **entonces** [resultado observable y evidencia].

### Casos límite

- [Describe los límites y estados inválidos relevantes.]
- [Describe cómo se comporta el sistema ante los errores previsibles.]

## Requisitos

### Requisitos funcionales

- **RF-001**: El sistema DEBE [capacidad concreta y verificable].
- **RF-002**: El sistema DEBE [regla de comportamiento o validación].
- **RF-003**: La persona usuaria DEBE poder [interacción requerida].

En una iniciativa retrospectiva, los requisitos documentan capacidades ya existentes;
no autorizan por sí mismos cambios de comportamiento.

### Entidades principales

Incluir esta sección únicamente si la iniciativa involucra datos o conceptos del dominio.

- **[Entidad]**: [Qué representa y sus atributos relevantes, sin prescribir detalles
  innecesarios de implementación.]

## Criterios de éxito

Definir resultados medibles, centrados en el comportamiento o valor esperado.

- **CE-001**: [Métrica y umbral verificable.]
- **CE-002**: [Métrica y umbral verificable.]

## Supuestos y dependencias

- [Supuesto adoptado cuando la solicitud no especificó un detalle.]
- [Dependencia de otro sistema, servicio o iniciativa.]

## Fuera de alcance

- [Capacidad explícitamente excluida de esta iniciativa.]

## Evidencia y artefactos operativos

- [Artefactos opcionales pertinentes y tarea que los produce; entre otros: `checklists/`,
  `research.md`, `data-model.md`, `contracts/` y `quickstart.md`.]
- [Para una iniciativa retrospectiva, indicar cómo `quickstart.md` demostrará los
  criterios de aceptación con evidencia verificable. No se requiere cambio de código
  de aplicación si el alcance es exclusivamente documental.]
