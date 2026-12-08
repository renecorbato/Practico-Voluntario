---
name: 017-blazor-delete-property
agent: speckit.specify
---

/speckit.specify


Crear la especificación 017-blazor-delete-property para definir el caso de uso de eliminación de una propiedad del catálogo Realtor, de extremo a extremo: slice Minimal API en backend y acción de eliminación en el frontend Blazor Web App mediante cliente Refit tipado. Con esta spec se completa el ciclo CRUD iniciado en las specs 003 a 016 (listado, detalle, create, update).

Backend (Minimal API):
La especificación debe cubrir un endpoint público DELETE /api/properties/{id}, sin autenticación, coherente con los demás endpoints existentes, siguiendo la arquitectura Vertical Slice y las convenciones del proyecto.

Reglas funcionales backend obligatorias:
1. RF-01: eliminar la propiedad cuyo id coincida con el valor de la ruta.
2. RF-02: respuesta exitosa 204 No Content, sin cuerpo.
3. RF-03: si la propiedad no existe, 404 Not Found, sin cambios ni efectos secundarios.
4. RF-04: si el id tiene un formato inválido (según el tipo de id vigente en el proyecto), 400 Bad Request.
5. RF-05: tras una eliminación exitosa, la propiedad no debe aparecer en el listado ni en el detalle por id (este último debe responder 404).
6. RF-06: la eliminación no debe modificar ni eliminar otras propiedades.
7. RF-07: acceso público, sin autenticación.

Frontend (Blazor Web App):
1. RF-08: antes de ejecutar la eliminación, solicitar confirmación explícita del usuario.
2. RF-09: tras una eliminación exitosa, retirar la propiedad de la vista actual, impedir que el usuario siga interactuando con ella y mostrar un mensaje de éxito.
3. Si la operación falla, mostrar un mensaje de error comprensible, mantener la propiedad visible y dejar la interfaz en un estado consistente.
4. Invocar el endpoint exclusivamente mediante el cliente Refit tipado existente.
5. Deshabilitar la acción y mostrar estado de progreso mientras la solicitud está en curso, para evitar envíos duplicados.

Decisiones que la spec debe resolver y justificar explícitamente (propuesta por defecto, a validar en speckit.clarify):
1. Tipo de eliminación: eliminación física, por simplicidad y por cumplir RF-05 sin filtros adicionales. Si se elige soft delete, documentar el impacto en el modelo de datos y garantizar que las consultas normales excluyan los registros eliminados.
2. Imagen asociada (imageUrl): se elimina solo el registro de la propiedad; la eliminación del archivo o recurso referenciado queda explícitamente fuera de alcance. Documentar la consecuencia (posibles archivos huérfanos) y que la eliminación no falla si el recurso no existe o es externo.
3. Estrategia de confirmación: diálogo modal reutilizable, con acciones Confirmar y Cancelar, que muestre el nombre o identificador de la propiedad a eliminar.
4. Ubicación de la acción: disponible en el listado y en la página de detalle. Tras eliminar desde el detalle, redirigir al listado con mensaje de éxito.

La spec debe incluir:
1. Historias de usuario por prioridad (P1/P2/P3) con escenarios independientes:
   - P1: eliminar una propiedad existente (204, desaparece del catálogo, las demás permanecen intactas).
   - P2: eliminar desde el listado y desde el detalle con confirmación, mensaje de éxito y actualización de la vista; cancelar la confirmación sin enviar ninguna solicitud.
   - P3: rechazos y errores: 404 por id inexistente, 400 por id inválido, error del backend o pérdida de conexión con mensaje comprensible y estado consistente.
2. Requisitos funcionales testables (FR) con el mismo nivel de detalle que las specs de create y update, cubriendo backend y frontend.
3. Escenarios de aceptación (Dado/Cuando/Entonces) para: eliminar existente, eliminar inexistente, id inválido, demás propiedades intactas, eliminar desde el listado, cancelar la eliminación y error durante la eliminación.
4. Edge cases, como mínimo:
   - Eliminar una propiedad ya eliminada por otra solicitud: la segunda operación responde 404.
   - Dos eliminaciones concurrentes sobre el mismo id: una responde 204 y la otra 404, sin errores 500.
   - Propiedad con valor asociado en imageUrl.
   - Respuesta de error o pérdida de conexión durante la operación.
   - Múltiples clics o solicitudes mientras la primera sigue en proceso.
   - Consultar el detalle de una propiedad después de eliminarla.
5. Criterios de éxito medibles (SC), incluyendo latencia p95 del endpoint en una muestra funcional de solicitudes válidas, 0 propiedades ajenas afectadas y 0 solicitudes enviadas al cancelar la confirmación.
6. Alineación explícita con la arquitectura Vertical Slice existente:
   - slice + handler + validator (+ mapping solo si aplica, sin lógica de negocio).
   - auto-registro por IHandler e ISlice.
   - en frontend, reutilización del cliente Refit tipado y de los componentes compartidos.
7. Compatibilidad con las specs previas (001-016: foundation, persistencia, listado, detalle, create y update) y con la gobernanza Spec-Driven del repositorio.

Flujo posterior obligatorio: speckit.specify → speckit.plan → speckit.tasks → speckit.implement, generando como mínimo specs/017-blazor-delete-property/spec.md, plan.md y tasks.md (y data-model.md si la decisión de tipo de eliminación lo requiere).