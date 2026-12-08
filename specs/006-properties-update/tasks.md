# Tareas: Actualización de propiedades

**Entrada**: documentos de diseño en `specs/006-properties-update/`.

**Prerrequisitos**: `spec.md` y `plan.md`.

**Pruebas**: las tareas incluyen pruebas unitarias de comportamiento para actualización,
validación, imágenes, persistencia, errores y compatibilidad con el modelo existente.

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

**Propósito**: preparar únicamente la estructura requerida por el plan.

- [X] T001 Confirmar la estructura existente de slices, persistencia, resultados,
  validadores y pruebas descrita en `specs/006-properties-update/plan.md`.
- [X] T002 Crear el directorio vertical de actualización en
  `app/backend/src/RealtorApi/Features/Properties/UpdateProperty/`.
- [X] T003 Crear el directorio de pruebas de actualización en
  `app/backend/tests/RealtorApiTests/Features/Properties/UpdateProperty/`.

**Punto de control**: las rutas de destino existen sin duplicar componentes de 005.

## Fase 2: Fundamentos

**Propósito**: implementar los contratos, mappings y reglas compartidas que bloquean
todas las historias.

- [X] T004 Crear `UpdatePropertyRequest` multipart y `UpdatePropertyResponse` explícitos en
  `app/backend/src/RealtorApi/Features/Properties/UpdateProperty/UpdatePropertyRequest.cs`
  y
  `app/backend/src/RealtorApi/Features/Properties/UpdateProperty/UpdatePropertyResponse.cs`.
- [X] T005 Crear el mapping explícito sin persistencia ni reglas de negocio en
  `app/backend/src/RealtorApi/Features/Properties/UpdateProperty/UpdatePropertyMapping.cs`.
- [X] T006 Crear `UpdatePropertyValidator` para los campos comerciales y las reglas PNG/JPG,
  tamaño y firmas de imagen en
  `app/backend/src/RealtorApi/Features/Properties/UpdateProperty/UpdatePropertyValidator.cs`.
- [X] T007 Registrar la semántica de `413` y `415` para los resultados de imagen en
  `UpdatePropertyHandler` y `UpdatePropertySlice` dentro de
  `app/backend/src/RealtorApi/Features/Properties/UpdateProperty/`, sin cambiar el
  modelo persistente ni generar migraciones.

**Punto de control**: los contratos base existen y no exponen entidades EF Core ni
rutas físicas.

## Fase 3: Historia de usuario 1 — Actualizar una propiedad sin imagen (Prioridad: P1)

**Objetivo**: permitir modificar los datos existentes sin adjuntar imagen y conservar
exactamente `imageUrl`; inexistencia debe responder 404.

**Prueba independiente**: ejecutar una actualización válida sin `IFormFile`, comprobar
`200`, datos persistidos y `imageUrl` conservada; repetir con un identificador inexistente
y comprobar `404`.

### Pruebas

- [X] T008 [P] [US1] Crear pruebas unitarias de actualización sin imagen y conservación
  de `imageUrl` en
  `app/backend/tests/RealtorApiTests/Features/Properties/UpdateProperty/UpdatePropertyHandlerTests.cs`.
- [X] T009 [P] [US1] Crear pruebas unitarias de identificador inexistente y ausencia de
  persistencia o archivo en
  `app/backend/tests/RealtorApiTests/Features/Properties/UpdateProperty/UpdatePropertyHandlerTests.cs`.
- [X] T010 [P] [US1] Crear pruebas del validator para datos comerciales válidos e inválidos
  en
  `app/backend/tests/RealtorApiTests/Features/Properties/UpdateProperty/UpdatePropertyValidatorTests.cs`.

### Implementación

- [X] T011 [US1] Implementar la búsqueda inicial por identificador y la respuesta `404`
  sin cambios en
  `app/backend/src/RealtorApi/Features/Properties/UpdateProperty/UpdatePropertyHandler.cs`.
- [X] T012 [US1] Implementar la actualización de campos comerciales, conservación de
  `ImageUrl` y establecimiento de `UpdatedAt` en
  `app/backend/src/RealtorApi/Features/Properties/UpdateProperty/UpdatePropertyMapping.cs`
  y `UpdatePropertyHandler.cs`.
- [X] T013 [US1] Implementar `PUT /api/properties/{id}` con respuesta `200` y cuerpo
  actualizado en
  `app/backend/src/RealtorApi/Features/Properties/UpdateProperty/UpdatePropertySlice.cs`.
