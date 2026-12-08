---
description: "Plantilla del plan de implementación"
---

# Plan de implementación: Alta de propiedades

**Rama**: `feat/005-properties-create` | **Fecha**: 2026-11-18 | **Spec**: [spec.md](./spec.md)

**Entrada**: Especificación ubicada en `specs/005-properties-create/spec.md`.

## Resumen

La iniciativa incorpora `POST /api/properties` como corte vertical Minimal API para crear
propiedades con datos comerciales y una imagen opcional. El handler reutiliza
`AppDbContext`, valida el estado contra el catálogo persistido, almacena imágenes
PNG/JPG verificadas bajo `wwwroot/assets/properties` y devuelve 201 con el contrato creado
y `Location: /api/properties/{id}`.

El modelo persistente cambiará `Property.ImageUrl` de requerido a opcional. El cambio
se representará en una migración EF Core única y el listado existente se adaptará para
conservar `imageUrl` como nulo cuando corresponda.

## Contexto técnico

**Lenguaje y versión**: .NET 11

**Dependencias principales**: ASP.NET Core Minimal APIs, EF Core, Npgsql,
FluentValidation y el sistema existente de publicación de archivos estáticos.

**Persistencia**: PostgreSQL con Npgsql. Se modifica `Property.ImageUrl` para permitir
valores nulos y se genera una migración EF Core única.

**Pruebas**: xUnit e InMemory/SQLite según los patrones existentes del proyecto.
Solo se permiten pruebas unitarias y de slice autorizadas por la constitución.

**Plataforma objetivo**: Backend ASP.NET Core local y publicación de la API.

**Tipo de proyecto**: Backend dentro de la solución web fullstack existente.

**Objetivos de rendimiento**:

- Validar y copiar como máximo un archivo por solicitud.
- Admitir una imagen de hasta 5.242.880 bytes.
- Persistir una propiedad y completar una escritura de imagen mediante operaciones
  asíncronas sin bloquear el hilo.

**Restricciones**:

- Sin controllers ni MediatR.
- Sin repositories triviales ni interfaces individuales para el handler.
- Sin estilos inline ni cambios frontend.
- Sin rutas físicas internas en respuestas o datos persistidos.
- Sin autenticación ni autorización adicional.
- Sin eliminación manual de columnas o cambios destructivos fuera de la migración.

**Escala y alcance**: Alta individual de propiedades en un catálogo pequeño o mediano,
con como máximo una imagen opcional por operación.

## Decisiones de diseño

### Solicitud y validación

La solicitud de `CreateProperty` se representará como `IFormFile? Image` junto con los
datos comerciales `title`, `description`, `address`, `price`, `status`,
`bedroomCount`, `bathroomCount` y `areaSquareMeters` mediante un formulario multipart.
`CreatePropertyValidator` exigirá:

- `Title` obligatorio y máximo 160 caracteres.
- `Description` obligatoria y máximo 1.200 caracteres.
- `Address` obligatoria y máximo 240 caracteres.
- `Price` mayor o igual que cero.
- `Status` obligatorio dentro de `Available`, `Rented` y `Maintenance`.
- `BedroomCount` y `BathroomCount` mayores o iguales que cero.
- `AreaSquareMeters` mayor que cero.
- Si existe imagen: tamaño máximo 5.242.880 bytes, extensión `.png`, `.jpg` o `.jpeg`,
  MIME compatible y firma binaria PNG/JPG.

Las firmas admitidas serán el encabezado PNG de 8 bytes o el encabezado JPEG
`FF D8 FF`. La validación rechazará coincidencias entre MIME/extensión y contenido.
Los errores usarán el mecanismo común de `ValidationProblemDetails`.

### Handler y persistencia

`CreatePropertyHandler` implementará `IHandler`, recibirá `AppDbContext`,
`IWebHostEnvironment`,
`ILogger<CreatePropertyHandler>` y coordinará el caso de uso.

Para cada creación:

1. Resolver y validar el estado existente antes de construir la entidad.
2. Crear la entidad con `Id = Guid.NewGuid()`, `CreatedAt = DateTimeOffset.UtcNow`,
   `UpdatedAt = null` e `ImageUrl = null`.
3. Si existe imagen válida, generar un nombre único con extensión normalizada,
   escribirlo bajo `wwwroot/assets/properties` mediante I/O asíncrono y asignar
   `/assets/properties/{fileName}` a la entidad.
4. Persistir la entidad dentro de una transacción.
5. Confirmar la transacción y responder con la entidad creada.
6. Ante cualquier fallo de escritura o persistencia, hacer rollback, eliminar el
   archivo recién escrito si existe y responder 500 mediante ProblemDetails.

El cancelation token se propagará a lecturas EF Core, escritura de archivo y guardado.
No se invoca el seeder manualmente.

### Respuesta y Location

`CreatePropertyResponse` expondrá todos los campos comerciales y `imageUrl` nullable.
No expondrá entidades EF ni rutas físicas.

El slice devolverá:

- `201 Created` con el cuerpo creado.
- `Location: /api/properties/{id}`.
- `400` con `ValidationProblemDetails` para datos o archivo inválidos.
- `500` con ProblemDetails ante fallos internos.

El `Location` responde al contrato solicitado aunque el endpoint completo de consulta
por identificador no forme parte de esta iniciativa.

