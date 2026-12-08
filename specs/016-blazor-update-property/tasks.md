# Tareas: Actualización de inmuebles en RealtorWeb

**Entrada**: documentos de diseño en `specs/016-blazor-update-property/`.

**Prerrequisitos**: `spec.md` y `plan.md`.

**Tipo de iniciativa**: Ordinaria; no es retrospectiva.

**Alcance de estas tareas**: implementar la experiencia Blazor y consumir las
operaciones existentes. No modificar el backend, persistencia, contratos backend,
dependencias ni proyectos; no editar atributos que no pertenezcan a
`UpdateProperty`.

**Pruebas y validación**: limitar las pruebas automatizadas a pruebas unitarias xUnit
en `app/frontend/test/RealtorWeb/RealtorWeb.Tests.csproj`, conforme a la constitución
y al plan. Cubrir reglas puras, identificadores, imagen, errores y estados comprobables
sin infraestructura externa. No planificar pruebas de integración, navegador ni
validación manual.

**Organización**: tareas agrupadas por historia de usuario, con prioridad y trazabilidad
a los requisitos funcionales (RF), criterios de éxito (CE) y decisiones de
`specs/016-blazor-update-property/plan.md`.

## Fase 1: Preparación

**Propósito**: confirmar los proyectos y puntos de integración existentes sin crear
proyectos ni añadir dependencias.

- [X] T001 Confirmar en `app/frontend/src/RealtorWeb/RealtorWeb.csproj` y
  `app/frontend/test/RealtorWeb/RealtorWeb.Tests.csproj` los proyectos previstos por el
  plan, y localizar en `app/frontend/src/RealtorWeb/Services/Api/Properties/IPropertiesApi.cs`
  el cliente Refit existente; mantener el stack y las dependencias actuales y usar
  explícitamente la ruta `specs/016-blazor-update-property/` sin inferir otra iniciativa
  desde metadatos locales; trazabilidad: entrada de la iniciativa y alcance del plan.

## Fase 2: Fundamentos

**Propósito**: no hay infraestructura nueva que bloquee todas las historias; el cliente
Refit, el proyecto Blazor, el proyecto xUnit y el detalle existente son parte de la
solución actual. Los cambios compartidos se asignan a la historia que los requiere.

## Fase 3: Historia de usuario 1 — Editar un inmueble (Prioridad: P1)

**Objetivo**: permitir iniciar la edición desde una tarjeta, cargar los datos actuales,
actualizar solo los campos del contrato existente y volver al detalle con confirmación.

**Prueba independiente**: seleccionar «Editar» en una tarjeta, comprobar que la ruta
identifica ese inmueble y que sus datos actuales preceden al formulario; guardar datos
válidos tanto sin imagen nueva como con una imagen admitida; confirmar actualización,
conservación o reemplazo de imagen y retorno al detalle con aviso destacado. La
validación automatizada se limita a pruebas unitarias y compilación, según el plan.

### Pruebas

- [X] T002 [P] [US1] Añadir en
  `app/frontend/test/RealtorWeb/PropertyUpdateRulesTests.cs` pruebas unitarias para la
  conversión de datos del detalle al modelo editable, la aceptación de un identificador
  válido, el resultado de omitir la imagen nueva y el estado de éxito que permite volver
  al detalle; trazabilidad: RF-002–RF-005, RF-012, RF-018, RF-019, CE-001, CE-005 y
  CE-008.

### Implementación

- [X] T003 [P] [US1] Añadir en
  `app/frontend/src/RealtorWeb/Features/Properties/List/PropertyCard.razor` la acción
  «Editar» que navega a `/properties/{id}/edit` usando el identificador de la tarjeta;
  trazabilidad: RF-001.
- [X] T004 [P] [US1] Extender
  `app/frontend/src/RealtorWeb/Services/Api/Properties/IPropertiesApi.cs` con la
  operación Refit `PUT /api/properties/{id:guid}` multipart conforme a
  `UpdatePropertyRequest` en `app/backend/src/RealtorApi/wwwroot/openapi/v1.json`;
  transmitir únicamente título, descripción, dirección, precio, estado e imagen
  opcional, omitiendo por completo la parte de imagen si no se seleccionó archivo;
  trazabilidad: RF-004, RF-005, RF-012 y RF-013.
