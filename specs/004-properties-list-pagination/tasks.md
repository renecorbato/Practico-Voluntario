# Tareas: Paginación del listado de propiedades

**Entrada**: Especificación y plan aprobados en `specs/004-properties-list-pagination/`.

**Prerrequisitos**: `spec.md` y `plan.md`.

**Pruebas**: incluir pruebas unitarias para los comportamientos modificados; no se requieren
pruebas de integración ni infraestructura externa.

**Organización**: agrupar las tareas por historia de usuario para permitir entregas
incrementales verificables.

## Formato

`[ID] [P?] [Historia] Descripción`

- **[P]**: puede ejecutarse en paralelo porque no depende de otra tarea ni modifica los
  mismos archivos.
- **[Historia]**: identifica la historia de usuario relacionada, por ejemplo `[US1]`.
- Cada descripción indica rutas concretas y mantiene trazabilidad con `spec.md`.

## Convenciones de rutas

- Backend: `app/backend/src/RealtorApi/`
- Pruebas: `app/backend/tests/RealtorApiTests/`
- Documentación: `specs/004-properties-list-pagination/`

## Fase 1: Preparación

**Propósito**: confirmar el punto de partida existente sin modificar persistencia ni dependencias.

- [X] T001 Revisar el contrato `ISlice`, el descubrimiento de slices y el proyecto backend en
  `app/backend/src/RealtorApi/Infrastructure/Endpoints/` y `app/backend/src/RealtorApi/Program.cs`.
- [X] T002 Confirmar que `AppDbContext.Properties` y las propiedades persistidas requeridas por
  la lectura existen en `app/backend/src/RealtorApi/Infrastructure/Persistence/AppDbContext.cs`
  y `app/backend/src/RealtorApi/Domain/Properties/Property.cs`.

## Fase 2: Fundamentos

**Propósito**: habilitar el registro automático de handlers y validators requerido por el slice.

- [X] T003 Crear la infraestructura compartida de registro automático de implementaciones
  concretas de `IHandler` en
  `app/backend/src/RealtorApi/Infrastructure/Handlers/`.
- [X] T004 Registrar el descubrimiento de handlers desde el assembly aprobado en
  `app/backend/src/RealtorApi/Program.cs`.
- [X] T005 [P] Configurar el descubrimiento automático de validators de FluentValidation desde
  el assembly aprobado en `app/backend/src/RealtorApi/Program.cs`.
- [X] T006 [P] Completar o ajustar las pruebas unitarias de descubrimiento y validación
  transversal en `app/backend/tests/RealtorApiTests/Infrastructure/InfrastructureTests.cs`.

**Punto de control**: validar que la infraestructura pueda resolver handlers y validators
antes de implementar el caso de uso.

## Fase 3: Historia de usuario 1 — Consultar el primer listado (Prioridad: P1)

**Objetivo**: permitir una consulta sin parámetros que devuelve la página 1 con hasta 6
propiedades ordenadas de forma estable e incluye una imagen pública absoluta.

**Prueba independiente**: ejecutar una consulta sin parámetros y comprobar página 1,
máximo 6 elementos, orden por título e `id`, contrato completo y URL absoluta.

### Pruebas

- [X] T007 [P] [US1] Crear pruebas unitarias para valores predeterminados, orden estable,
  metadatos y construcción de `items` en
  `app/backend/tests/RealtorApiTests/Features/Properties/ListProperties/ListPropertiesHandlerTests.cs`.
- [X] T008 [P] [US1] Crear pruebas unitarias para la conversión de la ruta persistida a URL
  absoluta basada en esquema y host en
  `app/backend/tests/RealtorApiTests/Features/Properties/ListProperties/ListPropertiesMappingTests.cs`.

### Implementación

- [X] T009 [US1] Crear el contrato de entrada con valores predeterminados de `Page = 1`
  y `PageSize = 6` en
  `app/backend/src/RealtorApi/Features/Properties/ListProperties/ListPropertiesRequest.cs`.
- [X] T010 [US1] Crear contratos explícitos de elemento paginado y respuesta paginada en
  `app/backend/src/RealtorApi/Features/Properties/ListProperties/ListPropertiesResponse.cs`.
