# Especificación: Alta de inmuebles en RealtorWeb

**Rama**: `015-blazor-property-create`

**Creada**: 2026-12-06

**Estado**: Implementada
**Transición del flujo**: Borrador → Aprobada → En implementación → Implementada

**Entrada**: Descripción de la persona solicitante: «Quiero crear una funcionalidad
para dar de alta nuevos inmuebles. Ya existe el endpoint para realizar esta tarea, cuya
definición está en `v1.json` y cuyo `operationId` es `CreateProperty`. Quiero una página
en el proyecto `RealtorWeb` con un formulario para ingresar la información del inmueble,
validando todos los campos y permitiendo omitir la imagen.»

**Tipo de iniciativa**: Ordinaria.

**Declaración retrospectiva**: No aplica.

## Decisiones confirmadas

- Después de crear un inmueble, la persona vuelve al listado y recibe una confirmación
  de éxito.
- El formulario puede abrirse tanto desde el listado de inmuebles como desde la
  navegación lateral.

## Escenarios de usuario y pruebas

### Historia de usuario 1 — Registrar un inmueble (Prioridad: P1)

Como persona que gestiona el inventario inmobiliario, quiero ingresar la información de
un inmueble en un formulario para incorporarlo al catálogo, con o sin imagen.

**Prioridad**: El alta permite incorporar nuevos inmuebles al catálogo y es el propósito
principal de esta iniciativa.

**Prueba independiente**: Abrir el formulario, completar todos los campos con datos
válidos, enviarlo con y sin imagen y comprobar el resultado de cada creación.

**Criterios de aceptación**:

1. **Dado** que estoy en el listado o en la navegación lateral, **cuando** selecciono la
   acción para crear un inmueble, **entonces** se abre el formulario de alta.
2. **Dado** que ingreso datos válidos sin seleccionar una imagen, **cuando** envío el
   formulario, **entonces** el inmueble se crea correctamente sin imagen.
3. **Dado** que ingreso datos válidos y selecciono una imagen admitida, **cuando** envío
   el formulario, **entonces** el inmueble se crea con esa imagen.
4. **Dado** que el servicio confirma la creación, **cuando** finaliza el envío,
   **entonces** vuelvo al listado y veo una confirmación de éxito.

### Historia de usuario 2 — Corregir datos inválidos antes del alta (Prioridad: P1)

Como persona que completa el formulario, quiero identificar qué campos son inválidos y
cómo corregirlos para enviar información que el servicio pueda aceptar.

**Prioridad**: La validación evita solicitudes incompletas o incompatibles con las reglas
del alta existente.

**Prueba independiente**: Enviar el formulario con campos obligatorios vacíos, valores
fuera de los límites permitidos y una imagen no admitida; comprobar los mensajes y que
no se crea el inmueble.

**Criterios de aceptación**:

1. **Dado** que falta un dato obligatorio o un valor no cumple su regla, **cuando**
   intento enviar el formulario, **entonces** se identifica el campo que debe corregirse
   y no se envía la solicitud mientras haya errores locales.
2. **Dado** que el servicio rechaza un dato o una imagen, **cuando** se presenta la
   respuesta, **entonces** se muestra un error comprensible y no se comunica un alta
   exitosa.
3. **Dado** que el servicio no está disponible o responde con un error inesperado,
   **cuando** termina el intento de alta, **entonces** la página informa que no se pudo
   completar la operación.

### Casos límite

- No seleccionar una imagen es válido y no debe impedir el alta.
- Los límites de texto y de tamaño de imagen se deben aceptar cuando se encuentran
  exactamente en el máximo permitido.
- La imagen debe rechazarse cuando su formato no sea PNG/JPG, su contenido no
  corresponda con el formato declarado o exceda el tamaño permitido.
- Los errores devueltos por el servicio deben mostrarse como errores, nunca como una
  confirmación de creación.
- Mientras se procesa una solicitud, la acción de envío no debe iniciar una segunda
  creación accidental.

## Requisitos

### Requisitos funcionales

- **RF-001**: RealtorWeb DEBE ofrecer una página con un formulario para dar de alta un
  inmueble usando la operación existente `CreateProperty`.
- **RF-002**: La persona DEBE poder abrir el formulario desde una acción del listado y
  desde la navegación lateral.
- **RF-003**: El formulario DEBE permitir ingresar título, descripción, dirección,
  precio, estado, cantidad de dormitorios, cantidad de baños y superficie en metros
  cuadrados.
