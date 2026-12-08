<!--
Informe de impacto de sincronización
- Cambio de versión: 1.5.0 -> 1.6.0 (MINOR: nuevo principio y ampliación material).
- Principios añadidos:
  - IX. Calidad, Alcance y Verificabilidad de las Especificaciones.
- Principios modificados:
  - II. Spec-Driven Development (No Negociable): la calidad, el alcance y la
    verificabilidad de cada especificación forman parte del flujo obligatorio.
- Secciones ampliadas:
  - Modo Interactivo de Preguntas: delimitación funcional de las preguntas de
    speckit.specify, visibilidad obligatoria del enunciado y formatos visibles para
    preguntas con opciones y preguntas Sí/No.
- Secciones añadidas:
  - Visibilidad obligatoria del enunciado dentro del Modo Interactivo de Preguntas.
- Secciones eliminadas:
  - Ninguna.
- Plantillas:
  - No requieren actualización por esta enmienda: las reglas se incorporan directamente
    a la constitución y deben propagarse únicamente si una plantilla dependiente se
    revisa en una enmienda posterior.
- Plantillas de comandos:
  - Sin cambios.
- Guías, agentes y prompts dependientes:
  - Sin cambios pendientes en esta enmienda.
- Pendientes: ninguno.
-->

# Constitución del Proyecto Realtor

## Principios Fundamentales

### I. Solución Única y Compartida
Esta solución es una y no puede dividirse. Frontend, backend, dominio y persistencia evolucionan dentro del mismo sistema.

Toda iniciativa en specs DEBE contribuir a esta solución compartida, independientemente de si pertenece a la capa frontend o backend.

No se permiten soluciones paralelas, bifurcaciones de arquitectura ni estructuras separadas por tipo de capa.

### II. Spec-Driven Development (No Negociable)
Las specs aprobadas en specs, carpeta ubicada en la raíz del repositorio, son la única fuente de verdad del proyecto.

No se DEBE implementar ninguna funcionalidad que no esté descrita en el spec vigente.

El flujo obligatorio mínimo es:
speckit.specify -> speckit.plan -> speckit.tasks -> speckit.implement

Para specs fundacionales o de alto impacto se recomienda:
speckit.specify -> speckit.clarify -> speckit.plan -> speckit.analyze -> speckit.tasks -> speckit.implement

Ninguna fase obligatoria puede saltarse.

Para una iniciativa retrospectiva se conserva el mismo flujo obligatorio
`speckit.specify -> speckit.plan -> speckit.tasks -> speckit.implement`. En ese caso,
la fase `/speckit.implement` produce y valida documentación; NO modifica código de
aplicación. El flujo retrospectivo solo documenta y analiza comportamiento ya existente,
se limita a evidencia verificable y no introduce ni autoriza comportamiento nuevo.

### III. Arquitectura Canónica de Backend y Frontend
El backend DEBE organizarse por features y casos de uso con Vertical Slice Architecture.

Están prohibidos controllers y carpetas técnicas globales genéricas para orquestar el dominio.

Program solo configura servicios, middleware, registro de infraestructura y mapeo de endpoints.

El frontend DEBE implementarse con Blazor Web App y Razor Components.

### IV. Stack Tecnológico Obligatorio
El stack no es negociable y DEBE aplicarse sin excepción:

- SDK: .NET 11.
- Frontend: Blazor Web App con Razor Components.
- Backend: ASP.NET Core Minimal APIs.
- Persistencia: EF Core + Npgsql + PostgreSQL.
- Comunicación: Refit con IHttpClientFactory.
- Validación y errores: FluentValidation + ProblemDetails.
- Estilos: CSS propio centralizado en wwwroot/app.css, sin frameworks CSS.
- Íconos: Lucide Icons como sistema principal.

### V. Calidad de Dominio y Contratos
La lógica de negocio no DEBE residir en componentes UI, endpoints ni DbContext.

Las entidades de dominio no DEBEN mezclarse con requests o responses.

Todo endpoint DEBE tener validación consistente y retornar ProblemDetails con status codes correctos.

DEBE existir logging estructurado.

Solo se permiten unit tests, salvo que una spec aprobada justifique explícitamente otro tipo de prueba en plan y tasks.

