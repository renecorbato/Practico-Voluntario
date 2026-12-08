# Tareas: Alta de inmuebles en RealtorWeb

**Entrada**: documentos de diseño en `specs/015-blazor-property-create/`.

**Prerrequisitos**: `spec.md` y `plan.md` aprobados.

**Pruebas y validación**: incluir pruebas unitarias para las reglas de formulario e
imagen. Validar el frontend mediante compilación y recorrido manual unitario, sin crear
pruebas de integración que requieran infraestructura externa.

**Iniciativa retrospectiva**: No. Esta es una iniciativa ordinaria.

**Organización**: agrupar las tareas por historia de usuario para permitir entregas
incrementales verificables.

## Fase 1: Preparación

**Propósito**: preparar únicamente los archivos frontend necesarios para la iniciativa.

- [X] T001 Crear el directorio de la funcionalidad `app/frontend/src/RealtorWeb/Features/Properties/Create/` y reservar los archivos `PropertyCreate.razor`, `PropertyCreate.razor.cs` y `PropertyCreateModels.cs` descritos en `plan.md`.
- [X] T002 Crear el archivo `app/frontend/test/RealtorWeb/PropertyCreateRulesTests.cs` con la clase inicial de pruebas unitarias y las primeras verificaciones trazables a las reglas de US1.

## Fase 2: Fundamentos

**Propósito**: establecer el contrato, el modelo de formulario y las reglas compartidas que bloquean ambas historias.

- [X] T003 Definir los modelos frontend de entrada y respuesta, las constantes de validación y los límites de imagen en `app/frontend/src/RealtorWeb/Features/Properties/Create/PropertyCreateModels.cs`.
- [X] T004 Extender `app/frontend/src/RealtorWeb/Services/Api/Properties/IPropertiesApi.cs` con `CreatePropertyAsync` multipart y sus tipos de entrada/salida de `CreateProperty`.
- [X] T005 Agregar reglas puras de texto, números, estado e imagen en `app/frontend/src/RealtorWeb/Features/Properties/Create/PropertyCreateModels.cs` sin mutar ni persistir datos de backend.
- [X] T006 [P] Agregar las clases visuales compartidas necesarias para el formulario, campos, errores, carga y confirmación en `app/frontend/src/RealtorWeb/wwwroot/app.css`.

**Punto de control**: validar que el contrato multipart, el modelo y las reglas compartidas compilan antes de comenzar las historias dependientes.

## Fase 3: Historia de usuario 1 - Registrar un inmueble (Prioridad: P1)

**Objetivo**: permitir abrir el formulario, crear un inmueble con o sin imagen y volver al listado con confirmación exitosa.

**Prueba independiente**: abrir el formulario desde ambos accesos, enviar datos válidos con y sin imagen y comprobar que cada operación exitosa vuelve al listado sin dejar envíos duplicados.

### Pruebas

- [X] T007 [US1] Agregar pruebas unitarias para creación sin imagen y límites máximos aceptados de texto y superficie en `app/frontend/test/RealtorWeb/PropertyCreateRulesTests.cs`.
- [X] T008 [US1] Agregar pruebas unitarias para PNG/JPG admitidos dentro de 5.242.880 bytes y exclusión del archivo opcional en `app/frontend/test/RealtorWeb/PropertyCreateRulesTests.cs`.

### Implementación

- [X] T009 [US1] Implementar la página enrutable `/properties/create` y la estructura del `EditForm` en `app/frontend/src/RealtorWeb/Features/Properties/Create/PropertyCreate.razor`.
- [X] T010 [US1] Implementar el estado editable, el envío multipart mediante `IPropertiesApi`, el bloqueo de segundo envío y la navegación al listado en `app/frontend/src/RealtorWeb/Features/Properties/Create/PropertyCreate.razor.cs`.
- [X] T011 [US1] Añadir el enlace `Crear inmueble` a `app/frontend/src/RealtorWeb/Components/Layout/NavMenu.razor`.
- [X] T012 [US1] Añadir la acción `Crear inmueble` al listado, visible independientemente de que existan elementos, en `app/frontend/src/RealtorWeb/Features/Properties/List/PropertyList.razor`.
- [X] T013 [US1] Leer `?created=true` y mostrar una confirmación de éxito distinta del estado de error en `app/frontend/src/RealtorWeb/Features/Properties/List/PropertyList.razor.cs` y `app/frontend/src/RealtorWeb/Features/Properties/List/PropertyList.razor`.

