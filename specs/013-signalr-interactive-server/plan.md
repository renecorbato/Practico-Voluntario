# Plan de implementación: Interactividad de servidor en Blazor

**Rama**: `013-signalr-interactive-server` | **Fecha**: 2026-12-02 | **Spec**: [spec.md](./spec.md)

**Entrada**: Especificación ubicada en `specs/013-signalr-interactive-server/spec.md`.

## Resumen

Activar la interactividad de servidor únicamente en las páginas host del listado y del
detalle declarando `@rendermode InteractiveServer` en `Home.razor` y
`PropertyDetail.razor`. `Program.cs` ya registra los servicios y endpoints necesarios.
Los componentes existentes conservarán sus manejadores, navegación y lógica de carga;
las páginas `Error` y `NotFound` permanecerán en Static SSR.

## Contexto técnico

**Lenguaje y versión**: .NET 11.

**Dependencias principales**: Blazor Web App con Razor Components y renderizado
interactivo de servidor de ASP.NET Core. No se agregan paquetes.

**Persistencia**: No aplica.

**Pruebas**: Compilación del proyecto `RealtorWeb`, ejecución de las pruebas unitarias
xUnit existentes y validación manual en navegador de paginación, estados `disabled`,
retorno y reintentos. La activación de un circuito SignalR, la entrega de eventos y la
ausencia de recarga completa requieren un navegador y no pueden verificarse únicamente
con pruebas unitarias; por ello, esta validación manual constituye la excepción
específica justificada por `spec.md` y `tasks.md`. Solo se ejecutará dentro del flujo
ordinario cuando la spec esté aprobada. No se requiere una nueva capa de pruebas de
integración.

**Plataforma objetivo**: Blazor Web App de RealtorWeb en .NET 11, ejecutada en entorno
local o en su publicación actual.

**Tipo de proyecto**: Frontend Blazor de la solución Realtor.

**Objetivos de rendimiento**: No se establecen objetivos numéricos. La interactividad
se limita a las dos páginas que contienen controles dependientes de eventos.

**Restricciones**:

- Solo declarar `@rendermode InteractiveServer` en `Home.razor` y
  `PropertyDetail.razor`.
- No activar modo interactivo en `App.razor` ni en `Routes.razor`.
- Mantener `Error.razor` y `NotFound.razor` en Static SSR.
- No modificar backend, contratos Refit, manejadores existentes, servicios ni estilos.
- No introducir paquetes ni cambiar el modo de renderizado a WebAssembly o `Auto`.

**Escala y alcance**: Dos páginas frontend. No se cambian endpoints ni datos.

## Verificación de la constitución

- [x] La iniciativa deriva de `specs/013-signalr-interactive-server/spec.md` y los
  cambios se trazarán a tareas.
- [x] No se modifica backend ni aplica la arquitectura de cortes verticales del backend.
- [x] La interfaz continúa usando Blazor; no cambia el consumo tipado mediante Refit.
- [x] No aplica persistencia, entidades ni migraciones.
- [x] Se definen compilación, pruebas unitarias existentes y verificación manual
  proporcional al comportamiento; la justificación de la excepción manual está en la
  sección de pruebas y requiere que la spec esté aprobada.
- [x] No se introducen dependencias ni patrones prohibidos.

**Excepciones y justificación**: La verificación manual en navegador es necesaria para
probar el circuito de servidor y la entrega real de eventos del navegador, aspectos que
las pruebas unitarias existentes no pueden verificar. La excepción solo aplica tras la
aprobación de esta spec.

## Estructura del proyecto

### Documentación de la iniciativa

```text
specs/013-signalr-interactive-server/
├── spec.md
├── plan.md
└── tasks.md
```

### Código fuente

```text
app/frontend/src/RealtorWeb/
├── Components/
│   ├── App.razor
│   ├── Routes.razor
│   └── Pages/
│       ├── Home.razor
│       ├── PropertyDetail.razor
│       ├── Error.razor
│       └── NotFound.razor
├── Features/
│   └── Properties/
│       ├── List/PropertyList.razor
│       ├── List/PropertyList.razor.cs
│       ├── Detail/PropertyDetailView.razor
│       └── Detail/PropertyDetailView.razor.cs
├── Program.cs
└── Components/_Imports.razor
```

