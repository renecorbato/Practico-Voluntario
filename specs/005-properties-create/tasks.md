# Tareas: Alta de propiedades

**Entrada**: documentos de diseño en `specs/005-properties-create/`.

**Prerrequisitos**: `spec.md` y `plan.md`.

**Pruebas**: las tareas incluyen pruebas unitarias de comportamiento para el alta,
validación de imágenes, persistencia, errores y compatibilidad con el listado.

**Organización**: las tareas están agrupadas por historia de usuario para permitir
entregas incrementales verificables.

## Formato

`[ID] [P?] [Historia] Descripción`

- **[P]**: puede ejecutarse en paralelo porque no modifica los mismos archivos ni depende
  de tareas incompletas.
- **[Historia]**: identifica la historia de usuario relacionada.
- Cada descripción incluye una ruta concreta y mantiene trazabilidad con `spec.md`.

## Convenciones de rutas

- Backend: `app/backend/src/RealtorApi/`
- Pruebas: `app/backend/tests/RealtorApiTests/`

## Fase 1: Preparación

**Propósito**: verificar y preparar únicamente la estructura requerida por el plan.

- [X] T001 Confirmar la estructura existente de slices, persistencia y pruebas descrita en
  `specs/005-properties-create/plan.md`.
- [X] T002 Crear el directorio vertical de alta en
  `app/backend/src/RealtorApi/Features/Properties/CreateProperty/`.

**Punto de control**: la estructura de destino existe y no duplica componentes de 004.

## Fase 2: Fundamentos

**Propósito**: implementar los cambios compartidos que bloquean todas las historias.

- [X] T003 Cambiar `Property.ImageUrl` a nullable y revisar su uso en
  `app/backend/src/RealtorApi/Domain/Properties/Property.cs`.
- [X] T004 Actualizar `PropertyConfiguration.ImageUrl` para permitir nulos en
  `app/backend/src/RealtorApi/Infrastructure/Persistence/Configurations/PropertyConfiguration.cs`.
- [X] T005 Generar una única migración EF Core denominada
  `MakePropertyImageUrlOptional` en
  `app/backend/src/RealtorApi/Infrastructure/Persistence/Migrations/`.
- [X] T006 Revisar `Up()`, `Down()` y el snapshot de la migración generada para confirmar
  que solo cambia la nulabilidad de `properties.image_url`.
- [X] T007 [P] Adaptar el modelo de salida y el mapping del listado para aceptar
  `ImageUrl` nulo sin construir URLs ficticias en
  `app/backend/src/RealtorApi/Features/Properties/ListProperties/`.
- [X] T008 Crear el contrato multipart y la respuesta explícita del slice en
  `app/backend/src/RealtorApi/Features/Properties/CreateProperty/CreatePropertyRequest.cs`
  y
  `app/backend/src/RealtorApi/Features/Properties/CreateProperty/CreatePropertyResponse.cs`.
- [X] T009 Crear el mapping explícito de creación sin acceso a persistencia ni reglas de
  negocio en
  `app/backend/src/RealtorApi/Features/Properties/CreateProperty/CreatePropertyMapping.cs`.

**Punto de control**: el modelo permite nulos, la migración está revisada y los contratos
base no exponen entidades EF.

## Fase 3: Historia de usuario 1 — Crear una propiedad sin imagen (Prioridad: P1)

**Objetivo**: permitir persistir una propiedad válida sin adjuntar imagen y devolver
`201` con cuerpo y cabecera `Location`.

**Prueba independiente**: ejecutar una creación válida sin `IFormFile`; comprobar
`201`, cabecera `Location`, identificador creado y `imageUrl` nulo.

### Pruebas

- [X] T010 [P] [US1] Crear pruebas unitarias del handler sin imagen en
  `app/backend/tests/RealtorApiTests/Features/Properties/CreateProperty/CreatePropertyHandlerTests.cs`.
- [X] T011 [P] [US1] Crear pruebas del validator para los datos comerciales obligatorios
  en
  `app/backend/tests/RealtorApiTests/Features/Properties/CreateProperty/CreatePropertyValidatorTests.cs`.
- [X] T012 [P] [US1] Crear una prueba de compatibilidad del listado con `ImageUrl` nulo en
  `app/backend/tests/RealtorApiTests/Features/Properties/ListProperties/ListPropertiesHandlerTests.cs`.

### Implementación

