---
description: "Plan de implementación"
---

# Plan de implementación: Actualización de inmuebles en RealtorWeb

**Rama**: `feat/016-blazor-update-property` | **Fecha**: 2026-12-06 | **Spec**:
[spec.md](./spec.md)

**Entrada**: Especificación aprobada ubicada en
`specs/016-blazor-update-property/spec.md`.

**Tipo de iniciativa**: Ordinaria. La iniciativa incorpora una experiencia de edición
en Blazor y consume operaciones existentes; no modifica el backend ni la persistencia.

## Resumen

Añadir una página de edición de inmuebles accesible desde cada tarjeta del listado.
La página cargará el detalle actual antes de habilitar el formulario y permitirá
modificar únicamente título, descripción, dirección, precio, estado e imagen opcional,
de acuerdo con `UpdateProperty`. El frontend utilizará las operaciones tipadas de
`IPropertiesApi` y Refit. Los errores locales y del servicio se presentarán sin perder
los valores introducidos; ante una respuesta exitosa se volverá al detalle y se mostrará
una confirmación destacada.

La fuente de verdad funcional y de alcance es exclusivamente la spec aprobada de esta
iniciativa. El contrato de `UpdateProperty` y la implementación backend vigente se usan
para resolver las decisiones de integración.

## Contexto técnico

**Lenguaje y versión**: C# con .NET 11 y Razor Components.

**Dependencias principales**: Blazor Web App con renderizado Interactive Server,
Refit 8 y Refit.HttpClientFactory, Lucide.Blazor y CSS propio en
`app/frontend/src/RealtorWeb/wwwroot/app.css`.

**Persistencia**: No aplica. Los cambios se delegan a la operación backend existente.

**Pruebas**: Pruebas unitarias xUnit del proyecto
`app/frontend/test/RealtorWeb/RealtorWeb.Tests.csproj` para reglas de validación,
identificadores, archivo de imagen y estados de la experiencia. La constitución limita
las pruebas a unitarias salvo aprobación explícita en la spec; por ello este plan no
propone pruebas de integración, navegador ni validación manual como tipos de prueba.

**Plataforma objetivo**: Blazor Web App Interactive Server dentro de la solución
compartida Realtor.

**Tipo de proyecto**: Frontend web de la solución fullstack existente.

**Objetivos de rendimiento**: No se añaden objetivos numéricos. Se impide iniciar más
de una actualización simultánea y se cancelan cargas/guardados obsoletos al abandonar
la página, según los criterios de aceptación.

**Restricciones**:

- Consumir el backend mediante el cliente tipado `IPropertiesApi` registrado con
  Refit; no crear llamadas HTTP directas ni clientes paralelos.
- Utilizar solamente la operación publicada `PUT /api/properties/{id:guid}` y la
  operación existente de consulta del detalle.
- No modificar endpoints, validadores, reglas, persistencia, entidades ni migraciones
  del backend.
- No incluir en el formulario ni enviar campos ajenos al contrato de actualización,
  por ejemplo dormitorios, baños y superficie.
- Mantener estilos en `wwwroot/app.css`; reutilizar el diseño actual y Lucide.Blazor,
  sin estilos inline ni frameworks CSS nuevos.
- No crear artefactos operativos opcionales. `tasks.md` corresponde a la fase posterior
  del flujo y no se genera en esta ejecución de planificación.

**Escala y alcance**: Un formulario enrutado, su modelo y reglas locales, una acción en
la tarjeta y un mensaje en la página de detalle. No se crean datos persistidos ni
contratos backend.

### Resolución del contexto de iniciativa

**Decisión**: Planificar en `specs/016-blazor-update-property/` según la ruta explícita
de esta solicitud y usar únicamente su `spec.md`.

**Racional**: `setup-plan.ps1 -Json` tomó el valor conservado en
`.specify/feature.json` y devolvió la carpeta de la iniciativa anterior
`015-blazor-property-create`, aunque la rama actual es `feat/016-blazor-update-property`.
La ruta indicada por la persona solicitante coincide con la spec aprobada que se
verificó antes de planificar.

**Alternativas consideradas**: Seguir las rutas devueltas por el setup y planificar
015. Se descarta porque contradice la iniciativa solicitada. No se modifica
`.specify/feature.json` ni los scripts de Spec Kit; la discrepancia queda documentada
para evitar alterar estado global o trabajar sobre la spec equivocada.

