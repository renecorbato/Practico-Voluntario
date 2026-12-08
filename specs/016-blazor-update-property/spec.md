# Especificación: Actualización de inmuebles en RealtorWeb

**Rama**: `016-blazor-update-property`

**Creada**: 2026-12-06

**Estado**: Implementada
**Transición del flujo**: Borrador → Aprobada → En implementación → Implementada

**Entrada**: Descripción de la persona solicitante: «Quiero crear una funcionalidad
que permita actualizar la información de un inmueble existente. Ya existe una operación
para realizar esta tarea y su contrato debe utilizarse como fuente de verdad. Desde la
tarjeta del inmueble debe ser posible abrir una página de edición que muestre los datos
actuales, permita modificarlos y conservarlos ante errores».

**Tipo de iniciativa**: Ordinaria.

**Declaración retrospectiva**: No aplica.

## Decisiones confirmadas

- La edición se inicia desde una acción disponible en la tarjeta del inmueble.
- La página obtiene la información actual del inmueble seleccionado antes de mostrar el
  formulario.
- El formulario permite editar únicamente la información contemplada por la operación
  existente de actualización.
- Si el usuario no selecciona una imagen nueva, se conserva la imagen actual.
- Al completar la actualización, la persona vuelve al detalle del inmueble actualizado.
- El detalle muestra un mensaje destacado que confirma la actualización exitosa.

## Escenarios de usuario y pruebas

### Historia de usuario 1 — Editar un inmueble (Prioridad: P1)

Como persona que gestiona el inventario inmobiliario, quiero modificar los datos de un
inmueble existente para mantener el catálogo actualizado.

**Prioridad**: La actualización permite corregir información publicada y representa el
propósito principal de esta iniciativa.

**Prueba independiente**: Abrir la edición desde una tarjeta, modificar datos válidos,
guardar con y sin una imagen nueva y comprobar que el detalle muestra la información
actualizada.

**Criterios de aceptación**:

1. **Dado** que estoy en el listado de inmuebles, **cuando** selecciono la acción de
   editar de una tarjeta, **entonces** se abre la página de edición del inmueble
   representado.
2. **Dado** que existe el inmueble seleccionado, **cuando** se carga la página de
   edición, **entonces** se muestran sus datos actuales en el formulario.
3. **Dado** que modifico el título, la descripción, la dirección, el precio o el estado
   y los datos son válidos, **cuando** guardo los cambios, **entonces** el inmueble se
   actualiza.
4. **Dado** que no selecciono una imagen nueva, **cuando** guardo los cambios,
   **entonces** se conserva la imagen actual del inmueble.
5. **Dado** que el servicio confirma la actualización, **cuando** finaliza el guardado,
   **entonces** vuelvo al detalle del inmueble actualizado y veo un mensaje destacado
   de actualización exitosa.

### Historia de usuario 2 — Corregir datos inválidos (Prioridad: P1)

Como persona que completa el formulario, quiero identificar qué campos son inválidos y
cómo corregirlos para enviar información que el servicio pueda aceptar.

**Prioridad**: La validación evita solicitudes incompletas o incompatibles con las reglas
existentes de actualización.

**Prueba independiente**: Intentar guardar campos vacíos, valores fuera de los límites
permitidos o una imagen no admitida; comprobar los mensajes y que no se realiza una
actualización.

**Criterios de aceptación**:

1. **Dado** que falta un dato obligatorio o un valor no cumple su regla, **cuando**
   intento guardar, **entonces** se identifica el campo correspondiente y no se envía
   la solicitud mientras existan errores locales.
2. **Dado** que el servicio rechaza datos o una imagen, **cuando** recibe la respuesta,
   **entonces** se muestra un error comprensible y se muestra el detalle junto al campo
   correspondiente cuando el servicio lo permita.
3. **Dado** que el servicio no está disponible o responde con un error inesperado,
   **cuando** termina el intento de actualización, **entonces** la página informa que no
   fue posible guardar y no comunica una actualización exitosa.
4. **Dado** que el guardado falla, **cuando** se muestra el error, **entonces** la
   información ingresada permanece en el formulario.

### Historia de usuario 3 — Evitar guardados duplicados (Prioridad: P2)

