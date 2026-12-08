# Tareas: Persistencia y carga inicial de propiedades

**Estado de la spec: Implementada**

**Prerrequisitos**: `spec.md` y `plan.md`.

**Alcance**: requisitos FR-001–FR-012 de `specs/003-properties-persistence-seeding/spec.md`.

Esta lista describe la ejecución autorizada de `/speckit.implement`; cada tarea se marcará
solo después de verificar su implementación.

**Pruebas**: solo se contemplan pruebas unitarias, conforme al plan. No se agregan pruebas
de integración ni infraestructura externa.

## Fase 1: Historia de usuario 1 — Carga inicial confiable (Prioridad: P1)

**Objetivo**: persistir el catálogo y las propiedades, y ejecutar de forma automática una
carga inicial idempotente antes de aceptar solicitudes.

**Prueba independiente**: con fixtures válidos y un contexto de prueba, verificar el
modelo y las restricciones, la carga automática, la ausencia de duplicados tras
repeticiones, el upsert con ID conservado y los resultados definidos para fuentes o
registros inválidos.

### Pruebas

- [X] T001 [US1] Crear pruebas unitarias del catálogo exacto `Available`, `Rented` y `Maintenance`, los campos, límites, precisión, relaciones y representación textual estable de `Property` y `PropertyStatus` en `app/backend/tests/RealtorApiTests/Infrastructure/PropertyPersistenceTests.cs`.
- [X] T002 [US1] Crear pruebas unitarias de carga inicial automática, repetición idempotente, upsert con ID estable, equivalencia síncrona/asíncrona, propagación de cancelación, manifiesto o JSON crítico ausente, imagen ausente y estado desconocido con logging estructurado y continuación en `app/backend/tests/RealtorApiTests/Infrastructure/DatabaseSeederTests.cs`.
- [X] T003 [US1] Crear pruebas unitarias de registro y ejecución de los callbacks síncrono y asíncrono de seeding al inicializar persistencia en `app/backend/tests/RealtorApiTests/Infrastructure/PersistenceStartupTests.cs`.
- [X] T004 [US1] Crear pruebas unitarias de `MigrateAsync()` para proveedor relacional y fallback no relacional, sin base de datos externa, en `app/backend/tests/RealtorApiTests/Infrastructure/MigrationExtensionsTests.cs`.

### Implementación

- [X] T005 [US1] Incorporar EF Core y `Npgsql.EntityFrameworkCore.PostgreSQL` como dependencias del backend en `app/backend/src/RealtorApi/RealtorApi.csproj`.
- [X] T006 [US1] Definir las entidades `Property` y `PropertyStatus` con los campos persistentes requeridos en `app/backend/src/RealtorApi/Domain/Properties/Property.cs` y `app/backend/src/RealtorApi/Domain/Properties/PropertyStatus.cs`.
- [X] T007 [P] [US1] Configurar el catálogo de estados, sus valores permitidos y sus restricciones en `app/backend/src/RealtorApi/Infrastructure/Persistence/Configurations/PropertyStatusConfiguration.cs`.
- [X] T008 [P] [US1] Configurar propiedades, relación con el estado, campos requeridos, longitudes, precisiones y restricciones de valores en `app/backend/src/RealtorApi/Infrastructure/Persistence/Configurations/PropertyConfiguration.cs`.
- [X] T009 [US1] Crear `AppDbContext`, exponer los conjuntos persistentes y descubrir las configuraciones del ensamblado con `ApplyConfigurationsFromAssembly` en `app/backend/src/RealtorApi/Infrastructure/Persistence/AppDbContext.cs`.
- [X] T010 [US1] Crear `support/seed-data/seed-manifest.json` con las rutas aprobadas de los JSON y las imágenes, y disponer `support/seed-data/properties-statuses.json` a partir de `support/seed-data/status.json` sin eliminar ni sobrescribir destructivamente la fuente existente.
- [X] T011 [US1] Compilar `app/backend/src/RealtorApi/RealtorApi.csproj` después de completar las entidades, configuraciones y `AppDbContext`, y antes de generar la migración EF Core.
- [X] T012 [US1] Crear la factoría de diseño de `AppDbContext` y añadir una única migración funcional con su snapshot en `app/backend/src/RealtorApi/Infrastructure/Persistence/`; revisar explícitamente `Up`, `Down` y el snapshot, verificando que `Down` elimine solo el esquema nuevo y no modifique datos preexistentes.
- [X] T013 [US1] Implementar `DatabaseSeeder` síncrono y asíncrono con reglas equivalentes: leer del manifiesto, cargar primero el catálogo de estados, insertar o actualizar propiedades por ID, conservar ese ID, informar los errores de fuentes críticas, omitir con logging las propiedades con imagen ausente o estado desconocido y propagar `CancellationToken` en `app/backend/src/RealtorApi/Infrastructure/Persistence/DatabaseSeeder.cs`.
- [X] T014 [P] [US1] Implementar `MigrateAsync()` para aplicar `Database.MigrateAsync()` a proveedores relacionales y usar `EnsureCreatedAsync()` únicamente como fallback no relacional en `app/backend/src/RealtorApi/Infrastructure/Persistence/MigrationExtensions.cs`.
- [X] T015 [US1] Registrar `AppDbContext` con Npgsql y configurar `UseSeeding` y `UseAsyncSeeding` mediante `app/backend/src/RealtorApi/Infrastructure/Persistence/PersistenceServiceCollectionExtensions.cs`, delegando ambos callbacks en `DatabaseSeeder`; invocar incondicionalmente `await app.MigrateAsync()` antes de `app.Run()` en `app/backend/src/RealtorApi/Program.cs`.