- [X] T013 [US1] Implementar `CreatePropertyValidator` para `title`, `description`,
  `address`, `price`, `status`, conteos y área en
  `app/backend/src/RealtorApi/Features/Properties/CreateProperty/CreatePropertyValidator.cs`.
- [X] T014 [US1] Implementar `CreatePropertyHandler` para generar la entidad, resolver el
  estado persistido y guardar sin imagen en
  `app/backend/src/RealtorApi/Features/Properties/CreateProperty/CreatePropertyHandler.cs`.
- [X] T015 [US1] Implementar `CreatePropertySlice` con `POST /api/properties`,
  `201` y cabecera `Location` en
  `app/backend/src/RealtorApi/Features/Properties/CreateProperty/CreatePropertySlice.cs`.
- [X] T016 [US1] Ejecutar build y pruebas dirigidas de la historia sin imagen.

**Punto de control**: la historia P1 funciona de forma independiente y persiste
`imageUrl` como nulo.

## Fase 4: Historia de usuario 2 — Crear una propiedad con imagen válida (Prioridad: P2)

**Objetivo**: almacenar una imagen PNG/JPG válida y persistir su URL pública relativa.

**Prueba independiente**: ejecutar una creación con PNG o JPG válido de hasta
5.242.880 bytes; comprobar archivo, URL persistida y respuesta `201`.

### Pruebas

- [X] T017 [P] [US2] Agregar pruebas unitarias para PNG/JPG válidos, nombres únicos,
  ubicación pública y persistencia de URL en
  `app/backend/tests/RealtorApiTests/Features/Properties/CreateProperty/CreatePropertyHandlerTests.cs`.
- [X] T018 [P] [US2] Agregar pruebas del validator para tamaño, extensión, MIME y firmas
  PNG/JPG en
  `app/backend/tests/RealtorApiTests/Features/Properties/CreateProperty/CreatePropertyValidatorTests.cs`.

### Implementación

- [X] T019 [US2] Implementar la validación de tamaño, extensión, MIME y firma binaria de
  imágenes PNG/JPG en
  `app/backend/src/RealtorApi/Features/Properties/CreateProperty/CreatePropertyValidator.cs`.
- [X] T020 [US2] Implementar el almacenamiento asíncrono seguro con nombre único bajo
  `app/backend/src/RealtorApi/wwwroot/assets/properties/` y asignar
  `/assets/properties/{fileName}` en
  `app/backend/src/RealtorApi/Features/Properties/CreateProperty/CreatePropertyHandler.cs`.
- [X] T021 [US2] Integrar respuesta `201`, URL relativa y cabecera `Location` para las
  creaciones con imagen en
  `app/backend/src/RealtorApi/Features/Properties/CreateProperty/CreatePropertySlice.cs`
  y `CreatePropertyMapping.cs`.
- [X] T022 [US2] Ejecutar build y pruebas dirigidas de la historia con imágenes válidas.

**Punto de control**: la historia P2 funciona de forma independiente y publica la imagen
mediante una URL relativa compatible con el listado.

## Fase 5: Historia de usuario 3 — Recibir errores claros ante datos o imágenes inválidos (Prioridad: P3)

**Objetivo**: rechazar datos e imágenes inválidos y evitar persistencia parcial mediante
respuestas `400` o `500` consistentes.

**Prueba independiente**: ejecutar datos inválidos, formatos falsos, archivos mayores de
5 MB y fallos simulados; comprobar errores, rollback y ausencia de archivos huérfanos.

### Pruebas

- [X] T023 [P] [US3] Agregar pruebas unitarias para datos inválidos y estado desconocido en
  `app/backend/tests/RealtorApiTests/Features/Properties/CreateProperty/CreatePropertyValidatorTests.cs`
  y
  `app/backend/tests/RealtorApiTests/Features/Properties/CreateProperty/CreatePropertyHandlerTests.cs`.
- [X] T024 [P] [US3] Agregar pruebas unitarias para extensión/MIME/firma inválidos y tamaño
  superior a 5.242.880 bytes en
  `app/backend/tests/RealtorApiTests/Features/Properties/CreateProperty/CreatePropertyValidatorTests.cs`.
- [X] T025 [P] [US3] Agregar pruebas unitarias de fallo de escritura y persistencia,
  comprobando eliminación del archivo parcial y ausencia de propiedad creada en
  `app/backend/tests/RealtorApiTests/Features/Properties/CreateProperty/CreatePropertyHandlerTests.cs`.
