# Especificación: Actualizar el estado de una propiedad

**Rama**: `feat/009-update-status`

**Creada**: 2026-11-25

**Estado**: En implementación
**Transición del flujo**: Borrador → Aprobada → En implementación → Implementada

**Entrada**: Descripción de la persona solicitante: «Crear una especificación para
actualizar únicamente el estado de una propiedad existente por id mediante un endpoint
público. Debe devolver 404 si no existe, 400 si falta o no es válido el estado y 200
con la propiedad actualizada si tiene éxito. Los demás datos, incluida `imageUrl`,
deben permanecer intactos. Incluir contrato OpenAPI, ejemplo manual `.http`,
quickstart, tareas y documentación en español, sin cambiar otros endpoints ni permitir
actualizaciones de imagen u otros campos.»

## Escenarios de usuario y pruebas

Ordenar los escenarios por prioridad. Cada escenario debe poder probarse de forma
independiente y aportar valor por sí mismo.

### Historia de usuario 1 — Cambiar el estado de una propiedad (Prioridad: P1)

Como persona que gestiona el inventario inmobiliario, quiero cambiar el estado de una
propiedad existente sin alterar el resto de sus datos para reflejar su disponibilidad
actual.

**Prioridad**: Es el flujo principal y permite mantener actualizado el estado comercial
de una propiedad sin repetir ni sobrescribir información que no forma parte del cambio.

**Prueba independiente**: Enviar un estado válido para una propiedad conocida y comprobar
el código 200, el nuevo estado y que los demás valores persistidos —en particular
`imageUrl`— coinciden con los anteriores.

**Criterios de aceptación**:

1. **Dado** que existe una propiedad, **cuando** se envía
   `PATCH /api/properties/{id}/status` con un `status` válido, **entonces** se devuelve
   200 con la propiedad actualizada.
2. **Dado** que la actualización tuvo éxito, **cuando** se comparan los datos anteriores
   con los posteriores, **entonces** solo cambia `status` y los demás datos, incluido
   `imageUrl`, permanecen intactos.
3. **Dado** que el endpoint es público, **cuando** se envía una solicitud válida sin
   credenciales, **entonces** puede completarse sin autenticación.

### Historia de usuario 2 — Recibir errores claros para solicitudes no válidas
(Prioridad: P1)

Como persona que integra o utiliza Realtor API, quiero distinguir entre una propiedad
inexistente y un estado ausente o inválido para corregir la solicitud sin modificar datos.

**Prioridad**: Evita cambios accidentales y ofrece resultados HTTP predecibles para las
condiciones de error principales.

**Prueba independiente**: Enviar solicitudes para un id inexistente y para una propiedad
existente con el `status` ausente o inválido; verificar los códigos de respuesta y que no
haya cambios persistidos.

**Criterios de aceptación**:

1. **Dado** un identificador de propiedad inexistente, **cuando** se solicita el cambio,
   **entonces** se devuelve 404 y la solicitud no cambia ninguna propiedad.
2. **Dada** una propiedad existente, **cuando** se omite `status` o se envía un valor no
   admitido, **entonces** se devuelve 400 con un detalle de validación que identifica
   `status` y no se modifica la propiedad.
3. **Dada** una propiedad inexistente y un cuerpo también inválido, **cuando** se procesa
   la solicitud, **entonces** se devuelve 404, de acuerdo con la precedencia de recurso
   inexistente establecida para esta operación.

### Historia de usuario 3 — Consultar y probar el contrato documentado (Prioridad: P2)

Como persona consumidora de Realtor API, quiero encontrar el contrato y una guía de prueba
en español para enviar correctamente la actualización sin consultar el código fuente.

**Prioridad**: Hace el endpoint descubrible y permite verificar de forma reproducible tanto
el resultado correcto como sus errores esperados.

**Prueba independiente**: Revisar la operación en el documento OpenAPI y seguir la guía
en español para ejecutar los ejemplos de solicitud y comprobar sus respuestas.

**Criterios de aceptación**:

1. **Dado** que se consulta el contrato público, **cuando** se inspecciona la operación,
   **entonces** se documentan el método, la ruta, el cuerpo con `status`, la respuesta 200
   y los errores 400 y 404.
2. **Dada** la guía de inicio rápido y los ejemplos manuales, **cuando** una persona sigue
   sus pasos, **entonces** puede probar un cambio válido y las respuestas de error sin
   tener que consultar la implementación.
3. **Dado** que se genera documentación de esta iniciativa, **cuando** se revisa su
   contenido, **entonces** está escrito en español, salvo los identificadores y términos
   técnicos propios del contrato.

### Casos límite

- `status` omitido, `null`, vacío, de tipo distinto de texto o con un valor no admitido
  se considera inválido y produce 400 para una propiedad existente.
- Los únicos valores aceptados son `Available`, `Rented` y `Maintenance`, con la
  escritura exacta del catálogo existente.
- Un id válido que no corresponde a una propiedad produce 404; si el cuerpo también es
  inválido, prevalece 404.
- Si el cuerpo contiene campos adicionales, no se usan para actualizar la propiedad; solo
  `status` puede cambiar.
- Una propiedad con `imageUrl` nulo y otra con una URL existente deben conservar su valor
  exacto en la persistencia tras una actualización válida.
- La operación no recibe ni almacena archivos de imagen.
- Una solicitud fallida no debe dejar cambios parciales en ningún dato de la propiedad.
- El endpoint no requiere autenticación y no modifica la semántica de endpoints existentes.
- Si el formato de `id` no es válido, se usa la respuesta de validación 400 coherente con
  la consulta por id existente.

## Requisitos

### Requisitos funcionales

- **RF-001**: Realtor API DEBE ofrecer una operación pública
  `PATCH /api/properties/{id}/status` para modificar el estado de una propiedad existente.
- **RF-002**: La solicitud DEBE identificar una propiedad mediante su id y aceptar un
  cuerpo JSON con el campo `status`.
- **RF-003**: El único campo de la propiedad que la operación DEBE poder modificar es
  `status`; cualquier campo adicional enviado en el cuerpo NO DEBE persistirse ni alterar
  otros datos.
- **RF-004**: `status` DEBE ser obligatorio y aceptar exclusivamente los valores
  `Available`, `Rented` o `Maintenance`, respetando la escritura del catálogo existente.
- **RF-005**: Si la propiedad no existe, la operación DEBE devolver 404 y NO DEBE modificar
  ningún dato. Este resultado prevalece aunque el cuerpo sea también inválido.
- **RF-006**: Si la propiedad existe y `status` falta, es nulo, vacío, no es texto o no
  pertenece al catálogo permitido, la operación DEBE devolver 400 con un error compatible
  con ProblemDetails que identifique la validación de `status`; ningún dato debe cambiar.
- **RF-007**: Si la solicitud es válida y la propiedad existe, la operación DEBE devolver
  200 con la propiedad actualizada y su contrato público completo.
- **RF-008**: En una respuesta exitosa, el valor de `status` DEBE reflejar el nuevo estado
  y todos los demás datos persistidos DEBEN conservar sus valores previos, incluido
  `imageUrl`.
- **RF-009**: La operación NO DEBE recibir, crear, reemplazar ni eliminar imágenes, y
  tampoco DEBE cambiar `title`, `description`, `address`, `price`, `bedroomCount`,
  `bathroomCount` ni `areaSquareMeters`.
- **RF-010**: La operación DEBE estar disponible sin autenticación y autorización
  específicas.
- **RF-011**: El contrato OpenAPI DEBE describir
  `PATCH /api/properties/{id}/status`, el parámetro de id, el cuerpo que contiene
  `status`, sus valores admitidos y las respuestas 200, 400 y 404 con sus contratos de
  respuesta.
- **RF-012**: El proyecto DEBE incluir en el archivo `.http` existente un ejemplo manual
  de actualización válida y ejemplos para comprobar las respuestas 400 y 404.