---

## Fase 2: Historia de usuario 2 — Integridad de recursos externos (Prioridad: P2)

**Objetivo**: garantizar que el manifiesto, los datos iniciales y las imágenes estén
disponibles durante la ejecución y en los artefactos de build y publish.

**Prueba independiente**: comprobar mediante pruebas unitarias y revisión de los
artefactos que el manifiesto y los JSON críticos se resuelven desde las rutas declaradas,
y que los recursos de datos e imágenes se incluyen en build y publish.

### Pruebas

- [X] T016 [P] [US2] Crear pruebas unitarias de resolución del manifiesto y de disponibilidad de los JSON e imágenes declarados en las rutas de salida de build y publish en `app/backend/tests/RealtorApiTests/Infrastructure/SeedResourcesPackagingTests.cs`.

### Implementación

- [X] T017 [US2] Configurar la inclusión y conservación de `support/seed-data/seed-manifest.json`, los JSON y las imágenes para build y publish en `app/backend/src/RealtorApi/RealtorApi.csproj`.
- [X] T018 [US2] Servir las imágenes incluidas en `support/seed-data/images/properties/` bajo la ruta pública `/assets/properties/` mediante middleware de archivos estáticos en `app/backend/src/RealtorApi/Program.cs`, sin duplicar ni eliminar los archivos fuente.

---

## Fase 3: Historia de usuario 3 — Referencias de imagen consistentes (Prioridad: P3)

**Objetivo**: entregar URLs públicas y estables para las imágenes iniciales sin exponer
rutas físicas del servidor.

**Prueba independiente**: verificar unitariamente que cada referencia de imagen sigue el
formato `/assets/properties/{fileName}`, no contiene rutas internas y corresponde a un
recurso disponible en la ubicación pública.

### Pruebas

- [X] T019 [US3] Crear pruebas unitarias de formato y estabilidad de la URL pública, de ausencia de rutas físicas internas y de correspondencia con los recursos de imagen en `app/backend/tests/RealtorApiTests/Infrastructure/PublicImageUrlTests.cs`.

### Implementación

- [X] T020 [US3] Generar y guardar en cada propiedad la URL pública `/assets/properties/{fileName}` sin almacenar rutas físicas internas en `app/backend/src/RealtorApi/Infrastructure/Persistence/DatabaseSeeder.cs`.

---

## Fase 4: Verificación final

**Propósito**: comprobar las validaciones aprobadas para el backend y los recursos de
esta iniciativa, sin añadir comportamientos ni infraestructura de pruebas.

- [X] T021 Ejecutar y verificar la compilación final del backend con `dotnet build app/backend/src/RealtorApi/RealtorApi.csproj`.
- [X] T022 Ejecutar y verificar las pruebas unitarias de la iniciativa con `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`.
- [X] T023 Publicar en un directorio temporal y verificar que el manifiesto, los JSON y las imágenes conservan las rutas de ejecución requeridas con `dotnet publish app/backend/src/RealtorApi/RealtorApi.csproj -c Release -o <directorio-temporal>`.

## Dependencias y orden lógico

Las relaciones siguientes describen prerrequisitos técnicos:

```text
T005/T006/T007/T008/T009 -> T011 -> T012 (el modelo debe compilar antes de generar la migración)
T009/T010 -> T013 (el seeder requiere el contexto y las fuentes del manifiesto)
T005 -> T014 (la extensión requiere EF Core)
T009/T012/T013/T014 -> T015 (el arranque configura persistencia y ejecuta la migración)
T010 -> T016/T017; T005 -> T017 (fuentes disponibles antes de probar y configurar su empaquetado)
T015/T017 -> T018 (el middleware expone los recursos empaquetados)
T013/T018 -> T019 -> T020 (la URL guardada corresponde a recursos públicos disponibles)
T015/T017/T018/T020 -> T021/T022/T023
```

- **US1 (P1)**: sus pruebas verifican modelo, integridad, carga e idempotencia. T010
  proporciona manifiesto y fuentes; T011–T015 completan compilación previa, migración y arranque.
- **US2 (P2)**: depende de T010 porque T017 modifica el mismo
  `app/backend/src/RealtorApi/RealtorApi.csproj` que configura las dependencias, y
  necesita los recursos declarados. T018 configura su entrega pública.
- **US3 (P3)**: depende de T013 y T018 para validar que el valor guardado corresponde
  a una imagen disponible en la ruta pública.
- **Verificación final**: T021, T022 y T023 validan las tres historias en conjunto.

## Oportunidades de paralelismo

- Las configuraciones de `Property` y `PropertyStatus` (T007 y T008) pueden prepararse
  en paralelo después de T006, porque editan archivos distintos.
- La prueba de empaquetado T016 y la configuración del proyecto T017 pueden prepararse
  en paralelo una vez disponible la fuente de datos T010; modifican archivos distintos.
- Las verificaciones finales son validaciones distintas; no se marca paralelismo entre
  ellas porque build, test y publish pueden compartir salidas de compilación.
- No se declara paralelismo entre historias: el empaquetado de US2 comparte el archivo
  de proyecto con dependencias de US1, y US3 requiere la carga de US1 y los recursos
  servidos por US2.

## Estrategia MVP-first e incremental

Como estrategia de entrega —no como descripción de la ejecución pasada— el MVP es US1:
modelo, persistencia, migración única y carga automática confiable. US2 aporta después la
disponibilidad reproducible de fuentes e imágenes en build y publish; US3 completa la
referencia y el servicio público de imágenes. Esta estrategia no altera el alcance aprobado de la iniciativa.