- [X] T011 [US1] Implementar el mapping explícito de propiedades y URLs públicas absolutas en
  `app/backend/src/RealtorApi/Features/Properties/ListProperties/ListPropertiesMapping.cs`.
- [X] T012 [US1] Implementar el handler con `AppDbContext`, `AsNoTracking`, conteo, proyección,
  orden estable, propagación de `CancellationToken` y logging estructurado en
  `app/backend/src/RealtorApi/Features/Properties/ListProperties/ListPropertiesHandler.cs`.
- [X] T013 [US1] Implementar el slice `ISlice` para `GET /api/properties` y delegar el caso de
  uso al handler en
  `app/backend/src/RealtorApi/Features/Properties/ListProperties/ListPropertiesSlice.cs`.
- [X] T014 [US1] Ejecutar build y pruebas unitarias aplicables a la historia sin cambiar el
  modelo persistente ni generar migraciones.

**Punto de control**: confirmar que `GET /api/properties` devuelve la primera página con
metadatos consistentes, contrato completo y URL absoluta.

## Fase 4: Historia de usuario 2 — Navegar por páginas posteriores (Prioridad: P1)

**Objetivo**: permitir consultas con `page` y `pageSize`, calcular metadatos y devolver
200 con colección vacía cuando la página solicitada esté fuera de rango.

**Prueba independiente**: consultar página 2 con tamaño 6, una última página parcial,
una página fuera de rango y un catálogo vacío; comprobar subconjuntos y metadatos.

### Pruebas

- [X] T015 [P] [US2] Añadir pruebas unitarias para página 2, última página parcial, catálogo
  vacío y página fuera de rango en
  `app/backend/tests/RealtorApiTests/Features/Properties/ListProperties/ListPropertiesHandlerTests.cs`.

### Implementación

- [X] T016 [US2] Completar el cálculo de paginación y navegación en
  `app/backend/src/RealtorApi/Features/Properties/ListProperties/ListPropertiesHandler.cs`,
  incluyendo `totalPages`, `hasNext` y `hasPrevious`.
- [X] T017 [US2] Asegurar que el slice y el handler devuelvan respuestas 200 con colección
  vacía para páginas fuera de rango en
  `app/backend/src/RealtorApi/Features/Properties/ListProperties/ListPropertiesSlice.cs`.
- [X] T018 [US2] Ejecutar las pruebas unitarias aplicables a páginas posteriores y metadatos.

**Punto de control**: confirmar que los subconjuntos, totales y flags corresponden al
conjunto persistido y a los parámetros solicitados.

## Fase 5: Historia de usuario 3 — Validar parámetros inválidos (Prioridad: P2)

**Objetivo**: rechazar valores inválidos de paginación mediante 400 con detalle por campo.

**Prueba independiente**: enviar `page = 0`, `pageSize = 0` y `pageSize = 101` y comprobar
`ValidationProblemDetails` asociado al campo correspondiente.

### Pruebas

- [X] T019 [P] [US3] Crear pruebas unitarias del validator para página positiva, tamaño positivo,
  máximo 100 y errores por campo en
  `app/backend/tests/RealtorApiTests/Features/Properties/ListProperties/ListPropertiesValidatorTests.cs`.

### Implementación

- [X] T020 [US3] Implementar `ListPropertiesValidator` con reglas para enteros mayores que cero
  y `PageSize <= 100` en
  `app/backend/src/RealtorApi/Features/Properties/ListProperties/ListPropertiesValidator.cs`.
- [X] T021 [US3] Verificar que el endpoint aplique `ValidationFilterFactory.Create()` sin
  validación manual y devuelva el filtro común de respuesta 400 en
  `app/backend/src/RealtorApi/Features/Properties/ListProperties/ListPropertiesSlice.cs`.
- [X] T022 [US3] Ejecutar las pruebas unitarias aplicables a parámetros inválidos.

**Punto de control**: confirmar que todos los parámetros fuera de regla producen 400
con el campo y el motivo identificados.

## Fase 6: Documentación y verificación final

**Propósito**: dejar disponible la prueba manual y verificar el alcance completo aprobado.

