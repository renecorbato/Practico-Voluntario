---
description: "Plan de implementación"
---

# Plan de implementación: Eliminación de inmuebles en Realtor

**Rama**: `017-blazor-delete-property` | **Fecha**: 2026-12-07 | **Spec**:
[spec.md](./spec.md)

**Entrada**: Especificación aprobada ubicada en
`specs/017-blazor-delete-property/spec.md`.

**Tipo de iniciativa**: Ordinaria. La iniciativa agrega el extremo backend de
eliminación y una acción frontend completa sin modificar el modelo persistente.

## Resumen

Implementar una eliminación física de una propiedad por identificador Guid mediante
`DELETE /api/properties/{id}` y una acción reutilizable en las vistas de listado y
detalle de Blazor. El backend seguirá la arquitectura de vertical slice con un
`ISlice`, `IHandler`, validación FluentValidation y `ProblemDetails`. El frontend
consumirá exclusivamente el cliente Refit tipado, solicitará confirmación antes del
envío y mantendrá estados de progreso, éxito y error consistentes.

La fuente funcional es exclusivamente el `spec.md` de esta iniciativa. Las
implementaciones existentes de listado y detalle serán extendidas sin crear rutas,
clientes o patrones paralelos.

## Contexto técnico

**Lenguaje y versión**: C# con .NET 11 y Razor Components.

**Dependencias principales**: ASP.NET Core Minimal APIs, EF Core, Npgsql,
FluentValidation, Refit con IHttpClientFactory y Lucide Icons disponibles en la
solución.

**Persistencia**: PostgreSQL con EF Core. Se elimina físicamente el registro
`Property` sin agregar columnas, relaciones, índices ni migraciones.

**Pruebas**: Pruebas unitarias xUnit en los proyectos backend y frontend existentes.
La constitución limita las pruebas automatizadas a unitarias salvo aprobación explícita
en spec y plan. No se incorporan pruebas de integración o navegador.

**Plataforma objetivo**: Blazor Web App Interactive Server y ASP.NET Core Minimal API
dentro de la solución `Realtor` compartida.

**Tipo de proyecto**: Funcionalidad fullstack en la solución existente.

**Objetivos de rendimiento**: Para solicitudes válidas, el percentil 95 del endpoint
deberá ser igual o inferior a 500 ms en una muestra funcional de al menos 100
solicitudes válidas y existentes. El frontend iniciará una sola solicitud por
confirmación en curso.

**Restricciones**:

- Exponer la operación pública sin autenticación ni autorización adicionales.
- Responder `204 No Content` sin cuerpo tras eliminar; responder `400` por Guid
  inválido y `404` por recurso inexistente mediante `ProblemDetails`.
- No eliminar, modificar ni consultar `imageUrl` como archivo. La eliminación solo
  removrá el registro persistido.
- Mantener el estado físico de las demás propiedades sin cambios parciales.
- Propagar `CancellationToken` en backend y frontend.
- Consumir `DELETE` únicamente mediante `IPropertiesApi` registrado con Refit.
- Mantener estilos propios en `wwwroot/app.css`; reutilizar componentes y Lucide Icons
  existentes sin frameworks CSS ni estilos inline.

**Escala y alcance**: Una propiedad por solicitud, dos ubicaciones de acción
(listado y detalle), una confirmación reutilizable y actualización inmediata de las
vistas disponibles.

## Verificación de la constitución

**Punto de control inicial y posterior al diseño**: se revisó la constitución antes
de definir el diseño y se volvió a contrastar el plan cerrado con sus principios.

- [x] La iniciativa deriva de una spec aprobada y sus cambios quedarán trazados a
  tareas específicas en `tasks.md`.
- [x] El backend usa Minimal APIs, `ISlice`, `IHandler`, validación y
  `ProblemDetails`, según la arquitectura vigente.
- [x] El frontend usa Razor Components y ampliará el único cliente Refit tipado de
  propiedades.
- [x] No se modifica el modelo EF Core ni se generan migraciones; solo se elimina una
  entidad mediante el contexto existente.
- [x] Las pruebas unitarias cubrirán validación, identificación, estados de resultado
  y reglas de prevención de duplicados comprobables.
- [x] No se agregan frameworks, paquetes ni patrones prohibidos.

**Excepciones y justificación**: Ninguna.

