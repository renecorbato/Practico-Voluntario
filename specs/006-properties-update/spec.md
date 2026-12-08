# Especificación: Actualización de propiedades

**Rama**: `feat/006-properties-update`

**Creada**: 2026-11-19

**Estado**: Implementada
**Transición del flujo**: Borrador → Aprobada → En implementación → Implementada

**Entrada**: Descripción de la persona solicitante: «Crear la especificación 006-properties-update para definir un nuevo caso de uso de actualización de propiedades mediante un slice Minimal API en backend. Debe existir un endpoint público para actualizar una propiedad por identificador, recibir los datos editables y admitir opcionalmente una imagen, manteniendo la lógica implementada en 005-properties-create para el manejo de imágenes. Antes de actualizar se debe buscar la propiedad por id; si no existe, la operación debe responder 404 sin cambios; si existe, deben actualizarse los campos válidos y, cuando corresponda, reemplazarse la imagen y su URL. Si no se incluye imagen, la URL anterior debe conservarse. Los errores deben distinguir validaciones de negocio, archivos no admitidos, archivos demasiado grandes y fallos internos de almacenamiento. Deben incluirse arquitectura Vertical Slice, casos independientes P1/P2/P3, requisitos testables, casos límite y criterios de éxito medibles con latencia.»

## Clarificaciones

### Sesión 2026-11-19

- Q: ¿Cómo se debe representar una solicitud de actualización con imagen opcional? → A: Mediante una petición multipart con los datos editables de la propiedad y un único archivo opcional.
- Q: ¿Qué debe ocurrir con `imageUrl` cuando no se envía una imagen? → A: Debe conservarse exactamente el valor anterior.
- Q: ¿Qué respuesta corresponde a cada tipo de rechazo de imagen? → A: 415 para formato no permitido, archivo vacío o contenido real inválido; 413 para tamaño superior a 5 MB.
- Q: ¿Qué ocurre si falla el almacenamiento o la persistencia durante una actualización con imagen? → A: La operación debe responder 500 y dejar sin cambios la propiedad, su URL anterior y los archivos permanentes.
- Q: ¿Debe eliminarse la imagen anterior cuando se reemplaza correctamente? → A: No forma parte del contrato de esta iniciativa; una vez reemplazada la URL en la propiedad, la limpieza física de recursos anteriores puede diferirse, siempre que no afecte al resultado ni cree archivos huérfanos durante una operación fallida.
- Q: ¿Qué respuesta debe recibir una actualización válida? → A: 200 OK con el cuerpo actualizado.

## Escenarios de usuario y pruebas

Ordenar los escenarios por prioridad. Cada escenario debe poder probarse de forma independiente y aportar valor por sí mismo.

### Historia de usuario 1 — Actualizar una propiedad sin imagen (Prioridad: P1)

Como persona que gestiona el inventario inmobiliario, quiero modificar los datos comerciales de una propiedad sin adjuntar una imagen para conservar su información visual actual.

**Prioridad**: Es el flujo principal de actualización y garantiza que los datos pueden cambiarse sin alterar recursos gráficos.

**Prueba independiente**: Enviar una solicitud válida sin archivo adjunto y comprobar que los campos editados se persisten y que `imageUrl` conserva el valor anterior.

**Criterios de aceptación**:

1. **Dado** que existe una propiedad con datos válidos y una URL de imagen anterior, **cuando** se envía una actualización válida sin imagen, **entonces** se persisten los campos editables y se devuelve una respuesta exitosa.
2. **Dado** que la actualización sin imagen fue exitosa, **cuando** se inspecciona la propiedad persistida, **entonces** `imageUrl` mantiene exactamente el mismo valor anterior.
3. **Dado** que la propiedad no existe, **cuando** se solicita su actualización sin imagen, **entonces** se devuelve 404 y no se realiza ninguna modificación.

### Historia de usuario 2 — Reemplazar la imagen de una propiedad (Prioridad: P2)

Como persona que gestiona propiedades, quiero adjuntar una imagen PNG o JPG válida al actualizar una propiedad para reemplazar su recurso visual con un archivo seguro y publicado.

**Prioridad**: Completa la experiencia de edición visual sin modificar el funcionamiento del flujo sin imagen.

