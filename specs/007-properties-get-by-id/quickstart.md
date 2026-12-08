# Quickstart de Validación: Consulta de propiedad por identificador

## Objetivo

Validar que `GET /api/properties/{id}` devuelve una propiedad pública, responde con
ProblemDetails ante identificadores inválidos o inexistentes y construye una URL absoluta
de imagen con el esquema y host efectivos de la solicitud.

## Prerrequisitos

- Backend iniciado y accesible.
- Base de datos inicializada por las migraciones y seeding aprobados.
- Al menos una propiedad persistida con imagen.

## Preparación

Obtén un identificador existente desde `GET /api/properties` y conserva su campo `id`.

## Escenario 1: Propiedad existente

Reemplaza `{id}` por un Guid existente y ejecuta:

```powershell
curl.exe -i "http://localhost:5023/api/properties/{id}"
```

Resultado esperado:

- Estado 200.
- Cuerpo JSON con `id`, `title`, `description`, `address`, `price`, `status`,
  `bedroomCount`, `bathroomCount`, `areaSquareMeters` e `imageUrl`.
- Si existe imagen, `imageUrl` comienza por el origen efectivo de la solicitud y contiene
  `/assets/properties/`.
- Si no existe imagen, `imageUrl` es `null`.
- No aparece una ruta física ni metadatos de paginación.

## Escenario 2: Propiedad inexistente

Reemplaza `{id}` por un Guid válido que no esté registrado:

```powershell
curl.exe -i "http://localhost:5023/api/properties/00000000-0000-0000-0000-000000000001"
```

Resultado esperado:

- Estado 404.
- Cuerpo `application/problem+json`.
- Sin metadatos de paginación ni datos parciales.

## Escenario 3: Identificador inválido

```powershell
curl.exe -i "http://localhost:5023/api/properties/no-es-un-guid"
```

Resultado esperado:

- Estado 400.
- Cuerpo `application/problem+json`.
- Detalle asociado al parámetro `id`.

## Escenario 4: Host y esquema variables

Realiza la consulta contra una base URL distinta válida para el entorno, por ejemplo HTTPS,
y verifica la respuesta de una propiedad con imagen.

Resultado esperado:

- `imageUrl` usa el mismo esquema y host efectivos de la solicitud.
- El valor termina en `/assets/properties/{fileName}`.
- No se fuerza `localhost` ni se devuelve una ruta relativa.

## Ejecución de pruebas

```powershell
dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj
```

Resultado esperado:

- Prueba verde para propiedad existente.
- Prueba verde para propiedad inexistente.
- Prueba verde para identificador inválido.
- Prueba verde para URL absoluta de imagen.
- Prueba verde para propiedad sin imagen.
- Prueba verde para propagación de cancelación.

## Referencias

- Especificación: `specs/007-properties-get-by-id/spec.md`
- Contrato OpenAPI:
  `specs/007-properties-get-by-id/contracts/backend-properties-get-by-id.openapi.yaml`
- Modelo de datos: `specs/007-properties-get-by-id/data-model.md`

## Evidencia de validación

- Fecha: 2026-11-22
- Compilación: `dotnet build app/backend/src/RealtorApi/RealtorApi.csproj`
- Resultado: compilación correcta, 0 errores y 0 advertencias.
- Suite: `dotnet test app/backend/tests/RealtorApiTests/RealtorApiTests.csproj`
- Resultado: 74 pruebas superadas, 0 fallidas y 0 omitidas.
- Pruebas específicas: 9 pruebas superadas para `GetPropertyById`.
- Validación HTTP real iniciada en `http://localhost:5179`:
  - Identificador seed existente: 200 y `imageUrl` igual a
    `http://localhost:5179/assets/properties/1.png`.
  - Guid válido inexistente: 404 con ProblemDetails.
  - Identificador con formato inválido: 400 con detalle asociado a `Id`.
