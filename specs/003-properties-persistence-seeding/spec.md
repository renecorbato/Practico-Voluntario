# Especificación: Persistencia inicial de propiedades

**Rama**: `[003-properties-persistence-seeding]`

**Creada**: 2026-07-09

**Estado**: Implementada

**Entrada**: Solicitud para definir un modelo persistente inicial de propiedades y estados, con una migración, carga automática idempotente desde fuentes externas y rutas públicas de imágenes.

## Aclaraciones

### Sesión del 2026-07-09

- Pregunta: ¿Qué política se aplica si una propiedad inicial ya existe en la base? → Respuesta: actualizar o insertar (upsert) sus campos funcionales y conservar su identidad.
- Pregunta: ¿Cómo se comporta el arranque si faltan el manifiesto o los archivos JSON críticos? → Respuesta: abortar el arranque con un error explícito.
- Pregunta: ¿Qué ocurre si falta la imagen de una propiedad durante la carga inicial? → Respuesta: omitir solo esa propiedad, registrar un error estructurado y continuar.

## Ciclo de estado de la especificación

- Estados permitidos: **Borrador**, **Aprobada**, **En implementación** e **Implementada**, conforme a la constitución.
- En el flujo ordinario, el cierre requiere completar las tareas de `tasks.md` y contar con evidencia de validación definida por la iniciativa.
- Esta iniciativa se reabre de forma excepcional y controlada conforme a la constitución v1.4.0, con autorización humana explícita y evidencia verificable de cierre incorrecto. El flujo de implementación comprobará y validará los requisitos y tareas pendientes antes de intentar el cierre.

## Trazabilidad del estado

- [2026-07-09] Borrador: especificación creada mediante `/speckit.specify`.
- [2026-07-09] En implementación: estado registrado durante la ejecución de la iniciativa.
- [2026-07-09] Implementada: estado registrado al cerrar la iniciativa. La lista de tareas y las evidencias del cierre no se conservaron en los artefactos canónicos.
- [2026-11-16] Reapertura autorizada dentro de `/speckit.implement`: `Implementada -> En implementación`. Evidencia del cierre incorrecto: las 23 tareas de `tasks.md` carecen de verificación y permanecen pendientes; la inspección del backend no encontró entidades ni infraestructura de persistencia requeridas (incluido `AppDbContext`, configuraciones y migraciones). Autorización humana explícita recibida para esta ejecución.
- [2026-11-16] Implementada al completar y verificar T001–T023 en `/speckit.implement`: build del backend correcto (0 errores), 21/21 pruebas unitarias aprobadas, migración/snapshot sin cambios pendientes y publicación con manifiesto, JSON y 10 imágenes tanto en `seed-data/images/properties` como en `wwwroot/assets/properties`.

## Escenarios de usuario y pruebas

### Historia de usuario 1: carga inicial confiable (prioridad P1)

Como responsable de operaciones, quiero que el servicio inicie con los datos base de propiedades y estados cargados automáticamente para disponer del inventario inicial sin pasos manuales.

**Importancia**: Sin una carga inicial confiable no existe una base de datos utilizable para las consultas y procesos posteriores.

**Prueba independiente**: Iniciar el servicio sobre una base vacía y verificar que se creen los registros de estados y propiedades sin intervención manual.

**Criterios de aceptación**:

1. **Dada** una base vacía y fuentes válidas, **cuando** inicia el servicio, **entonces** se crea el esquema requerido y se insertan los estados y las propiedades iniciales.
2. **Dada** una base inicializada, **cuando** el servicio vuelve a iniciar, **entonces** no se duplican los registros existentes y las propiedades iniciales existentes se actualizan según la política de upsert.

---

### Historia de usuario 2: integridad de recursos externos (prioridad P2)

Como responsable de plataforma, quiero que los archivos de datos y recursos visuales estén disponibles en el entorno de ejecución para que la carga inicial y las consultas futuras puedan resolver información completa.

**Importancia**: La disponibilidad consistente de las fuentes externas evita fallos de arranque y datos incompletos para su consumo.

**Prueba independiente**: Verificar que, durante la ejecución y en la publicación, los archivos declarados estén presentes y sean legibles por el proceso de inicialización.

**Criterios de aceptación**:

1. **Dado** el artefacto de despliegue, **cuando** inicia el servicio, **entonces** puede leer el manifiesto y los archivos de datos declarados.
2. **Dados** los recursos de imagen incluidos, **cuando** termina la inicialización, **entonces** los recursos están disponibles en su ubicación pública servida por la API.

---

### Historia de usuario 3: referencias de imagen consistentes (prioridad P3)

Como consumidor de la API, quiero que cada propiedad devuelva una URL de imagen pública y estable para poder renderizar imágenes directamente sin conocer rutas internas del servidor.

**Importancia**: Una URL pública consistente permite integrar clientes y evita el acoplamiento a rutas físicas internas.

**Prueba independiente**: Consultar las propiedades inicializadas y comprobar que la URL almacenada puede servirse desde la API y no expone rutas físicas internas.

**Criterios de aceptación**:

1. **Dada** una propiedad inicializada con imagen, **cuando** se consulta su información, **entonces** la URL apunta a `/assets/properties/{fileName}`.
2. **Dada** una propiedad inicializada, **cuando** se inspecciona la URL guardada, **entonces** no contiene rutas locales ni rutas internas de soporte.

---

### Casos límite

