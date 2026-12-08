# Especificación: Eliminación de inmuebles en Realtor

**Rama**: `017-blazor-delete-property`

**Creada**: 2026-12-07

**Estado**: En implementación
**Transición del flujo**: Borrador → Aprobada → En implementación → Implementada

**Entrada**: Descripción de la persona solicitante: «Crear la especificación 017-blazor-delete-property para definir el caso de uso de eliminación de una propiedad del catálogo Realtor, de extremo a extremo: eliminación mediante operación pública en backend y acción de eliminación en el frontend Blazor Web App mediante cliente Refit tipado. Con esta especificación se completa el ciclo CRUD iniciado en las iniciativas 003 a 016.»

**Tipo de iniciativa**: Ordinaria.

**Declaración retrospectiva**: No aplica.

## Clarificaciones

### Sesión 2026-12-07

- Q: ¿Qué respuesta debe confirmar una eliminación existente y exitosa? → A: `204 No Content` sin cuerpo.
- Q: ¿Cómo se verificarán latencia y concurrencia sin añadir pruebas automatizadas de integración? → A: mediante una validación funcional manual puntual contra el entorno local configurado; no se considera una prueba automatizada de integración ni navegador.

## Decisiones confirmadas

- La eliminación será física: el registro de la propiedad deja de existir y no requiere filtros adicionales en las consultas posteriores.
- La eliminación solo afecta al registro de la propiedad. No elimina ni modifica el archivo o recurso externo referenciado por `imageUrl`; este último puede quedar huérfano.
- Antes de eliminar se mostrará un diálogo modal reutilizable que identifique el nombre o el identificador de la propiedad y permita confirmar o cancelar.
- La acción estará disponible en el listado y en la página de detalle. Después de eliminar desde el detalle, la persona será dirigida al listado con un mensaje de éxito.
- Las solicitudes de cancelación no deben iniciar ninguna operación de eliminación.

## Escenarios de usuario y pruebas

### Historia de usuario 1 — Eliminar una propiedad existente (Prioridad: P1)

Como persona que gestiona el catálogo inmobiliario, quiero eliminar una propiedad existente para retirar información obsoleta o incorrecta sin afectar a otras propiedades.

**Prioridad**: Es el flujo principal y completa la operación CRUD del catálogo.

**Prueba independiente**: Seleccionar una propiedad conocida, confirmar su eliminación y comprobar la respuesta exitosa, la ausencia del registro en listado y detalle y la permanencia de las demás propiedades.

**Criterios de aceptación**:

1. **Dado** que existe una propiedad con identificador Guid válido, **cuando** se solicita su eliminación, **entonces** la operación responde `204 No Content` sin cuerpo y el catálogo deja de incluir el recurso.
2. **Dado** que se elimina una propiedad existente, **cuando** se consulta el listado, **entonces** la propiedad eliminada no aparece y las demás conservan sus datos.
3. **Dado** que se eliminó una propiedad existente, **cuando** se consulta su detalle por identificador, **entonces** el sistema informa que el recurso no existe.
4. **Dado** que existe una propiedad con `imageUrl`, **cuando** se elimina el registro, **entonces** solo desaparece el registro; el recurso referenciado no forma parte de la operación y no impide eliminar.

### Historia de usuario 2 — Confirmar o cancelar desde la interfaz (Prioridad: P2)

Como persona que administra inmuebles, quiero confirmar explícitamente una eliminación y cancelar antes de enviar la solicitud para evitar retiradas accidentales.

**Prioridad**: Protege al usuario de eliminaciones involuntarias y mantiene una interacción predecible desde las vistas principales.

**Prueba independiente**: Abrir la acción desde una tarjeta del listado y desde el detalle, confirmar uno de los casos y cancelar otro; comprobar solicitudes, navegación, mensajes y permanencia del registro.

**Criterios de aceptación**:

