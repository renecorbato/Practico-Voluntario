# Especificación: Alta de propiedades

**Rama**: `feat/005-properties-create`

**Creada**: 2026-11-18

**Estado**: Implementada
**Transición del flujo**: Borrador → Aprobada → En implementación → Implementada

**Entrada**: Descripción de la persona solicitante: «Crear la especificación 005-properties-create para definir un nuevo caso de uso de alta de propiedades mediante un slice Minimal API en backend. La especificación debe cubrir un endpoint público de creación que reciba los datos de la propiedad y permita de forma opcional el upload de imagen. Si no se envía imagen, la propiedad debe persistirse correctamente con imageUrl en null. Si se envía imagen válida, debe almacenarse en app/backend/src/RealtorApi/wwwroot/assets/properties y persistirse la URL pública/relativa correspondiente en la propiedad para su consumo posterior por clientes. Incluir criterios de validación funcional del upload (formatos PNG/JPG y tamaño máximo 5MB), reglas de respuesta y errores esperados, escenarios independientes por prioridad (P1/P2/P3), requisitos funcionales testables y criterios de éxito medibles. Mantener alineación con la arquitectura existente de Vertical Slice (slice + handler + mapping + validator), auto-registro por IHandler e ISlice, y mapeos explícitos por slice sin lógica de negocio en mapping. Respetar gobernanza Spec-Driven del repositorio y dependencias con specs previas de foundation, persistencia y listado.»

## Clarificaciones

### Sesión 2026-11-18

- Q: ¿Cómo debe determinarse que un archivo recibido es realmente PNG o JPG? → A: Validar la firma binaria del contenido y la extensión admitida.
- Q: ¿Qué información debe anunciarse al crear correctamente una propiedad? → A: Devolver 201 con el cuerpo creado y una cabecera Location a `/api/properties/{id}`.
- Q: ¿Qué debe ocurrir si falla el almacenamiento de la imagen o la persistencia? → A: Devolver 500, deshacer la creación y eliminar cualquier archivo recién escrito.
- Q: ¿Debe validarse el MIME declarado además de la firma y la extensión? → A: Sí; exigir un `Content-Type` compatible además de la firma y la extensión.
- Q: ¿Debe anunciarse `Location` aunque el GET individual todavía no exista? → A: Sí; `Location: /api/properties/{id}` forma parte del contrato 201 y el GET individual podrá implementarse posteriormente.

## Escenarios de usuario y pruebas

Ordenar los escenarios por prioridad. Cada escenario debe poder probarse de forma independiente y aportar valor por sí mismo.

### Historia de usuario 1 — Crear una propiedad sin imagen (Prioridad: P1)

Como persona que gestiona el inventario inmobiliario, quiero registrar una propiedad proporcionando sus datos comerciales sin tener que adjuntar una imagen para que el registro quede disponible inmediatamente.

**Prioridad**: Es el flujo principal de alta y demuestra que una propiedad puede persistirse aunque no tenga recurso gráfico.

**Prueba independiente**: Enviar una solicitud válida sin archivo adjunto y comprobar que se crea una propiedad, se devuelve su identificador y `imageUrl` conserva el valor nulo.

**Criterios de aceptación**:

1. **Dado** que se proporcionan todos los datos obligatorios válidos y no se adjunta una imagen, **cuando** se procesa el alta, **entonces** se persiste una propiedad nueva y se devuelve una respuesta 201.
2. **Dado** que se creó una propiedad sin imagen, **cuando** se inspecciona su información persistida, **entonces** `imageUrl` tiene el valor nulo.
3. **Dado** que la creación fue exitosa, **cuando** se devuelve la respuesta, **entonces** se incluye el cuerpo creado, el estado 201 y una cabecera `Location` con `/api/properties/{id}` sin exponer rutas físicas del servidor.

### Historia de usuario 2 — Crear una propiedad con imagen válida (Prioridad: P2)

Como persona que gestiona propiedades, quiero adjuntar una imagen PNG o JPG al crear una propiedad para publicar información visual completa desde el primer momento.

**Prioridad**: Añade el contenido visual requerido por el catálogo sin impedir el funcionamiento del flujo sin imagen.

**Prueba independiente**: Enviar una solicitud válida con una imagen PNG o JPG de hasta 5 MB y comprobar el archivo almacenado, la URL persistida y la respuesta creada.

**Criterios de aceptación**:

1. **Dado** que se proporcionan datos válidos y una imagen PNG o JPG de 5 MB como máximo, **cuando** se procesa el alta, **entonces** el archivo queda almacenado en el directorio público de imágenes de propiedades y se devuelve una respuesta 201.
2. **Dado** que el archivo fue almacenado, **cuando** se persiste la propiedad, **entonces** `imageUrl` contiene una URL pública relativa con el formato `/assets/properties/{fileName}`.
3. **Dado** que se creó una propiedad con imagen, **cuando** un cliente consulta el listado posterior, **entonces** puede resolver y consumir la imagen mediante la URL guardada.

