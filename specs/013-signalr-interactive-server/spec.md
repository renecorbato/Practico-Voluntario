# Especificación: Interactividad de servidor en Blazor

**Rama**: `013-signalr-interactive-server`

**Creada**: 2026-12-02

**Estado**: En implementación
**Transición del flujo**: Borrador → Aprobada → En implementación → Implementada

**Entrada**: Descripción de la persona solicitante: «Habilitar interactividad de servidor
en las páginas Blazor del frontend RealtorWeb para que los botones de navegación
funcionen.»

## Escenarios de usuario y pruebas

Ordenar los escenarios por prioridad. Cada escenario debe poder probarse de forma
independiente y aportar valor por sí mismo.

### Historia de usuario 1 — Navegar entre páginas del listado (Prioridad: P1)

Como persona usuaria del catálogo inmobiliario, quiero pulsar «Anterior» y «Siguiente»
sin recargar la página para consultar las propiedades siguientes o anteriores de forma
rápida.

**Prioridad**: Es el flujo principal que actualmente no responde porque el componente
de paginación no tiene un circuito interactivo.

**Prueba independiente**: Abrir `/`, pulsar «Siguiente» y comprobar que cambia el número
de página y las propiedades mostradas sin recarga completa; repetir con «Anterior».

**Criterios de aceptación**:

1. **Dado** que existe una página siguiente, **cuando** la persona pulsa «Siguiente»,
   **entonces** se muestra la siguiente página y la navegación termina sin recargar el
   navegador.
2. **Dado** que existe una página anterior, **cuando** la persona pulsa «Anterior»,
   **entonces** se muestra la página anterior y la navegación termina sin recargar el
   navegador.
3. **Dado** que no existe una página anterior o siguiente, **cuando** se renderiza la
   paginación, **entonces** el botón correspondiente permanece deshabilitado.

### Historia de usuario 2 — Volver al listado desde el detalle (Prioridad: P1)

Como persona usuaria que consulta una propiedad, quiero volver al listado desde el
detalle para continuar navegando sin perder el contexto del catálogo.

**Prioridad**: La navegación de retorno es parte del recorrido principal de detalle y
actualmente puede no responder en modo Static SSR.

**Prueba independiente**: Abrir `/properties/{id}`, pulsar «Volver al listado» y
comprobar que se navega a `/`, tanto con detalle cargado como en los estados de error.

**Criterios de aceptación**:

1. **Dado** que el detalle está cargado, **cuando** la persona pulsa «Volver al listado»,
   **entonces** la aplicación navega a `/`.
2. **Dado** que el detalle está en estado no encontrada o error, **cuando** la persona
   pulsa «Volver al listado», **entonces** la aplicación navega a `/`.

### Historia de usuario 3 — Reintentar cargas fallidas (Prioridad: P2)

Como persona usuaria que encuentra un error temporal, quiero pulsar «Reintentar» para
volver a solicitar los datos sin recargar manualmente toda la aplicación.

**Prioridad**: Permite recuperarse de fallos temporales en listado y detalle mediante
los manejadores existentes.

**Prueba independiente**: Provocar un error de carga en listado o detalle, pulsar
«Reintentar» y comprobar que se vuelve a ejecutar la consulta.

**Criterios de aceptación**:

1. **Dado** que el listado está en estado de error, **cuando** la persona pulsa
   «Reintentar», **entonces** se vuelve a ejecutar la carga de la página actual.
2. **Dado** que el detalle está en estado de error, **cuando** la persona pulsa
   «Reintentar», **entonces** se vuelve a ejecutar la carga del identificador activo.

### Casos límite

- La página principal `/` debe ser interactiva porque contiene la paginación.
- La página `/properties/{Id}` debe ser interactiva porque contiene navegación y
  reintento.
- Las páginas `Error` y `NotFound` deben permanecer en Static SSR.
- No se debe habilitar interactividad global en `App.razor` ni en `Routes.razor`.
- Los endpoints, contratos Refit y manejadores existentes no deben cambiar.
- El estado de los botones debe seguir las capacidades calculadas por la paginación.
- Los comandos de navegación deben actualizar la interfaz sin recarga completa del navegador.

