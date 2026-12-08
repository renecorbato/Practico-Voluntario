# Especificación: Detalle de propiedad en Blazor

**Rama**: `012-blazor-property-detail`

**Creada**: 2026-12-01

**Estado**: Implementada
**Transición del flujo**: Borrador → Aprobada → En implementación → Implementada

**Entrada**: Descripción de la persona solicitante: «Crear una nueva spec llamada
012-blazor-property-detail para agregar una página de detalle de una propiedad en el
frontend Blazor del proyecto RealtorWeb (app/frontend/src/RealtorWeb).»

## Escenarios de usuario y pruebas

### Historia de usuario 1 — Consultar el detalle completo de una propiedad (Prioridad: P1)

Como persona que explora el catálogo inmobiliario, quiero abrir una propiedad desde el
listado y ver toda su información pública para decidir si me interesa sin perder el contexto
de navegación.

**Prioridad**: Es el flujo principal de lectura y requiere mostrar la información completa
que ya publica el backend sin crear ni modificar datos.

**Prueba independiente**: Abrir una tarjeta del listado, pulsar «Ver», comprobar que se navega
a `/properties/{id}`, cargar el detalle y ver los datos completos de la propiedad.

**Criterios de aceptación**:

1. **Dado** que una tarjeta del listado contiene una propiedad con id válido, **cuando** la
   persona pulsa «Ver», **entonces** se navega a la ruta de detalle correspondiente usando
   ese id.
2. **Dado** que se abre `/properties/{id}` con un id existente, **cuando** finaliza la carga,
   **entonces** se muestra el contrato público completo: título, imagen, descripción,
   dirección, precio, estado, dormitorios, baños y metros cuadrados.
3. **Dado** que la página de detalle muestra datos cargados, **cuando** la persona selecciona
   volver al listado, **entonces** regresa a la ruta principal `/`.

### Historia de usuario 2 — Entender los estados de carga y error (Prioridad: P1)

Como persona usuaria, quiero saber si el detalle está cargando o no está disponible para
distinguir una propiedad inexistente de un fallo temporal del servicio.

**Prioridad**: Evita presentar datos obsoletos y permite reaccionar correctamente ante
errores 404, errores de backend, respuestas inválidas y fallos de red.

**Prueba independiente**: Simular carga en curso, id inexistente, id inválido y error de
red; comprobar que cada caso muestra una presentación distinta y comprensible.

**Criterios de aceptación**:

1. **Dado** que se inició la consulta, **cuando** todavía no existe respuesta, **entonces**
   se muestra explícitamente un estado de carga.
2. **Dado** que el backend responde 404, **cuando** finaliza la consulta, **entonces** se
   muestra un estado específico de propiedad no encontrada y no un error genérico.
3. **Dado** que el backend responde 400, 500 o falla la comunicación de red, **cuando**
   finaliza la consulta, **entonces** se muestra un estado de error general claro.
4. **Dado** que el backend responde con datos válidos, **cuando** la carga termina,
   **entonces** se deja de mostrar la carga y se presenta el contenido.

### Historia de usuario 3 — Mostrar propiedades con y sin imagen (Prioridad: P2)

Como persona usuaria, quiero recibir una presentación consistente aunque una propiedad no
tenga imagen para que la interfaz no quede incompleta o rota.

**Prioridad**: El contrato permite `imageUrl` nulo y la experiencia visual debe conservar
una composición estable.

**Prueba independiente**: Abrir propiedades con URL de imagen y con `imageUrl` nulo,
comprobando que ambas muestran una imagen válida o un marcador consistente.

**Criterios de aceptación**:

1. **Dado** que `imageUrl` contiene una URL, **cuando** se renderiza el detalle, **entonces**
   se muestra esa imagen con texto alternativo basado en el título.
2. **Dado** que `imageUrl` es nulo, **cuando** se renderiza el detalle, **entonces** se
   muestra un marcador o imagen por defecto consistente con el diseño existente.
3. **Dado** que la imagen no puede cargarse, **cuando** el navegador lo detecta, **entonces**
   la página mantiene una presentación estable y no altera el resto del detalle.
   El fallback reemplazará la imagen por un marcador visual con el texto accesible
   «Imagen no disponible».

### Casos límite

- Un id con formato inválido debe tratarse como un error de solicitud y no como propiedad
  existente ni como estado vacío.
- Un id válido que no identifica una propiedad debe mostrar el estado específico de
  no encontrada.
- Un fallo de red, una respuesta 400 y una respuesta 500 deben mostrar el estado de error
  general.
- Un cambio rápido de parámetros o navegación durante una carga no debe permitir que una
  respuesta anterior reemplace el detalle activo.
- Una respuesta inesperada o incompleta no debe presentarse como detalle válido.
- Cada tarjeta del listado debe ofrecer el botón «Ver», independientemente del estado o
  la URL de imagen de la propiedad.
- En móvil, tableta y escritorio, la página debe conservar legibilidad y controles de
  navegación accesibles.
- La página no debe mostrar botones ni acciones de edición, eliminación o cambio de estado.

## Requisitos

### Requisitos funcionales

