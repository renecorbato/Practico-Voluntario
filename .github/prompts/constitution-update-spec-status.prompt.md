---
name: constitution-update-spec-status
description: Implementa una política obligatoria de ciclo de estados para specs y que el cambio de estado ocurra automáticamente en el flujo Speckit.
agent: speckit.constitution
---

/speckit.constitution

### Objetivo
Implementa una política obligatoria de ciclo de estados para specs y que el cambio de estado ocurra automáticamente en el flujo Speckit.

### Alcance
1. Actualiza la constitución en constitution.md para agregar una sección llamada Ciclo de estado de specs.
2. Ajusta el flujo de implementación para que el estado del spec cambie automáticamente durante la ejecución.
3. Mantén todo el contenido markdown en español.

### Estados Canónicos
- Borrador: al crear el spec.
- Aprobada: al aprobar revisión de spec.
- En implementación: al iniciar implementación.
- Implementada: al finalizar implementación con validaciones cumplidas.

### Reglas Obligatorias
1. Las transiciones ordinarias permitidas son:
- Borrador - Aprobada
- Aprobada - En implementación
- En implementación - Implementada
2. Se permite excepcionalmente `Implementada - En implementación` únicamente dentro de
`/speckit.implement`, con autorización humana explícita para la iniciativa concreta y
evidencia verificable de que el cierre fue incorrecto. El flujo debe registrar el estado
anterior, el nuevo y el motivo sustentado por la evidencia. La edición manual del estado
sigue prohibida. Las tareas pendientes creadas durante una regularización retrospectiva
no bastan para reabrir la iniciativa; esa regularización es documental y no modifica el
estado.
3. Está prohibido marcar un spec como Implementada si:
- Existe al menos una tarea sin completar en tasks.md
- No existe evidencia de validación en quickstart.md o equivalente de verificación del flujo
4. Si falla alguna condición, mantener estado En implementación y reportar bloqueo con causa explícita.
5. Una iniciativa declarada retrospectiva puede cerrarse sin cambios en el código de aplicación
si todas las tareas aprobadas de análisis, documentación y validación están verificadas y
quickstart.md contiene evidencia verificable de los criterios de aceptación observables.
No se permite introducir comportamiento nuevo bajo el alcance retrospectivo.

### Cambios Técnicos Requeridos
1. Mantener estado inicial en plantilla de spec en spec-template.md
2. Extender lógica de implementación en speckit.implement.agent.md para:
- Cambiar a En implementación al inicio
- Cambiar a Implementada al final solo si se cumplen condiciones
3. Si el proyecto usa hooks en extensiones, agregar o ajustar hooks before_implement y after_implement para asegurar que la transición sea automática.

### Gobernanza Y Versionado
- Clasificar este cambio constitucional como MINOR por agregar una regla nueva de gobierno operativo.
- Actualizar versión y fecha de enmienda en la constitución.

### Criterios De Aceptación
1. El estado cambia automáticamente sin edición manual.
2. No se puede cerrar implementación con estado inválido.
3. El flujo deja trazabilidad clara de por qué cambió o no cambió el estado.