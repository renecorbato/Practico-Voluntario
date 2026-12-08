# Plan de implementación: Detalle de propiedad en Blazor

**Rama**: `012-blazor-property-detail` | **Fecha**: 2026-12-02 | **Spec**: [spec.md](./spec.md)

**Entrada**: Especificación ubicada en `specs/012-blazor-property-detail/spec.md`.

## Resumen

Agregar una página frontend de detalle en `/properties/{id}` que consulte
`GET /api/properties/{id}` mediante Refit y muestre el contrato público completo.
El listado existente conservará sus datos y visualización, añadiendo únicamente un
control «Ver» que navegue al detalle. El plan reutiliza `IPropertiesApi`,
`PropertyDetailResponse`, Lucide Icons y las clases/tokens existentes de
`wwwroot/app.css`.

## Contexto técnico

**Lenguaje y versión**: .NET 11

**Dependencias principales**: ASP.NET Core Minimal APIs, Blazor Web App con Razor
Components, EF Core, Npgsql y Refit, según aplique al alcance.

**Persistencia**: No aplica. No se modifican entidades, `AppDbContext`, migraciones,
seeds ni OpenAPI.

**Pruebas**: Compilación del proyecto frontend, pruebas unitarias xUnit en el proyecto
existente `app/frontend/test/RealtorWeb/` y validación manual del recorrido
listado → detalle → listado. Las pruebas unitarias cubrirán validación de un GUID,
validación de la respuesta completa y el estado visual para imagen nula o fallida.
Las respuestas HTTP 404, 400, 500 y los fallos de red se cubrirán mediante validación
manual controlada porque la spec no justifica pruebas de integración.

**Plataforma objetivo**: Blazor Web App ejecutándose en ASP.NET Core .NET 11, consumiendo
la API local RealtorApi mediante Refit.

**Tipo de proyecto**: Solución web fullstack .NET, salvo que el alcance aprobado indique
lo contrario.

**Objetivos de rendimiento**: No se establece un nuevo objetivo numérico. Cada navegación
debe iniciar una sola consulta Refit para el id activo y cancelar o ignorar la respuesta
de cargas reemplazadas.

**Restricciones**:

- Solo frontend: no se cambia el backend ni el contrato publicado.
- La comunicación de datos usa `IPropertiesApi` e `IHttpClientFactory`; no se usa
  `HttpClient` directo ni `RestService.For<T>()`.
- No se crean estilos inline ni archivos CSS adicionales.
- Se reutiliza Lucide Icons mediante `Lucide.Blazor`.
- La página solo permite lectura y retorno al listado.

**Escala y alcance**: Una ruta de lectura por identificador y una modificación menor
en cada tarjeta del listado paginado existente.

## Verificación de la constitución

**Punto de control**: validar antes de la investigación y volver a validar después del
diseño. Para cada principio aplicable, indicar cómo lo satisface el plan. Toda excepción
requiere justificación explícita y aprobación en la spec.

- [x] La iniciativa deriva de `spec.md` y sus cambios se trazarán a tareas.
- [x] El backend no forma parte del alcance y permanece en Minimal APIs.
- [x] La UI usa Blazor y el contrato tipado existente mediante Refit.
- [x] No aplica persistencia ni migraciones.
- [x] Se definen compilación y validación manual proporcionadas al comportamiento.
- [x] No se introducen dependencias, frameworks CSS ni patrones prohibidos.

**Excepciones y justificación**: Ninguna.

**Verificación posterior al diseño**: Todas las decisiones conservan el alcance frontend
de la spec, reutilizan el cliente Refit registrado y no crean persistencia, migraciones,
dependencias prohibidas ni contratos paralelos. El plan queda listo para descomponerse
en tareas trazables sin ambigüedades técnicas pendientes.

## Estructura del proyecto

### Documentación de la iniciativa

```text
specs/012-blazor-property-detail/
├── spec.md
├── plan.md
└── tasks.md
```

No se deben crear documentos adicionales en la iniciativa salvo que la constitución y
una tarea aprobada lo permitan expresamente.

### Código fuente

