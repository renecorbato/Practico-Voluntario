# Tareas: Detalle de propiedad en Blazor

**Entrada**: documentos de diseño en `specs/012-blazor-property-detail/`.

**Prerrequisitos**: `spec.md` y `plan.md`.

**Pruebas**: El plan reutiliza el proyecto unitario existente
`app/frontend/test/RealtorWeb/` y mantiene la validación manual definida en la spec
para respuestas HTTP y navegación.

**Organización**: Las tareas se agrupan por historia de usuario para permitir entregas
incrementales verificables.

## Formato

`[ID] [P?] [Historia] Descripción`

- [P]: puede ejecutarse en paralelo porque no modifica archivos compartidos dependientes.
- [Historia]: identifica la historia de usuario relacionada.
- Toda tarea incluye una ruta concreta y trazabilidad con `spec.md`.

## Fase 1: Preparación

**Propósito**: preparar los contratos frontend y la estructura necesaria para el detalle.

- [X] T001 Verificar que el proyecto `app/frontend/src/RealtorWeb/RealtorWeb.csproj`
  mantiene Refit, Refit.HttpClientFactory y Lucide.Blazor como dependencias del frontend.
- [X] T002 Crear la única representación tipada frontend `PropertyDetailResponse`,
  alineada exactamente con el schema OpenAPI, en
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailModels.cs`.
- [X] T003 [P] Añadir `Guid Id` al contrato del listado
  `PropertyListItem` en
  `app/frontend/src/RealtorWeb/Features/Properties/List/PropertyListModels.cs`.

---

## Fase 2: Fundamentos

**Propósito**: implementar el contrato compartido de consulta y navegación básico.

- [X] T004 Añadir `GetPropertyByIdAsync` a `IPropertiesApi` usando
  `GET /api/properties/{id}` y `PropertyDetailResponse` en
  `app/frontend/src/RealtorWeb/Services/Api/Properties/IPropertiesApi.cs`.
- [X] T005 Crear las clases visuales compartidas necesarias para el detalle en
  `app/frontend/src/RealtorWeb/wwwroot/app.css`, reutilizando tokens existentes y
  sin estilos inline ni valores hardcodeados.
- [X] T006 [P] Crear la ruta mínima `/properties/{Id}` en
  `app/frontend/src/RealtorWeb/Components/Pages/PropertyDetail.razor`.

**Punto de control**: el cliente tipado, el modelo de detalle y la ruta base deben
compilar antes de implementar las historias.

---

## Fase 3: Historia de usuario 1 — Consultar el detalle completo (Prioridad: P1)

**Objetivo**: permitir navegar desde cualquier tarjeta al detalle completo y volver al
listado mediante `/`.

**Prueba independiente**: Abrir una tarjeta desde `/`, pulsar «Ver», comprobar que navega
a `/properties/{id}`, mostrar el contrato completo y volver a `/`.

- [X] T007 [P] [US1] Añadir el botón «Ver» que navegue a `/properties/{Id}` en
  `app/frontend/src/RealtorWeb/Features/Properties/List/PropertyCard.razor`.
- [X] T008 [US1] Implementar la carga inicial tipada y el ciclo de vida del detalle en
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor.cs`.
- [X] T009 [US1] Crear la presentación del detalle con título, descripción, dirección,
  precio, estado, dormitorios, baños y metros cuadrados en
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor`.
- [X] T010 [US1] Conectar la ruta Razor con el corte vertical de detalle en
  `app/frontend/src/RealtorWeb/Components/Pages/PropertyDetail.razor`.
- [X] T011 [US1] Añadir una acción accesible de retorno a `/` con texto «Volver» e
  icono Lucide cuando corresponda en
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor`.
- [X] T012 [US1] Validar manualmente el recorrido listado → detalle → listado y que
  el detalle muestra todos los campos públicos.

**Punto de control**: el flujo principal debe funcionar de forma independiente y cada
tarjeta debe conservar el id recibido del listado.

---

## Fase 4: Historia de usuario 2 — Entender carga y errores (Prioridad: P1)

**Objetivo**: distinguir carga, contenido, propiedad no encontrada y errores generales
sin presentar respuestas obsoletas o incompletas.

**Prueba independiente**: Simular carga, id válido inexistente, id inválido, 400, 500,
red y respuesta incompleta; comprobar estados claros y independientes.