**Artefactos operativos opcionales**: Ninguno. Esta operación no requiere cambio de
modelo, por lo que no se crea `data-model.md`. Tampoco se crean contratos separados:
el contrato HTTP se resolverá en el endpoint y su documentación OpenAPI mediante el
proceso posterior, si la tarea correspondiente lo exige. Las decisiones de datos,
validación, integración y pruebas quedan descritas en este plan y se trasladarán a
`tareas.md`.

Esta iniciativa es ordinaria; no aplica evidencia retrospectiva ni `quickstart.md`.

## Investigación y decisiones de diseño

### Eliminación persistente

**Decisión**: Implementar eliminación física con EF Core. El handler buscará la
propiedad por Guid, devolverá not found si no existe y llamará `Remove` solo sobre la
entidad encontrada antes de `SaveChangesAsync`.

**Racional**: La spec exige que el registro desaparezca de listado y detalle sin
filtros adicionales y excluye soft delete. Una eliminación física satisface ambos
comportamientos y no requiere migración ni cambio de entidad.

**Alternativas consideradas**: Soft delete con columna de estado. Se descarta porque
la spec confirmó eliminación física y exigiría modificar el modelo y todas las
consultas normales.

### Identificador y respuestas HTTP

**Decisión**: Validar el formato Guid canónico vigente con un validator cerca del
slice. La respuesta exitosa será `204 No Content` sin cuerpo. Un Guid válido sin
registro será `404 ProblemDetails`; un formato inválido será `400
ValidationProblemDetails` asociado a `id`.

**Racional**: Las iniciativas anteriores usan Guid canónico y `ProblemDetails` para
400/404. Reutilizar esas convenciones evita respuestas divergentes y satisface la
clarificación registrada.

**Alternativas consideradas**: Usar el binding de ruta tipado para producir 404 por
ruta. Se descarta porque el proyecto exige validación y respuesta coherente y ya
mantiene validadores específicos para id.

### Concurrencia

**Decisión**: El handler hará una búsqueda y una eliminación dentro de una sola
operación persistida. Dos solicitudes concurrentes podrán obtener diferentes estados:
solo la primera encontrará y eliminará la entidad; la segunda responderá 404 si
EF Core ya refleja su ausencia.

**Racional**: No se necesita lógica adicional de bloqueo para este alcance. El
resultado observable puede ser 204 para la primera solicitud y 404 para la segunda,
sin errores 500 esperados.

**Alternativas consideradas**: Bloqueo pesimista o control transaccional adicional.
Se descarta sin requisito que lo justifique y por su complejidad en PostgreSQL.

### Contrato frontend

**Decisión**: Extender `IPropertiesApi` con un método tipado Refit `DeletePropertyAsync` sobre
`DELETE /api/properties/{id}`. El método será el único punto frontend que invoque el
endpoint de eliminación.

**Racional**: El proyecto ya usa un único contrato Refit para sus operaciones de
propiedades y la spec exige esa reutilización.

**Alternativas consideradas**: HttpClient directo o un servicio paralelo. Se descartan
porque contradicen RF-016 y las convenciones existentes.

### Confirmación y ubicación de la acción

**Decisión**: Crear o reutilizar un componente compartido de confirmación para mostrar
nombre o id, Confirmar y Cancelar. Extender `PropertyCard` y la vista de detalle con
acciones que abran el diálogo; desde el detalle se navegará al listado tras 204.

**Racional**: El mismo diálogo elimina duplicación y garantiza que cancelar nunca
envía una solicitud. Las ubicaciones cubren todos los accesos requeridos por la spec.

**Alternativas consideradas**: Confirmación nativa `confirm()`, botones separados por
vista o navegación directa. Se descartan por falta de reutilización, consistencia visual
y control adecuado del estado de progreso.

### Estado de solicitud y errores

**Decisión**: Mantener una sola operación activa por propiedad mediante bloqueo local
de la acción y botón deshabilitado con progreso. Un 204 retira la tarjeta o redirige
desde detalle; 404, 400 y fallos de transporte muestran error comprensible sin retirar
ni modificar la propiedad. Cancelar e cerrar el diálogo no inicia ni mantiene una
solicitud.

**Racional**: Esta combinación satisface prevención de duplicados, preservación ante
fallos y navegación solo después de una respuesta confirmada. Los resultados antiguos
se invalidarán al abandonar o cambiar la vista.

**Alternativas consideradas**: Retirar optimistamente la propiedad antes de recibir
la respuesta o mostrar éxito para cualquier 2xx. Se descartan porque contradicen la
preservación ante errores y la confirmación explícita de `204`.

### Imagen asociada