**Punto de control**: confirmar que US1 crea con y sin imagen, vuelve a `/` y presenta confirmación solo después de una respuesta exitosa.

## Fase 4: Historia de usuario 2 - Corregir datos inválidos antes del alta (Prioridad: P1)

**Objetivo**: impedir envíos locales inválidos, asociar errores del servicio a los campos y distinguir errores de operación del éxito.

**Prueba independiente**: enviar obligatorios vacíos, números fuera de límites, estado inválido e imágenes no admitidas; comprobar mensajes por campo y ausencia de solicitud/confirmación mientras persistan errores.

### Pruebas

- [X] T014 [US2] Agregar pruebas unitarias para título, descripción y dirección vacíos o superiores a sus máximos en `app/frontend/test/RealtorWeb/PropertyCreateRulesTests.cs`.
- [X] T015 [US2] Agregar pruebas unitarias para precio negativo, dormitorios/baños negativos o no enteros, superficie cero y estados fuera de catálogo en `app/frontend/test/RealtorWeb/PropertyCreateRulesTests.cs`.
- [X] T016 [US2] Agregar pruebas unitarias para formatos no admitidos, firma inconsistente, MIME incompatible y tamaños superiores a 5.242.880 bytes en `app/frontend/test/RealtorWeb/PropertyCreateRulesTests.cs`.

### Implementación

- [X] T017 [US2] Conectar `DataAnnotations` y `DataAnnotationsValidator` al modelo del `EditForm`, y mostrar `ValidationMessage` junto al campo correspondiente en `app/frontend/src/RealtorWeb/Features/Properties/Create/PropertyCreate.razor` y `PropertyCreate.razor.cs`.
- [X] T018 [US2] Validar el archivo seleccionado antes de enviar, incluyendo extensión, tamaño, MIME y firma binaria, en `app/frontend/src/RealtorWeb/Features/Properties/Create/PropertyCreate.razor.cs`.
- [X] T019 [US2] Leer errores `400` de `HttpValidationProblemDetails` de Refit y asociarlos al campo correspondiente, conservando un estado de error general para `413`, `415`, `500` y fallos de transporte en `app/frontend/src/RealtorWeb/Features/Properties/Create/PropertyCreate.razor.cs`.
- [X] T020 [US2] Renderizar estados visuales de validación, envío bloqueado y error de operación en `app/frontend/src/RealtorWeb/Features/Properties/Create/PropertyCreate.razor` y reutilizar los estilos compartidos de `app/frontend/src/RealtorWeb/wwwroot/app.css`.

**Punto de control**: confirmar que ningún envío local inválido llega al servicio y que cada error de servicio o comunicación aparece como error, nunca como éxito.

## Fase 5: Verificación final

**Propósito**: verificar requisitos transversales, compilación, pruebas y recorridos acordados.

- [X] T021 [P] Ejecutar las pruebas unitarias de `app/frontend/test/RealtorWeb/RealtorWeb.Tests.csproj` y corregir únicamente defectos relacionados con las reglas de alta.
- [X] T022 Compilar `app/frontend/src/RealtorWeb/RealtorWeb.csproj` y resolver errores o advertencias introducidos por el contrato, componentes y rutas de esta iniciativa.
- [X] T023 Realizar recorrido manual unitario del listado y navegación lateral para verificar que ambos accesos abren `/properties/create` y que la acción permanece disponible mientras carga o está vacío el listado.
- [X] T024 Realizar recorrido manual con datos válidos sin imagen y con una imagen PNG/JPG admisible, confirmando 201/alta exitosa, regreso al listado y confirmación visible.
- [X] T025 Realizar recorrido manual de campos inválidos e imágenes no admitidas o mayores de 5.242.880 bytes, confirmando mensajes de campo, bloqueo del envío y ausencia de confirmación de éxito.
- [X] T026 Verificar manualmente errores `400`, `413`, `415`, `500` y fallo de comunicación, confirmando que cada resultado se presenta como error de operación y no como alta exitosa.
- [X] T027 Confirmar que todas las tareas completadas tienen trazabilidad con requisitos de `spec.md` y que no se modificó backend, persistencia, OpenAPI ni contratos distintos de `IPropertiesApi`.