1. **Dado** que estoy en el listado y selecciono eliminar una propiedad, **cuando** se abre el diálogo, **entonces** se muestran el nombre o identificador de la propiedad y las acciones Confirmar y Cancelar.
2. **Dado** que estoy en el detalle y solicito eliminar la propiedad, **cuando** confirmo la operación, **entonces** se elimina el registro y vuelvo al listado con un mensaje de éxito.
3. **Dado** que la eliminación se inicia desde el listado y se confirma, **cuando** termina con éxito, **entonces** la propiedad desaparece de la vista actual y se presenta un mensaje de éxito.
4. **Dado** que el usuario selecciona Cancelar o cierra el diálogo sin confirmar, **cuando** finaliza el cierre, **entonces** no se envía ninguna solicitud y la propiedad permanece visible e interactiva.
5. **Dado** que una solicitud de eliminación está en curso, **cuando** la persona activa varias veces la acción, **entonces** se envía una sola solicitud y la acción permanece deshabilitada con progreso visible.

### Historia de usuario 3 — Manejar recursos inexistentes y errores (Prioridad: P3)

Como persona que elimina o integra propiedades, quiero recibir errores comprensibles ante identificadores inválidos, recursos ya eliminados o fallos técnicos para saber qué ocurrió y mantener el catálogo consistente.

**Prioridad**: Evita confusión ante estados de error y evita mensajes de éxito incorrectos.

**Prueba independiente**: Solicitar la eliminación de un identificador inválido, un id válido inexistente, repetir una eliminación ya completada y simular un fallo del backend o de conexión; comprobar respuestas y estado visible.

**Criterios de aceptación**:

1. **Dado** un identificador con formato distinto de Guid válido, **cuando** se solicita eliminar, **entonces** la operación informa un rechazo por solicitud inválida y no modifica propiedades.
2. **Dado** un Guid válido que no identifica ninguna propiedad, **cuando** se solicita eliminar, **entonces** la operación informa que el recurso no existe y no tiene efectos secundarios.
3. **Dado** que otra solicitud ya eliminó la propiedad, **cuando** se intenta eliminarla nuevamente, **entonces** la segunda operación informa que no existe.
4. **Dado** que el backend devuelve un error o se pierde la conexión, **cuando** finaliza el intento, **entonces** la interfaz muestra un mensaje comprensible, mantiene la propiedad visible y vuelve a un estado consistente que permite reintentar.

### Casos límite

- Si otra solicitud elimina primero la propiedad, una segunda eliminación del mismo identificador devuelve recurso no encontrado.
- Dos eliminaciones concurrentes del mismo identificador permiten exactamente una eliminación exitosa y una respuesta de recurso no encontrado, sin errores internos inesperados.
- Una propiedad con `imageUrl` se elimina mediante su registro sin intentar eliminar el recurso asociado.
- Un `imageUrl` externo, ausente o que apunte a un archivo inexistente no impide ni hace fallar la eliminación.
- Una respuesta de error o una pérdida de conexión mantiene la propiedad visible y no muestra éxito.
- Activar varias veces la acción mientras la solicitud está en curso no envía solicitudes duplicadas.
- Cancelar el diálogo no inicia ni deja activa ninguna operación de eliminación.
- Consultar el detalle después de eliminar produce recurso no encontrado.
- Consultar el listado después de eliminar excluye el registro eliminado y conserva todas las demás propiedades.
- Al abandonar o cambiar de página mientras una eliminación está en curso, la interfaz no debe presentar una confirmación obsoleta ni una navegación contradictoria.

## Requisitos

### Requisitos funcionales