## Requisitos

### Requisitos funcionales

- **RF-001**: La página host `Home.razor` DEBE declarar `@rendermode InteractiveServer`
  para activar el modo interactivo de servidor únicamente en el listado.
- **RF-002**: La página host `PropertyDetail.razor` DEBE declarar
  `@rendermode InteractiveServer` para activar el modo interactivo de servidor únicamente
  en el detalle.
- **RF-003**: Los botones «Anterior» y «Siguiente» del listado DEBEN ejecutar sus
  manejadores existentes sin recargar el navegador.
- **RF-004**: El botón «Anterior» DEBE permanecer deshabilitado cuando no exista página
  anterior.
- **RF-005**: El botón «Siguiente» DEBE permanecer deshabilitado cuando no exista página
  siguiente.
- **RF-006**: El control de retorno del detalle DEBE navegar a `/` desde los estados
  cargado, no encontrada y error.
- **RF-007**: El botón «Reintentar» del listado DEBE volver a ejecutar su carga actual.
- **RF-008**: El botón «Reintentar» del detalle DEBE volver a ejecutar la carga del
  identificador activo.
- **RF-009**: Las páginas `Error` y `NotFound` DEBEN permanecer en Static SSR.
- **RF-010**: La interactividad DEBE mantenerse granular y no habilitarse en
  `App.razor` ni en `Routes.razor`.
- **RF-011**: La iniciativa NO DEBE modificar backend, OpenAPI, contratos Refit ni
  code-behind existentes.

### Entidades principales

- **Modo de renderizado**: Configuración de la página host que determina si sus
  componentes pueden recibir eventos interactivos del navegador.
- **Página host interactiva**: Componente de página que contiene controles con
  manejadores `@onclick` y declara el modo interactivo de servidor.
- **Página Static SSR**: Página que no declara un modo interactivo y conserva el
  renderizado estático.

## Criterios de éxito

- **CE-001**: Con al menos dos páginas disponibles, al pulsar una vez «Siguiente» se
  muestra la página siguiente sin recargar el documento.
- **CE-002**: Cuando hay una página anterior disponible, al pulsar una vez «Anterior» se
  muestra la página anterior sin recargar el documento.
- **CE-003**: Los botones de paginación reflejan correctamente el estado deshabilitado
  en cada extremo del listado.
- **CE-004**: Al probar por separado los estados de detalle cargado, no encontrado y
  error, «Volver al listado» navega a `/` en cada estado.
- **CE-005**: Ante un fallo controlado del listado y del detalle, una pulsación de
  «Reintentar» genera exactamente una nueva solicitud para la carga correspondiente.
- **CE-006**: `Error` y `NotFound` permanecen sin modo interactivo y no reciben
  interactividad global.

## Enfoque de verificación

La validación manual en navegador es necesaria para comprobar que el navegador establece
el circuito interactivo, entrega eventos a los componentes y actualiza la interfaz sin
recargar el documento. Las pruebas unitarias existentes se ejecutarán como regresión,
pero por sí solas no verifican esos comportamientos del navegador. La validación manual
se justifica como excepción específica a la restricción de pruebas unitarias únicamente
cuando esta spec haya sido aprobada; no se debe iniciar la implementación mientras el
estado siga siendo `Borrador`.

## Supuestos y dependencias

- El proyecto ya registra `AddInteractiveServerComponents()` y
  `AddInteractiveServerRenderMode()` en la infraestructura.
- Las páginas actuales del listado y detalle están disponibles como `Home.razor` y
  `PropertyDetail.razor`.
- Los componentes `PropertyList` y `PropertyDetailView` contienen la lógica de botones
  que debe activarse mediante el modo de la página host.
- El frontend se ejecuta sobre Blazor Web App con .NET 11.

## Fuera de alcance

- Modificar backend, OpenAPI, entidades, persistencia o contratos Refit.
- Migrar a InteractiveWebAssembly o a modo `Auto`.
- Habilitar interactividad global en `App.razor` o `Routes.razor`.
- Refactorizar `PropertyList` o `PropertyDetailView` más allá de lo necesario para la
  página host.
- Cambiar el comportamiento de `Error` y `NotFound`.