Las tareas de análisis o documentación no requieren pruebas de comportamiento de código
cuando no lo modifican; DEBEN contar con validaciones documentales observables y
trazables. En iniciativas retrospectivas se permite registrar validaciones manuales
realizadas como parte del cambio existente, cuando apliquen y su evidencia quede
registrada en `quickstart.md`. Esto no autoriza a ejecutar validaciones no unitarias
nuevas antes de la aprobación correspondiente ni a cambiar comportamiento.

### VI. Idioma y Documentación
Todo contenido markdown propio del repositorio DEBE estar escrito en español.

Se permiten nombres técnicos, APIs, comandos, namespaces y paquetes en inglés cuando corresponda.

Está prohibido mezclar idiomas dentro de un mismo documento.

### VII. Gobernanza y Divergencias
Esta constitución prevalece sobre cualquier preferencia personal o convención no normativa.

Si existe divergencia entre convenciones locales y comportamiento operativo upstream de spec-kit, el agente DEBE detenerse, reportar el conflicto y esperar instrucción humana explícita.

Toda divergencia se resuelve por enmienda explícita de esta constitución, no por edición silenciosa de scripts ni por reubicación unilateral de archivos.

### VIII. Ingeniería Inversa y Documentación Retrospectiva
Una iniciativa puede tener como entregable principal el análisis o la documentación de
un cambio ya presente en el repositorio, en lugar de implementar funcionalidad nueva.
El spec DEBE declararla explícitamente como retrospectiva en `Input` (`Entrada`) o
`Resumen`, y describir el comportamiento existente que analizará, los límites del análisis
y criterios de aceptación observables.

Las conclusiones DEBEN basarse en evidencia verificable, como el diff de Git, compilación,
pruebas automatizadas y validación manual cuando aplique. `quickstart.md` DEBE registrar
los pasos, resultados y referencias a dicha evidencia. Las tareas DEBEN distinguir entre
análisis/documentación y la ejecución de verificaciones de build, tests y validación
manual cuando corresponda.

Está prohibido introducir comportamiento nuevo o modificar código de aplicación bajo el
pretexto de documentar retrospectivamente. Si el análisis detecta una necesidad de cambio,
debe proponerse como una iniciativa funcional nueva, con su flujo ordinario y aprobación
propios.

---

## IX. Calidad, Alcance y Verificabilidad de las Especificaciones

Toda iniciativa DEBE contar con un `spec.md` que describa de manera suficiente, clara y verificable el comportamiento funcional esperado.

El `spec.md` DEBE concentrarse en definir qué necesita hacer el sistema, qué problema resuelve, quién se beneficia y cómo se comprobará que la iniciativa funciona correctamente.

### Contenido funcional obligatorio

Toda especificación DEBE incluir, cuando aplique:

* El contexto o problema actual.
* El objetivo de la iniciativa.
* Los usuarios, actores o sistemas involucrados.
* Los flujos principales de usuario.
* Los requisitos funcionales.
* Las reglas de negocio.
* Las validaciones funcionales.
* Los escenarios de aceptación.
* Los casos límite relevantes.
* El alcance incluido.
* Los elementos fuera de alcance.
* Los criterios objetivos de éxito.
* Las dependencias y supuestos funcionales conocidos.

Una sección PUEDE omitirse únicamente cuando no sea aplicable a la iniciativa. No se deben crear secciones con contenido artificial solo para completar una plantilla.

### Separación entre especificación e implementación

El `spec.md` DEBE describir comportamientos, resultados y restricciones observables, sin convertir la especificación en un documento de diseño técnico.

Salvo que formen parte explícita de un contrato funcional externo, el `spec.md` NO DEBE definir:

* Clases, interfaces, métodos o namespaces.
* Frameworks, librerías o paquetes.
* Patrones de arquitectura o diseño.
* Endpoints, rutas HTTP o métodos HTTP concretos.
* Tablas, columnas, migraciones o esquemas de base de datos.
* Componentes internos de frontend.
* Estructuras de carpetas o nombres de archivos de implementación.
* Estrategias de persistencia.
* Configuraciones específicas de infraestructura.
* Fragmentos de código como solución propuesta.

Las decisiones técnicas y de implementación DEBEN documentarse posteriormente en `plan.md`.

