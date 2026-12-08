---
description: "Plantilla del plan de implementación"
---

# Plan de implementación: Actualización de propiedades

**Rama**: `feat/006-properties-update` | **Fecha**: 2026-11-19 | **Spec**: [spec.md](./spec.md)

**Entrada**: Especificación ubicada en `specs/006-properties-update/spec.md`.

## Resumen

La iniciativa incorpora `PUT /api/properties/{id}` como corte vertical Minimal API para
actualizar una propiedad existente con datos comerciales y una imagen opcional.

El `UpdatePropertyHandler` buscará primero la entidad por identificador, aplicará la
actualización de los campos válidos y conservará `ImageUrl` cuando no exista una nueva
imagen. Si se adjunta una imagen válida, escribirá un archivo único bajo el directorio
público existente y reemplazará la URL persistida. Los archivos nuevos se eliminarán
ante cualquier fallo posterior de escritura o persistencia.

El cambio no requiere modificar el modelo EF Core ni generar una migración: reutiliza
`Property`, `PropertyStatus`, `AppDbContext` y la convención de imágenes aprobadas por
las iniciativas 003 y 005.

## Contexto técnico

**Lenguaje y versión**: .NET 11

**Dependencias principales**: ASP.NET Core Minimal APIs, EF Core, Npgsql,
FluentValidation y publicación de archivos estáticos desde `wwwroot`.

**Persistencia**: PostgreSQL con Npgsql. No requiere cambio de esquema ni migración.

**Pruebas**: xUnit e InMemory/SQLite según los patrones existentes del proyecto.
Solo se permiten pruebas unitarias, como exige la constitución.

**Plataforma objetivo**: Backend ASP.NET Core local y publicación de la API.

**Tipo de proyecto**: Solución web fullstack .NET, salvo que el alcance aprobado indique
lo contrario.

**Objetivos de rendimiento**:

- Mostrar el resultado en menos de 500 ms para al menos el percentil 95 de 100
  solicitudes funcionales válidas en el entorno de prueba.
- Validar como máximo una imagen por solicitud y admitir hasta 5.242.880 bytes.
- Usar operaciones asíncronas de EF Core y I/O sin bloquear el hilo.

**Restricciones**:

- Sin controllers, repositorios triviales ni MediatR.
- Sin cambios frontend.
- Sin modificación del modelo persistente ni migraciones.
- Sin autenticación ni autorización adicional.
- Sin eliminación obligatoria de la imagen anterior reemplazada.
- Sin exposición de rutas físicas en respuestas o datos persistidos.
- La operación debe preservar `imageUrl` si no llega imagen nueva.

**Escala y alcance**: Actualización individual de propiedades en el catálogo existente,
con como máximo una imagen opcional por solicitud.

## Decisiones de diseño

### Búsqueda y actualización

El handler resolverá `Property` con `context.Properties` y `FindAsync(id, cancellationToken)`
antes de escribir archivos o mutar entidades. Si no existe, devolverá un resultado 404
sin continuar.

Una vez encontrada la propiedad, validará el estado comercial consultando
`PropertyStatus`. Después aplicará mediante mapping explícito los campos:
`Title`, `Description`, `Address`, `Price`, `Status`, `BedroomCount`,
`BathroomCount` y `AreaSquareMeters`. `UpdatedAt` se establecerá con
`DateTimeOffset.UtcNow`.

Si no existe imagen, `ImageUrl` no se asignará ni se modificará.

### Solicitud y validación

`UpdatePropertyRequest` representará los datos multipart editables y un único
`IFormFile? Image`. `UpdatePropertyValidator` exigirá las mismas reglas comerciales
de la creación aprobada:

- `Title`: obligatorio y máximo 160 caracteres.
- `Description`: obligatoria y máximo 1.200 caracteres.
- `Address`: obligatoria y máximo 240 caracteres.
- `Price`: mayor o igual que cero.
- `Status`: obligatorio dentro de `Available`, `Rented` y `Maintenance`.
- `BedroomCount` y `BathroomCount`: mayores o iguales que cero.
- `AreaSquareMeters`: mayor que cero.

La validación de imagen distinguirá:

- Más de 5.242.880 bytes: 413.
- 0 bytes, extensión no admitida, `Content-Type` incompatible o firma real inválida: 415.
- PNG/JPG válido: extensión normalizada `.png`, `.jpg` o `.jpeg`, MIME compatible y
  firma binaria compatible.

La validación comercial debe devolver `400` con detalle identificable por campo. La
validación de archivo no debe devolver `400` ni crear nombres o archivos.

### Imagen y atomicidad

Cuando exista una imagen válida, el handler generará
`{Guid:N}.{extensión}` y escribirá el archivo bajo
`environment.WebRootPath/assets/properties` mediante `FileStream` asíncrono y modo
`CreateNew`, evitando reutilizar el nombre original.

El archivo se considerará nuevo hasta que `SaveChangesAsync` termine. Para una
actualización sin imagen no se tocará el sistema de archivos.

La operación debe usar una transacción cuando el proveedor sea relacional. El orden
será:

1. Buscar la propiedad.
2. Validar estado comercial.
3. Escribir la imagen nueva, si corresponde.
4. Aplicar campos y asignar la URL nueva.
5. Guardar en una transacción.
6. Confirmar y responder `200`.

Ante cancelación, excepción de escritura o excepción de persistencia, se hará rollback,
se eliminará el archivo nuevo recién escrito si existe y se conservará el estado previo
de la entidad y `imageUrl`. El sistema debe devolver `500` con ProblemDetails para
fallos internos sin exponer rutas físicas ni datos internos.