- [X] T005 [US1] Crear
  `app/frontend/src/RealtorWeb/Features/Properties/Update/PropertyUpdateModels.cs` con
  el modelo transitorio de edición y la representación de datos cargados; limitar los
  campos editables a título, descripción, dirección, precio y estado, más el archivo
  nuevo opcional; trazabilidad: RF-003–RF-005, RF-012 y decisión «Contrato y límites de
  datos» del plan.
- [X] T006 [US1] Crear
  `app/frontend/src/RealtorWeb/Features/Properties/Update/PropertyUpdate.razor` y
  `app/frontend/src/RealtorWeb/Features/Properties/Update/PropertyUpdate.razor.cs` con
  la ruta `/properties/{id}/edit`, validación del identificador y carga del detalle
  mediante `GetPropertyByIdAsync`; mostrar carga y error/no encontrado sin formulario
  cuando corresponda, y poblar el formulario solo después de recibir los valores
  actuales; trazar a RF-002, RF-003, RF-019 y CE-008.
- [X] T007 [US1] Completar en
  `app/frontend/src/RealtorWeb/Features/Properties/Update/PropertyUpdate.razor` y
  `app/frontend/src/RealtorWeb/Features/Properties/Update/PropertyUpdate.razor.cs` el
  envío exitoso con los campos permitidos y la imagen opcional, conservando la imagen
  actual al omitir el archivo; cancelar o invalidar cargas obsoletas al abandonar la
  página y no navegar después de una salida del usuario; trazabilidad: RF-004–RF-006,
  RF-012, RF-013, CE-001, CE-002 y caso límite de navegación del plan.
- [X] T008 [US1] En
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor` y
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor.cs`,
  reconocer la indicación de éxito posterior a la actualización, volver a cargar el
  detalle y presentar allí un aviso destacado únicamente tras una actualización
  confirmada; trazabilidad: RF-018 y CE-005.
- [X] T009 [US1] Añadir en
  `app/frontend/src/RealtorWeb/wwwroot/app.css` los estilos propios necesarios para la
  acción de edición, el formulario y el aviso destacado, coherentes con el diseño
  existente y sin estilos inline ni frameworks CSS; trazabilidad: RF-001 y RF-018.
- [X] T010 [US1] Ejecutar las pruebas unitarias de
  `app/frontend/test/RealtorWeb/RealtorWeb.Tests.csproj` y compilar
  `app/frontend/src/RealtorWeb/RealtorWeb.csproj`; resolver fallos introducidos por la
  historia y comprobar que la interfaz Refit coincide con el contrato OpenAPI citado
  en `app/backend/src/RealtorApi/wwwroot/openapi/v1.json`; validación de RF-001–RF-005,
  RF-012, RF-013, RF-018, RF-019 y CE-001, CE-002, CE-005, CE-008.

**Punto de control**: validar el flujo exitoso, la carga de los datos antes de editar,
el límite de campos del contrato y el retorno al detalle. No considerar el guardado
exitoso hasta recibir la respuesta confirmatoria del servicio.

## Fase 4: Historia de usuario 2 — Corregir datos inválidos (Prioridad: P1)

**Objetivo**: detectar errores locales y del servicio, asociarlos a campos cuando sea
posible y preservar el contenido del formulario ante cualquier fallo.

**Prueba independiente**: intentar guardar datos obligatorios ausentes, longitudes
superiores a los máximos, precio no positivo, estado no permitido e imágenes vacías,
inválidas o demasiado grandes; verificar que no se envía la operación ante errores
locales. Ante errores de servicio o comunicación, comprobar mensajes de error, ausencia
de confirmación de éxito y conservación de los valores ingresados. Las pruebas
automatizadas se limitan a unidades, según el plan.

### Pruebas

- [X] T011 [US2] Ampliar
  `app/frontend/test/RealtorWeb/PropertyUpdateRulesTests.cs` con pruebas unitarias de
  campos obligatorios, límites inclusivos de 160/1.200/240 caracteres, precio mayor
  que cero, estados `Available`/`Rented`/`Maintenance`, tamaño inclusivo de
  5.242.880 bytes y extensiones/firmas PNG y JPG/JPEG; incluir archivo vacío, firma
  incompatible y exceso de tamaño como casos inválidos, y comprobar la traducción pura
  de errores de servicio a campos/mensajes y la conservación de la entrada tras un
  fallo; trazabilidad: RF-006–RF-016, CE-003, CE-004 y CE-006.

### Implementación