## Verificación de la constitución

**Punto de control inicial y posterior al diseño**: se revisó `.specify/memory/constitution.md`
antes de definir el diseño y se volvió a contrastar el plan con sus principios al
cerrarlo.

- [x] La iniciativa deriva de una spec aprobada; el trabajo de implementación deberá
  quedar trazado a tareas en la fase correspondiente.
- [x] El backend sigue organizado mediante Minimal APIs y cortes verticales; no forma
  parte de los cambios previstos.
- [x] La UI permanece en Blazor y consume contratos tipados existentes mediante Refit.
- [x] No se cambian persistencia, EF Core ni migraciones.
- [x] Se definen pruebas unitarias y validaciones de compilación proporcionadas al
  alcance.
- [x] No se añaden dependencias, frameworks CSS ni patrones prohibidos.

**Excepciones y justificación**: Ninguna.

**Artefactos operativos opcionales**: Ninguno. Las decisiones de interfaz, datos,
validación y comprobación están descritas en este plan. La lista de tareas se generará
en su fase obligatoria posterior, no en esta ejecución.

Esta iniciativa es ordinaria; no aplica evidencia retrospectiva ni `quickstart.md`.

## Estructura del proyecto

### Documentación de la iniciativa

```text
specs/016-blazor-update-property/
├── spec.md
└── plan.md
```

`tasks.md` no se crea en esta fase por instrucción expresa; su generación corresponde
a `speckit.tasks`.

### Código fuente previsto

```text
app/frontend/src/RealtorWeb/
├── Features/Properties/Update/
│   ├── PropertyUpdate.razor
│   ├── PropertyUpdate.razor.cs
│   └── PropertyUpdateModels.cs
├── Features/Properties/List/
│   └── PropertyCard.razor
├── Features/Properties/Detail/
│   ├── PropertyDetailView.razor
│   └── PropertyDetailView.razor.cs
├── Services/Api/Properties/
│   └── IPropertiesApi.cs
└── wwwroot/app.css

app/frontend/test/RealtorWeb/
└── PropertyUpdateRulesTests.cs
```

**Decisión de estructura**: Seguir la organización frontend existente por
`Features/Properties`, mantener el formulario de actualización separado de creación y
detalle, ampliar el único puerto Refit de propiedades y limitar los cambios visuales
a la tarjeta, al detalle y a los estilos compartidos. El acceso de edición se añade a la
tarjeta; no se añade un enlace de navegación global que permita editar sin un inmueble
seleccionado.

## Investigación y decisiones de diseño

### Contrato y límites de datos

**Decisión**: Extender `IPropertiesApi` con una llamada Refit multipart `PUT` a
`/api/properties/{id}`. Enviar el identificador de ruta, título, descripción, dirección,
precio, estado y archivo opcional. Para cargar el formulario, usar el método existente
`GetPropertyByIdAsync`.

**Racional**: `app/backend/src/RealtorApi/wwwroot/openapi/v1.json` publica `UpdateProperty`
con `PUT`, contenido `multipart/form-data`, respuesta `200`, errores `400`, `404`,
`413`, `415` y `500`. El esquema `UpdatePropertyRequest` contiene solo esos cinco
campos editables y `image`; `UpdatePropertyResponse` contiene `id`, `title`, `status`
y `imageUrl`. El detalle existente aporta título, descripción, dirección, precio,
estado y los demás datos visibles.

**Alternativas consideradas**: Crear endpoint/contrato, enviar JSON o incluir campos
que no están en `UpdatePropertyRequest`. Se descartan porque la spec prohíbe cambios
backend y el contrato publicado es la fuente de verdad de la integración.

No se introducen entidades persistidas ni transiciones de estado nuevas. El modelo del
formulario será transitorio y contendrá solo título, descripción, dirección, precio y
estado; el archivo nuevo será una selección opcional transitoria. Los demás campos del
detalle quedan fuera del formulario y de la petición, por lo que conservan el valor
existente.

### Ruta, carga y errores de consulta

**Decisión**: Exponer la edición mediante `/properties/{id}/edit`, accesible desde una
acción «Editar» de la tarjeta correspondiente. Antes de mostrar el formulario, validar
el identificador y cargar el detalle con `GetPropertyByIdAsync`. Identificadores
inválidos y respuestas `404` se mostrarán como inválidos/no encontrados sin formulario;
los fallos de comunicación mostrarán un estado de error. Las cargas se cancelarán al
abandonar la vista y las respuestas antiguas no modificarán una vista ya sustituida.