No se eliminará ni modificará la imagen anterior como parte de una operación exitosa;
su limpieza física queda fuera de esta iniciativa.

### Contratos HTTP

`UpdatePropertyResponse` expondrá `id`, `title`, `description`, `address`, `price`,
`status`, `bedroomCount`, `bathroomCount`, `areaSquareMeters` y `imageUrl`.

El slice registrará `PUT /api/properties/{id}`, delegará en
`UpdatePropertyHandler` y devolverá:

- `200 OK` con el cuerpo actualizado.
- `400` para validaciones comerciales.
- `413` para imágenes mayores de 5.242.880 bytes.
- `415` para archivo vacío, formato no permitido o contenido real inválido.
- `404` si la entidad no existe.
- `500` para fallos internos de almacenamiento o persistencia.

El endpoint aceptará `multipart/form-data`, usará el filtro de validación existente,
el auto-registro por `IHandler` e `ISlice`, y no expondrá entidades EF Core ni rutas físicas.

## Modelo de datos y contratos

### Propiedad persistida

No hay cambios persistentes. Se reutilizarán:

- `Id`: identificador existente.
- `Title`, `Description`, `Address`, `Price`, `Status`.
- `BedroomCount`, `BathroomCount`, `AreaSquareMeters`.
- `ImageUrl`: conserva el valor previo o recibe `/assets/properties/{fileName}`.
- `CreatedAt`: conserva su valor.
- `UpdatedAt`: se actualiza al confirmar.

### Contratos HTTP

`UpdatePropertyRequest` contendrá los datos comerciales y el `IFormFile` opcional.
`UpdatePropertyResponse` será un contrato explícito independiente de `Property`.
`UpdatePropertyMapping` únicamente copiará datos y generará la respuesta; no consultará
persistencia ni aplicará reglas de negocio.

## Decisiones de errores

- Búsqueda sin entidad: resultado `404`, sin validación de archivo ni escritura.
- Campos comerciales inválidos: `400` con errores por campo.
- Imagen vacía o real inválida: `415`, sin cambios ni archivo permanente.
- Imagen mayor de 5 MB: `413`, sin cambios ni archivo permanente.
- Estado desconocido: `400`, sin cambios ni archivo.
- Fallo de I/O o persistencia: `500`, rollback y limpieza del archivo nuevo.

No se debe usar `GetPendingMigrationsAsync`, `EnsureCreatedAsync` ni manual seeding.

## Pruebas y validación

Pruebas unitarias previstas:

- Actualización sin imagen conserva `ImageUrl` y modifica los campos comerciales.
- Actualización con PNG válido reemplaza `ImageUrl` y crea el archivo.
- Actualización con JPG válido acepta `.jpg` y `.jpeg`.
- Identificador inexistente devuelve 404 sin persistencia ni archivo.
- Datos comerciales inválidos devuelven 400 y no cambian la entidad.
- Estado desconocido devuelve 400 y no cambia la entidad.
- Archivo vacío devuelve 415.
- Firma, extensión, MIME o contenido inválido devuelven 415.
- Archivo mayor de 5.242.880 bytes devuelve 413.
- Fallo de escritura elimina el archivo parcial y no modifica la propiedad.
- Fallo de persistencia elimina el archivo nuevo y conserva `ImageUrl` anterior.
- Colisiones internas producen nombres UUID distintos.
- Cancelación se propaga durante búsqueda, persistencia y I/O.
- Actualización exitosa devuelve todos los campos y `200 OK`.

Comandos de verificación:

- `dotnet build app/backend/src/RealtorApi/RealtorApi.csproj`
- `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`

No se ejecutará `dotnet ef migrations add` ni `dotnet ef database update`, porque la
spec no modifica el esquema persistente.

Revisión manual posterior:

- Estado HTTP de 200/400/413/415/404/500.
- Conservación de `imageUrl` sin imagen.
- Reemplazo y atomicidad con imagen.
- Ausencia de archivos huérfanos tras fallos.
- Cancelación y logging estructurado.
- Muestra funcional de al menos 100 solicitudes válidas y percentil 95.

## Verificación de la constitución

**Punto de control**: validar antes de la investigación y volver a validar después del
diseño. Para cada principio aplicable, indicar cómo lo satisface el plan. Toda excepción
requiere justificación explícita y aprobación en la spec.

- [x] La iniciativa deriva de una spec aprobada y sus cambios son trazables a tareas.
- [x] El backend usa Minimal APIs y un corte vertical aislado.
- [x] No aplica UI, Blazor ni Refit en esta iniciativa.
- [x] No hay cambios persistentes ni migraciones; se reutiliza el modelo aprobado.
- [x] Las pruebas unitarias cubren actualización, validación, persistencia, imagen y fallos.
- [x] No se introducen dependencias ni patrones prohibidos.

**Excepciones y justificación**: Ninguna.

## Estructura del proyecto

### Documentación de la iniciativa

```text
specs/006-properties-update/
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
│           └── Features/
│               └── Properties/
│                   └── UpdateProperty/
└── backend/
    └── tests/
        └── RealtorApiTests/
            └── Features/
                └── Properties/
                    └── UpdateProperty/
```

**Decisión de estructura**: El caso de uso completo vivirá bajo
`Features/Properties/UpdateProperty`, junto al endpoint, solicitud, respuesta, mapping,
validator y handler. No se modificarán `AppDbContext`, entidades ni configuraciones
persistentes, porque el modelo existente ya admite `ImageUrl` opcional.

## Complejidad

Ninguna. No existen excepciones a la constitución ni a la arquitectura aprobada.