- ¿Qué ocurre si el manifiesto referencia un archivo de datos inexistente o inaccesible durante la ejecución?
- ¿Cómo responde el sistema cuando una imagen declarada no está disponible durante la inicialización?
- ¿Cómo se comporta la carga automática si solo parte del conjunto de datos existe en la base?
- ¿Qué ocurre cuando el estado de una propiedad no pertenece al catálogo permitido?

## Requisitos

### Requisitos funcionales

- **FR-001**: El sistema DEBE mantener un catálogo de estados de propiedad con exactamente estos tres valores iniciales: `Available`, `Rented` y `Maintenance`.
- **FR-002**: El sistema DEBE persistir `Property` con `Id` (`Guid`), `Title`, `Description`, `Address`, `Price` (`decimal`), `Status`, `BedroomCount` y `BathroomCount` (`int`), `AreaSquareMeters` (`decimal`), `ImageUrl`, `CreatedAt` (`DateTimeOffset`) y `UpdatedAt` (`DateTimeOffset?`). `Status` DEBE referenciar el valor de un registro de `PropertyStatus`.
- **FR-003**: El sistema DEBE almacenar y recuperar el estado de una propiedad con una representación textual estable.
- **FR-004**: El sistema DEBE aplicar estas reglas de integridad: `PropertyStatus.Value` requerido y con un máximo de 32 caracteres; `PropertyStatus.Description` requerido y con un máximo de 200 caracteres; `Property.Title` requerido y con un máximo de 160 caracteres; `Property.Description` requerido y con un máximo de 1.200 caracteres; `Property.Address` requerido y con un máximo de 240 caracteres; `Property.ImageUrl` requerido y con un máximo de 260 caracteres; `Property.Price` requerido como `decimal(12,2)`; `Property.AreaSquareMeters` requerido como `decimal(10,2)` y mayor que cero; `BedroomCount` y `BathroomCount` requeridos y mayores o iguales a cero. `Property.Id`, `Status` y `CreatedAt` también son requeridos; `UpdatedAt` es opcional.
- **FR-005**: El sistema DEBE crear o actualizar el esquema de persistencia al iniciar, antes de aceptar solicitudes normales.
- **FR-006**: El sistema DEBE ejecutar la carga inicial en cada arranque, incluso cuando no haya cambios pendientes en el esquema.
- **FR-007**: La carga inicial DEBE ser idempotente y evitar duplicados en arranques repetidos.
- **FR-007.1**: Si una propiedad inicial ya existe, el sistema DEBE actualizar sus campos funcionales mediante upsert y conservar su identificador.
- **FR-008**: El sistema DEBE leer desde un manifiesto central las ubicaciones de las fuentes de datos y los recursos.
- **FR-008.1**: Si falta el manifiesto o un archivo JSON crítico, el sistema DEBE abortar el arranque con un error explícito y trazable.
- **FR-009**: Los archivos de datos y recursos visuales requeridos DEBEN estar disponibles durante la ejecución y en la publicación.
- **FR-009.1**: Si falta la imagen de una propiedad, el sistema DEBE omitir únicamente esa propiedad, registrar un error estructurado y continuar con el resto de la carga inicial.
- **FR-010**: El sistema DEBE guardar para cada propiedad una URL de imagen pública servida por la API con el formato `/assets/properties/{fileName}`; NO DEBE guardar rutas físicas internas.
- **FR-011**: Las pruebas DEBEN permitir verificar el modelo persistente, la carga inicial automática, la idempotencia y las URL de imágenes.
- **FR-012**: Si una propiedad inicial hace referencia a un estado ajeno al catálogo permitido, el sistema DEBE omitir ese registro, registrar un error estructurado y continuar con el resto de la carga inicial.

### Entidades principales

- **PropertyStatus**: Catálogo de estados operativos. Contiene `Value` y `Description` para cada estado permitido.
- **Property**: Registro del inventario inmobiliario con `Id`, `Title`, `Description`, `Address`, `Price`, `Status`, `BedroomCount`, `BathroomCount`, `AreaSquareMeters`, `ImageUrl`, `CreatedAt` y `UpdatedAt`.
- **SeedManifest**: Manifiesto central que identifica las fuentes de datos iniciales y los recursos visuales.

## Criterios de éxito

### Resultados medibles

- **SC-001**: En una base vacía, el arranque crea el esquema y carga los datos iniciales sin intervención manual.
- **SC-002**: Tras al menos tres arranques consecutivos, cada propiedad inicial aparece una sola vez y los valores actualizados por upsert coinciden con la fuente.
- **SC-003**: Todas las propiedades inicializadas con imagen guardan una URL pública válida y servida por la API.
- **SC-004**: El manifiesto y los JSON de estados y propiedades se resuelven durante la ejecución. La ausencia de una imagen individual se gestiona según FR-009.1 sin detener la carga completa.
- **SC-005**: Todas las pruebas de integridad del modelo, carga inicial, idempotencia y consistencia de recursos pasan.

## Supuestos

- Se asume que los archivos de datos y recursos visuales proporcionados contienen la estructura necesaria para la carga inicial.
- Se asume que el entorno de despliegue permite leer los recursos declarados en el manifiesto durante el arranque.
- Se asume que las rutas públicas de imágenes se sirven mediante archivos estáticos de la API.
- Esta iniciativa cubre el modelo persistente y la carga inicial; no incluye casos de uso de creación o edición.