Como persona que guarda cambios, quiero que una acción repetida no genere solicitudes
duplicadas mientras el inmueble se está actualizando.

**Prioridad**: Esta protección evita cambios accidentales o solicitudes redundantes
durante una operación en curso.

**Prueba independiente**: Seleccionar el botón de guardar varias veces durante una
respuesta lenta y comprobar que se inicia una sola actualización.

**Criterios de aceptación**:

1. **Dado** que existe un guardado en curso, **cuando** la persona vuelve a activar la
   acción de guardar, **entonces** no se inicia una segunda solicitud.
2. **Dado** que el guardado está en curso, **cuando** la operación todavía no finaliza,
   **entonces** se muestra un estado visual de guardado.

### Casos límite

- No seleccionar una imagen nueva es válido y conserva la imagen existente.
- Seleccionar una imagen PNG o JPG/JPEG válido con un tamaño exacto de 5.242.880 bytes
  es válido.
- Seleccionar una imagen vacía, con formato no admitido, con firma no compatible o
  superior a 5.242.880 bytes no es válido.
- Los límites máximos de texto se consideran válidos cuando el dato contiene exactamente
  160 caracteres en título, 1.200 caracteres en descripción o 240 caracteres en dirección.
- Un inmueble inexistente se informa como no encontrado y no se presenta como
  actualizado.
- Los errores devueltos por el servicio nunca deben mostrarse como una confirmación de
  éxito.
- Si el usuario abandona la página mientras se carga o guarda la información, no debe
  completarse una navegación posterior que contradiga esa acción. Este caso aplica
  después de cargar o iniciar la edición de un inmueble existente; no vuelve a presentar
  el formulario cuando el inmueble no existe o el identificador es inválido.

## Requisitos

### Requisitos funcionales

- **RF-001**: RealtorWeb DEBE permitir abrir la edición de un inmueble desde una acción
  disponible en su tarjeta.
- **RF-002**: La página de edición DEBE obtener la información actual del inmueble
  seleccionado antes de presentar el formulario.
- **RF-003**: La página DEBE mostrar el título, la descripción, la dirección, el precio
  y el estado actuales del inmueble.
- **RF-004**: La persona DEBE poder modificar el título, la descripción, la dirección,
  el precio y el estado.
- **RF-005**: Los datos que no formen parte del contrato de actualización DEBEN
  permanecer fuera del formulario editable.
- **RF-006**: La información ingresada DEBE conservarse si la actualización falla.
- **RF-007**: El formulario DEBE validar que el título sea obligatorio y tenga como
  máximo 160 caracteres.
- **RF-008**: El formulario DEBE validar que la descripción sea obligatoria y tenga como
  máximo 1.200 caracteres.
- **RF-009**: El formulario DEBE validar que la dirección sea obligatoria y tenga como
  máximo 240 caracteres.
- **RF-010**: El formulario DEBE validar que el precio sea un valor numérico mayor que
  cero.
- **RF-011**: El formulario DEBE exigir un estado limitado a `Available`, `Rented` o
  `Maintenance`.
- **RF-012**: La persona DEBE poder guardar sin reemplazar la imagen actual.
- **RF-013**: Cuando se adjunte una imagen, el sistema DEBE aceptar únicamente PNG o
  JPG/JPEG, sin vaciar ni exceder 5.242.880 bytes.
- **RF-014**: Cuando un campo no cumpla su validación, la interfaz DEBE identificar el
  campo y mostrar un mensaje claro junto a él; no DEBE enviar la solicitud mientras
  persistan errores locales.
- **RF-015**: Si el servicio rechaza la operación con errores de validación, la interfaz
  DEBE presentarlos como errores y asociarlos al campo correspondiente cuando la
  respuesta permita identificarlo.
- **RF-016**: Ante un error de comunicación, imagen no
  admitida, tamaño excedido o fallo inesperado del servicio, la interfaz DEBE mostrar un
  mensaje comprensible y mantener el contenido del formulario. Esta regla aplica después
  de cargar un inmueble existente; la inexistencia o invalidez inicial se rigen por
  RF-019 y no presentan un formulario editable.
- **RF-017**: Mientras se procesa el guardado, la interfaz DEBE impedir solicitudes
  duplicadas y mostrar un estado visual de carga o guardado.