- [X] T012 [US2] Implementar en
  `app/frontend/src/RealtorWeb/Features/Properties/Update/PropertyUpdateModels.cs` las
  reglas puras de validación de texto, precio, estado y archivo, con máximos inclusivos
  y comprobación de extensión, firma y tamaño; omitir la imagen cuando no se elija
  reemplazo; trazabilidad: RF-007–RF-014, CE-001–CE-004 y decisiones «Validación local
  e imagen» del plan.
- [X] T013 [US2] Actualizar
  `app/frontend/src/RealtorWeb/Features/Properties/Update/PropertyUpdate.razor` y
  `app/frontend/src/RealtorWeb/Features/Properties/Update/PropertyUpdate.razor.cs` para
  mostrar errores junto a sus campos, impedir el envío con errores locales, mapear los
  errores de validación del servicio a campos cuando sean identificables y mostrar
  mensajes comprensibles para 404, 413, 415, 500, fallos de transporte e inesperados;
  mantener intactos el modelo y el archivo seleccionados ante el fallo y no mostrar
  éxito; trazabilidad: RF-006, RF-014–RF-016, RF-019, CE-003, CE-004, CE-006 y CE-008.
- [X] T014 [US2] Añadir en
  `app/frontend/src/RealtorWeb/wwwroot/app.css` estilos para errores de campo y avisos
  de fallo que los distingan visualmente del éxito y mantengan legibilidad; trazabilidad:
  RF-014–RF-016 y CE-003, CE-004, CE-006.
- [X] T015 [US2] Ejecutar las pruebas unitarias de
  `app/frontend/test/RealtorWeb/RealtorWeb.Tests.csproj` y compilar
  `app/frontend/src/RealtorWeb/RealtorWeb.csproj`; comprobar las fronteras inclusivas,
  las firmas y los errores locales y de servicio representables mediante pruebas
  unitarias, sin añadir pruebas de integración, navegador o manuales; validación de
  RF-006–RF-016, RF-019 y CE-001–CE-004, CE-006, CE-008.

**Punto de control**: los errores locales deben impedir la solicitud; los errores del
servicio deben permanecer diferenciados del éxito y conservar la entrada del usuario.

## Fase 5: Historia de usuario 3 — Evitar guardados duplicados (Prioridad: P2)

**Objetivo**: impedir envíos repetidos mientras una actualización está en curso y
mostrar el estado visual de guardado.

**Prueba independiente**: con una actualización pendiente, intentar activar guardar
varias veces y verificar en pruebas unitarias de la guarda de estado que solo se admite
una solicitud y que la interfaz refleja el guardado en curso.

### Pruebas

- [X] T016 [US3] Añadir a
  `app/frontend/test/RealtorWeb/PropertyUpdateRulesTests.cs` pruebas unitarias del
  estado de envío que comprueben que una segunda activación durante una operación
  pendiente se rechaza, que la transición de carga termina al completar o fallar y que
  una operación obsoleta por abandono no habilita navegación ni confirmación de éxito;
  trazabilidad: RF-017, RF-020, CE-007 y CE-009.

### Implementación

- [X] T017 [US3] Proteger en
  `app/frontend/src/RealtorWeb/Features/Properties/Update/PropertyUpdate.razor.cs` el
  envío con una guarda de estado comprobable mediante pruebas unitarias en
  `app/frontend/src/RealtorWeb/Features/Properties/Update/PropertyUpdateModels.cs`, y
  reflejarlo en
  `app/frontend/src/RealtorWeb/Features/Properties/Update/PropertyUpdate.razor` con
  indicador visual y acción de guardar deshabilitada/rechazada durante el proceso;
  asegurar que la guarda se libera al terminar correctamente o con error; trazabilidad:
  RF-017, CE-007 y decisión «Guardado, concurrencia y confirmación» del plan.
  Complementar en el mismo componente la invalidación de carga y guardado al abandonar
  la página, evitando navegación o confirmación tardía; trazabilidad: RF-020 y CE-009.
- [X] T018 [US3] Ejecutar las pruebas unitarias de
  `app/frontend/test/RealtorWeb/RealtorWeb.Tests.csproj` y compilar
  `app/frontend/src/RealtorWeb/RealtorWeb.csproj`; verificar que el estado de guardado
  se activa y libera y que una segunda activación no produce otra llamada; validación
  de RF-017 y CE-007.

**Punto de control**: una operación pendiente debe impedir un segundo envío y mostrar
un estado de guardado hasta que la llamada concluya.