- [X] T023 [P] Agregar las consultas manuales `GET /api/properties` y
  `GET /api/properties?page=1&pageSize=6` en
  `app/backend/src/RealtorApi/RealtorApi.http`.
- [X] T024 Ejecutar `dotnet build app/backend/src/RealtorApi/RealtorApi.csproj`.
- [X] T025 Ejecutar
  `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`.
- [X] T026 Verificar manualmente que el endpoint usa el host efectivo, devuelve URLs bajo
  `/assets/properties/{fileName}` y no expone rutas físicas.
- [X] T027 Revisar que no se creó ni modificó una migración, entidad persistente o configuración
  EF fuera del alcance aprobado.
- [X] T028 Confirmar que todas las tareas completadas tienen verificación y marcar únicamente
  las tareas verificadas como `[X]`.

## Dependencias y orden de ejecución

### Dependencias entre fases

- Preparación: no depende de otras fases.
- Fundamentos: depende de la preparación y bloquea las historias.
- Historia de usuario 1: depende de los fundamentos y entrega el caso base.
- Historia de usuario 2: depende del handler creado por US1 y amplía su paginación.
- Historia de usuario 3: depende del contrato de entrada y del filtro existente.
- Verificación final: depende de las tres historias completadas.

### Dependencias entre historias

- **US1 (P1)**: dependiente de T001–T006 y sin dependencia de otras historias.
- **US2 (P1)**: depende de US1 porque reutiliza el handler, las respuestas y el slice.
- **US3 (P2)**: depende de US1 para el contrato de entrada y el slice; es independiente
  respecto de US2.

### Dentro de cada historia

- Las pruebas relacionadas con un comportamiento deben existir antes de cerrarlo.
- Los contratos preceden a las operaciones que los consumen.
- El handler accede directamente a `AppDbContext` sin repositories triviales.
- El endpoint delega al handler y no contiene lógica de negocio.
- Completar y verificar cada tarea antes de marcarla `[X]`.

## Oportunidades de paralelismo

- T005 y T006 pueden ejecutarse en paralelo una vez conocida la estructura de infraestructura.
- T007 y T008 pueden ejecutarse en paralelo por tratar archivos de prueba separados.
- T015 puede desarrollarse en paralelo con las pruebas de US1 una vez fijados los contratos.
- T019 puede desarrollarse en paralelo con las tareas de implementación de US1 y US2.
- Las historias US1 y US3 pueden solapar trabajo de implementación solo después de fijar
  los contratos compartidos en US1.

## Ejemplos de ejecución paralela

**US1**:

- T007 y T008 pueden ejecutarse en paralelo.
- T009 y T010 pueden ejecutarse en paralelo.
- T011, T012 y T013 dependen de los contratos, pero pueden repartirse después de T009–T010.

**US2**:

- T015 puede ejecutarse mientras T016 completa el cálculo compartido.
- T017 puede completarse una vez confirmado el contrato de salida de US1.

**US3**:

- T019 y T020 pueden ejecutarse en paralelo porque prueban y implementan archivos separados.

## Estrategia de implementación

1. Completar preparación y fundamentos aprobados.
2. Implementar US1 y validar el recorrido sin parámetros.
3. Añadir US2 y validar páginas posteriores, límites parciales y páginas fuera de rango.
4. Añadir US3 y validar errores de paginación.
5. Ejecutar las validaciones finales, build y pruebas.
6. Marcar `[X]` únicamente las tareas con evidencia verificable.

## Notas

- No implementar capacidades que no estén descritas en `spec.md`.
- No crear archivos o cambios sin una tarea trazable.
- La etiqueta `[P]` representa independencia real, no una preferencia de planificación.
- Las pruebas de integración no están aprobadas por la spec ni el plan.

## Evidencia de verificación

- Build del backend: compilación correcta, 0 advertencias y 0 errores.
- Suite unitarias: 35 pruebas aprobadas, 0 fallidas y 0 omitidas.
- Prueba del slice: `GET /api/properties?page=1&pageSize=6` respondió 200 con contrato paginado.
- Archivos persistentes revisados: no se creó ni modificó ninguna migración ni entidad EF.
