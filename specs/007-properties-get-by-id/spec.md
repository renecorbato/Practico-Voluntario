# Especificación: Consulta de propiedad por identificador

**Rama**: `feat/007-properties-get-by-id`

**Creada**: 2026-11-22

**Estado**: Implementada
**Transición del flujo**: Borrador → Aprobada → En implementación → Implementada

**Entrada**: Descripción de la persona solicitante: «Crear la especificación 007-properties-get-by-id para definir e implementar un endpoint público de consulta por id que devuelva una única propiedad mediante GET /api/properties/{id}.»

## Escenarios de usuario y pruebas

### Historia de usuario 1 — Consultar una propiedad existente (Prioridad: P1)

Como persona que gestiona o visita el catálogo, quiero consultar una propiedad por su
identificador para obtener todos sus datos públicos y la imagen disponible sin utilizar
el listado completo.

**Prioridad**: Es el recorrido principal de detalle y permite integrar catálogos, páginas
individuales y enlaces desde el listado.

**Prueba independiente**: Consultar un identificador persistido y verificar el estado
200, los campos públicos y la URL absoluta de la imagen.

**Criterios de aceptación**:

1. **Dado** que existe una propiedad con un identificador válido, **cuando** se consulta
   `GET /api/properties/{id}`, **entonces** se devuelve 200 con `id`, `title`,
   `description`, `address`, `price`, `status`, `bedroomCount`, `bathroomCount`,
   `areaSquareMeters` e `imageUrl`.
2. **Dado** que la propiedad tiene una imagen persistida, **cuando** se consulta,
   **entonces** `imageUrl` es una URL absoluta pública construida con el esquema y el host
   efectivos de la solicitud y sigue el patrón
   `http(s)://{host}/assets/properties/{fileName}`.
3. **Dado** que la solicitud usa esquemas o hosts distintos entre entornos, **cuando** se
   consulta la propiedad, **entonces** el origen de `imageUrl` coincide con el origen
   efectivo de la solicitud y no contiene rutas físicas ni rutas relativas internas.

### Historia de usuario 2 — Informar que una propiedad no existe (Prioridad: P1)

Como persona que sigue enlaces de propiedad o integra la API, quiero recibir una respuesta
clara cuando el identificador corresponde a un recurso inexistente.

**Prioridad**: Distingue un recurso ausente de un fallo interno y permite mostrar un estado
adecuado al usuario.

**Prueba independiente**: Consultar un identificador válido que no exista y comprobar el
estado 404 y el formato ProblemDetails.

**Criterios de aceptación**:

1. **Dado** que el identificador tiene un formato válido pero no existe una propiedad,
   **cuando** se consulta el recurso, **entonces** se devuelve 404 con un ProblemDetails
   que identifica el recurso y no expone datos internos.
2. **Dado** que el identificador no existe, **cuando** se procesa la respuesta,
   **entonces** no se devuelven metadatos de paginación ni datos parciales de otras propiedades.

### Historia de usuario 3 — Rechazar identificadores inválidos (Prioridad: P2)

Como persona que usa o integra la API, quiero recibir una respuesta consistente cuando el
identificador no cumple el formato público aceptado.

**Prioridad**: Evita ambiguidades entre datos faltantes y errores de formato y facilita
la corrección de consultas.

**Prueba independiente**: Enviar identificadores con formato inválido y comprobar que
reciben un 400 con detalle identificable.

**Criterios de aceptación**:

1. **Dado** que el valor de `id` no tiene el formato Guid aceptado, **cuando** se consulta
   el recurso, **entonces** se devuelve 400 con ProblemDetails.
2. **Dado** que el identificador inválido llega como parte de la ruta, **cuando** se genera
   el error, **entonces** el detalle identifica el parámetro `id` y no expone excepciones
   internas ni rutas físicas.

### Casos límite

- Un identificador Guid válido que no existe devuelve 404.
- Un identificador con formato inválido devuelve 400, no 404.
- Una propiedad sin imagen persistida conserva el campo `imageUrl` con valor nulo.
- Una propiedad con una imagen persistida pública devuelve únicamente el nombre de archivo
  dentro de una URL absoluta; no devuelve el directorio físico ni una ruta relativa.
- El esquema y el host usados para construir `imageUrl` pueden variar según la solicitud
  efectiva y no deben quedar fijados a `localhost` o a una configuración de entorno concreta.
- Los errores de lectura o persistencia deben traducirse a una respuesta 500 con
  ProblemDetails y logging estructurado.
- Las operaciones de lectura deben respetar la cancelación solicitada por el cliente.

## Requisitos

### Requisitos funcionales