### Historia de usuario 3 — Recibir errores claros ante datos o imágenes inválidos (Prioridad: P3)

Como persona que integra o usa el servicio de altas, quiero identificar qué dato o archivo impidió la creación para corregir la solicitud sin ambigüedades.

**Prioridad**: Facilita el uso correcto del alta y evita persistir registros incompletos o recursos no admitidos.

**Prueba independiente**: Enviar solicitudes con campos inválidos, formatos no admitidos o archivos que excedan el límite y comprobar el estado y el detalle del error.

**Criterios de aceptación**:

1. **Dado** que falta un campo obligatorio o contiene un valor inválido, **cuando** se solicita la creación, **entonces** se devuelve 400 con un detalle de validación identificable por campo.
2. **Dado** que se adjunta una imagen que no usa formato PNG o JPG, **cuando** se solicita la creación, **entonces** se devuelve 400 y no se persiste la propiedad ni el archivo.
3. **Dado** que se adjunta una imagen superior a 5 MB, **cuando** se solicita la creación, **entonces** se devuelve 400 y no se persiste la propiedad ni el archivo.

### Casos límite

- Si no se adjunta ningún archivo, `imageUrl` debe persistirse como nulo.
- Se aceptan únicamente archivos con formato PNG o JPG y un tamaño máximo de 5 MB.
- La validación del archivo debe comprobar la firma binaria del contenido, la extensión admitida
  y que el `Content-Type` declarado sea compatible con PNG/JPG.
- Si ocurre un error al almacenar la imagen o persistir la propiedad, el sistema debe responder 500,
  deshacer la creación y eliminar cualquier archivo recién escrito para evitar propiedades o archivos huérfanos.
- El nombre almacenado debe ser generado por el sistema, único y seguro; no debe reutilizarse el nombre original ni exponer rutas físicas.
- Debe existir una extensión admitida correspondiente para JPG: `.jpg` o `.jpeg`.
- Los estados válidos para una propiedad son `Available`, `Rented` y `Maintenance`.
- Las operaciones deben propagar la cancelación solicitada por el cliente.
- La ruta de creación debe estar disponible sin autenticación ni autorización específica.

## Requisitos

### Requisitos funcionales

- **RF-001**: El sistema DEBE ofrecer una operación pública de creación de propiedades en la ruta HTTP `POST /api/properties`.
- **RF-002**: La solicitud DEBE permitir adjuntar opcionalmente una imagen mediante una petición de formulario con datos multipart.
- **RF-003**: La creación DEBE recibir `title`, `description`, `address`, `price`, `status`, `bedroomCount`, `bathroomCount` y `areaSquareMeters`.
- **RF-004**: `title` DEBE ser obligatorio y tener como máximo 160 caracteres.
- **RF-005**: `description` DEBE ser obligatoria y tener como máximo 1.200 caracteres.
- **RF-006**: `address` DEBE ser obligatoria y tener como máximo 240 caracteres.
- **RF-007**: `price` DEBE ser un valor decimal válido y mayor o igual que cero.
- **RF-008**: `status` DEBE ser obligatorio y pertenecer a `Available`, `Rented` o `Maintenance`.
- **RF-009**: `bedroomCount` y `bathroomCount` DEBEN ser enteros mayores o iguales que cero.
- **RF-010**: `areaSquareMeters` DEBE ser un valor decimal mayor que cero.
- **RF-011**: Si no se incluye imagen, el sistema DEBE persistir `imageUrl` como nulo.
- **RF-012**: Si se incluye una imagen, esta DEBE aceptar exclusivamente formatos PNG o JPG verificando la firma binaria del contenido, la extensión correspondiente y un `Content-Type` compatible.
- **RF-013**: Las imágenes aceptadas DEBEN tener una extensión admitida `.png`, `.jpg` o `.jpeg`.
- **RF-014**: El tamaño máximo admitido para una imagen DEBE ser 5 MB, equivalentes a 5.242.880 bytes.
- **RF-015**: Las imágenes válidas DEBEN almacenarse bajo `app/backend/src/RealtorApi/wwwroot/assets/properties`.
- **RF-016**: Para una imagen almacenada, la propiedad DEBE persistir una URL relativa pública con el formato `/assets/properties/{fileName}`.
- **RF-017**: El nombre persistido del archivo DEBE ser seguro y único para evitar colisiones y uso de rutas no controladas.
- **RF-018**: Una solicitud con datos obligatorios inválidos DEBE producir una respuesta 400 con detalle de validación por campo.
- **RF-019**: Una solicitud con formato de imagen no admitido DEBE producir una respuesta 400 sin crear el registro ni almacenar el archivo.
- **RF-020**: Una solicitud con una imagen superior a 5 MB DEBE producir una respuesta 400 sin crear el registro ni almacenar el archivo.
- **RF-021**: Una solicitud válida sin imagen DEBE producir una respuesta 201 con el cuerpo creado y sin persistir una ruta de archivo ficticia.
- **RF-022**: Una solicitud válida con imagen DEBE producir una respuesta 201 con el cuerpo creado y una cabecera `Location` que apunte a `/api/properties/{id}`.
- **RF-022.1**: `Location: /api/properties/{id}` DEBE anunciarse en toda creación exitosa, aunque el GET individual no forme parte de esta iniciativa.
- **RF-023**: Si falla el almacenamiento de la imagen o la persistencia de la propiedad, el sistema DEBE devolver 500, deshacer la creación de la propiedad y eliminar cualquier archivo escrito durante esa operación.
- **RF-024**: Las operaciones de creación DEBEN propagar el token de cancelación durante validación, persistencia y almacenamiento.
- **RF-025**: La respuesta DEBE incluir `id`, `title`, `description`, `address`, `price`, `status`, `bedroomCount`, `bathroomCount`, `areaSquareMeters` e `imageUrl`.
- **RF-026**: La creación DEBE mantenerse alineada con la arquitectura de Vertical Slice: slice, handler, mapping y validator asociados al caso de uso.
- **RF-027**: El slice DEBE utilizar el auto-registro existente mediante `IHandler` e `ISlice`.
- **RF-028**: Los mapeos de solicitud y respuesta DEBEN permanecer explícitos dentro del slice y no deben contener reglas de negocio ni acceder a persistencia.
- **RF-029**: La persistencia DEBE admitir `imageUrl` nulo para las propiedades creadas sin imagen.
- **RF-030**: La creación DEBE reutilizar el modelo de propiedad y el catálogo de estados aprobados por la iniciativa 003.
- **RF-031**: La respuesta de creación y el listado existente DEBEN resolver las imágenes mediante URLs públicas compatibles.