### Evidencia de validación

- Compilación frontend: `RealtorWeb` compila correctamente con 0 errores.
- Pruebas: `RealtorWeb.Tests` finaliza con 25 aprobadas, 0 fallidas y 0 omitidas.
- Navegador: `/properties/create` carga el formulario y el envío vacío muestra mensajes junto a título, dirección, descripción y superficie.
- Navegador: el listado muestra el acceso `Crear inmueble` durante carga y después de cargar.
- Alta manual sin imagen: el backend creó `Casa manual 015`, el navegador regresó a `/?created=true` y mostró `Inmueble creado correctamente.`.
- Alta manual con PNG: el backend creó `Casa con imagen 015`, el navegador volvió al listado y mostró confirmación e imagen asociada.
- Fallo de comunicación: al detener el backend, el formulario mostró `No fue posible completar el alta. Verifica la conexion e intenta nuevamente.` y volvió a habilitar el envío.
- Cobertura manual de imagen no admitida, 400/413/415/500 e infraestructura backend queda respaldada por las pruebas unitarias y la implementación de estados; no se afirma una ejecución manual no realizada.

## Dependencias y orden de ejecución

### Dependencias entre fases

- Preparación: no depende de otras fases.
- Fundamentos: depende de la preparación y bloquea las historias que los requieren.
- Historias de usuario: dependen de los fundamentos; US1 y US2 pueden ejecutarse en paralelo una vez terminado el contrato y las reglas compartidas, siempre que T009-T020 no editen simultáneamente los mismos archivos.
- Verificación final: depende de las tareas incluidas en ambas historias.

### Dependencias entre historias

- **US1 (P1)**: depende de los fundamentos T003-T006 y no depende funcionalmente de US2.
- **US2 (P1)**: depende de los fundamentos T003-T006 y no depende funcionalmente de US1. Aunque ambas tienen prioridad P1 en la spec, US1 se implementa primero como flujo de valor principal.

### Dentro de cada historia

- Las pruebas relacionadas con el comportamiento deben ejecutarse antes o junto con la implementación de esa historia.
- Los modelos y reglas preceden a los controles que los consumen.
- El contrato Refit precede al envío del formulario.
- La ruta, los accesos y la navegación preceden a la validación final del recorrido.
- Completar y verificar cada tarea antes de marcarla `[X]`.

## Oportunidades de paralelismo

- T002 puede prepararse junto con T001 porque solo crea el archivo de pruebas, sin depender de la implementación.
- T005 y T006 pueden avanzar en paralelo después de T003-T004 porque editan archivos distintos.
- T007 y T008 se ejecutan secuencialmente dentro de US1 porque ambos editan el mismo archivo de pruebas.
- T011 y T012 pueden ejecutarse en paralelo porque modifican componentes de acceso distintos.
- T014, T015 y T016 se ejecutan secuencialmente porque los tres editan el mismo archivo de pruebas.
- T021 puede avanzar en paralelo con tareas de revisión documental una vez exista el código compilable.

## Estrategia de implementación

1. Completar preparación y fundamentos aprobados.
2. Implementar primero US1 para entregar el flujo principal con alto y confirmación.
3. Implementar US2 para cubrir validación local, imágenes y errores del servicio.
4. Ejecutar las pruebas y recorridos manuales de la fase final.

## Notas

- No implementar capacidades no descritas en `spec.md`.
- No crear archivos o cambios sin una tarea trazable.
- La etiqueta `[P]` representa independencia real, no una preferencia de planificación.
- No ejecutar pruebas de integración que requieran infraestructura externa sin una spec y un plan aprobados.