- **RF-001**: RealtorWeb DEBE ofrecer una página enrutable mediante una ruta con id de
  propiedad, como `/properties/{id}`.
- **RF-002**: La página DEBE obtener el detalle mediante el endpoint
  `GET /api/properties/{id}` y el cliente Refit existente.
- **RF-003**: La página DEBE mostrar `title`, `description`, `address`, `price`, `status`,
  `bedroomCount`, `bathroomCount`, `areaSquareMeters` e `imageUrl`.
- **RF-004**: La carga inicial DEBE presentar explícitamente un estado de carga.
- **RF-005**: La respuesta 404 DEBE presentar un estado específico de propiedad no encontrada.
- **RF-006**: Los errores 400, 500 y los fallos de red DEBEN presentar un estado de error
  general distinto del estado de no encontrada.
- **RF-007**: Cuando `imageUrl` sea nulo, la página DEBE mostrar un marcador o imagen
  por defecto consistente con el sistema visual.
- **RF-008**: Cada tarjeta del listado existente DEBE incluir un botón con el texto «Ver».
- **RF-009**: El botón «Ver» DEBE navegar a la ruta de detalle usando el id de la tarjeta.
- **RF-010**: La página de detalle DEBE proporcionar una forma accesible de volver al listado.
- **RF-011**: La comunicación frontend-backend DEBE usar la interfaz tipada `IPropertiesApi`
  registrada con IHttpClientFactory y Refit.
- **RF-012**: El frontend DEBE reutilizar el contrato `PropertyDetailResponse` disponible
  en el contrato de la API, sin duplicar manualmente ese modelo fuera de la organización
  aprobada por el plan.
- **RF-013**: El código de detalle DEBE organizarse como vertical slice dentro de
  `Features/Properties/Detail`; la ruta puede vivir en `Components/Pages`.
- **RF-014**: Todo estilo nuevo DEBE utilizar `wwwroot/app.css`, clases reutilizables y
  tokens visuales existentes; no se permiten estilos inline, colores hardcodeados ni
  frameworks CSS.
- **RF-015**: Los controles y estados visuales DEBEN usar la composición responsive,
  accesible y desktop first definida por el sistema visual del proyecto.
- **RF-016**: Los íconos que se incorporen DEBEN usar Lucide Icons y clases CSS existentes.
- **RF-017**: La página DEBE evitar cualquier acción de creación, edición, eliminación o
  cambio de estado.
- **RF-018**: El único cambio permitido sobre el listado existente es agregar el botón
  «Ver» y su navegación; no se rediseñarán ni cambiarán sus datos existentes.

### Entidades principales

- **Detalle de propiedad**: Datos públicos de una propiedad recibidos desde el backend,
  incluida su imagen opcional.
- **Estado de detalle**: Representación visual de carga, contenido cargado, no encontrada
  y error general.
- **Navegación de detalle**: Relación entre el id de una tarjeta del listado y la ruta
  `/properties/{id}`, además del retorno al listado.

## Criterios de éxito

- **CE-001**: El 100 % de las propiedades existentes probadas desde el listado llegan a su
  página de detalle y muestran los datos completos del contrato.
- **CE-002**: En el 100 % de las pruebas de 404, la interfaz muestra el estado específico
  de propiedad no encontrada.
- **CE-003**: En el 100 % de las pruebas de id inválido, error de red y otros errores
  backend, la interfaz muestra un estado de error comprensible y distinto de no encontrada.
- **CE-004**: En el 100 % de las pruebas con `imageUrl` nulo, la interfaz muestra el marcador
  o imagen por defecto sin romper la composición.
- **CE-005**: En desktop, tableta y móvil, la página conserva navegación, legibilidad,
  contraste y controles accesibles.
- **CE-006**: El proyecto frontend compila y el recorrido completo listado → detalle →
  listado funciona sin errores visibles.

## Supuestos y dependencias

- El endpoint `GET /api/properties/{id}` y su contrato son los entregados por la
  especificación 007 y publicados actualmente en `v1.json`.
- El listado de propiedades de la especificación 011 sigue disponible en la ruta `/`.
- El cliente Refit, IHttpClientFactory y la configuración base ya están registrados en
  `RealtorWeb`.
- El contrato del frontend DEBE alinearse con `PropertyDetailResponse`; no se esperan
  campos adicionales ni cálculos de negocio en el componente.
- La interfaz se implementará como lectura solamente y no modificará el backend.

## Pruebas aprobadas

- Se permiten pruebas unitarias en `app/frontend/test/RealtorWeb/` para funciones puras
  de validación de estado, formato del id y comportamiento del fallback de imagen.
- No se requieren pruebas de integración ni infraestructura externa; las rutas HTTP y
  respuestas 404, 400 y 500 se verificarán mediante ejecución manual controlada.

## Fuera de alcance

- Crear, editar o eliminar propiedades.
- Cambiar el estado de una propiedad.
- Modificar el backend, `AppDbContext`, entidades, migraciones o el contrato OpenAPI.
- Rediseñar o reorganizar las tarjetas existentes más allá del botón «Ver».
- Agregar búsqueda, filtros, favoritos, comentarios o otras operaciones no descritas.
- Implementar imágenes locales cuando el contrato entregue una URL.