### Entidades principales

- **Propiedad**: Recurso inmobiliario persistido con identificador, título, descripción, dirección, precio, estado, recámaras, baños, área, URL de imagen opcional, fecha de creación y fecha de actualización opcional.
- **Archivo de imagen**: Recurso gráfico de extensión PNG/JPG que se publica bajo el directorio público de propiedades y se asocia opcionalmente a una propiedad.
- **Estado de propiedad**: Catálogo permitido con los valores `Available`, `Rented` y `Maintenance`.

## Criterios de éxito

- **CE-001**: El 100 % de las solicitudes válidas sin imagen crean una propiedad y persisten `imageUrl` como nulo.
- **CE-002**: El 100 % de las solicitudes válidas con una imagen PNG/JPG de hasta 5 MB crean una propiedad y almacenan el archivo en el directorio público esperado.
- **CE-003**: Las imágenes almacenadas producen URLs relativas del patrón `/assets/properties/{fileName}` en al menos el 100 % de los casos exitosos.
- **CE-004**: Las solicitudes con formato no admitido o tamaño superior a 5 MB reciben 400 y no producen ni propiedades ni archivos persistidos.
- **CE-005**: Las solicitudes con campos obligatorios faltantes o valores inválidos reciben 400 con al menos un detalle identificable por campo.
- **CE-006**: Las respuestas 201 incluyen el identificador creado y todos los datos comerciales establecidos por la solicitud.
- **CE-007**: Una propiedad creada sin imagen puede consultarse posteriormente en el listado sin exponer una ruta física ni una URL ficticia.
- **CE-008**: Las pruebas unitarias previstas cubren los tres escenarios principales y sus casos límite antes de considerar la iniciativa completada.
- **CE-009**: Ante fallos de escritura o persistencia, el 100 % de las operaciones probadas terminan sin propiedad creada ni archivo huérfano y responden 500.

## Supuestos y dependencias

- Se supone que la iniciativa 003 proporciona la entidad `Property`, el catálogo `PropertyStatus` y la infraestructura de persistencia.
- Se supone que la iniciativa 004 ya estableció el modelo de listado y la resolución pública de imágenes.
- Se supone que el servidor conserva habilitada la publicación de archivos estáticos desde `wwwroot`.
- Se supone que una solicitud de creación puede contener datos comerciales y un único archivo de imagen opcional.
- Se supone que el límite de 5 MB se mide sobre el tamaño real del archivo recibido.
- Depende de que el modelo persistente permita representar `ImageUrl` como opcional para propiedades sin imagen.
- Depende de que la infraestructura existente registre validadores, slices y handlers por descubrimiento automático.

## Fuera de alcance

- Crear interfaces, formularios o pantallas frontend para el alta.
- Editar o eliminar propiedades existentes.
- Adjuntar varias imágenes a una propiedad.
- Cambiar el modelo persistente de propiedades más allá de hacer opcional `imageUrl`.
- Procesar formatos de imagen distintos de PNG y JPG.
- Modificar el catálogo de estados aprobado por la iniciativa 003.
- Añadir autenticación o autorización específica para el endpoint.
- Proporcionar reintentos, cola o almacenamiento distribuido externo de imágenes.
