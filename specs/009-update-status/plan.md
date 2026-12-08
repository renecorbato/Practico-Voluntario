# Plan de implementación: Actualizar únicamente el estado de una propiedad

**Rama**: `feat/009-update-status` | **Fecha**: 2026-11-25 | **Spec**: [spec.md](./spec.md)

**Entrada**: Especificación ubicada en `specs/009-update-status/spec.md`.

## Resumen

Se añadirá un corte vertical Minimal API para `PATCH /api/properties/{id}/status`.
La operación buscará primero la propiedad existente y, solo después de confirmar que
existe, leerá y validará el cuerpo JSON. De este modo, un id inexistente produce 404
incluso si el cuerpo está ausente o contiene un estado inválido. Una solicitud válida
asignará únicamente `Property.Status`, persistirá el cambio con el `AppDbContext`
existente y devolverá el contrato público completo de la propiedad.

No se cambiarán el esquema, las migraciones, los endpoints existentes ni los archivos de
imagen. La iniciativa enriquecerá el documento OpenAPI generado, añadirá ejemplos al
archivo `.http` existente y documentará una guía de inicio rápido en este plan, sin crear
un cuarto artefacto de iniciativa.

## Contexto técnico

**Lenguaje y versión**: .NET 11.

**Dependencias principales**: ASP.NET Core Minimal APIs, OpenAPI nativo, FluentValidation,
EF Core, Npgsql, `System.Text.Json` y xUnit.

**Persistencia**: PostgreSQL con Npgsql y `AppDbContext` existentes. Se reutilizan
`Property.Status` y el catálogo persistido de `PropertyStatus`; no se requieren cambios
de modelo, esquema ni migraciones.

**Pruebas**: Pruebas unitarias xUnit para handler, validador, mapping y precedencia de
errores, con los dobles/proveedores ya usados por `RealtorApiTests`. No se añaden pruebas
de integración: la constitución limita las pruebas a unitarias salvo aprobación explícita
en la spec.

**Plataforma objetivo**: Backend RealtorApi en desarrollo local y su publicación actual.

**Tipo de proyecto**: Backend de la solución web fullstack existente. No hay cambios en
Blazor ni en Refit.

**Objetivos de rendimiento**: No se define un objetivo nuevo. La operación realiza una
lectura de propiedad, validación del catálogo y una escritura asíncrona de una sola
propiedad.

**Restricciones**:

- Mantener Minimal APIs, `ISlice`, `IHandler`, `MapSlices()` y los errores ProblemDetails.
- La operación es pública y no añade autenticación ni autorización.
- El único campo persistido modificable es `Status`; se conservan todos los demás,
  incluidos `ImageUrl`, `CreatedAt` y `UpdatedAt`.
- No se reciben ni manipulan archivos; los campos JSON adicionales se ignoran.
- No se cambia la semántica de endpoints actuales ni se crea una ruta alternativa.
- El cuerpo es JSON y los estados válidos son exactamente `Available`, `Rented` y
  `Maintenance`.
- No se crean archivos adicionales de iniciativa. La guía rápida se integra en este
  `plan.md` para respetar la estructura canónica de tres artefactos.

**Escala y alcance**: Una operación PATCH de actualización individual en el feature
existente de propiedades, con respuestas 200, 400 y 404.

## Verificación inicial de la constitución

- [x] Existe `specs/009-update-status/spec.md` y el alcance se deriva de sus RF-001 a
  RF-016 y criterios CE-001 a CE-006.
- [x] El backend se mantiene en Minimal API y Vertical Slice, sin controllers.
- [x] No aplica UI, Blazor ni Refit.
- [x] Se reutiliza EF Core y el esquema existente; no se requieren migraciones.
- [x] Se prevén pruebas unitarias proporcionales a la validación y la persistencia.
- [x] No se introducen dependencias ni patrones prohibidos.

**Estado de aprobación**: La spec fue aprobada y el flujo de implementación la
transicionó automáticamente a `En implementación` al iniciar `/speckit.implement`.

**Excepciones y justificación**: Ninguna.

## Decisiones de diseño

### Arquitectura y ubicación

El nuevo corte vertical vivirá en:

```text
app/backend/src/RealtorApi/Features/Properties/UpdatePropertyStatus/
├── UpdatePropertyStatusSlice.cs
├── UpdatePropertyStatusHandler.cs
├── UpdatePropertyStatusRequest.cs
├── UpdatePropertyStatusResponse.cs
├── UpdatePropertyStatusMapping.cs
└── UpdatePropertyStatusValidator.cs
```

Los nombres concretos podrán seguir las convenciones del feature durante la fase de
tareas, manteniendo cada pieza dentro del mismo caso de uso. El slice se descubrirá por
`MapSlices()` y el handler por el auto-registro `IHandler`; `Program.cs` no contendrá
lógica de negocio ni mapeo manual del endpoint.

**Decisión**: Aislar el caso en un slice propio de actualización de estado y reutilizar el
`AppDbContext`, los contratos públicos de estado y el mapeador de errores existente.

**Justificación**: Es una operación distinta del `PUT` completo: limita el conjunto de
campos mutables y permite preservar los datos sin volver a enlazar el request amplio de
`UpdateProperty`.

**Alternativas consideradas**: Añadir una rama al slice/handler `UpdateProperty` o
reutilizar `UpdatePropertyRequest`. Se descartan porque acoplan el PATCH al contrato
multipart completo, amplían innecesariamente su superficie de entrada y arriesgan
sobrescribir campos fuera del alcance.

### Contrato API, body y precedencia

- Método y ruta: `PATCH /api/properties/{id}/status`.
- `id`: GUID de propiedad en la ruta. Se conservará la estrategia de binding de
  identificador usada por la consulta por id existente, sin constraint `:guid` que
  altere el 400 de formato inválido.
- Body: `application/json`, objeto con el único campo funcional obligatorio
  `status: string`; valores permitidos exactos: `Available`, `Rented`, `Maintenance`.
- Los campos adicionales se toleran pero se ignoran y nunca se asignan al dominio.
- Respuesta 200: objeto completo de propiedad con `id`, `title`, `description`,
  `address`, `price`, `status`, `bedroomCount`, `bathroomCount`, `areaSquareMeters` e
  `imageUrl`.
- Respuesta 400: `HttpValidationProblemDetails`/ProblemDetails con error identificable
  bajo `status` para campo omitido, `null`, vacío, tipo no textual o valor no admitido.
- Respuesta 404: ProblemDetails cuando el GUID no identifica una propiedad.
- No se exige credencial; no se declara una respuesta de autenticación.

**Decisión**: El delegado recibirá el `HttpRequest` sin que Minimal API enlace el JSON a
un DTO antes de invocar el caso de uso. El handler buscará primero la propiedad; solo
para una propiedad existente leerá/deserializará el body, validará el request con
FluentValidation y comprobará el estado exacto en el catálogo persistido. Errores de
lectura/deserialización se convertirán en `HttpValidationProblemDetails` con una entrada
`status`.

**Justificación**: El binding automático del body puede rechazar JSON ausente o mal
formado antes de ejecutar el handler y, por tanto, impedir la precedencia 404 requerida
por RF-005. La lectura diferida conserva la misma precedencia para body inválido y
asegura que la regla de validación solo se evalúe si la propiedad existe.

**Alternativas consideradas**: Binding convencional a DTO con filtro de endpoint o
validación antes de la consulta. Se descartan porque pueden responder 400 antes de
consultar el id y contradicen el caso explícito de id inexistente más body inválido.

### Validación y errores

La solicitud de dominio será un contrato mínimo, separado de la entidad y de los
contratos de `PUT`. `UpdatePropertyStatusValidator` exigirá `status` no nulo/no vacío y
aceptará solo los tres literales exactos, sin normalización de mayúsculas/minúsculas.
El cuerpo vacío, JSON inválido, `status` ausente, `null`, no textual o desconocido
producirá un error ProblemDetails/ValidationProblemDetails con clave `status` y no
modificará estado alguno.

El orden del handler será:

1. Resolver el GUID y buscar la propiedad con EF Core.
2. Devolver ProblemDetails 404 inmediatamente si no existe, sin leer ni validar body.
3. Leer/deserializar el JSON y validar `status`.
4. Confirmar que el literal está presente en el catálogo de estados existente.
5. Asignar solo `property.Status`, guardar con `SaveChangesAsync` y mapear la respuesta.

La respuesta 400 se producirá como `Results.ValidationProblem` (o equivalente) con un
diccionario de errores cuya clave sea `status`, compatible con
`HttpValidationProblemDetails`; no basta con un `ProblemDetails` genérico cuyo texto no
identifique el campo. La respuesta 404 usará `Result<T>` y el mapper
`ResultProblemDetailsMapper` existente. Cancelación se propagará según las convenciones
de EF Core y las operaciones asíncronas actuales. No se expondrán detalles internos de
persistencia.

### Garantías de datos y persistencia

No hay nuevas entidades ni atributos persistidos. El modelo reutilizado es
`Property(Id, Title, Description, Address, Price, Status, BedroomCount, BathroomCount,
AreaSquareMeters, ImageUrl, CreatedAt, UpdatedAt)` y el catálogo
`PropertyStatus(Value, Description)`.

**Decisión**: Una vez superadas todas las comprobaciones, cambiar solo `Property.Status`
y ejecutar una única escritura EF Core. No actualizar `UpdatedAt`, no mapear el body
sobre la entidad, no reasignar `ImageUrl` y no usar el campo de respuesta como entidad.

**Justificación**: RF-003, RF-008 y RF-009 requieren que todos los datos distintos de
`status` mantengan exactamente el valor anterior. Al ser una sola fila y una sola
operación SQL, la escritura existente es atómica; no se necesita transacción explícita
ni cambio de esquema.

**Alternativas consideradas**: Reutilizar el mapping de `PUT`, que asigna varios campos y
actualiza `UpdatedAt`, o introducir tabla/columna de estado. Ambas opciones violarían el
alcance y la preservación exigida.

La respuesta se construirá desde la entidad persistida con el contrato público completo
ya utilizado por las operaciones de propiedad. El estado se serializará como string del
enum público y `ImageUrl` conservará su valor exacto, sea `null` o una URL existente.
No se incluyen archivos, efectos externos, migraciones ni rollback de archivos.

### OpenAPI y ejemplos manuales

El slice declarará metadata explícita para el body JSON y las respuestas:

- `200` con el response público completo.
- `400` con validation ProblemDetails.
- `404` con ProblemDetails.

La operación describirá el parámetro de ruta `id`, el body `status` requerido y sus tres
valores permitidos en el schema OpenAPI (incluida la enumeración explícita de los
literales si el tipo string del contrato no la infiere automáticamente). Se mantendrá la
generación OpenAPI nativa de v1 desde las Minimal APIs y la publicación estática
existente; el documento se actualizará mediante el build, no editando manualmente
`wwwroot/openapi/v1.json`. Se verificará que el endpoint nuevo aparezca en el documento
sin drift ni cambios de los endpoints actuales.

Se añadirán al archivo existente
`app/backend/src/RealtorApi/RealtorApi.http` solicitudes separadas para:

1. Actualizar con un GUID existente y estado permitido (200).
2. Enviar `status` ausente/inválido para un GUID existente (400).
3. Enviar body inválido con un GUID válido inexistente (404, para verificar precedencia).

Los ejemplos usarán JSON, un GUID de prueba reemplazable y el puerto local que ya usa el
archivo (`http://localhost:5023`); no cambiarán las solicitudes de otros endpoints.

### Documentación de inicio rápido

La iniciativa mantendrá solo sus tres artefactos canónicos. Por ello, la guía siguiente
queda documentada en este `plan.md`; no se creará `quickstart.md` independiente, en
cumplimiento de la estructura de iniciativa de la constitución.

1. Iniciar el backend y la base de datos configurados en el entorno local:

   ```powershell
   dotnet run --project app/backend/src/RealtorApi/RealtorApi.csproj
   ```

2. Consultar `GET http://localhost:5023/api/properties` y copiar el `id` de una propiedad.
3. Enviar el cambio con un estado permitido:

   ```powershell
   curl.exe -i -X PATCH "http://localhost:5023/api/properties/{id}/status" `
     -H "Content-Type: application/json" `
     -d '{"status":"Rented"}'
   ```

   Resultado esperado: 200 y el contrato completo actualizado. Verificar que solamente
   `status` cambió y que `imageUrl` conserva su valor previo (incluido `null`).