**Racional**: La ruta anidada identifica inequívocamente el inmueble y no colisiona
con la ruta de detalle existente `/properties/{Id}`. El frontend ya usa cancelación y
versionado de solicitudes en `PropertyDetailView`.

**Alternativas consideradas**: Abrir un modal o editar desde un acceso global. Se
descartan porque una ruta con identificador preserva navegación y carga directa, y la
spec pide iniciar la edición desde la tarjeta.

### Validación local e imagen

**Decisión**: Validar localmente título obligatorio hasta 160 caracteres, descripción
obligatoria hasta 1.200, dirección obligatoria hasta 240, precio numérico estrictamente
mayor que cero y estado limitado a `Available`, `Rented` o `Maintenance`. Los máximos
de texto son inclusivos. Si se adjunta imagen, aceptar solo extensión PNG/JPG/JPEG,
contenido cuya firma corresponda al formato y tamaño entre 1 y 5.242.880 bytes,
inclusive. No seleccionar archivo significa omitir la parte `image` de la solicitud.
La validación local invalida el envío y asocia los errores a los campos pertinentes.

**Racional**: Estas reglas corresponden a RF-007–RF-014 y a los casos límite de la
spec. El validador backend `UpdatePropertyValidator` confirma los límites de texto,
precio y estado. `UpdatePropertyImageValidator` confirma tamaño máximo, archivo no
vacío, extensiones PNG/JPG/JPEG y firmas PNG/JPEG. `UpdatePropertyHandler` solo cambia
la ruta de imagen si recibe una imagen nueva, por lo que omitirla conserva la actual.

**Alternativas consideradas**: Permitir precio cero, copiar los campos de dormitorios,
baños y superficie del formulario de alta, validar solo por extensión o volver a enviar
la imagen existente. Se descartan porque contradicen la spec o el contrato y porque el
servicio confirma que la imagen existente se conserva cuando el archivo es nulo.

La decisión no exige que el MIME informado por el navegador coincida: el contrato
existente valida extensión, firma y tamaño, mientras que la spec exige el formato real.
La respuesta del backend sigue siendo autoritativa.

### Errores de actualización y preservación de entrada

**Decisión**: Mantener el modelo enlazado y la selección de archivo mientras se presenta
cualquier error. Traducir errores `400` de `HttpValidationProblemDetails` en mensajes
locales cuando el campo sea identificable y mostrar un mensaje general comprensible
para errores no asociados. Tratar `404`, `413`, `415`, `500` y errores de transporte o
inesperados como fallos; ninguno activa navegación ni confirmación de éxito.

**Racional**: Cumple RF-006 y RF-015–RF-016 y aprovecha la forma de error publicada por
el servicio. La separación entre errores por campo, errores generales y éxito evita
presentar respuestas fallidas como una actualización completada.

**Alternativas consideradas**: Vaciar el formulario al recibir error o mostrar el
cuerpo técnico completo de la respuesta. Se descartan porque se perdería trabajo
introducido y porque el detalle técnico puede no ser comprensible ni asociable a un
campo.

### Guardado, concurrencia y confirmación

**Decisión**: Proteger el envío con un estado de guardado, bloquear/rechazar una segunda
activación mientras la primera llamada siga pendiente y mostrar el estado visual
correspondiente. Asociar la operación a cancelación/versionado de la vista. Solo tras
respuesta exitosa se navegará a `/properties/{id}?updated=true`; el detalle volverá a
cargar la fuente actual y mostrará allí un mensaje destacado. Si la persona abandona
la página durante la carga o el guardado, no se ejecutará después una navegación
programática que contradiga esa acción.

**Racional**: `UpdateProperty` confirma con respuesta `200`, que contiene el
identificador; el detalle es el destino de éxito expresamente requerido. El proyecto
ya presenta confirmaciones de operación en estados destacados del listado, y el detalle
es una página enrutable con carga por identificador.

**Alternativas consideradas**: Navegar al detalle antes de confirmar, mostrar éxito
basándose solo en que terminó la petición o enviar solicitudes repetidas. Se descartan
porque no distinguen éxito real, pueden contradecir un error y violan RF-017–RF-018.

## Contratos de interfaz

- **Acceso desde el listado**: acción «Editar» en la tarjeta del inmueble, dirigida a
  `/properties/{id}/edit`.