**Decisión de estructura**: El cambio se limita a las directivas de renderizado en
`Components/Pages/Home.razor` y `Components/Pages/PropertyDetail.razor`. El archivo
`Components/_Imports.razor` ya importa estáticamente `RenderMode`; por tanto,
`InteractiveServer` puede usarse sin un `using` adicional. `Program.cs` ya registra
`AddInteractiveServerComponents()` y `AddInteractiveServerRenderMode()`, así que no
requiere modificaciones. `App.razor`, `Routes.razor`, `Error.razor` y `NotFound.razor`
se conservan sin cambios.

## Decisiones de diseño

### Modo de renderizado por página

**Decisión**: Declarar `@rendermode InteractiveServer` en las dos páginas host indicadas
por la spec, y no en sus componentes hijos ni en el layout global.

**Racional**: La página host establece el límite del árbol interactivo y sus componentes
descendientes (`PropertyList` y `PropertyDetailView`) reciben el circuito y pueden
procesar los manejadores existentes. De esta forma se activan los controles solicitados
sin convertir en interactiva la aplicación completa.

**Alternativas consideradas**:

- Activar interactividad en `Routes.razor` o `App.razor`: descartado porque ampliaría el
  alcance a páginas que deben permanecer en Static SSR.
- Añadir render mode a cada componente con `@onclick`: descartado porque fragmentaría
  el árbol interactivo y no sigue el alcance aprobado.
- Cambiar a InteractiveWebAssembly o `Auto`: descartado por no estar solicitado y por
  requerir una arquitectura y dependencias distintas.

### Servicios existentes

**Decisión**: No modificar `Program.cs`, `IPropertiesApi`, servicios Refit ni
componentes code-behind.

**Evidencia**: `Program.cs` registra `AddInteractiveServerComponents()` y el mapeo de
`AddInteractiveServerRenderMode()`. La paginación y el detalle ya tienen manejadores
para cargar, navegar y reintentar; el problema descrito es que las páginas host no
seleccionan el modo interactivo.

### Validación y pruebas

Se validarán los comportamientos existentes con estos escenarios:

1. Con la API devolviendo al menos dos páginas, pulsar «Siguiente» una vez y confirmar
   que aparece la página siguiente sin recarga completa; pulsar «Anterior» una vez y
   confirmar que aparece la página anterior sin recarga completa.
2. Confirmar que «Anterior» está deshabilitado en la primera página y «Siguiente» en la
   última.
3. Abrir un detalle existente, un id inexistente y un estado de error, por separado;
   pulsar «Volver al listado» en cada caso y confirmar que la ruta pasa a `/`.
4. Provocar un fallo controlado en cada carga, listado y detalle. En el panel de red del
   navegador, confirmar que una pulsación de «Reintentar» genera exactamente una nueva
   solicitud para la carga actual del listado o para el id activo del detalle.
5. Confirmar que las páginas de error y ruta desconocida se siguen renderizando sin
   circuito interactivo.

No se añaden pruebas unitarias nuevas porque el cambio solo selecciona un modo de
renderizado en páginas Razor; la respuesta del navegador a eventos y la conexión del
circuito requieren validación manual en navegador, justificada por la spec como excepción
específica a la restricción de pruebas unitarias. Esta verificación solo se ejecutará
cuando la spec esté aprobada. Las pruebas unitarias existentes se ejecutarán como
regresión.

## Interfaces y dependencias

- Render modes requeridos: `InteractiveServer` de Blazor.
- Rutas afectadas: `/` y `/properties/{Id}`.
- Navegación, botones de paginación y reintentos: manejadores existentes en los
  componentes del frontend.
- Dependencias de infraestructura ya disponibles en `Program.cs`; no se añaden
  servicios ni paquetes.
- Las páginas `Error` y `NotFound` no declaran render mode.

## Verificación y guía de ejecución

Desde la raíz del repositorio:

```powershell
dotnet build app/frontend/src/RealtorWeb/RealtorWeb.csproj
dotnet test app/frontend/test/RealtorWeb/RealtorWebTests.csproj
dotnet run --project app/backend/src/RealtorApi/RealtorApi.csproj --launch-profile http
dotnet run --project app/frontend/src/RealtorWeb/RealtorWeb.csproj --launch-profile http
```

La ejecución manual se realizará en `http://localhost:5025/` con RealtorApi en
`http://localhost:5023`. Para paginar, la API debe devolver más de una página. Se
observará la URL y el contenido antes y después de cada acción para confirmar que no
ocurrió una navegación completa del documento. Los errores transitorios se validarán
mediante una interrupción controlada de conectividad en el entorno local y se restaurará
la conexión antes de finalizar.

## Complejidad

Ninguna.