- **RF-001**: El sistema DEBE permitir eliminar únicamente la propiedad cuyo identificador coincide con el id proporcionado.
- **RF-002**: Al eliminar exitosamente una propiedad existente, el sistema DEBE responder `204 No Content` sin cuerpo y sin devolver datos del recurso eliminado.
- **RF-003**: Cuando un identificador válido no corresponde a una propiedad existente, el sistema DEBE informar recurso no encontrado y no realizar cambios ni efectos secundarios.
- **RF-004**: Cuando el identificador no tiene el formato Guid válido vigente en el catálogo, el sistema DEBE rechazar la solicitud sin eliminar ninguna propiedad.
- **RF-005**: Después de una eliminación exitosa, la propiedad eliminada NO DEBE aparecer en el listado ni en la consulta individual por id.
- **RF-006**: Una eliminación exitosa NO DEBE modificar ni eliminar ninguna otra propiedad.
- **RF-007**: La operación de eliminación DEBE estar disponible sin autenticación ni autorización específicas.
- **RF-008**: RealtorWeb DEBE solicitar confirmación explícita antes de iniciar cualquier eliminación.
- **RF-009**: El diálogo de confirmación DEBE mostrar el nombre o identificador de la propiedad y ofrecer Confirmar y Cancelar.
- **RF-010**: La eliminación DEBE estar disponible desde el listado y desde la página de detalle.
- **RF-011**: Después de una eliminación exitosa desde el listado, la propiedad DEBE retirarse de la vista actual y mostrarse un mensaje de éxito.
- **RF-012**: Después de una eliminación exitosa desde el detalle, la persona DEBE volver al listado y ver un mensaje de éxito relacionado con la eliminación.
- **RF-013**: Al cancelar la confirmación o cerrarla sin confirmar, la interfaz NO DEBE enviar ninguna solicitud y DEBE conservar la propiedad visible.
- **RF-014**: Mientras una eliminación está en curso, la acción DEBE deshabilitarse y mostrar progreso visible para impedir solicitudes duplicadas.
- **RF-015**: Si la operación falla, la interfaz DEBE mostrar un mensaje comprensible, mantener la propiedad visible y dejar la acción disponible para un nuevo intento.
- **RF-016**: La interfaz DEBE invocar la operación de eliminación únicamente mediante el cliente tipado existente de propiedades; no DEBE realizar llamadas HTTP paralelas o no tipadas.
- **RF-017**: Una eliminación DEBE afectar solo al registro de la propiedad y NO DEBE eliminar el archivo o recurso referenciado por `imageUrl`.
- **RF-018**: La ausencia, inexistencia o carácter externo de un recurso `imageUrl` NO DEBE impedir la eliminación del registro.
- **RF-019**: Ante un id inexistente o inválido en la interfaz, se DEBE presentar el estado correspondiente sin mostrar una eliminación como exitosa.
- **RF-020**: Ante una respuesta inesperada del backend o una pérdida de conexión, la interfaz NO DEBE mostrar confirmación de éxito y DEBE conservar un estado consistente.
- **RF-021**: Tras cancelar o finalizar una operación, el usuario DEBE poder volver a interactuar con el listado o el detalle sin acciones bloqueadas.
- **RF-022**: La operación de eliminación DEBE mantener compatibilidad con el listado, el detalle y los datos existentes de las propiedades creadas o actualizadas por las iniciativas anteriores.

### Entidades principales

- **Propiedad**: Recurso inmobiliario persistido identificado por un Guid. Contiene datos comerciales y una referencia opcional `imageUrl` que no constituye parte de la operación de eliminación.
- **Solicitud de eliminación**: Identificación de una propiedad mediante el identificador incluido en la operación pública.
- **Confirmación de eliminación**: Estado transitorio de la interfaz que presenta el objetivo y exige una decisión explícita de confirmar o cancelar.
- **Resultado de eliminación**: Confirmación observable de éxito o estados de error comprensibles para id inválido, recurso inexistente o fallo técnico.

## Criterios de éxito