```text
app/frontend/src/RealtorWeb/
├── Components/
│   └── Pages/
│       └── PropertyDetail.razor
├── Features/
│   └── Properties/
│       ├── Detail/
│       │   ├── PropertyDetailView.razor
│       │   ├── PropertyDetailView.razor.cs
│       │   └── PropertyDetailModels.cs
│       └── List/
│           ├── PropertyCard.razor
│           ├── PropertyList.razor
│           ├── PropertyList.razor.cs
│           ├── PropertyListModels.cs
│           └── PropertyListState.razor
├── Services/
│   └── Api/
│       └── Properties/
│           └── IPropertiesApi.cs
└── wwwroot/
    └── app.css
```

**Decisión de estructura**: La ruta Razor estará en `Components/Pages/PropertyDetail.razor`
y delegará la presentación y carga al corte vertical
`Features/Properties/Detail/PropertyDetailView.razor.cs`. El listado conservará su organización
actual; solo `PropertyListItem` incorporará el `Id` publicado por OpenAPI y `PropertyCard`
añadirá navegación «Ver». Los contratos frontend seguirán alineados con los schemas
`PropertyDetailResponse` y `PropertyListItem` del documento OpenAPI; no se duplicarán
estructuras equivalentes dentro del componente.

## Decisiones de diseño

### Contrato y cliente Refit

`IPropertiesApi` incorporará una operación tipada para el detalle:

```csharp
[Get("/api/properties/{id}")]
Task<PropertyDetailResponse> GetPropertyByIdAsync(
    string id,
    CancellationToken cancellationToken = default);
```

**Decisión**: Añadir el método a la interfaz existente registrada por
`IHttpClientFactory`, sin crear otro cliente ni duplicar el modelo
`PropertyDetailResponse`.

**Justificación**: Reutiliza la configuración aprobada y mantiene el contrato alineado
con `v1.json`. El modelo de detalle se definirá una sola vez en el corte frontend de
propiedades y el id se añadirá al modelo de listado publicado por el mismo OpenAPI.

**Contrato frontend**: `PropertyDetailResponse` será una única representación tipada
en `Features/Properties/Detail/PropertyDetailModels.cs`. Sus nombres y tipos serán
exactamente los publicados por OpenAPI (`Guid`, `string`, `decimal`, `int`, `decimal`
y `string?`). No reutilizará ni referenciará tipos del proyecto backend, pero tampoco
duplicará otra representación equivalente en componentes o servicios. Esta adaptación
frontend es el contrato único consumido por Refit y el detalle; se mantendrá alineada
cuando `v1.json` cambie.

**Alternativas consideradas**: Usar `ApiResponse<PropertyDetailResponse>` para tratar
todos los estados HTTP. Se descarta como decisión inicial porque Refit expone
`ApiException` con status code suficiente para los casos 400 y 404, manteniendo el
mismo método tipado y sin introducir otra abstracción HTTP en el componente.

### Estado y carga de la página

El componente de detalle tendrá estados explícitos:

- `Loading`: mientras está en curso la consulta activa.
- `Loaded`: solo con una respuesta completa y que pueda mostrar los campos públicos.
- `NotFound`: para una excepción Refit con status HTTP 404.
- `Error`: para id inválido, 400, 500, respuesta inesperada, red y otros fallos.

Cada carga cancelará la consulta anterior mediante `CancellationTokenSource`, incrementará
una versión de solicitud y solo actualizará el estado si la respuesta corresponde al id
activo. La navegación a otra ruta o el cambio rápido del parámetro no permitirá que una
respuesta anterior sustituya el detalle actual.

Un id que no sea `Guid` válido se presentará como error general y no como estado vacío.
Esta validación se hará en el corte frontend antes de invocar Refit, evitando una
consulta innecesaria. El error general será textual y distinto de «propiedad no encontrada».

### Presentación y navegación

La ruta se declarará como `@page "/properties/{Id}"` y recibirá `Id` mediante el parámetro
Razor `[Parameter]`. La ruta se implementará en `Components/Pages/PropertyDetail.razor`
como composición mínima y delegará a
`Features/Properties/Detail/PropertyDetailView.razor`.

El detalle renderizará título, descripción, dirección, precio, estado, dormitorios,
baños y metros cuadrados. Si `imageUrl` contiene una URL se mostrará con texto alternativo
basado en el título; si es nula se renderizará un marcador visual dentro de la misma
composición mediante una clase nueva en `app.css`.