- [X] T014 [US1] Ejecutar build y pruebas dirigidas de actualización sin imagen e
  inexistencia.

**Punto de control**: US1 funciona de forma independiente y conserva `imageUrl`.

## Fase 4: Historia de usuario 2 — Reemplazar la imagen (Prioridad: P2)

**Objetivo**: almacenar una imagen PNG/JPG válida con nombre UUID y reemplazar
`imageUrl` junto con los datos comerciales.

**Prueba independiente**: ejecutar una actualización con PNG o JPG válido de hasta
5.242.880 bytes y comprobar archivo único, URL persistida y respuesta `200`.

### Pruebas

- [X] T015 [P] [US2] Agregar pruebas unitarias para PNG válido y reemplazo de `ImageUrl`
  en
  `app/backend/tests/RealtorApiTests/Features/Properties/UpdateProperty/UpdatePropertyHandlerTests.cs`.
- [X] T016 [P] [US2] Agregar pruebas unitarias para JPG `.jpg` y `.jpeg`, nombres UUID
  únicos y URLs relativas en
  `app/backend/tests/RealtorApiTests/Features/Properties/UpdateProperty/UpdatePropertyHandlerTests.cs`.
- [X] T017 [P] [US2] Agregar pruebas del validator para tamaño, extensión, MIME y firma
  PNG/JPG en
  `app/backend/tests/RealtorApiTests/Features/Properties/UpdateProperty/UpdatePropertyValidatorTests.cs`.

### Implementación

- [X] T018 [US2] Implementar la validación discriminada de tamaño, extensión, MIME y firma
  binaria en
  `app/backend/src/RealtorApi/Features/Properties/UpdateProperty/UpdatePropertyValidator.cs`.
- [X] T019 [US2] Implementar escritura asíncrona segura con nombre UUID y extensión
  normalizada bajo
  `app/backend/src/RealtorApi/wwwroot/assets/properties/` en
  `app/backend/src/RealtorApi/Features/Properties/UpdateProperty/UpdatePropertyHandler.cs`.
- [X] T020 [US2] Persistir `/assets/properties/{fileName}` y devolver `200` con el
  contrato actualizado en
  `UpdatePropertyMapping.cs`, `UpdatePropertyHandler.cs` y `UpdatePropertySlice.cs`.
- [X] T021 [US2] Ejecutar build y pruebas dirigidas de reemplazo válido de imágenes.

**Punto de control**: US2 funciona de forma independiente y publica una URL relativa
compatible con el listado.

## Fase 5: Historia de usuario 3 — Rechazos y consistencia (Prioridad: P3)

**Objetivo**: rechazar datos e imágenes inválidos y evitar cambios parciales mediante
`400`, `413`, `415`, `404` y `500`.

**Prueba independiente**: ejecutar campos inválidos, archivo vacío o falso, archivo
mayor de 5 MB, fallos de escritura/persistencia y cancelar operaciones; comprobar estados,
rollback y ausencia de archivos huérfanos.

### Pruebas

- [X] T022 [P] [US3] Agregar pruebas unitarias para datos comerciales inválidos y estado
  desconocido en
  `app/backend/tests/RealtorApiTests/Features/Properties/UpdateProperty/UpdatePropertyValidatorTests.cs`
  y `UpdatePropertyHandlerTests.cs`.
- [X] T023 [P] [US3] Agregar pruebas unitarias para archivo vacío, firma inválida,
  MIME/extensión incompatibles y respuesta `415` en
  `app/backend/tests/RealtorApiTests/Features/Properties/UpdateProperty/UpdatePropertyValidatorTests.cs`
  y `UpdatePropertyHandlerTests.cs`.
- [X] T024 [P] [US3] Agregar pruebas unitarias para imágenes mayores de 5.242.880 bytes
  y respuesta `413` sin persistencia ni archivo en
  `app/backend/tests/RealtorApiTests/Features/Properties/UpdateProperty/UpdatePropertyHandlerTests.cs`.
- [X] T025 [P] [US3] Agregar pruebas unitarias de fallo de escritura y persistencia,
  comprobando rollback, limpieza y conservación de `imageUrl` anterior en
  `app/backend/tests/RealtorApiTests/Features/Properties/UpdateProperty/UpdatePropertyHandlerTests.cs`.
- [X] T026 [P] [US3] Agregar pruebas de propagación de `CancellationToken` durante búsqueda,
  persistencia y escritura en
  `app/backend/tests/RealtorApiTests/Features/Properties/UpdateProperty/UpdatePropertyHandlerTests.cs`.