### Modelo persistente y migración

Se cambiará `Property.ImageUrl` a `string?` y
`PropertyConfiguration.ImageUrl` dejará de requerirse. La columna
`properties.image_url` se volverá nullable mediante una migración EF Core única,
por ejemplo `MakePropertyImageUrlOptional`.

No se recreará la entidad ni se modificarán otros campos. El snapshot y el método
`Down()` se revisarán antes de finalizar. El cambio no es destructivo porque conserva
los valores existentes y permite nulos.

El listado existente cambiará su proyección y mapping para admitir `string?`.
Si `ImageUrl` es nulo, devolverá `null`; si existe, continuará resolviendo una URL
absoluta compatible con el esquema y host actuales.

### Endpoint ISlice

`CreatePropertySlice` implementará `ISlice`, registrará
`POST /api/properties` y delegará en `CreatePropertyHandler`.
El handler se resolverá en el proceso de solicitud. No se modificará `Program.cs`
para registrar el endpoint.

El validator se descubrirá desde el assembly mediante
`AddValidatorsFromAssembly(typeof(Program).Assembly)`. Los slices y handlers continuarán
auto-descubiertos mediante las infraestructuras existentes.

## Modelo de datos y contratos

### Propiedad persistida

- `Id`: Guid generado.
- `Title`: máximo 160, requerido.
- `Description`: máximo 1.200, requerido.
- `Address`: máximo 240, requerido.
- `Price`: decimal(12,2), mayor o igual que cero.
- `Status`: cadena de máximo 32 asociada a `PropertyStatus`.
- `BedroomCount`: entero no negativo.
- `BathroomCount`: entero no negativo.
- `AreaSquareMeters`: decimal(10,2) positivo.
- `ImageUrl`: cadena pública relativa opcional, máximo 260.
- `CreatedAt`: requerido.
- `UpdatedAt`: opcional.

### Contratos HTTP

`CreatePropertyRequest` contendrá los datos comerciales y el `IFormFile` opcional.
`CreatePropertyResponse` será un contrato explícito independiente de la entidad EF.

No se usarán entidades persistentes directamente en parámetros o respuestas.

## Pruebas y validación

Pruebas unitarias previstas:

- Creación sin imagen persiste `ImageUrl = null` y devuelve 201.
- Creación con PNG válido escribe el archivo y persiste `/assets/properties/{fileName}`.
- Creación con JPG válido acepta `.jpg` y `.jpeg`.
- Imagen con firma no admitida recibe 400 y no genera archivo ni propiedad.
- Extensión admitida con MIME o contenido falso recibe 400.
- Archivo superior a 5.242.880 bytes recibe 400.
- Campos obligatorios inválidos reciben 400 con detalle por campo.
- Estado desconocido recibe 400 y no persiste.
- Fallo de escritura de imagen devuelve 500 y elimina cualquier archivo parcial.
- Fallo de persistencia elimina el archivo escrito y deja sin propiedad.
- Cancelación se propaga a EF Core y I/O.
- El listado existente acepta `ImageUrl = null` y devuelve `null`.

Comandos de verificación:

- `dotnet build app/backend/src/RealtorApi/RealtorApi.csproj`
- `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`
- `dotnet ef migrations add MakePropertyImageUrlOptional --project app/backend/src/RealtorApi --startup-project app/backend/src/RealtorApi --output-dir Infrastructure/Persistence/Migrations`

Revisión manual posterior:

- `Up()` y `Down()` de la migración.
- Snapshot del modelo.
- Nulabilidad de `image_url`.
- Conservación de datos existentes.
- Respuestas 400/500 y cabecera `Location`.

## Verificación de la constitución

**Punto de control**: validar antes de la investigación y volver a validar después del
diseño. Para cada principio aplicable, indicar cómo lo satisface el plan. Toda excepción
requiere justificación explícita y aprobación en la spec.

- [x] La iniciativa deriva de una spec aprobada y sus cambios son trazables a tareas.
- [x] El backend usa Minimal APIs y cortes verticales.
- [x] No aplica UI ni Refit en esta iniciativa.
- [x] Los cambios de persistencia siguen EF Core, configuración separada y una migración única.
- [x] Las pruebas unitarias cubren creación, validación, persistencia y fallos.
- [x] No se introducen controllers, repositorios, MediatR ni dependencias nuevas.

**Excepciones y justificación**: Ninguna.

## Estructura del proyecto

### Documentación de la iniciativa

```text
specs/005-properties-create/
├── spec.md
├── plan.md
└── tasks.md
```

No se deben crear documentos adicionales en la iniciativa salvo que la constitución y
una tarea aprobada lo permitan expresamente.

### Código fuente

```text
app/
├── backend/
│   └── src/
│       └── RealtorApi/
│           ├── Features/
│           │   └── Properties/
│           │       └── CreateProperty/
│           └── Infrastructure/
│               └── Persistence/
└── backend/
    └── tests/
        └── RealtorApiTests/
            └── Features/
                └── Properties/
                    └── CreateProperty/
```

**Decisión de estructura**: El caso de uso completo vivirá bajo
`Features/Properties/CreateProperty`, junto a endpoint, solicitud, respuesta, mapping,
validator y handler. La configuración persistente continuará en
`Infrastructure/Persistence/Configurations`, sin configuración inline.

## Complejidad

Ninguna.
