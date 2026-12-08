# Especificación: Referencias compartidas para componentes de funcionalidades

**Rama**: `hotfix/import-razor-utils`

**Creada**: 2026-12-03

**Estado**: Borrador
**Transición del flujo**: Borrador → Aprobada → En implementación → Implementada

**Entrada**: Descripción de la persona solicitante: «Documenta retrospectivamente el
hotfix que ya está implementado. Analiza el diff actual de Git, las pruebas relacionadas
y el comportamiento observable de la aplicación. La especificación debe describir qué
problema resolvemos, el comportamiento esperado, los escenarios principales, los casos
límite y los criterios de aceptación. No propongas una nueva implementación y no
modifiques el código.»

## Escenarios de usuario y pruebas

Ordenar los escenarios por prioridad. Cada escenario debe poder probarse de forma
independiente y aportar valor por sí mismo.

### Historia de usuario 1 — Mantener componentes de funcionalidades (Prioridad: P1)

Como persona desarrolladora, quiero que los componentes agrupados por funcionalidad
puedan utilizar de forma coherente las referencias compartidas de la interfaz, para
mantenerlos y compilarlos sin repetir declaraciones comunes en cada componente.

**Prioridad**: Evita errores de referencias compartidas y reduce fricción al trabajar
con componentes organizados por funcionalidad.

**Prueba independiente**: Compilar la aplicación con los componentes existentes en sus
áreas funcionales y confirmar que no hay errores por referencias compartidas ausentes.

**Criterios de aceptación**:

1. **Dado** un componente de una funcionalidad que utiliza referencias comunes de la
   interfaz, **cuando** se valida la aplicación, **entonces** dichas referencias están
   disponibles y no se producen errores de compilación por su ausencia.
2. **Dado** que hay varios componentes en una misma funcionalidad, **cuando** se
   compilan juntos, **entonces** el resultado es coherente sin exigir que cada uno
   repita las declaraciones comunes.

### Historia de usuario 2 — Conservar el comportamiento de la aplicación (Prioridad: P1)

Como persona usuaria de RealtorWeb, quiero que el ajuste de soporte a los componentes no
altere el listado ni la consulta de detalles de propiedades.

**Prioridad**: El hotfix es de soporte para el desarrollo y no debe cambiar la
experiencia existente.

**Prueba independiente**: Ejecutar la regresión disponible y, en una sesión de
navegador, recorrer el listado y el detalle para comprobar que las acciones visibles y
los estados se mantienen.

**Criterios de aceptación**:

1. **Dado** que la persona abre el listado, **cuando** carga la página, **entonces** se
   conserva su contenido y sus controles de paginación.
2. **Dado** que la persona abre un detalle, **cuando** se representa la información o un
   estado de error existente, **entonces** se conservan el contenido y las acciones de
   navegación correspondientes.

### Casos límite

- Los componentes situados fuera de las áreas funcionales no deben cambiar su
  comportamiento por este ajuste.
- Las referencias específicas de un componente siguen siendo responsabilidad de ese
  componente; la disponibilidad compartida no debe convertirlas en comportamiento
  global nuevo.
- El hotfix no añade acciones visibles ni cambia rutas, solicitudes o estados de la
  interfaz.
- La validación unitaria existente no demuestra por sí sola el comportamiento en un
  navegador; cualquier afirmación de interacción en ejecución requiere esa comprobación.

## Requisitos

### Requisitos funcionales

- **RF-001**: Los componentes agrupados por funcionalidad DEBEN poder utilizar de forma
  coherente las referencias compartidas que necesitan para representar la interfaz.
- **RF-002**: La aplicación DEBE compilar sin errores atribuibles a referencias comunes
  ausentes en esos componentes.
- **RF-003**: El ajuste NO DEBE cambiar el comportamiento observable del listado, el
  detalle, la navegación ni los estados existentes.

## Criterios de éxito

- **CE-001**: La compilación de la aplicación finaliza con cero errores.
- **CE-002**: Las 11 pruebas unitarias existentes finalizan correctamente.
- **CE-003**: La revisión de regresión confirma que el listado y el detalle mantienen
  sus acciones y estados visibles, sin cambios atribuibles al hotfix.

## Supuestos y dependencias

- La evidencia retrospectiva disponible es un único archivo nuevo, todavía sin
  seguimiento por Git, en el área de funcionalidades. El diff versionado contiene
  cambios documentales en `.specify/feature.json` y `.github/copilot-instructions.md`,
  pero no cambios versionados de código de aplicación.
- El ajuste proporciona soporte común a componentes existentes; no representa una
  capacidad nueva para la persona usuaria.
- La aplicación y la suite unitaria existentes son las dependencias para verificar la
  compilación y la regresión.
- La compilación actual terminó sin errores y las 11 pruebas unitarias existentes
  pasaron. La persona solicitante confirma que completó satisfactoriamente la regresión
  manual en navegador y recopiló evidencia. Esa evidencia no se adjuntó a esta
  iniciativa ni fue inspeccionada de forma independiente.

## Fuera de alcance

- Cambiar la lógica, el contenido o los estilos del listado y del detalle.
- Añadir comportamientos, rutas, solicitudes o dependencias.
- Modificar pruebas o código de la aplicación como parte de esta regularización
  documental.
- Replantear la organización de funcionalidades o el diseño de la aplicación.