- [X] T013 [P] [US2] Crear el modelo de estado del detalle con carga, contenido,
  no encontrada y error en
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor.cs`.
- [X] T014 [US2] Implementar validación de `Guid`, cancelación de cargas anteriores y
  protección contra respuestas de navegación reemplazada en
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor.cs`.
- [X] T015 [US2] Mapear `ApiException` con status 404 a la presentación específica de
  propiedad no encontrada y los demás errores a error general en
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor.cs`.
- [X] T016 [US2] Renderizar estados explícitos de carga, no encontrada y error usando
  `loading-state`, `error-state` y clases existentes en
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor`.
- [X] T017 [US2] Rechazar respuestas inesperadas o incompletas como detalle válido y
  mostrar el estado de error general en
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor.cs`.
- [X] T018 [US2] Validar manualmente carga, 404, id inválido, 400, 500, red y cambio
  rápido de parámetro sin que una respuesta anterior reemplace el detalle activo.

**Punto de control**: no encontrada debe diferenciarse claramente de todos los fallos
generales y las cargas reemplazadas no deben alterar el detalle activo.

---

## Fase 5: Historia de usuario 3 — Mostrar propiedades con y sin imagen (Prioridad: P2)

**Objetivo**: mantener una presentación estable cuando la propiedad no tenga imagen o
cuando la URL no pueda cargarse.

**Prueba independiente**: Abrir propiedades con URL válida, `imageUrl` nula y URL inválida;
comprobar composición estable y texto alternativo.

- [X] T019 [P] [US3] Renderizar `imageUrl` con texto alternativo basado en el título y
  una representación por defecto para `null` en
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor`.
- [X] T020 [P] [US3] Añadir las clases CSS del marcador y estado de imagen en
  `app/frontend/src/RealtorWeb/wwwroot/app.css`, usando únicamente tokens existentes.
- [X] T021 [US3] Implementar el fallback visual de `onerror` reemplazando la imagen por
  `.property-detail-image-placeholder`, sin estilos inline ni cambios en los demás datos,
  en
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor`.
- [X] T022 [US3] Validar manualmente URLs válidas, `imageUrl` nula y imágenes fallidas en
  desktop, tableta y móvil.

**Punto de control**: la ausencia o indisponibilidad de imagen no debe eliminar datos ni
romper el layout del detalle.

---

## Fase 6: Verificación final

**Propósito**: verificar requisitos transversales, compilación y recorrido completo.

- [X] T023 [P] Revisar que no se añadieron estilos inline, colores hardcodeados,
  frameworks CSS, `HttpClient` directo ni `RestService.For<T>()` en
  `app/frontend/src/RealtorWeb/`.
- [X] T024 [P] Revisar que el listado conserva sus datos y composición existentes y solo
  incorpora navegación «Ver» en
  `app/frontend/src/RealtorWeb/Features/Properties/List/`.
- [X] T025 Verificar accesibilidad y responsive de la ruta de detalle y sus estados en
  `app/frontend/src/RealtorWeb/Features/Properties/Detail/` y
  `app/frontend/src/RealtorWeb/wwwroot/app.css`.
- [X] T026 Compilar el frontend con
  `dotnet build app/frontend/src/RealtorWeb/RealtorWeb.csproj`.
- [X] T027 Ejecutar la validación final de listado → detalle → listado y registrar los
  estados aprobados por las historias US1, US2 y US3.
- [X] T028 Confirmar que todos los cambios realizados están cubiertos por tareas y que
  no se modificaron backend, persistencia, migraciones ni OpenAPI.
- [X] T029 [P] [US1] Agregar pruebas unitarias xUnit para validación de GUID y respuesta
  completa del detalle en `app/frontend/test/RealtorWeb/`.
- [X] T030 [P] [US2] Agregar pruebas unitarias xUnit para estados de carga, 404 y error
  general en `app/frontend/test/RealtorWeb/`.
- [X] T031 [P] [US3] Agregar pruebas unitarias xUnit para `imageUrl` nula, URL presente
  y estado de imagen fallida en `app/frontend/test/RealtorWeb/`.

## Dependencias y orden de ejecución

### Dependencias entre fases

- Preparación: no depende de otras fases.
- Fundamentos: depende de preparación y bloquea las historias.
- Historias de usuario: dependen de fundamentos.
- Verificación final: depende de todas las historias incluidas.

### Dependencias entre historias

- US1: requiere T001-T006 y el modelo `PropertyListItem` con `Id`.
- US2: puede implementarse después de T008 y reutiliza la ruta y el contrato de US1.
- US3: puede implementarse después de T009 y reutiliza el layout de US1.

### Dentro de cada historia

- Los modelos y el cliente preceden a la UI que los consume.
- La ruta se crea antes de delegar al corte de presentación.
- Las pruebas manuales siguen a las tareas de implementación.
- Ningún componente contiene persistencia ni reglas de negocio backend.

## Oportunidades de paralelismo

- T003 puede ejecutarse con T002.
- T006 puede ejecutarse con T005 después de confirmar el contrato base.
- T007 puede avanzar en paralelo con las tareas de detalle dentro de US1.
- T013, T019 y T020 representan preparaciones independientes entre historias.
- Las revisiones T023 y T024 pueden ejecutarse en paralelo durante la verificación final.
- T029-T031 pueden ejecutarse en paralelo una vez existan las funciones puras que verifican.

## Estrategia de implementación

1. Completar preparación y fundamentos.
2. Implementar US1 y validar el recorrido principal.
3. Implementar US2 y validar todos los estados de error.
4. Implementar US3 y validar imágenes válidas, nulas y fallidas.
5. Ejecutar compilación y validación final de responsive y navegación.
6. Ejecutar las pruebas unitarias xUnit de `app/frontend/test/RealtorWeb/`.

## Notas

- No implementar capacidades fuera de `spec.md`.
- No crear archivos o cambios sin una tarea trazable.
- La etiqueta [P] representa independencia real, no una preferencia de planificación.
- Esta iniciativa no modifica backend ni requiere migraciones ni pruebas de integración.