4. Para verificar validación, enviar `{"status":"Unknown"}` para una propiedad existente;
   esperar 400 con error asociado a `status`.
5. Para comprobar precedencia, enviar `{"status":"Unknown"}` con un GUID válido ausente;
   esperar 404 ProblemDetails, no 400.

Las tres solicitudes reproducibles también se incluirán en `RealtorApi.http`, que será la
referencia ejecutable manual.

## Verificación posterior a diseño

- [x] La operación y sus decisiones son trazables a RF-001–RF-016 y CE-001–CE-006 de la
  spec, sin añadir comportamiento ajeno.
- [x] Se mantiene Minimal API/Vertical Slice, sin controllers ni lógica de dominio en
  `Program.cs`.
- [x] No aplica UI, Blazor ni Refit.
- [x] La persistencia reutiliza el modelo y no requiere migración; la actualización solo
  asigna `Status`.
- [x] Se definen pruebas unitarias para éxito, errores, precedencia, preservación de
  datos y contrato de validación.
- [x] OpenAPI y ejemplos `.http` cubren 200, 400 y 404.
- [x] La documentación de inicio rápido permanece en uno de los artefactos canónicos.
- [x] No se introducen dependencias o patrones prohibidos.

**Excepciones y justificación**: Ninguna. La spec sigue en estado `Borrador`; no se
modifica su estado durante la planificación y la aprobación permanece como requisito de
gobernanza previo a las fases posteriores aplicables.

## Estructura del proyecto

### Documentación de la iniciativa

```text
specs/009-update-status/
├── spec.md
├── plan.md
└── tasks.md
```

No se generará `tasks.md` en esta fase. La guía rápida se integra en `plan.md` para no
añadir un artefacto no canónico.

### Código fuente previsto

```text
app/
└── backend/
    ├── src/RealtorApi/
    │   ├── Features/Properties/UpdatePropertyStatus/
    │   └── RealtorApi.http
    └── tests/RealtorApiTests/
        └── Features/Properties/UpdatePropertyStatus/
```

**Decisión de estructura**: El slice, su validación, mapping y handler se agrupan bajo el
feature de propiedades; sus pruebas unitarias quedan bajo la ruta paralela de tests. Se
actualiza el `.http` existente y la salida OpenAPI ya generada por el backend. No se
tocan frontend, persistencia, `Program.cs` salvo que el descubrimiento existente lo
requiera (no se prevé cambio), ni endpoints anteriores.

## Pruebas y validación

Pruebas unitarias previstas:

- Estado válido actualiza la propiedad existente y devuelve 200 con todos sus campos.
- Cada valor permitido respeta la escritura exacta del catálogo.
- Body vacío, JSON inválido, campo ausente, `null`, vacío, no textual o literal no
  admitido devuelve 400 con error identificable como `status`.
- Propiedad inexistente produce 404 antes de leer/deserializar body inválido.
- Un body con propiedades adicionales no las persiste ni modifica los campos existentes.
- `ImageUrl` nulo y no nulo, `CreatedAt`, `UpdatedAt` y todos los datos comerciales
  permanecen idénticos tras el cambio.
- Errores de validación y 404 no dejan cambios persistidos.
- El response mapea el contrato público completo y el estado como string.

Comandos de validación:

```powershell
dotnet build app/backend/src/RealtorApi/RealtorApi.csproj --tl:off
dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj --tl:off
npx @redocly/cli lint --config .redocly.yaml app/backend/src/RealtorApi/wwwroot/openapi/v1.json
```

Resultados esperados: compilación correcta; pruebas unitarias verdes; build actualiza el
OpenAPI v1; lint sin errores; la operación documenta los esquemas de request/response y
los resultados 200/400/404; la comparación de drift existente continúa pasando y no
aparecen cambios contractuales en rutas previas. No ejecutar herramientas de migración ni
comandos de actualización de base de datos.

## Complejidad

Ninguna.