Las restricciones globales ya definidas por esta constitución, incluido el stack tecnológico obligatorio, se consideran heredadas y NO DEBEN repetirse innecesariamente en cada `spec.md`.

### Requisitos observables y verificables

Todo requisito funcional DEBE expresar un comportamiento que pueda comprobarse mediante revisión, prueba automatizada o validación manual.

Se DEBEN evitar requisitos ambiguos o subjetivos como:

* El sistema debe ser rápido.
* La interfaz debe ser moderna.
* La experiencia debe ser intuitiva.
* La solución debe ser escalable.
* El proceso debe ser sencillo.

Cuando una característica de calidad sea necesaria, DEBE expresarse mediante una condición verificable, un límite medible o un resultado observable.

Cada requisito DEBE permitir determinar objetivamente si fue cumplido o no.

### Escenarios de aceptación

Los escenarios de aceptación DEBEN describirse utilizando una estructura equivalente a:

* Dado un estado inicial.
* Cuando un usuario, actor o sistema realiza una acción.
* Entonces ocurre un resultado observable.

Cada iniciativa DEBE cubrir como mínimo, cuando sean aplicables:

1. El flujo principal exitoso.
2. Las validaciones funcionales relevantes.
3. Los recursos inexistentes o estados inválidos.
4. Los errores funcionales esperados.
5. Los casos límite con impacto en el usuario o el negocio.

No se deben agregar escenarios que describan detalles internos de implementación sin relevancia funcional.

### Manejo de ambigüedades

Está prohibido inventar requisitos, reglas de negocio, datos, actores, restricciones o comportamientos que no estén respaldados por:

1. El input proporcionado por el humano.
2. Una decisión respondida durante el modo interactivo.
3. Una especificación vigente y aprobada.
4. Esta constitución.
5. Evidencia verificable del repositorio, únicamente cuando se trate de una iniciativa retrospectiva regulada por el Principio VIII.

Cuando falte una decisión funcional material, `speckit.specify` DEBE solicitarla mediante el Modo Interactivo de Preguntas.

Si la decisión no puede resolverse durante la generación inicial, se DEBE registrar temporalmente utilizando el formato:

`[NEEDS CLARIFICATION: pregunta concreta que debe resolverse]`

La pregunta DEBE indicar exactamente qué decisión falta y por qué afecta el comportamiento esperado.

Una especificación NO PUEDE pasar al estado Aprobada mientras contenga una aclaración pendiente que afecte:

* El objetivo.
* El alcance.
* Las reglas de negocio.
* Los datos requeridos.
* El flujo principal.
* Los escenarios de aceptación.
* Los criterios de éxito.

Las aclaraciones sin impacto material PUEDEN documentarse como supuestos explícitos, siempre que no contradigan el input, otra spec aprobada o esta constitución.

### Control de alcance

Toda especificación DEBE identificar explícitamente:

* Qué comportamiento está incluido.
* Qué comportamiento está fuera de alcance.
* Qué capacidades se reservan para iniciativas futuras.

Está prohibido incorporar funcionalidades adicionales por conveniencia técnica, interpretación del agente o anticipación de necesidades futuras.

Un requisito adicional solo PUEDE incorporarse cuando:

* Sea indispensable para completar el flujo solicitado.
* Derive directamente de una regla de negocio confirmada.
* Sea requerido por una spec aprobada.
* Sea aceptado explícitamente por el humano durante el modo interactivo.

Las oportunidades de mejora que no pertenezcan al alcance actual DEBEN registrarse como recomendaciones futuras y no como requisitos obligatorios.

### Criterios de éxito

Los criterios de éxito DEBEN describir las condiciones objetivas que permitirán considerar completada la iniciativa.

Un criterio de éxito NO DEBE limitarse a indicar que:

* El código fue escrito.
* El endpoint fue creado.
* El componente fue implementado.
* La tarea fue cerrada.
* La aplicación compila.

Los criterios DEBEN reflejar resultados funcionales o evidencia verificable de que el comportamiento solicitado está disponible y funciona correctamente.

Para iniciativas retrospectivas, los criterios de éxito DEBEN alinearse también con las reglas de evidencia establecidas en el Principio VIII.