### Implementación

- [X] T027 [US3] Completar el manejo de validación comercial con `ValidationProblemDetails`
  y respuestas `400` identificables por campo en
  `app/backend/src/RealtorApi/Features/Properties/UpdateProperty/`.
- [X] T028 [US3] Implementar respuestas `413` y `415` sin persistencia ni archivo permanente
  en `UpdatePropertyHandler.cs` y `UpdatePropertySlice.cs`.
- [X] T029 [US3] Implementar transacción, rollback y limpieza del archivo nuevo ante fallos
  de escritura o persistencia en
  `app/backend/src/RealtorApi/Features/Properties/UpdateProperty/UpdatePropertyHandler.cs`.
- [X] T030 [US3] Implementar respuesta `500` con ProblemDetails y logging estructurado,
  sin exponer rutas físicas ni datos internos, en
  `app/backend/src/RealtorApi/Features/Properties/UpdateProperty/`.
- [X] T031 [US3] Ejecutar build y pruebas dirigidas de errores, cancelación y fallos parciales.

**Punto de control**: US3 rechaza entradas inválidas y no deja propiedad o archivo
huérfano después de fallos.

## Fase 6: Verificación final

**Propósito**: verificar requisitos transversales incluidos en la especificación.

- [X] T032 [P] Actualizar la colección HTTP manual con ejemplos válidos e inválidos de
  `PUT /api/properties/{id}` en
  `app/backend/src/RealtorApi/RealtorApi.http`.
- [X] T033 Ejecutar `dotnet build app/backend/src/RealtorApi/RealtorApi.csproj`.
- [X] T034 Ejecutar `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`.
- [X] T035 Verificar la muestra funcional de al menos 100 solicitudes válidas y que el
  percentil 95 no exceda 500 ms.
- [X] T036 Revisar que `imageUrl` se conserva sin imagen, se reemplaza con imagen válida,
  se ejecuta rollback ante fallos y no existen cambios persistentes ni migraciones.
- [X] T037 Confirmar que todos los cambios están cubiertos por tareas y que no se modificó
  frontend, ni se introdujeron controllers, repositorios, MediatR ni infraestructura paralela.

**Punto de control**: build, pruebas, estados HTTP, atomicidad y criterios de éxito
cumplen la especificación.

## Dependencias y orden de ejecución

### Dependencias entre fases

- Preparación: no depende de otras fases.
- Fundamentos: depende de la preparación y bloquea las historias dependientes.
- Historia US1: depende de los fundamentos y debe validarse antes de cerrar P1.
- Historia US2: depende de los fundamentos y puede avanzar en paralelo con US1 si no
  comparten las mismas tareas de escritura.
- Historia US3: depende de US1 y US2 porque completa el manejo de errores del handler,
  validator y slice.
- Verificación final: depende de completar las tres historias.

### Dependencias entre historias

- **US1 (P1)**: depende de T004-T007.
- **US2 (P2)**: depende de T004-T007 y comparte handler/slice con US1.
- **US3 (P3)**: depende de US1 y US2.

### Dentro de cada historia

- Las pruebas relacionadas preceden a la implementación del mismo comportamiento.
- La búsqueda por identificador precede a toda validación que pueda cambiar datos o
  iniciar escritura.
- El backend implementa el caso de uso mediante un corte vertical.
- Completar y verificar cada tarea antes de marcarla `[X]`.

## Oportunidades de paralelismo

- T008-T010 pueden ejecutarse en paralelo dentro de US1.
- T015-T017 pueden ejecutarse en paralelo dentro de US2.
- T022-T026 pueden ejecutarse en paralelo dentro de US3.
- T032 puede ejecutarse en paralelo con las verificaciones finales una vez establecida
  la API.

## Estrategia de implementación

1. Completar preparación y fundamentos aprobados.
2. Implementar y validar US1 como MVP de actualización sin imagen.
3. Incorporar US2 y validar reemplazo PNG/JPG.
4. Incorporar US3 y validar estados HTTP, rollback y limpieza.
5. Ejecutar build, suite de pruebas y comprobación de rendimiento.

## MVP sugerido

El MVP es US1: actualizar datos válidos sin imagen, conservar `imageUrl` y devolver
`200` con el cuerpo actualizado.

## Notas

- No implementar capacidades no descritas en `spec.md`.
- No crear archivos o cambios sin una tarea trazable.
- No generar ni ejecutar migraciones para esta iniciativa.
- Toda tarea completada debe marcarse `[X]` solo después de su verificación.
