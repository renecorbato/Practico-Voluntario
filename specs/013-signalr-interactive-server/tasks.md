# Tareas: Interactividad de servidor en Blazor

**Entrada**: documentos de diseño en `specs/013-signalr-interactive-server/`.

**Prerrequisitos**: `spec.md` y `plan.md`.

**Pruebas**: La activación del circuito, la entrega de eventos, la ausencia de recarga y
el número de solicitudes de reintento se validan manualmente en navegador porque no son
verificables únicamente mediante pruebas unitarias. Esta excepción está justificada en
`spec.md` y `plan.md` y solo se ejecutará cuando la spec esté aprobada. La compilación y
el proyecto unitario xUnit existente se ejecutan como regresión; no se añade
infraestructura de pruebas de integración.

**Organización**: tareas agrupadas por historia de usuario y ordenadas por prioridad.

## Formato

`[ID] [P?] [Historia] Descripción con ruta concreta`

- [P]: tarea paralelizable que no depende de otra ni modifica archivos compartidos.
- [Historia]: historia de usuario de `spec.md`; no se usa en preparación ni fundamentos.
- Las validaciones manuales indican los pasos y el comportamiento que se debe confirmar.

## Fase 1: Preparación

**Propósito**: comprobar que la infraestructura existente permite activar interactividad
en páginas Razor.

- [X] T001 Confirmar que `Program.cs` conserva `AddInteractiveServerComponents()` y `AddInteractiveServerRenderMode()`, y que `_Imports.razor` importa `Microsoft.AspNetCore.Components.Web.RenderMode` en `app/frontend/src/RealtorWeb/Program.cs` y `app/frontend/src/RealtorWeb/Components/_Imports.razor`.

---

## Fase 2: Historia de usuario 1 — Navegar entre páginas del listado (Prioridad: P1)

**Objetivo**: activar los eventos de paginación sin recargar el documento.

**Prueba independiente**: En `/`, pulsar «Siguiente» y «Anterior»; confirmar que cambian
los resultados y la página mostrada sin recarga completa y que cada botón respeta su
estado deshabilitado en los extremos.

### Implementación

- [X] T002 [US1] Declarar `@rendermode InteractiveServer` en la página host `app/frontend/src/RealtorWeb/Components/Pages/Home.razor`, sin cambiar `PropertyList` ni sus manejadores existentes.

### Validación

- [ ] T003 [US1] Con RealtorApi y RealtorWeb locales, probar una vez «Siguiente» y «Anterior» con al menos dos páginas disponibles, confirmar que cambia la página sin recarga y revisar que cada botón está deshabilitado en su extremo; en el navegador, comprobar `app/frontend/src/RealtorWeb/Components/Pages/Home.razor` y `app/frontend/src/RealtorWeb/Features/Properties/List/PropertyList.razor`.

**Punto de control**: la paginación anterior y siguiente debe responder mediante el
circuito interactivo, sin cambio de su lógica existente.

---

## Fase 3: Historia de usuario 2 — Volver al listado desde el detalle (Prioridad: P1)

**Objetivo**: activar el control de retorno del detalle en los estados cargado, no
encontrado y error.

**Prueba independiente**: Abrir un detalle existente, un id inexistente y un caso de
error recuperable; en cada estado, pulsar «Volver al listado» y comprobar navegación a
`/`.

### Implementación

- [X] T004 [US2] Declarar `@rendermode InteractiveServer` en `app/frontend/src/RealtorWeb/Components/Pages/PropertyDetail.razor`, sin modificar `PropertyDetailView` ni su lógica existente.

### Validación

- [ ] T005 [US2] Probar por separado el retorno al listado desde los estados cargado, no encontrado y error; confirmar que cada pulsación lleva a `/`. Inspeccionar sin modificar `app/frontend/src/RealtorWeb/Components/Pages/PropertyDetail.razor` y `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor`.

**Punto de control**: el control de retorno debe navegar a `/` en los tres estados sin
alterar el contrato ni el cliente Refit.

---

## Fase 4: Historia de usuario 3 — Reintentar cargas fallidas (Prioridad: P2)

**Objetivo**: hacer ejecutables los manejadores existentes de «Reintentar» en listado y
detalle mediante la interactividad de las páginas host.

**Prueba independiente**: Provocar un fallo temporal de acceso a RealtorApi, pulsar
«Reintentar» en listado y detalle, y confirmar que se repite la carga; restaurar después
el acceso al servicio.