### Revisión previa a la aprobación

Antes de cambiar una especificación de Borrador a Aprobada, el agente DEBE verificar que:

* El problema y el objetivo estén claramente definidos.
* Los requisitos sean observables y verificables.
* Las reglas de negocio estén respaldadas por información confirmada.
* Los escenarios de aceptación cubran los comportamientos principales.
* El alcance y los elementos fuera de alcance estén identificados.
* No existan contradicciones con esta constitución.
* No existan contradicciones no resueltas con specs aprobadas.
* No existan aclaraciones materiales pendientes.
* No se hayan introducido decisiones técnicas que correspondan a `plan.md`.

Si alguna condición no se cumple, la especificación DEBE permanecer en estado Borrador y el agente DEBE reportar el motivo concreto.

---

## Estructura del Repositorio

Las specs viven en la raíz del repositorio:

- specs/NNN-nombre/spec.md
- specs/NNN-nombre/plan.md
- specs/NNN-nombre/tasks.md

No se permite almacenar specs funcionales dentro de .specify.

La carpeta .specify se reserva para infraestructura operativa de spec-kit.

---

## Método de Trabajo

Cada iniciativa DEBE contener como mínimo estos tres artefactos canónicos:

- spec.md
- plan.md
- tasks.md

Se permiten, cuando aporten trazabilidad o evidencia, los siguientes artefactos
operativos opcionales: `research.md`, `data-model.md`, `quickstart.md`, `contracts/` y
`checklists/`. La spec o el plan DEBEN justificar su uso y `tasks.md` DEBE incluir la
tarea que los produce o mantiene. No sustituyen, omiten ni alteran los tres artefactos
obligatorios ni las fases obligatorias.

Para una iniciativa retrospectiva, `quickstart.md` es obligatorio como registro de
evidencia para el cierre, aunque no haya cambios de código de aplicación.

Antes de implementar:

1. Leer spec.md.
2. Leer plan.md.
3. Leer tasks.md.
4. Identificar tarea específica.
5. Implementar solo el alcance aprobado. En iniciativas retrospectivas, producir y
   validar la documentación aprobada sin modificar código de aplicación.
6. Verificar resultado.
7. Marcar tarea como X solo tras verificación.

Reglas de secuencia obligatorias:

1. speckit.clarify requiere spec.md.
2. speckit.plan requiere spec.md.
3. speckit.analyze requiere spec.md y plan.md.
4. speckit.tasks requiere plan.md.
5. speckit.implement requiere tasks.md.

---

## Modo Interactivo de Preguntas

Los comandos speckit.specify y speckit.clarify operan en modo interactivo obligatorio: presentan sus preguntas de una en una y esperan respuesta antes de continuar.

El comando speckit.plan opera en modo interactivo condicional: solo lanza preguntas si existen decisiones estructurales que afecten todas las specs futuras y que no estén resueltas en esta constitución ni en la spec vigente.

Durante `speckit.specify`, las preguntas DEBEN limitarse a decisiones que afecten el problema, el objetivo, los actores, el alcance, las reglas de negocio, las validaciones, los comportamientos observables, los escenarios de aceptación o los criterios de éxito.

Está prohibido utilizar `speckit.specify` para preguntar por frameworks, librerías, patrones de arquitectura, clases, endpoints, tablas, carpetas u otras decisiones de implementación que correspondan a `speckit.plan`.

El agente NO DEBE preguntar por decisiones que ya estén resueltas explícitamente en esta constitución, en el input del humano o en una spec aprobada aplicable.

Cuando una respuesta ya pueda deducirse inequívocamente de una fuente normativa, el agente DEBE utilizarla y registrar la fuente correspondiente, en lugar de volver a preguntarla.

Cuando un comando opera en modo interactivo, DEBE seguir este protocolo sin excepción.

### Visibilidad obligatoria del enunciado

Antes de presentar opciones o solicitar una respuesta, el agente DEBE imprimir de forma visible y completa el enunciado de la pregunta.

Cada interacción DEBE mostrar, en este orden:

1. El número y el tema de la pregunta.
2. El enunciado completo de la pregunta.
3. La explicación de por qué la decisión es importante.
4. Las opciones disponibles, cuando corresponda.
5. Las instrucciones para responder.