**Prueba independiente**: Enviar una solicitud válida con una imagen PNG o JPG de hasta 5 MB y comprobar el archivo almacenado, la URL reemplazada y la actualización persistida.

**Criterios de aceptación**:

1. **Dado** que existe una propiedad y se adjunta una imagen PNG o JPG válida de hasta 5 MB, **cuando** se procesa la actualización, **entonces** el archivo queda almacenado con un nombre interno único y seguro.
2. **Dado** que el archivo fue almacenado correctamente, **cuando** se confirma la actualización, **entonces** `imageUrl` contiene una URL pública relativa nueva basada en el nombre único generado.
3. **Dado** que existe una propiedad con una imagen anterior, **cuando** se reemplaza correctamente por una imagen válida, **entonces** los datos editables y la nueva URL quedan persistidos en la misma operación exitosa.

### Historia de usuario 3 — Rechazar solicitudes inválidas y preservar consistencia (Prioridad: P3)

Como persona que integra o usa el servicio de actualización, quiero recibir errores inequívocos ante datos inválidos, archivos no admitidos o fallos internos para corregir la solicitud sin dejar cambios parciales.

**Prioridad**: Protege la integridad de los datos y evita estados inconsistentes entre la propiedad y sus archivos.

**Prueba independiente**: Enviar solicitudes con identificadores inexistentes, campos inválidos, archivos vacíos, formatos falsos o fallos simulados y comprobar el estado, el detalle y la ausencia de cambios parciales.

**Criterios de aceptación**:

1. **Dado** que existe una propiedad y se envían datos comerciales inválidos, **cuando** se solicita la actualización, **entonces** se devuelve 400 con detalle identificable por campo y no se realiza ningún cambio.
2. **Dado** que se adjunta un archivo vacío, con formato no permitido o con contenido real inválido, **cuando** se solicita la actualización, **entonces** se devuelve 415 y no se modifica la propiedad ni se crea un archivo permanente.
3. **Dado** que se adjunta una imagen mayor de 5 MB, **cuando** se solicita la actualización, **entonces** se devuelve 413 y no se modifica la propiedad ni se crea un archivo permanente.
4. **Dado** que falla el almacenamiento de una imagen válida o la persistencia de la propiedad, **cuando** se procesa la actualización, **entonces** se devuelve 500 y se elimina cualquier archivo nuevo escrito sin dejar cambios parciales.
5. **Dado** que el identificador no corresponde a ninguna propiedad, **cuando** se solicita la actualización, **entonces** se devuelve 404 y no se modifica ningún dato ni archivo.

### Casos límite

- Si no se adjunta imagen, `imageUrl` debe conservarse y no deben escribirse archivos.
- Se aceptan exclusivamente archivos PNG o JPG, con firma binaria compatible, extensión admitida y `Content-Type` compatible.
- Las imágenes válidas deben tener una extensión `.png`, `.jpg` o `.jpeg` y un tamaño máximo real de 5.242.880 bytes.
- Un archivo vacío de 0 bytes debe responder 415.
- Un archivo con extensión o `Content-Type` admitido pero con contenido real distinto de PNG/JPG debe responder 415.
- Dos imágenes válidas deben poder almacenar nombres distintos aun si comparten contenido o nombre original.
- Una colisión interna de nombre debe resolverse mediante un identificador único UUID y una extensión normalizada.
- Si no existe la propiedad, no debe crearse un archivo ni debe ejecutarse almacenamiento aunque la solicitud incluya imagen.
- Si el almacenamiento de imagen falla después de escribir un archivo parcial, el sistema debe eliminar el archivo parcial y responder 500.
- Si la persistencia falla después de almacenar una imagen nueva, la operación debe eliminar el archivo nuevo y conservar `imageUrl` anterior.
- Si la actualización incluye campos inválidos e imagen inválida, los errores de validación deben ser deterministas y no deben producir cambios ni archivos.
- Las operaciones deben propagar la cancelación solicitada por el cliente.
- La ruta de actualización debe estar disponible sin autenticación ni autorización específica.
- Los estados válidos para una propiedad son `Available`, `Rented` y `Maintenance`.

## Requisitos