- **CE-001**: En el entorno local con PostgreSQL configurado, después de 10 solicitudes de calentamiento excluidas de la muestra, al menos 100 solicitudes válidas y existentes producirán exclusivamente `204 No Content`; el percentil 95 de latencia registrada de extremo a extremo será igual o inferior a 500 ms.
- **CE-002**: El 100 % de las eliminaciones válidas probadas elimina solo la propiedad objetivo y deja intactos los datos de todas las demás propiedades.
- **CE-003**: El 100 % de las cancelaciones probadas envían cero solicitudes de eliminación y mantienen visible la propiedad seleccionada.
- **CE-004**: El 100 % de las eliminaciones exitosas probadas hacen que el recurso desaparezca del listado y que su consulta de detalle devuelva recurso no encontrado.
- **CE-005**: El 100 % de las eliminaciones repetidas sobre un id ya eliminado devuelve recurso no encontrado y no modifica otros registros.
- **CE-006**: En una validación funcional manual local de al menos 10 pares de solicitudes concurrentes sobre identificadores existentes distintos, cada par producirá exactamente una respuesta `204 No Content` y una respuesta `404`, sin respuestas `500` ni cambios ajenos.
- **CE-007**: El 100 % de los intentos probados con id con formato inválido devuelve rechazo por solicitud inválida y cero propiedades afectadas.
- **CE-008**: El 100 % de los errores de servicio o pérdida de conexión probados muestra un mensaje comprensible y mantiene la propiedad sin presentar una confirmación falsa de éxito.
- **CE-009**: El 100 % de las pruebas con clics repetidos durante una eliminación en curso inicia una sola solicitud.
- **CE-010**: El 100 % de las eliminaciones desde el detalle probadas termina en el listado con el mensaje de éxito correspondiente.
- **CE-011**: La acción es accesible desde el listado y desde el detalle en las mismas sesiones y experiencias en las que esas vistas estén disponibles.

## Supuestos y dependencias

- Los identificadores persistidos y públicos son Guid, según las iniciativas 005, 006 y 007.
- El catálogo ya dispone de operaciones y vistas de listado y detalle compatibles con esta iniciativa.
- La eliminación física será suficiente para impedir que el registro eliminado aparezca en consultas posteriores.
- El recurso referenciado por `imageUrl` puede estar almacenado localmente, ser externo o no existir; su limpieza no forma parte de esta iniciativa.
- Los mensajes de éxito y error deberán ser comprensibles y distinguirse visualmente sin requerir datos internos de infraestructura.
- El plan determinará en su fase posterior cómo se integran backend y frontend respetando la arquitectura existente.

## Alcance incluido

- Operación pública de eliminación de una propiedad por id.
- Validación de id, respuesta exitosa y respuestas 404/400 cuando corresponda.
- Eliminación física del registro de la propiedad.
- Confirmación modal reutilizable en el frontend.
- Acción de eliminación en listado y detalle.
- Estado de progreso, prevención de envíos duplicados y mensajes de éxito o error.
- Actualización de las vistas posteriores a una eliminación exitosa.
- Verificación mediante unit tests de los comportamientos puramente comprobables según el plan y las tareas posteriores.

## Fuera de alcance

- Eliminación de archivos locales, recursos externos o activos huérfanos referenciados por `imageUrl`.
- Eliminación de varias propiedades en una sola operación.
- Soft delete o conservación histórica del registro eliminado.
- Restauración de propiedades eliminadas.
- Nuevas reglas de autenticación o autorización.
- Cambios en los datos editables, en el listado o en el detalle que no sean necesarios para representar la eliminación.
- Nuevas dependencias de UI, frameworks CSS o patrones paralelos al frontend existente.
- Pruebas automatizadas de integración o navegador no aprobadas por esta especificación. Sí se permite una validación funcional manual puntual para medir CE-001 y CE-006, sin convertirla en una suite automatizada ni introducir infraestructura externa nueva.

## Evidencia y artefactos operativos

- El plan determinará si se requieren contratos, modelo de datos, guía rápida u otros artefactos operativos opcionales.
- Los artefactos y cambios posteriores deberán quedar trazados a tareas específicas en `tasks.md`.
- Esta especificación no crea ni modifica código de aplicación ni genera `plan.md` o `tasks.md`.