Está prohibido mostrar únicamente:

* Las opciones disponibles.
* La opción recomendada.
* Una tabla de alternativas sin el enunciado.
* Un selector, widget o control interactivo sin texto visible que explique la pregunta.
* Recomendaciones sin indicar claramente qué decisión debe tomar el usuario.

El enunciado DEBE aparecer como texto legible en la salida principal del agente. No es suficiente incluirlo únicamente en:

* Metadatos internos.
* Parámetros de una herramienta.
* Texto oculto.
* El título de un componente interactivo.
* Un placeholder.
* Una descripción que solo aparece al colocar el cursor.
* Una interfaz que pueda no renderizarse en todos los clientes.

Las opciones A, B, C y D NO DEBEN mostrarse hasta que el enunciado completo de la pregunta haya sido impreso.

#### Formato visible obligatorio

Toda pregunta con opciones DEBE renderizarse de forma equivalente al siguiente formato:

**Pregunta [N de TOTAL] — [tema corto]**

**Pregunta:**
[Enunciado completo, claro y concreto de la decisión que debe tomar el usuario]

**Por qué importa:**
[Explicación breve del impacto de esta decisión]

**Opciones:**

A) [opción concreta]
B) [opción concreta] — Recomendada
C) [opción concreta]
D) Otro — escribe tu respuesta

**Cómo responder:**
Responde con A, B, C o D, o escribe directamente tu decisión.

La palabra **“Pregunta:”** y el enunciado correspondiente DEBEN aparecer siempre, aunque el título `Pregunta [N de TOTAL]` ya proporcione contexto.

#### Uso de controles o componentes interactivos

Cuando el agente utilice un widget, selector, formulario, herramienta interactiva o componente visual para presentar las opciones, también DEBE imprimir el enunciado completo como texto visible antes del componente.

El control interactivo PUEDE complementar la pregunta, pero NO PUEDE reemplazar su enunciado.

Cuando el entorno no garantice que el componente interactivo será visible, el agente DEBE utilizar Markdown o texto plano como mecanismo principal y considerar el componente interactivo únicamente como apoyo opcional.

#### Verificación antes de esperar respuesta

Antes de detenerse para esperar la respuesta del usuario, el agente DEBE comprobar que la salida visible contiene:

* El identificador de la pregunta.
* La palabra `Pregunta:`.
* El enunciado completo.
* La explicación `Por qué importa:`.
* Todas las opciones disponibles.
* La instrucción para responder.

Si alguno de estos elementos no fue mostrado, quedó truncado o no pudo renderizarse, el agente NO DEBE esperar la respuesta.

En ese caso, DEBE volver a imprimir inmediatamente la pregunta completa utilizando Markdown o texto plano.

#### Prohibición de preguntas implícitas

Está prohibido obligar al usuario a deducir la pregunta a partir de las opciones.

Ejemplo prohibido:

A) 768px
B) 1024px — Recomendado
C) 1280px
D) Otro

Ejemplo obligatorio:

**Pregunta 2 de 4 — Ancho para tablet**

**Pregunta:**
¿A partir de qué ancho debe activarse el diseño para tablet?

**Por qué importa:**
Esta decisión determina cuándo cambia la distribución de los componentes.

**Opciones:**

A) 768px
B) 1024px — Recomendada
C) 1280px
D) Otro — escribe tu respuesta

**Cómo responder:**
Responde con A, B, C o D, o escribe directamente el ancho deseado.

Toda pregunta DEBE redactarse e imprimirse de forma visible, completa, clara, directa y entendible por el humano antes de mostrar cualquier opción, recomendación o control interactivo. El usuario nunca DEBE tener que deducir el enunciado a partir de las respuestas disponibles.

### Formato de pregunta con opciones

**Pregunta [N de TOTAL] — [tema corto]**

**Pregunta:**
[Enunciado completo, claro, concreto y entendible de la pregunta]

**Por qué importa:**
[Una línea que explique el impacto funcional de la decisión]

**Opciones:**

A) [opción concreta con valor específico]
B) [opción concreta con valor específico] — Recomendada
C) [opción concreta con valor específico]
D) Otro — escribe tu respuesta