### Requisitos funcionales

- **RF-001**: El sistema DEBE ofrecer una operación pública de actualización de propiedades en la ruta HTTP `PUT /api/properties/{id}`.
- **RF-002**: La solicitud DEBE identificar la propiedad mediante el parámetro de ruta `id`.
- **RF-003**: Antes de cualquier validación que pueda alterar datos, el sistema DEBE buscar la propiedad por `id`.
- **RF-004**: Si no existe la propiedad, el sistema DEBE responder 404 y no realizar almacenamiento, persistencia ni cambios.
- **RF-005**: La solicitud DEBE permitir datos editables mediante una petición multipart con `title`, `description`, `address`, `price`, `status`, `bedroomCount`, `bathroomCount` y `areaSquareMeters`.
- **RF-006**: `title` DEBE ser obligatorio y tener como máximo 160 caracteres.
- **RF-007**: `description` DEBE ser obligatoria y tener como máximo 1.200 caracteres.
- **RF-008**: `address` DEBE ser obligatoria y tener como máximo 240 caracteres.
- **RF-009**: `price` DEBE ser un valor decimal válido y mayor o igual que cero.
- **RF-010**: `status` DEBE ser obligatorio y pertenecer a `Available`, `Rented` o `Maintenance`.
- **RF-011**: `bedroomCount` y `bathroomCount` DEBEN ser enteros mayores o iguales que cero.
- **RF-012**: `areaSquareMeters` DEBE ser un valor decimal mayor que cero.
- **RF-013**: Los datos comerciales válidos DEBEN reemplazar los valores editables existentes de la propiedad.
- **RF-014**: Si no se incluye imagen, `imageUrl` DEBE conservarse sin modificación.
- **RF-015**: Si se incluye una imagen, la solicitud DEBE admitir exclusivamente PNG o JPG.
- **RF-016**: La validación de imagen DEBE comprobar la extensión admitida, el `Content-Type` compatible y la firma binaria real del contenido.
- **RF-017**: Las imágenes aceptadas DEBEN tener una extensión `.png`, `.jpg` o `.jpeg`.
- **RF-018**: El tamaño máximo admitido DEBE ser 5.242.880 bytes.
- **RF-019**: Un archivo de 0 bytes DEBE considerarse contenido no permitido y responder 415.
- **RF-020**: Las imágenes válidas DEBEN almacenarse bajo el directorio público de propiedades definido por la convención existente.
- **RF-021**: El nombre interno de una imagen almacenada DEBE ser seguro y único, construido con UUID y una extensión válida.
- **RF-022**: Al reemplazar la imagen, la propiedad DEBE persistir una URL relativa pública con el formato `/assets/properties/{fileName}`.
- **RF-023**: Los campos inválidos DEBEN producir una respuesta 400 con detalles identificables por campo.
- **RF-024**: Una imagen con formato no permitido, contenido real inválido, extensión incompatible o archivo vacío DEBE producir una respuesta 415 sin modificar datos ni almacenar archivos permanentes.
- **RF-025**: Una imagen superior a 5.242.880 bytes DEBE producir una respuesta 413 sin modificar datos ni almacenar archivos permanentes.
- **RF-026**: Si falla el almacenamiento de la imagen, el sistema DEBE devolver 500 y eliminar cualquier archivo nuevo escrito parcialmente.
- **RF-027**: Si falla la persistencia de la propiedad después de escribir una imagen nueva, el sistema DEBE devolver 500, deshacer la actualización y eliminar el archivo nuevo.
- **RF-028**: Toda actualización exitosa con o sin imagen DEBE responder `200 OK` con el cuerpo actualizado que contiene todos los datos comerciales persistidos y `imageUrl`.
- **RF-029**: Las operaciones de actualización DEBEN propagar el token de cancelación durante validación, búsqueda, persistencia y almacenamiento.
- **RF-030**: La actualización DEBE mantenerse alineada con la arquitectura Vertical Slice existente mediante slice, handler, mapping y validator asociados al caso de uso.
- **RF-031**: El slice DEBE utilizar el auto-registro existente mediante `IHandler` e `ISlice`.
- **RF-032**: Los mapeos de solicitud y respuesta DEBEN ser explícitos dentro del slice y no deben contener lógica de negocio ni acceso directo a persistencia.
- **RF-033**: La actualización DEBE reutilizar el modelo de propiedad, el catálogo de estados y la convención de imágenes aprobados por las iniciativas 003 y 005.
- **RF-034**: Los estados HTTP y los detalles de error DEBEN ser consistentes con la semántica definida: 400 para validaciones de negocio, 415 para archivo no permitido o inválido, 413 para tamaño excedido, 500 para fallos internos y 404 para entidad inexistente.
- **RF-035**: La respuesta exitosa DEBE conservar la compatibilidad con el modelo de propiedad usado por el listado e incluir el identificador, los campos comerciales y `imageUrl`.