- [X] T026 [P] [US3] Agregar pruebas de propagación de `CancellationToken` durante la
  persistencia y escritura en
  `app/backend/tests/RealtorApiTests/Features/Properties/CreateProperty/CreatePropertyHandlerTests.cs`.

### Implementación

- [X] T027 [US3] Completar el manejo de validación con `ValidationProblemDetails` y
  respuestas `400` identificables por campo en
  `app/backend/src/RealtorApi/Features/Properties/CreateProperty/`.
- [X] T028 [US3] Implementar transacción, rollback y limpieza de archivos recién escritos
  ante fallos de almacenamiento o persistencia en
  `app/backend/src/RealtorApi/Features/Properties/CreateProperty/CreatePropertyHandler.cs`.
- [X] T029 [US3] Implementar respuesta `500` con ProblemDetails y logging estructurado sin
  exponer rutas físicas ni datos internos en
  `app/backend/src/RealtorApi/Features/Properties/CreateProperty/CreatePropertySlice.cs`
  y `CreatePropertyHandler.cs`.
- [X] T030 [US3] Ejecutar build y pruebas dirigidas de datos inválidos y fallos parciales.

**Punto de control**: la historia P3 rechaza entradas inválidas y no deja propiedad o
archivo huérfano después de fallos.

## Fase 6: Verificación final

**Propósito**: verificar requisitos transversales incluidos en la spec.

- [X] T031 [P] Actualizar la colección HTTP manual con ejemplos válidos e inválidos de
  `POST /api/properties` en
  `app/backend/src/RealtorApi/RealtorApi.http`.
- [X] T032 Ejecutar `dotnet build app/backend/src/RealtorApi/RealtorApi.csproj`.
- [X] T033 Ejecutar `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`.
- [X] T034 Revisar que todos los cambios están cubiertos por tareas y que no se modificó
  código frontend ni se introdujeron controllers, repositorios o MediatR.
- [X] T035 Confirmar que la migración, el listado, las respuestas 400/500, la cabecera
  `Location` y los criterios de éxito cumplen la especificación.

## Dependencias y orden de ejecución

### Dependencias entre fases

- Preparación: no depende de otras fases.
- Fundamentos: depende de la preparación y bloquea las historias dependientes.
- Historia US1: depende de los fundamentos y debe validarse antes de cerrar P1.
- Historia US2: depende de los fundamentos y puede avanzar en paralelo con US1 cuando
  no compartan los mismos archivos.
- Historia US3: depende de US1 y US2 porque amplía el comportamiento del handler,
  validator y slice.
- Verificación final: depende de completar las tres historias.

### Dependencias entre historias

- **US1 (P1)**: depende de T003-T009.
- **US2 (P2)**: depende de T003-T009 y comparte el handler con US1.
- **US3 (P3)**: depende de US1 y US2.

### Dentro de cada historia

- Las pruebas relacionadas preceden a la implementación del mismo comportamiento.
- Los cambios persistentes preceden a las operaciones que dependen de ellos.
- El backend implementa el caso de uso mediante un corte vertical.
- Completar y verificar cada tarea antes de marcarla `[X]`.

## Oportunidades de paralelismo

- T003 y T004 pueden ejecutarse por separado una vez identificada la entidad y la
  configuración, pero T005 debe esperar a ambos cambios.
- T007 puede ejecutarse en paralelo con T008 y T009.
- Dentro de US1, T010-T012 son paralelas y T013-T015 dependen de sus contratos.
- Dentro de US2, T017-T018 son paralelas y T019-T021 dependen de sus resultados.
- Dentro de US3, T023-T026 son paralelas y T027-T029 dependen de las pruebas.

## Estrategia de implementación

1. Completar preparación y fundamentos aprobados.
2. Implementar y validar US1 como MVP sin imagen.
3. Incorporar US2 y validar almacenamiento PNG/JPG.
4. Incorporar US3 y validar errores, rollback y limpieza.
5. Ejecutar build, suite de pruebas y revisión final.

## MVP sugerido

El MVP es US1: creación válida sin imagen, persistencia con `imageUrl` nulo y respuesta
`201` con cabecera `Location`.

## Notas

- No implementar capacidades no descritas en `spec.md`.
- No crear archivos o cambios sin una tarea trazable.
- No ejecutar `dotnet ef database update` como paso obligatorio de cierre.
- Toda tarea completada debe marcarse `[X]` solo después de su verificación.
