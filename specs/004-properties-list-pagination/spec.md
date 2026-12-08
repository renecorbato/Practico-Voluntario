# Especificación: Paginación del listado de propiedades

**Rama**: `feat/004-properties-list-pagination`

**Creada**: 2026-11-17

**Estado**: Implementada
**Transición del flujo**: Borrador → Aprobada → En implementación → Implementada

**Entrada**: Descripción de la persona solicitante: «Crear la especificación 004-properties-list-pagination para definir y implementar un endpoint Minimal API basado en ISlice que devuelva la lista paginada de propiedades, incluyendo la imagen correspondiente de cada propiedad mediante URL absoluta pública.»

## Clarificaciones

### Sesión 2026-11-17

- Q: ¿Cómo debe comportarse la API cuando se solicita una página que no tiene propiedades? → A: Devolver 200 con una colección vacía y metadatos consistentes.
- Q: ¿Cuál debe ser el límite máximo permitido para `pageSize`? → A: 100 elementos por página.
- Q: ¿Qué criterio secundario debe usarse para ordenar propiedades con el mismo título? → A: Ordenar empates por `id` ascendente.

## Escenarios de usuario y pruebas

Ordenar los escenarios por prioridad. Cada escenario debe poder probarse de forma
independiente y aportar valor por sí mismo.

### Historia de usuario 1 — Consultar el primer listado de propiedades (Prioridad: P1)

Como persona que gestiona propiedades, quiero consultar el catálogo sin especificar
paginación para recibir una primera página útil, ordenada y completa.

**Prioridad**: La consulta inicial es el recorrido principal de navegación por el catálogo.

**Prueba independiente**: Consultar el listado sin parámetros y comprobar la primera
página, el orden, el tamaño, los metadatos y las imágenes.

**Criterios de aceptación**:

1. **Dado** que existen propiedades disponibles, **cuando** se consulta el listado sin parámetros,
   **entonces** se devuelve la página 1 con hasta 6 propiedades ordenadas por título ascendente.
2. **Dado** que se consultan propiedades con imágenes persistidas, **cuando** se obtiene el listado,
   **entonces** cada elemento incluye la información comercial y la URL pública absoluta de su imagen.
3. **Dado** que se usa el host local `http://localhost:5023`, **cuando** se obtiene el listado,
   **entonces** cada URL de imagen comienza por `http://localhost:5023/assets/properties/` y termina
   con el nombre del archivo correspondiente.

### Historia de usuario 2 — Navegar a una página posterior (Prioridad: P1)

Como persona que revisa el catálogo, quiero solicitar una página y un tamaño específicos
para navegar por grandes volúmenes de propiedades sin recibir elementos duplicados ni omitir registros.

**Prioridad**: Permite recorrer el catálogo completo y controlar la cantidad mostrada por página.

**Prueba independiente**: Consultar una página posterior con un tamaño conocido y comparar
los elementos y metadatos con el conjunto total.

**Criterios de aceptación**:

1. **Dado** que existen suficientes propiedades, **cuando** se solicita la página 2 con 6 elementos,
   **entonces** se devuelven los elementos correspondientes a esa página y solo esos elementos.
2. **Dado** el resultado de una consulta paginada, **cuando** se revisan sus metadatos,
   **entonces** se incluyen la página solicitada, el tamaño de página, el total de elementos,
   el total de páginas, si existe una página siguiente y si existe una página anterior.
3. **Dado** que la última página no está completa, **cuando** se consulta,
   **entonces** se devuelven únicamente los elementos restantes y los metadatos reflejan ese estado.

### Historia de usuario 3 — Recibir errores claros ante parámetros inválidos (Prioridad: P2)

Como persona que integra o usa el catálogo, quiero saber de forma clara cuándo los parámetros
de paginación son inválidos para corregir la consulta.

**Prioridad**: Evita respuestas ambiguas y facilita el uso correcto del listado.

**Prueba independiente**: Enviar valores negativos o cero en los parámetros de paginación y
comprobar el detalle de error.

**Criterios de aceptación**:

1. **Dado** que se solicita una página menor o igual a cero, **cuando** se consulta el listado,
   **entonces** se devuelve una respuesta de error de validación con estado 400.
2. **Dado** que se solicita un tamaño de página menor o igual a cero, **cuando** se consulta el listado,
   **entonces** se devuelve una respuesta de error de validación con estado 400.
3. **Dado** que los parámetros son inválidos, **cuando** se devuelve el error,
   **entonces** el detalle identifica qué campo de paginación falló y la razón.

### Casos límite

- Cuando no se proporcionan `page` ni `pageSize`, se usan respectivamente los valores 1 y 6.
- El título se usa como criterio principal de orden ascendente y el identificador como
  criterio secundario ascendente para títulos iguales.
- Cuando no existen propiedades, se devuelve una página vacía con metadatos consistentes.
- Cuando se solicita una página posterior al total de páginas, se devuelve una respuesta 200
  con una colección vacía y metadatos consistentes con el total existente.