- **RF-013**: La documentación de la iniciativa DEBE incluir en español una guía de inicio
  rápido reproducible para ejecutar y verificar el flujo; la ubicación del documento
  respetará la convención que se defina durante la planificación.
- **RF-014**: La iniciativa DEBE documentar sus tareas en español durante la fase
  correspondiente del flujo Spec Kit; esta especificación no sustituye ni genera
  `tasks.md`.
- **RF-015**: La operación DEBE seguir la arquitectura Minimal API y Vertical Slice
  establecida por el proyecto y mantener la validación y los errores coherentes con
  ProblemDetails.
- **RF-016**: La incorporación de esta operación NO DEBE cambiar las rutas, respuestas ni
  semántica de los endpoints existentes.

### Entidades principales

- **Propiedad**: Recurso inmobiliario existente, identificado por id y con datos
  comerciales, estado e imagen opcional. Para esta iniciativa solo su estado es
  modificable; el resto de sus datos se conserva.
- **Estado de propiedad**: Valor del catálogo existente, restringido a `Available`,
  `Rented` o `Maintenance`.
- **Solicitud de actualización de estado**: Cuerpo público que contiene el estado nuevo
  obligatorio y no autoriza la actualización de otros campos.

## Criterios de éxito

- **CE-001**: El 100 % de las solicitudes válidas probadas para propiedades existentes
  devuelve 200, el estado solicitado y la propiedad actualizada.
- **CE-002**: En el 100 % de las actualizaciones válidas probadas, todos los valores
  persistidos distintos de `status` permanecen sin cambios, incluido `imageUrl` tanto
  cuando tiene valor como cuando es nulo.
- **CE-003**: El 100 % de las solicitudes probadas para ids inexistentes devuelve 404 y
  no produce cambios, incluso si el cuerpo contiene un estado inválido.
- **CE-004**: El 100 % de las solicitudes probadas para propiedades existentes con
  `status` omitido o inválido devuelve 400 con un error identificable para `status` y sin
  cambios persistidos.
- **CE-005**: El contrato OpenAPI y los ejemplos `.http` cubren el 100 % de los resultados
  requeridos: éxito 200, validación 400 y recurso inexistente 404.
- **CE-006**: En una evaluación con cinco personas que no consulten el código fuente, al
  menos cuatro pueden seguir la guía en español, enviar el ejemplo válido y reconocer el
  resultado esperado en menos de cinco minutos.

## Supuestos y dependencias

- Se asume que el id mantiene el formato público ya establecido para las propiedades; un
  formato inválido recibe 400 de forma coherente con la consulta existente por id.
- Se asume que el catálogo de estados vigente sigue siendo `Available`, `Rented` y
  `Maintenance`; esta iniciativa no lo amplía ni redefine.
- Se asume que el cuerpo de la solicitud es JSON y que los nombres de sus campos respetan
  el contrato público existente.
- Se asume que los campos adicionales del cuerpo, si se envían, se ignoran y nunca se
  persisten; no se rechaza la solicitud únicamente por incluirlos.
- Se asume que una respuesta 400 debe identificar el campo y seguir el formato de error
  ProblemDetails ya adoptado por el proyecto.
- Depende del modelo y persistencia de propiedades, del catálogo de estados y del contrato
  público definidos por iniciativas anteriores.
- Depende de la publicación y generación del contrato OpenAPI existente.
- La guía de inicio rápido y `tasks.md` se producirán en las fases correspondientes; no
  forman parte de la creación de esta especificación.

## Fuera de alcance

- Actualizar cualquier propiedad distinta de `status`.
- Crear o editar una interfaz de usuario.
- Adjuntar, subir, reemplazar, eliminar o transformar imágenes.
- Cambiar los valores permitidos del catálogo de estados.
- Añadir autenticación o autorización.
- Cambiar, sustituir o reinterpretar endpoints y contratos existentes.
- Crear `plan.md`, `tasks.md`, quickstart, documentación de implementación o código durante
  la fase de especificación.