**Cómo responder:**
Responde con A, B, C o D, o escribe directamente tu decisión.

El enunciado completo DEBE estar presente y visible antes de las opciones. El título, las opciones y la recomendación NO sustituyen el enunciado de la pregunta.

### Formato de pregunta Sí/No

**Pregunta [N de TOTAL] — [tema corto]**

**Pregunta:**
[Enunciado completo, claro y entendible de la pregunta]

**Por qué importa:**
[Una línea que explique el impacto funcional de la decisión]

**Opciones:**

S) Sí — Recomendado
N) No

**Cómo responder:**
Responde S o N.

El enunciado completo DEBE estar presente y visible antes de las opciones. Las opciones `S` y `N` nunca DEBEN mostrarse de manera aislada.

### Reglas de las opciones

Cada opción A, B o C DEBE ser concreta y ejecutable, nunca genérica.

Ejemplo correcto: 1024px (tablet landscape).  
Ejemplo prohibido: Un breakpoint estándar.

Las opciones DEBEN ser mutuamente excluyentes: cada una lleva a un resultado de código distinto.

La opción marcada como Recomendado DEBE ser la más adoptada por equipos que usan este stack o la que mejor respeta los principios de esta constitución.

La opción D) Otro SIEMPRE debe estar presente como escape hatch para respuesta personalizada.

### Reglas de respuesta

Si el usuario responde con una letra (A, B, C, S o N), el agente DEBE confirmar la elección en una línea con el valor concreto elegido y pasar inmediatamente a la siguiente pregunta.

Si el usuario responde con texto libre o elige D, el agente DEBE aceptar la respuesta, confirmarla en una línea y pasar inmediatamente a la siguiente pregunta.

Al terminar todas las preguntas, el agente DEBE mostrar un resumen de las decisiones tomadas y generar el artefacto correspondiente: spec.md, sección de clarificaciones en spec.md, o plan.md.

---

## Ciclo de estado de specs

Cada iniciativa gestionada en specs DEBE mantener un estado canónico que refleje su progreso real y permita controlar el cierre de la implementación.

Los estados permitidos son:

- Borrador: estado inicial al crear el spec.
- Aprobada: estado alcanzado después de la revisión y aprobación de la spec.
- En implementación: estado activo durante la ejecución de speckit.implement.
- Implementada: estado final solo cuando la implementación queda validada y cerrada.

Las transiciones ordinarias permitidas son:

1. Borrador -> Aprobada
2. Aprobada -> En implementación
3. En implementación -> Implementada

Queda prohibida cualquier otra transición, salvo la reapertura excepcional definida
abajo. Está prohibido editar manualmente el estado para forzar cualquier transición.

El cambio de estado DEBE producirse automáticamente dentro del flujo de Speckit y no por intervención manual del usuario ni por edición puntual del archivo de spec.

Una spec NO puede marcarse como Implementada si:

- durante el flujo ordinario existe al menos una tarea sin completar en tasks.md;
- no existe evidencia de validación en quickstart.md o equivalente de verificación del flujo;
- la validación no demuestra cumplimiento de los criterios y pruebas definidos en la spec.

En una iniciativa declarada retrospectiva, el cierre puede completarse sin cambios en el
código de aplicación si todas las tareas aprobadas de análisis, documentación y validación
están verificadas, y `quickstart.md` registra evidencia verificable de build, pruebas
automatizadas y/o validación manual, según aplique, vinculada a los criterios de
aceptación observables.
El estado sigue cambiando únicamente dentro del flujo Speckit; esta condición no permite
introducir comportamiento nuevo ni requiere un cambio de código de aplicación.

Si falla cualquiera de estas condiciones, el estado DEBE mantenerse en En implementación y el agente DEBE reportar explícitamente el bloqueo con la causa precisa que impide el cierre.

La trazabilidad del cambio de estado DEBE quedar clara en el reporte final del flujo de implementación, indicando el estado anterior, el estado nuevo y la razón de la transición o del bloqueo.

### Reapertura excepcional por cierre incorrecto

Una iniciativa en estado `Implementada` SOLO PUEDE volver a `En implementación` dentro
de `/speckit.implement` cuando exista evidencia verificable de que el cierre fue
incorrecto y una persona autorice explícitamente la reapertura de esa iniciativa.