- [ ] T006 [US3] Provocar un fallo controlado en el listado, pulsar «Reintentar» una vez y comprobar en el panel de red que se genera exactamente una nueva solicitud para la página actual; inspeccionar sin modificar `app/frontend/src/RealtorWeb/Features/Properties/List/PropertyList.razor` y `app/frontend/src/RealtorWeb/Features/Properties/List/PropertyList.razor.cs`.
- [ ] T007 [US3] Provocar un fallo controlado en el detalle, pulsar «Reintentar» una vez y comprobar en el panel de red que se genera exactamente una nueva solicitud para el id activo; inspeccionar sin modificar `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor` y `app/frontend/src/RealtorWeb/Features/Properties/Detail/PropertyDetailView.razor.cs`.

**Punto de control**: cada pulsación debe volver a ejecutar la carga correspondiente y
mostrar el resultado o estado de error vigente.

---

## Fase 5: Verificación final

**Propósito**: confirmar alcance granular, compilación y regresión.

- [X] T008 Confirmar que no se añadió `@rendermode` a `app/frontend/src/RealtorWeb/Components/App.razor`, `app/frontend/src/RealtorWeb/Components/Routes.razor`, `app/frontend/src/RealtorWeb/Components/Pages/Error.razor` ni `app/frontend/src/RealtorWeb/Components/Pages/NotFound.razor`.
- [X] T009 Compilar RealtorWeb con `dotnet build app/frontend/src/RealtorWeb/RealtorWeb.csproj`.
- [X] T010 Ejecutar las pruebas unitarias xUnit existentes con `dotnet test app/frontend/test/RealtorWeb/RealtorWebTests.csproj`.
- [ ] T011 Validar en navegador los recorridos de US1, US2 y US3 y confirmar que paginación y retorno no recargan el documento en `app/frontend/src/RealtorWeb/Components/Pages/Home.razor` y `app/frontend/src/RealtorWeb/Components/Pages/PropertyDetail.razor`.

## Dependencias y orden de ejecución

### Dependencias entre fases

- Preparación: sin dependencias.
- Historias de usuario: dependen de T001; las tareas T002 y T004 son independientes.
- Verificación final: depende de las implementaciones y las validaciones de las tres
  historias.

### Dependencias entre historias

- **US1 (P1)**: depende de T001; no depende de las demás historias.
- **US2 (P1)**: depende de T001; no depende de US1.
- **US3 (P2)**: depende de T002 y T004 porque ambos hosts deben establecer interactividad
  antes de probar los reintentos.

### Dentro de cada historia

- Añadir el modo de renderizado antes de probar sus eventos.
- Mantener intactos los manejadores existentes y las llamadas Refit.
- Confirmar cada comportamiento independientemente antes de la verificación final.

## Oportunidades de paralelismo

- T002 y T004 pueden ejecutarse en paralelo después de T001 porque modifican páginas
  Razor distintas; no llevan `[P]` porque ambas dependen de la comprobación de preparación.
- T003 y T005 pueden validarse independientemente una vez aplicados T002 y T004.
- T006 y T007 pueden validarse en paralelo después de ambas implementaciones, siempre
  que se coordine la disponibilidad del servicio de API.
- T008 puede revisarse en paralelo con la compilación y las pruebas una vez aplicadas
  las dos directivas; no lleva `[P]` porque depende de que termine la implementación.

## Estrategia de implementación

1. Verificar los servicios de renderizado ya registrados.
2. Aplicar los modos por página y probar primero US1 y US2, prioridades P1.
3. Comprobar los reintentos existentes de US3 sin modificar sus manejadores.
4. Confirmar que Error y NotFound siguen en Static SSR.
5. Ejecutar build, pruebas xUnit y recorrido final del navegador.

## Notas

- No implementar capacidades fuera de `spec.md`.
- Mientras la spec permanezca en estado `Borrador`, no iniciar las tareas de
  implementación ni las validaciones manuales de excepción. Esperar la aprobación por
  el flujo correspondiente; no editar manualmente el estado.
- No modificar `Program.cs`, `App.razor`, `Routes.razor`, servicios Refit o code-behind.
- No crear dependencias ni pruebas de integración nuevas.
- Marcar una tarea como completada únicamente después de verificarla.