- **RF-018**: Cuando el servicio confirme la actualización, la interfaz DEBE volver al
  detalle del inmueble actualizado y mostrar un mensaje destacado de éxito.
- **RF-019**: Si el inmueble solicitado no existe o su identificador no es válido, la
  página DEBE informar el estado como no encontrado o inválido y no mostrar un formulario
  editable.
- **RF-020**: Si la persona abandona la página durante la carga inicial o el guardado,
  la interfaz DEBE invalidar o cancelar la operación pendiente y no ejecutar una
  navegación posterior ni mostrar confirmación asociada a esa operación obsoleta.

### Entidades principales

- **Inmueble**: Registro existente que contiene información editable y datos asociados
  que pueden mostrarse sin modificarse en esta iniciativa.
- **Formulario de edición**: Interfaz que presenta los datos actuales y permite modificar
  título, descripción, dirección, precio y estado.
- **Imagen del inmueble**: Imagen opcional actual o archivo nuevo PNG/JPG/JPEG limitado
  a 5.242.880 bytes.

## Criterios de éxito

- **CE-001**: En el 100 % de las pruebas con datos válidos y sin imagen nueva, el
  inmueble se actualiza y conserva su imagen actual.
- **CE-002**: En el 100 % de las pruebas con datos válidos y una imagen PNG/JPG/JPEG
  admitida de hasta 5.242.880 bytes, el inmueble se actualiza con la imagen reemplazada.
- **CE-003**: En el 100 % de las pruebas con datos inválidos, la interfaz identifica al
  menos el campo correspondiente y no presenta la actualización como exitosa.
- **CE-004**: En el 100 % de las pruebas con imagen vacía, formato no admitido, firma
  no compatible o tamaño excedido, no se comunica una actualización exitosa y se muestra
  un error comprensible.
- **CE-005**: En el 100 % de las actualizaciones exitosas probadas, se vuelve al detalle
  del inmueble actualizado y se muestra el mensaje destacado de éxito.
- **CE-006**: En el 100 % de las pruebas con fallo de comunicación o error del servicio,
  el contenido ingresado permanece visible y se presenta un estado de error distinto del
  estado de éxito.
- **CE-007**: En el 100 % de las pruebas de guardado repetido mientras la operación está
  en curso, se inicia una sola solicitud.
- **CE-008**: En el 100 % de las pruebas de un inmueble inexistente o con identificador
  inválido, la página no permite editarlo y presenta el estado correspondiente.
- **CE-009**: En el 100 % de las pruebas de abandono de la página durante carga o
  guardado, no se ejecuta navegación posterior ni se muestra confirmación de éxito
  asociada a la operación obsoleta.

## Supuestos y dependencias

- La operación existente `UpdateProperty` permanece disponible y publicada en el
  contrato OpenAPI del backend.
- Las reglas funcionales de los campos y de la imagen se alinean con las definidas por
  esa operación.
- Existe una operación existente para obtener el detalle del inmueble seleccionado.
- El listado de inmuebles conserva la tarjeta desde la cual se puede iniciar la edición.
- El detalle del inmueble permanece disponible como destino posterior a una actualización
  exitosa.

## Alcance incluido

- Acción de edición en la tarjeta del inmueble.
- Página de edición dentro de RealtorWeb.
- Carga de datos actuales del inmueble.
- Formulario editable para los campos contemplados por la operación de actualización.
- Validación local y presentación de errores devueltos por el servicio.
- Conservación o reemplazo opcional de la imagen.
- Estados de carga y guardado.
- Confirmación de actualización exitosa dentro del detalle.
- Retorno al detalle del inmueble actualizado.

## Fuera de alcance

- Crear o modificar endpoints, reglas de negocio, persistencia o contratos del backend.
- Modificar datos no contemplados por la operación existente de actualización.
- Cambiar el estado de un inmueble mediante una acción separada de edición.
- Eliminar inmuebles.
- Adjuntar varias imágenes o crear una galería.
- Añadir búsqueda, filtros u otras funciones al listado.
- Cambiar el comportamiento de las páginas existentes salvo por el acceso necesario a
  la edición y la confirmación de éxito acordada.

## Evidencia y artefactos operativos

- No aplica en esta fase. El plan determinará si se necesitan artefactos operativos
  opcionales y deberá trazarlos a tareas.