- Las rutas físicas internas de almacenamiento no deben aparecer en la respuesta.
- Si no existe una imagen persistida para una propiedad, la respuesta debe mantener la estructura
  de datos y utilizar el valor correspondiente definido por la consulta, sin exponer rutas internas.
  En el modelo aprobado por la iniciativa 003, las propiedades sin una imagen válida no son cargadas
  por el seeder y, por tanto, no aparecen en el listado.
- Las operaciones de lectura deben respetar la cancelación solicitada por el cliente.

## Requisitos

### Requisitos funcionales

- **RF-001**: El sistema DEBE ofrecer una consulta HTTP de listado de propiedades en la ruta `/api/properties`.
- **RF-002**: La consulta DEBE aceptar los parámetros opcionales `page` y `pageSize`.
- **RF-003**: Cuando `page` no se proporciona, el sistema DEBE utilizar 1.
- **RF-004**: Cuando `pageSize` no se proporciona, el sistema DEBE utilizar 6.
- **RF-005**: El listado DEBE ordenar las propiedades por `title` en orden ascendente y, para
  títulos iguales, por `id` ascendente.
- **RF-006**: Cada elemento de la respuesta DEBE incluir `id`, `title`, `description`, `address`,
  `price`, `status`, `bedroomCount`, `bathroomCount`, `areaSquareMeters` e `imageUrl`.
- **RF-007**: `imageUrl` DEBE ser una URL absoluta pública servible por la API y DEBE seguir el patrón
  `http(s)://{host}/assets/properties/{fileName}`.
- **RF-008**: La respuesta DEBE incluir `page`, `pageSize`, `totalItems`, `totalPages`, `hasNext`
  y `hasPrevious`.
- **RF-009**: Los parámetros `page` y `pageSize` DEBEN ser enteros mayores que cero.
- **RF-009.1**: `pageSize` DEBE tener un máximo de 100 elementos por página.
- **RF-009.2**: Cuando una página solicitada no contiene elementos, el sistema DEBE devolver
  una respuesta 200 con una colección vacía y metadatos consistentes.
- **RF-010**: Los parámetros inválidos DEBEN producir una respuesta 400 con detalle de validación
  identificable por campo.
- **RF-011**: Las operaciones de lectura DEBEN propagar el token de cancelación durante todo el flujo.
- **RF-012**: El listado DEBE mantener compatibilidad con las propiedades persistidas por la iniciativa
  003 y no DEBE modificar su modelo ni sus datos.
- **RF-013**: La respuesta DEBE usar contratos explícitos de salida y no debe exponer entidades
  persistentes directamente.
- **RF-014**: La prueba manual de `/api/properties` y `/api/properties?page=1&pageSize=6`
  DEBE quedar disponible en la colección HTTP del backend.

### Entidades principales

- **Propiedad**: Recurso inmobiliario persistido que contiene identificador, título, descripción,
  dirección, precio, estado, recámaras, baños, área e imagen asociada.
- **Resultado paginado**: Conjunto de propiedades de una página, junto con el número de página,
  tamaño de página, totales y indicadores de navegación.

## Criterios de éxito

- **CE-001**: Una consulta sin parámetros devuelve como máximo 6 propiedades de la página 1,
  todas ordenadas por título ascendente y, para títulos iguales, por identificador ascendente.
- **CE-002**: Una consulta de página 2 con tamaño 6 devuelve el subconjunto correcto y metadatos
  consistentes con el total de propiedades existentes.
- **CE-003**: Las consultas con `page` o `pageSize` menores o iguales a cero producen una respuesta
  400 y identifican el campo inválido en al menos el 100 % de los casos probados.
- **CE-004**: El 100 % de las propiedades devueltas con imagen persistida incluyen una URL absoluta
  que comienza por el esquema y host efectivos y contiene `/assets/properties/`.
- **CE-005**: Las consultas manuales documentadas permiten validar ambos ejemplos de URL solicitados
  sin requerir configuración adicional cuando se ejecutan en el entorno local.
- **CE-006**: Los valores de `pageSize` mayores que 100 producen una respuesta 400,
  mientras que una página posterior al total produce 200 con una colección vacía.

## Supuestos y dependencias

- Se supone que la iniciativa 003 ya proporciona propiedades persistidas, estados e imágenes públicas
  bajo `/assets/properties/{fileName}`.
- Se supone que el sistema puede derivar el esquema y el host públicos de la solicitud actual.
- Se supone que `pageSize` acepta como máximo 100 elementos por consulta.
- Depende del modelo persistente existente de propiedades y del servidor que publica las imágenes.
- Depende de que la API disponga de una forma centralizada de registrar consultas Minimal API
  mediante el patrón ISlice.

## Fuera de alcance

- Crear, editar o eliminar propiedades.
- Filtrar propiedades por estado, precio, ubicación u otros criterios.
- Cambiar el modelo persistente existente.
- Crear o reemplazar imágenes.
- Añadir lógica de autenticación o autorización específica para el listado.
- Sustituir el patrón ISlice existente o introducir controllers.