- **Página de edición**: muestra primero el estado de carga y, tras recibir el detalle,
  los valores actuales de título, descripción, dirección, precio y estado. El formulario
  no expone atributos ajenos al contrato.
- **Puerto frontend/backend**: interfaz existente `IPropertiesApi`; consulta de detalle
  mediante `GET /api/properties/{id}` y actualización mediante
  `PUT /api/properties/{id:guid}` con `multipart/form-data`.
- **Resultado de actualización**: HTTP `200` se considera éxito; navegar al detalle
  del mismo identificador con indicación de éxito. Errores publicados por OpenAPI o
  fallos de transporte se presentan como error.
- **Imagen**: archivo multipart opcional. Su ausencia no envía reemplazo y conserva
  la imagen vigente según el comportamiento de `UpdatePropertyHandler`.
- **Confirmación**: aviso destacado accesible en el detalle, condicionado a la
  navegación generada después de una respuesta exitosa.

## Trazabilidad de aceptación

| Requisitos / criterios | Decisión de diseño |
|---|---|
| RF-001, RF-002, RF-003, RF-019; CE-008 | Acción en tarjeta; validación del identificador y carga del detalle antes de representar el formulario; estado no encontrado/ inválido sin edición. |
| RF-004, RF-005, RF-007–RF-013; CE-001, CE-002, CE-004 | Modelo limitado al contrato, reglas locales de campos e imagen, omisión del archivo para conservar la imagen existente. |
| RF-006, RF-014–RF-016; CE-003, CE-006 | Mensajes por campo/general y retención del modelo ante errores locales, de validación, transporte o servicio. |
| RF-017; CE-007 | Exclusión de envíos concurrentes y estado visual de guardado. |
| RF-018; CE-005 | Solo un `200` permite navegar al detalle y mostrar confirmación destacada. |
| RF-020; CE-009 | Cancelación o invalidación al abandonar la vista y bloqueo de navegación/confirmación tardía. |
| Caso límite de navegación durante carga/guardado | Cancelación/versionado de solicitudes y comprobación antes de cualquier navegación posterior. |

## Validación y riesgos

Validaciones previstas para la implementación posterior:

1. `dotnet build app/frontend/src/RealtorWeb/RealtorWeb.csproj` — debe compilar sin
   errores.
2. `dotnet test app/frontend/test/RealtorWeb/RealtorWeb.Tests.csproj` — deben pasar las
   pruebas unitarias existentes y las nuevas pruebas unitarias de reglas de edición.
3. Las pruebas unitarias deben cubrir límites inclusivos de longitud e imagen, precio
   estrictamente positivo, estados permitidos, imagen ausente y firmas/formato no
   válidos, identificador y errores asociables a campos cuando existan reglas puras
   comprobables.
4. Revisar la interfaz Refit propuesta contra `openapi/v1.json` y comprobar que el
   formulario no declara ni envía campos distintos de los aprobados en la spec y en
   `UpdatePropertyRequest`.

No se proponen pruebas de integración ni navegador: la constitución restringe el tipo
de prueba a unitarias y la spec no aprueba una excepción.

**Riesgos**:

- La respuesta de actualización es compacta y no contiene todos los valores del
  inmueble; por ello la confirmación debe mostrarse tras volver a consultar el detalle,
  no construirse desde la respuesta parcial.
- La cancelación en Blazor Interactive Server debe distinguir una operación cancelada
  por navegación de un fallo real y no disparar una navegación tardía.
- La petición multipart debe omitir completamente la parte de imagen si no se
  selecciona un archivo; enviar un valor vacío podría no equivaler a conservar la
  imagen.

## Verificación posterior al diseño

- La spec usada es `specs/016-blazor-update-property/spec.md`, aprobada y no
  retrospectiva.
- El contrato OpenAPI y el código vigente identifican la operación de actualización y
  la consulta del detalle sin necesidad de cambios backend.
- Campos, validaciones, estados de error, imagen opcional, concurrencia y navegación
  están trazados a requisitos y criterios de la spec.
- La solución respeta Blazor, Refit, CSS propio, pruebas unitarias y ausencia de cambios
  de persistencia exigidos por la constitución.
- No quedan aclaraciones técnicas pendientes ni excepciones constitucionales.

## Complejidad

Ninguna. No hay excepciones constitucionales que requieran justificación adicional.