- **RF-004**: El formulario DEBE validar que el título sea obligatorio y tenga como
  máximo 160 caracteres.
- **RF-005**: El formulario DEBE validar que la descripción sea obligatoria y tenga
  como máximo 1.200 caracteres.
- **RF-006**: El formulario DEBE validar que la dirección sea obligatoria y tenga como
  máximo 240 caracteres.
- **RF-007**: El formulario DEBE validar que el precio sea un valor numérico válido
  mayor o igual que cero.
- **RF-008**: El formulario DEBE exigir un estado y limitarlo a `Available`, `Rented` o
  `Maintenance`.
- **RF-009**: El formulario DEBE validar que dormitorios y baños sean números enteros
  mayores o iguales que cero.
- **RF-010**: El formulario DEBE validar que la superficie sea un valor numérico mayor
  que cero.
- **RF-011**: La persona DEBE poder enviar el formulario sin seleccionar una imagen.
- **RF-012**: Cuando se adjunte una imagen, el sistema DEBE aceptar únicamente PNG o
  JPG/JPEG, con un tamaño máximo de 5.242.880 bytes.
- **RF-013**: Cuando un campo no cumpla su validación, la interfaz DEBE identificar el
  campo y mostrar un mensaje comprensible; no DEBE enviar el formulario mientras
  persistan errores locales.
- **RF-014**: Si el servicio devuelve errores de validación, la interfaz DEBE
  presentarlos como errores de la operación y asociarlos al campo correspondiente
  cuando la respuesta permita identificarlo.
- **RF-015**: Ante un error de comunicación o del servicio, la interfaz DEBE informar
  que el alta no se completó y no DEBE mostrar una confirmación de éxito.
- **RF-016**: Durante el envío, la interfaz DEBE impedir que una acción repetida inicie
  accidentalmente otra creación.
- **RF-017**: Cuando el servicio confirme la creación, la interfaz DEBE volver al
  listado y mostrar una confirmación de éxito.

### Entidades principales

- **Inmueble**: Registro que se agrega al catálogo y que contiene título, descripción,
  dirección, precio, estado, cantidad de dormitorios, cantidad de baños, superficie y
  una imagen opcional.
- **Imagen del inmueble**: Archivo opcional asociado al alta, limitado a los formatos
  PNG o JPG/JPEG y al tamaño máximo indicado.

## Criterios de éxito

- **CE-001**: En el 100 % de los casos válidos probados, el servicio recibe la solicitud
  y crea el inmueble, tanto con imagen como sin ella.
- **CE-002**: En el 100 % de los casos probados con campos inválidos, la interfaz
  identifica al menos el campo que debe corregirse y no informa que el alta fue exitosa.
- **CE-003**: En el 100 % de los casos probados con imagen no admitida o superior a
  5.242.880 bytes, no se comunica una creación exitosa y se muestra un error
  comprensible.
- **CE-004**: En el 100 % de las creaciones exitosas probadas, se vuelve al listado y se
  presenta la confirmación acordada.
- **CE-005**: En el 100 % de los casos probados con fallo de comunicación o error del
  servicio, se muestra un estado de error distinto del estado de éxito.
- **CE-006**: La página permite iniciar el alta desde ambos accesos acordados: el
  listado y la navegación lateral.

## Supuestos y dependencias

- La operación `CreateProperty` publicada en `v1.json` permanece disponible para crear
  inmuebles.
- Las reglas de validación de los campos y de la imagen se alinean con las definidas
  por la iniciativa backend [005-properties-create](../005-properties-create/spec.md).
- El listado de inmuebles y la navegación lateral existentes permanecen disponibles;
  el listado se define en [011-blazor-list-properties](../011-blazor-list-properties/spec.md).
- La interfaz presenta los detalles de validación que devuelva el servicio sin depender
  de que una solicitud rechazada se comunique mediante un único código de respuesta.

## Fuera de alcance

- Crear o modificar endpoints, reglas de negocio, persistencia o contratos del backend.
- Editar, eliminar o cambiar el estado de inmuebles existentes.
- Adjuntar varias imágenes a un inmueble.
- Cambiar la imagen después de crear el inmueble.
- Añadir búsqueda, filtros u otras funciones al listado.

## Evidencia y artefactos operativos

- No aplica en esta fase. El plan determinará si se necesitan artefactos operativos
  opcionales y deberá trazarlos a tareas.