## Fase 6: Pulido y verificación transversal

**Propósito**: confirmar la cobertura documental y ejecutar las verificaciones
finales permitidas para el alcance aprobado.

- [X] T019 Ejecutar `dotnet test app/frontend/test/RealtorWeb/RealtorWeb.Tests.csproj`
  y `dotnet build app/frontend/src/RealtorWeb/RealtorWeb.csproj`; registrar y corregir
  los fallos atribuibles a los cambios de esta iniciativa sin ampliar el alcance.
- [X] T020 Revisar
  `specs/016-blazor-update-property/tasks.md` contra
  `specs/016-blazor-update-property/spec.md` y
  `specs/016-blazor-update-property/plan.md`; confirmar cobertura de RF-001–RF-020 y
  CE-001–CE-009, rutas concretas, ausencia de cambios backend y cumplimiento del
  formato de tareas. Confirmar explícitamente que la ruta utilizada es
  `specs/016-blazor-update-property/` y no una carpeta detectada por metadatos previos.

## Dependencias y orden de ejecución

### Dependencias entre fases

- Preparación: T001; no depende de otras tareas.
- Fundamentos: no contiene tareas; no hay prerrequisitos transversales adicionales.
- US1: T002, T003 y T004 son tareas paralelizables e independientes. T005 depende de
  T002; T006 depende de T004 y T005; T007 depende de T004 y T006; T008 depende de T007;
  T009 depende de T003, T006 y T008; T010 depende de T002–T009.
- US2: depende de completar US1. T011 precede a T012; T012 y T013 requieren T006/T007,
  y T013 debe integrar las reglas de T012. T014 depende de T013; T015 depende de
  T011–T014.
- US3: depende de completar US2. T016 precede a T017; T017 depende de T006/T007 y
  actualiza la misma página; T018 depende de T016 y T017.
- Pulido: T019 depende de T010, T015 y T018; T020 depende de T019.

### Dependencias entre historias

- **US1 (P1)**: ninguna; establece la página y el flujo de actualización.
- **US2 (P1)**: depende de US1 porque añade validación y manejo de errores a la página y
  modelo creados por esa historia.
- **US3 (P2)**: depende de US2 porque añade la guarda de envío sobre el flujo de
  guardado ya validado y sus estados de error.

### Oportunidades de paralelismo

- **US1**: ejecutar T002, T003 y T004 en paralelo; afectan respectivamente el archivo
  de pruebas, la tarjeta y la interfaz Refit. Después, T005 y los pasos de página,
  detalle y estilos siguen las dependencias indicadas.
- **US2**: sus tareas se ejecutan en secuencia: T011 prepara las pruebas antes de
  T012–T014, que actualizan sucesivamente reglas, página y estilos.
- **US3**: no hay paralelismo interno entre T016 y T017 porque T017 depende del
  comportamiento especificado en las pruebas; ambas historias comparten la página y el
  archivo de pruebas y no se planifican en paralelo entre sí.
- Marcar `[P]` solo en las tareas con archivos distintos y sin dependencia pendiente.

## Estrategia de implementación

1. Confirmar los proyectos existentes, sin añadir paquetes ni infraestructura.
2. Completar US1 como MVP: acceso desde tarjeta, carga, edición conforme al contrato,
   actualización opcional de imagen y confirmación en el detalle.
3. Completar US2 para validar y preservar datos ante fallos.
4. Completar US3 para impedir envíos duplicados.
5. Ejecutar las pruebas unitarias y compilación definidas en el plan y revisar la
   trazabilidad final.

## Trazabilidad resumida

| Requisitos / criterios | Tareas |
|---|---|
| RF-001 | T003, T009 |
| RF-002–RF-005 | T002, T004–T007 |
| RF-006, RF-014–RF-016 | T011–T015 |
| RF-007–RF-013 | T011–T012 |
| RF-017 | T016–T018 |
| RF-018 | T008–T010 |
| RF-019 | T002, T006, T013, T015 |
| RF-020 | T016–T017 |
| CE-001–CE-002 | T002, T004, T007, T010, T012, T015 |
| CE-003–CE-004 | T011–T015 |
| CE-005 | T008–T010 |
| CE-006 | T013–T015 |
| CE-007 | T016–T018 |
| CE-008 | T002, T006, T010, T013, T015 |
| CE-009 | T016–T017 |