**Decisión**: El handler no inspeccionará ni tocará `imageUrl`. No se eliminará el
archivo local ni el recurso externo y la eliminación seguirá adelante aun cuando el
recurso ya no exista.

**Racional**: La spec excluye explícitamente la limpieza de recursos y la convierte en
causa potencial de huérfanos, no de fallo de eliminación.

**Alternativas consideradas**: Eliminar el archivo cuando exista o intentar eliminar
recursos remotos. Se descartan por estar fuera de alcance y por introducir efectos
secundarios no aprobados.

## Validación y pruebas

### Backend

- Probar que un Guid válido existente produce un resultado sin encontrar el registro
  en listado/detalle y mantiene las demás propiedades.
- Probar que un Guid válido inexistente produce 404 sin efectos secundarios.
- Probar que un id inválido produce 400 con el campo `id`.
- Probar que una propiedad con `imageUrl` conserva o deja fuera de alcance el recurso
  asociado mientras desaparece su registro.
- Probar compilación y validación OpenAPI del endpoint registrado por reflexión.

### Frontend

- Probar reglas puras de la confirmación y estados de progreso/éxito/error.
- Probar que Cancelar no activa la operación Refit.
- Probar que solicitudes repetidas producen una sola ejecución activa.
- Probar retirada de la tarjeta tras 204 y redirección desde detalle al listado.
- Probar que 404, 400, error de transporte y respuesta inesperada dejan la propiedad
  visible y distinta de éxito.

La latencia de al menos 100 solicitudes válidas y la concurrencia se verificarán
mediante una validación funcional manual puntual contra el entorno local con
PostgreSQL, después de 10 solicitudes de calentamiento excluidas de CE-001. No se
creará una suite automatizada de integración ni se incorporará una herramienta de
rendimiento nueva. Los resultados deberán registrar método, latencia p95 y conteo de
respuestas 204/404/500. Las pruebas automatizadas continuarán limitadas a unitarias.

## Verificación de diseño y ejecución

- Comando posterior: `dotnet test app/Realtor.sln --no-restore` o el filtro de plataforma
  definido por `run-tests` para los proyectos unitarios afectados.
- Comando de compilación: `dotnet build app/Realtor.sln --no-restore`.
- Resultado esperado: compilación limpia y pruebas unitarias aprobadas sin introducir
  migraciones ni dependencias nuevas.
- Validación funcional: endpoint validado para 204, 400 y 404; listado sin registro
  eliminado; detalle 404; cancelación sin solicitud; duplicados evitados; detalle
  redirige al listado con éxito.

## Estructura del proyecto

### Documentación de la iniciativa

```text
specs/017-blazor-delete-property/
├── spec.md
├── plan.md
└── tasks.md
```

No se crearán `data-model.md`, `research.md`, `quickstart.md` ni `contracts/` porque
la eliminación no cambia el modelo ni aporta una ambigüedad técnica que requiera esos
artefactos operativos opcionales.

### Código fuente previsto

```text
app/backend/src/RealtorApi/Features/Properties/DeleteProperty/
├── DeletePropertySlice.cs
├── DeletePropertyValidator.cs
├── DeletePropertyHandler.cs
└── DeletePropertyQuery.cs

app/frontend/src/RealtorWeb/
├── Features/Properties/List/PropertyCard.razor
├── Features/Properties/List/PropertyList.razor
├── Features/Properties/List/PropertyList.razor.cs
├── Features/Properties/Detail/PropertyDetailView.razor
├── Features/Properties/Detail/PropertyDetailView.razor.cs
├── Features/Properties/Delete/PropertyDeleteConfirmation.razor
├── Features/Properties/Delete/PropertyDeleteModels.cs
├── Services/Api/Properties/IPropertiesApi.cs
└── wwwroot/app.css

app/backend/tests/RealtorApiTests/
app/frontend/test/RealtorWeb/
```

**Decisión de estructura**: Backend y frontend extienden sus estructuras existentes
por feature y caso de uso. El backend mantiene el nuevo corte `DeleteProperty` junto a
los demás casos de uso de propiedades. El frontend reutiliza la tarjeta, el detalle, el
listado y el único puerto Refit, y coloca únicamente el diálogo y sus reglas puras en
una feature compartida de eliminación.

## Complejidad

Ninguna. No se introducen excepciones arquitectónicas, migraciones, dependencias,
contratos paralelos ni abstracciones adicionales.

| Excepción | Motivo necesario | Alternativa más simple descartada y por qué |
|---|---|---|
| Ninguna | No aplica | No aplica |