Para la imagen que falle al cargar, el navegador aplicará el mismo marcador conservando
la tarjeta; no se introducirá lógica de negocio ni manipulación inline de estilos.
La acción de retorno usará una navegación Razor o `NavigationManager` hacia `/`.

**Fallback exacto de imagen**: la UI mantendrá un booleano local `ImageUnavailable`.
Inicialmente será verdadero cuando `ImageUrl` sea nulo y falso cuando contenga una URL.
Si el navegador dispara el evento `onerror` en la etiqueta `<img>`, `ImageUnavailable`
pasará a verdadero y el componente reemplazará la imagen por
`.property-detail-image-placeholder`, con un alto igual al contenedor y texto alternativo
«Imagen no disponible». Al cambiar de propiedad, se volverá a calcular desde el nuevo
`ImageUrl`. La implementación no modificará el `src` ni usará JavaScript.

`PropertyCard` añadirá un vínculo o botón «Ver» dentro del mismo componente y usará el
`Id` tipado de `PropertyListItem`. Solo se ampliará el pie visual necesario; no se
rediseñarán métricas, imagen ni datos existentes.

### Estilos e iconografía

Se reutilizarán `page-container`, `page-header`, `page-title`, `page-actions`, `card`,
`btn`, `btn-primary`, `btn-secondary`, `loading-state`, `error-state`, `empty-state`,
`badge` y los tokens existentes.

Solo si las clases existentes no cubren la composición de detalle se añadirán clases
Razor puramente visuales a `wwwroot/app.css`, siempre con tokens CSS y sin valores
hardcodeados. «Volver» podrá usar un ícono Lucide existente, acompañado de texto visible
para accesibilidad.

### Validación de datos inesperados

Una respuesta válida debe contener `Id`, `Title`, `Description`, `Address`, `Price`,
`Status`, `BedroomCount`, `BathroomCount`, `AreaSquareMeters` e `ImageUrl`. Para evitar
presentar un detalle incompleto como válido, el corte verificará que el id coincide con
la respuesta esperada y que los campos requeridos por el contrato no sean nulos o vacíos
cuando correspondan. `ImageUrl` acepta explícitamente `null`; los demás campos se
considerarán válidos según el tipo OpenAPI.

## Interfaz y contratos

- Ruta: `GET /properties/{id}` en el frontend.
- Ruta backend existente: `GET /api/properties/{id}`.
- Respuesta 200: `PropertyDetailResponse`.
- Respuesta 400: `HttpValidationProblemDetails`.
- Respuesta 404: `ProblemDetails`.
- Navegación: desde cada `PropertyCard` a `/properties/{id}` y desde el detalle a `/`.

El plan no modifica el documento OpenAPI ni las respuestas del backend.

## Verificación y guía rápida

Antes de finalizar las tareas correspondientes:

1. Compilar:

```powershell
dotnet build app/frontend/src/RealtorWeb/RealtorWeb.csproj
```

2. Iniciar RealtorApi y RealtorWeb con sus configuraciones locales existentes.
3. Abrir una propiedad desde `/`, pulsar «Ver» y confirmar la navegación a
   `/properties/{id}`.
4. Confirmar que el detalle muestra título, imagen o marcador, descripción, dirección,
   precio, estado, dormitorios, baños y metros cuadrados.
5. Confirmar los estados:
   - id válido existente: contenido completo;
   - id inexistente: no encontrada;
   - id con formato inválido: error general;
   - 400/500 o red: error general distinto de no encontrada;
   - `imageUrl` nula: marcador estable;
   - navegación rápida con otro id: solo se conserva el detalle activo.
6. Confirmar que «Volver» regresa a `/`.
7. Comprobar desktop, tableta y móvil sin desbordamientos ni pérdida de navegación.

## Complejidad

Completar solo cuando exista una excepción a la constitución. Si no hay excepciones,
indicar «Ninguna».

| Excepción | Motivo necesario | Alternativa más simple descartada y por qué |
|---|---|---|
| Ninguna | No se requieren divergencias | El plan mantiene el stack, la estructura y las restricciones aprobadas |