La evidencia DEBE identificar qué condición de cierre no se cumplió, por ejemplo,
tareas del flujo ordinario aún incompletas o validación requerida ausente o fallida.
La mera existencia de tareas pendientes en una lista retrospectiva no demuestra un
cierre incorrecto ni autoriza la reapertura.

Autorizada la excepción, `/speckit.implement` DEBE realizar automáticamente la transición
`Implementada -> En implementación` dentro del flujo. La edición manual del estado sigue
prohibida. El reporte de ejecución DEBE registrar el estado anterior, el nuevo estado y
el motivo respaldado por la evidencia.

### Regularización retrospectiva de tareas

Si `spec.md` declara explícitamente una iniciativa retrospectiva, `speckit.tasks` DEBE
generar tareas después de `spec.md` y `plan.md` como parte del flujo ordinario, aunque el
cambio de aplicación ya exista. Las tareas DEBEN documentar el análisis, los artefactos
retrospectivos y las verificaciones; no autorizan cambios de código de aplicación.

También se permite generar retrospectivamente `tasks.md` para una iniciativa cuyo estado
ya sea `Implementada` y que no tenga ese archivo. En ambos casos, las tareas DEBEN
derivarse de la spec y el plan; la verificación DEBE basarse en evidencia de la
implementación existente o del resultado documental que ya exista.

La creación de una lista retrospectiva no cambia por sí sola el estado de la iniciativa
ni afirma que la ejecución histórica siguió el orden de la lista. Las tareas y sus
dependencias describen trazabilidad, no secuencia histórica. Para una iniciativa en curso,
el cierre sigue sujeto a las reglas de estado y a la evidencia requerida en `quickstart.md`.

En una lista retrospectiva, una tarea DEBE marcarse `[X]` únicamente si su implementación
o resultado documental está verificado mediante evidencia. Si no está verificado, DEBE
permanecer `[ ]`. El estado Implementada, por sí solo, no constituye evidencia para
marcar una tarea `[X]`.
Esta regularización documental no es la reapertura excepcional anterior y nunca cambia
por sí misma el estado de la iniciativa.

---

## Gobierno

Esta constitución es el documento rector del proyecto y tiene precedencia sobre cualquier otra práctica, convención o preferencia personal.

Toda enmienda requiere autorización humana explícita, debe actualizar esta constitución
y su versión y fecha, y debe propagarse únicamente a plantillas, guías y agentes
directamente dependientes.

Las enmiendas DEBEN documentarse con versión semántica:

- MAJOR: eliminación o redefinición incompatible de un principio o del stack obligatorio.
- MINOR: nuevo principio o sección añadida; expansión material de un principio existente.
- PATCH: aclaraciones, redacción o correcciones no semánticas.

Toda PR o revisión DEBE verificar cumplimiento de esta constitución antes de aprobarse.

Cualquier violación DEBE justificarse explícitamente en plan de la iniciativa correspondiente. En ausencia de justificación, la PR DEBE rechazarse.

---

## Precedencia ante Conflictos con Upstream Spec-Kit

Cuando un script, hook, plantilla o feature active state provisto por spec-kit upstream entre en conflicto con esta constitución sobre rutas físicas de artefactos, ubicación de specs, nombres de carpetas o estructura operativa, el agente DEBE detenerse y escalar decisión humana.

Está prohibido armonizar el conflicto moviendo artefactos hacia rutas no canónicas o parcheando scripts upstream para satisfacer convenciones locales sin aprobación explícita.

---

## Protocolo del Agente ante Divergencias

Si un agente detecta divergencia entre un script de spec-kit y esta constitución, DEBE:

1. Detenerse inmediatamente y no ejecutar el comando que provocaría la divergencia.
2. Reportar al humano la naturaleza exacta del conflicto.
3. Esperar instrucción explícita antes de continuar.

Está prohibido al agente mover archivos por iniciativa propia, renombrar carpetas, o editar scripts y templates upstream para resolver el conflicto.

La única resolución legítima es la decisión humana documentada vía enmienda constitucional o ajuste explícito de convención local.



**Versión**: 1.6.0 | **Ratificada**: 2026-07-04 | **Última enmienda**: 2026-12-05
