# Modelo de datos: Consulta de propiedad por identificador

## Entidad consultada: Property

Descripción: Recurso persistido definido y poblado por las iniciativas previas.

Campos utilizados por la consulta:

- `Id` (Guid, requerido): identificador público de la propiedad.
- `Title` (string, requerido).
- `Description` (string, requerido).
- `Address` (string, requerido).
- `Price` (decimal, requerido).
- `Status` (estado comercial persistido, requerido).
- `BedroomCount` (entero, requerido).
- `BathroomCount` (entero, requerido).
- `AreaSquareMeters` (decimal, requerido).
- `ImageUrl` (string nullable): referencia relativa persistida cuando existe imagen.

## Contrato público unitario

- `id`: Guid.
- `title`: string.
- `description`: string.
- `address`: string.
- `price`: decimal.
- `status`: string.
- `bedroomCount`: entero.
- `bathroomCount`: entero.
- `areaSquareMeters`: decimal.
- `imageUrl`: string absoluto nullable.

## Reglas

- `id` debe ser Guid válido.
- La consulta debe no devolver metadatos de paginación.
- `status` debe conservar el mismo valor público utilizado por la especificación 004.
- Si `ImageUrl` existe, representa `/assets/properties/{fileName}` internamente y la
  respuesta construye una URL absoluta con el esquema y host efectivos de la solicitud.
- Si `ImageUrl` no existe, la respuesta pública usa `null`.
- El contrato público no contiene entidades EF ni propiedades de navegación.