- **RF-001**: El sistema DEBE ofrecer `GET /api/properties/{id}` para consultar una propiedad.
- **RF-002**: El parámetro de ruta `id` DEBE representar un identificador Guid válido.
- **RF-003**: Cuando existe la propiedad, el sistema DEBE devolver 200 con el recurso completo.
- **RF-004**: La respuesta DEBE incluir `id`, `title`, `description`, `address`, `price`,
  `status`, `bedroomCount`, `bathroomCount`, `areaSquareMeters` e `imageUrl`.
- **RF-005**: La respuesta DEBE usar un contrato público explícito y no exponer entidades EF Core.
- **RF-006**: Cuando el identificador válido no tiene una propiedad asociada, el sistema
  DEBE devolver 404 con ProblemDetails.
- **RF-007**: Cuando `id` tiene un formato inválido, el sistema DEBE devolver 400 con
  ProblemDetails e identificar el parámetro `id`.
- **RF-008**: Cuando existe una imagen persistida, `imageUrl` DEBE ser una URL absoluta,
  pública y servible por la API.
- **RF-009**: `imageUrl` DEBE construirse con el esquema y el host de la solicitud actual
  siguiendo `http(s)://{host}/assets/properties/{fileName}`.
- **RF-010**: La respuesta no DEBE contener rutas físicas internas ni URLs relativas persistidas.
- **RF-011**: Cuando una propiedad no tiene imagen persistida, `imageUrl` DEBE devolver `null`.
- **RF-012**: El flujo de consulta DEBE aceptar y propagar `CancellationToken` a las operaciones de lectura.
- **RF-013**: Los fallos internos durante la consulta DEBEN devolver 500 con ProblemDetails
  sin exponer detalles internos.
- **RF-014**: Esta operación DEBE devolver un único recurso y no DEBE incluir metadatos de paginación.
- **RF-015**: El comportamiento DEBE mantener compatibilidad con las propiedades, estados e
  imágenes creados por las iniciativas 003, 004, 005 y 006.
- **RF-016**: El contrato HTTP de esta operación DEBE quedar documentado en
  `contracts/backend-properties-get-by-id.openapi.yaml`.

### Entidades principales

- **Propiedad**: Recurso inmobiliario persistido con identificador Guid, datos comerciales,
  estado, dimensiones, conteos y referencia pública opcional a una imagen.
- **Respuesta de propiedad**: Contrato público unitario con los campos funcionales definidos
  en el requisito RF-004.
- **Problema HTTP**: Estructura ProblemDetails utilizada para respuestas 400, 404 y 500.

## Criterios de éxito

- **CE-001**: El 100 % de las consultas realizadas con identificadores existentes producen
  200 y contienen los diez campos públicos definidos por la respuesta.
- **CE-002**: El 100 % de las propiedades con imagen persistida devuelven una URL absoluta
  cuyo origen coincide con la solicitud y contiene `/assets/properties/{fileName}`.
- **CE-003**: El 100 % de los identificadores válidos inexistentes producen 404 con
  ProblemDetails.
- **CE-004**: El 100 % de los identificadores con formato inválido producen 400 con un
  detalle asociado a `id`.
- **CE-005**: Las consultas manuales documentadas permiten validar una propiedad existente,
  un identificador inexistente y un identificador inválido sin pasos adicionales.
- **CE-006**: Ninguna respuesta de éxito contiene rutas físicas internas, rutas relativas
  persistidas o metadatos de paginación.
- **CE-007**: Una consulta cancelada por el cliente finaliza sin respuestas parciales ni
  mutaciones del recurso.

## Supuestos y dependencias

- Se supone que los identificadores persistidos son Guid y que el identificador público
  también se representa como Guid.
- Se supone que una respuesta sin imagen debe representar el campo `imageUrl` como `null`,
  sin generar una URL de reemplazo.
- Se supone que el esquema y el host públicos se pueden derivar de la solicitud actual,
  como ocurre con el listado aprobado en la especificación 004.
- Se supone que las propiedades persistidas contienen `ImageUrl` relativo
  `/assets/properties/{fileName}` cuando existe una imagen válida.
- Depende del modelo persistente y del servidor de imágenes de las iniciativas 003 y 005.
- Depende del contrato de campos públicos establecido por la iniciativa 004.
- Depende de la arquitectura vertical y del patrón ISlice/IHandler aprobados en el proyecto.

## Fuera de alcance

- Crear, actualizar o eliminar propiedades.
- Añadir filtros, paginación o ordenamiento en la consulta unitaria.
- Añadir autenticación o autorización específica.
- Cambiar el modelo persistente o ejecutar migraciones.
- Generar, reemplazar o eliminar archivos de imagen.
- Crear variantes de respuesta para roles o tipos de usuario.
- Exponer entidades EF Core, rutas físicas o propiedades de navegación.