### Entidades principales

- **Propiedad**: Recurso inmobiliario persistido con identificador, título, descripción, dirección, precio, estado, recámaras, baños, área, URL de imagen opcional y datos de auditoría existentes.
- **Archivo de imagen**: Recurso gráfico PNG/JPG almacenado bajo el directorio público de propiedades y asociado a una propiedad mediante una URL relativa.
- **Estado de propiedad**: Catálogo permitido con los valores `Available`, `Rented` y `Maintenance`.

## Criterios de éxito

- **CE-001**: El 100 % de las actualizaciones válidas sin imagen conservan exactamente el valor previo de `imageUrl`.
- **CE-002**: El 100 % de las actualizaciones válidas con una imagen PNG/JPG de hasta 5 MB producen una URL relativa nueva y verificable en `/assets/properties/{fileName}`.
- **CE-003**: Las solicitudes con identificador inexistente reciben 404 y dejan el catálogo sin cambios en el 100 % de los casos probados.
- **CE-004**: Las solicitudes con datos comerciales inválidos reciben 400 con al menos un detalle identificable por campo en el 100 % de los casos probados.
- **CE-005**: Los archivos vacíos, con formato no permitido o con contenido real inválido reciben 415 sin propiedad modificada ni archivo permanente en el 100 % de los casos probados.
- **CE-006**: Las imágenes mayores de 5.242.880 bytes reciben 413 sin propiedad modificada ni archivo permanente en el 100 % de los casos probados.
- **CE-007**: Los fallos probados de escritura o persistencia reciben 500, eliminan cualquier archivo nuevo y dejan la propiedad sin cambios parciales en el 100 % de las ejecuciones.
- **CE-008**: En una muestra funcional de al menos 100 solicitudes válidas para actualizar propiedades existentes, el percentil 95 de latencia no excede 500 ms en el entorno de prueba del proyecto.
- **CE-009**: Las pruebas unitarias previstas cubren las historias P1, P2 y P3 y sus casos límite antes de considerar la iniciativa completada.
- **CE-010**: Cada actualización exitosa responde con todos los datos comerciales persistidos y el identificador correcto.

## Supuestos y dependencias

- Se supone que las iniciativas 003, 004 y 005 ya proporcionan la entidad `Property`, la persistencia, el listado y la convención de almacenamiento y publicación de imágenes.
- Se supone que una propiedad puede actualizarse mediante una única solicitud multipart con como máximo una imagen opcional.
- Se supone que el límite de 5 MB se mide sobre el tamaño real del archivo recibido.
- Depende de que el modelo persistente de `Property` permita representar `ImageUrl` como opcional y conserve su valor previo cuando no haya reemplazo.
- Depende de que el servidor tenga habilitada la publicación de archivos estáticos desde `wwwroot`.
- Depende de que existan infraestructura común de validación, ProblemDetails, logging, slices y handlers por descubrimiento automático.

## Fuera de alcance

- Crear una interfaz, formulario o pantalla frontend para actualizar propiedades.
- Implementar el endpoint individual `GET /api/properties/{id}` si aún no existe.
- Permitir que una propiedad tenga varias imágenes.
- Procesar formatos distintos de PNG y JPG.
- Cambiar el catálogo de estados aprobado por la iniciativa 003.
- Añadir autenticación o autorización específica.
- Crear almacenamiento distribuido externo, colas o reintentos.
- Definir una política nueva de eliminación o retención de imágenes anteriores reemplazadas.
