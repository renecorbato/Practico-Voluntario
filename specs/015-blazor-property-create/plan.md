---
description: "Plan de implementación"
---

# Plan de implementación: Alta de inmuebles en RealtorWeb

**Rama**: `015-blazor-property-create` | **Fecha**: 2026-12-06 | **Spec**:
[spec.md](./spec.md)

**Entrada**: Especificación ubicada en
`specs/015-blazor-property-create/spec.md`.

**Tipo de iniciativa**: Ordinaria. Es una implementación frontend nueva que consume
la operación `CreateProperty` ya aprobada por la iniciativa 005; no introduce ni
modifica comportamiento de backend.

## Resumen

Crear una pantalla enrutable de alta en `RealtorWeb`, accesible desde el listado y
desde la navegación lateral. El formulario recogerá los ocho datos comerciales, permitirá
una imagen opcional y enviará una petición `multipart/form-data` a `CreateProperty`
mediante Refit. La validación local impedirá envíos inválidos; las respuestas de error
del servicio se presentarán como errores de operación y el alta exitosa volverá al
listado con confirmación visual.

## Contexto técnico

**Lenguaje y versión**: C# con .NET 11 y Razor Components.

**Dependencias principales**: Blazor Web App con renderizado interactivo, Refit,
Refit.HttpClientFactory, Lucide.Blazor y el sistema CSS propio en
`app/frontend/src/RealtorWeb/wwwroot/app.css`.

**Persistencia**: No aplica. El alta delega la persistencia en la operación backend
existente.

**Pruebas**: Suite xUnit del proyecto `app/frontend/test/RealtorWeb` para reglas puras
de formulario e imagen, compilación del proyecto frontend y recorrido manual unitario
de creación con y sin imagen.

**Plataforma objetivo**: Blazor Web App Interactive Server, ejecutada dentro de la
solución Realtor existente.

**Tipo de proyecto**: Frontend web dentro de la solución fullstack compartida.

**Objetivos de rendimiento**: Evitar solicitudes duplicadas durante el envío y evitar
que una navegación o respuesta tardía se presente como éxito. No se requieren objetivos
adicionales no definidos por la spec.

**Restricciones**:

- Consumir backend exclusivamente mediante `IPropertiesApi` registrado por Refit; no
  usar `HttpClient` directo ni crear otra instancia Refit fuera de DI.
- Mantener el backend, EF Core, PostgreSQL y las migraciones fuera del alcance.
- Presentar los estilos solo en `wwwroot/app.css`, reutilizando clases existentes y
  Lucide Icons para acciones e información visual.
- No crear estilos inline ni dependencias CSS adicionales.
- No declarar archivos vacíos o modificaciones simuladas para completar la especificación.

**Escala y alcance**: Una página enrutable, un componente de formulario de alta, una
extensión del contrato Refit de propiedades, un enlace en la navegación lateral, una
acción en el listado y ajustes unitarios de reglas visuales. No se crean entidades,
migraciones ni endpoints nuevos.

## Verificación de la constitución

**Punto de control**: validar antes de la investigación y volver a validar después del
diseño. Para cada principio aplicable, indicar cómo lo satisface el plan. Toda excepción
requiere justificación explícita y aprobación en la spec.

- [x] La iniciativa deriva de una spec aprobada y sus cambios son trazables a tareas.
  La implementación no comenzará hasta que se cumpla el flujo especificado.
- [x] El backend usa Minimal APIs y cortes verticales cuando forma parte del alcance.
  Esta iniciativa no modifica backend ni persistencia.
- [x] La UI usa Blazor y consume el backend mediante el contrato tipado existente de
  Refit, ampliado únicamente con `CreateProperty`.
- [x] Los cambios de persistencia siguen el flujo aprobado de EF Core y migraciones.
  No hay cambios de persistencia.
- [x] Se definen pruebas unitarias para reglas locales y validaciones ejecutables de
  compilación y recorrido manual proporcionales al cambio.
- [x] No se introducen dependencias ni patrones prohibidos; no se añade framework CSS.

**Excepciones y justificación**: Ninguna.

**Artefactos operativos opcionales**: Ninguno. Los datos, contratos e interfaces
necesarios se describen directamente en este plan. `tasks.md` contiene el registro
operativo obligatorio antes de implementar.

Esta es una iniciativa ordinaria, por lo que no aplica registrar evidencia retrospectiva
mediante `quickstart.md`.

## Estructura del proyecto

### Documentación de la iniciativa

```text
specs/015-blazor-property-create/
├── spec.md
├── plan.md
└── tasks.md
```

La fase de tareas ha creado `tasks.md`; cada cambio de implementación deberá estar
vinculado a una tarea antes de ejecutarse.
Los artefactos opcionales se crean únicamente si la constitución y una tarea aprobada lo
permiten expresamente.

### Código fuente

```text
app/frontend/src/RealtorWeb/
├── Components/
│   ├── Layout/NavMenu.razor
│   └── Pages/Home.razor
├── Features/Properties/Create/
│   ├── PropertyCreate.razor
│   ├── PropertyCreate.razor.cs
│   └── PropertyCreateModels.cs
├── Features/Properties/List/
│   └── PropertyList.razor
├── Services/Api/Properties/
│   └── IPropertiesApi.cs
└── wwwroot/app.css

app/frontend/test/RealtorWeb/
└── PropertyCreateRulesTests.cs
```

**Decisión de estructura**: Crear la experiencia de alta dentro del corte funcional
`Features/Properties/Create`, como componente Razor con código subyacente si supera
el umbral práctico de un único archivo. Exponer la ruta `/properties/create` desde
un componente page en ese subárbol. Mantener `IPropertiesApi` como único puerto Refit
para listado, detalle y creación. Añadir los accesos a `NavMenu` y `PropertyList` sin
crear una navegación paralela ni componentes de infraestructura nuevos.

## Diseño funcional y técnico

### Decisiones cerradas

#### Ruta y accesos

**Decisión**: Exponer el formulario en `/properties/create` y enlazarlo desde la
navegación lateral y desde una acción visible del listado.

**Motivo**: Cumple ambos accesos exigidos sin modificar rutas existentes ni duplicar
pantallas. Mantener el listado como origen principal permite volver a él después del
alta.

**Alternativas consideradas**: Abrir el formulario como modal desde la página principal.
Se descartó porque no existe un patrón modal establecido en el frontend y una ruta
enrutable ofrece mejor navegación y recuperación ante recargas o errores.

#### Modelo del formulario

**Decisión**: Usar un modelo frontend específico para el alta, con propiedades editables
para título, descripción, dirección, precio, estado, dormitorios, baños, superficie e
imagen. Separar el modelo visual del modelo de respuesta y de la entidad persistida.

**Motivo**: Permite representar entrada vacía y valores numéricos pendientes sin
mezclar tipos persistidos o respuestas del API con controles de edición.

**Alternativas consideradas**: Usar directamente la respuesta o entidades del backend.
Se descartó porque estas entidades no están diseñadas para datos pendientes, edición ni
mensajes de validación locales.

#### Validación local

**Decisión**: Validar localmente título 1 a 160 caracteres, descripción 1 a 1.200,
dirección 1 a 240, precio mayor o igual que cero, estado dentro de `Available`,
`Rented` y `Maintenance`, dormitorios y baños enteros mayores o iguales que cero,
superficie mayor que cero e imagen opcional.

**Motivo**: Los límites coinciden con la especificación backend existente y permiten
bloquear el envío antes de llamar al servicio.

**Alternativas consideradas**: Confiar únicamente en el backend. Se descartó porque
la interfaz debe impedir solicitudes locales inválidas y asociar errores comprensibles
al campo correspondiente.

La validación de imagen comprobará extensión `.png`, `.jpg` o `.jpeg`, `Content-Type`
compatible, tamaño máximo `5.242.880` bytes y una firma binaria mínima que demuestre
contenido PNG o JPEG. Los límites se aceptarán exactamente en el máximo permitido.

#### Validación de formularios

**Decisión**: Usar `DataAnnotations` en el modelo frontend específico del formulario
como única estrategia de validación local. Las reglas existentes se reflejarán mediante
atributos y `ValidationMessage`; las reglas adicionales de imagen se evaluarán en el
mismo flujo antes de construir la solicitud multipart.

**Motivo**: `EditForm` integra `DataAnnotationsValidator` y permite identificar campos,
presentar mensajes junto a ellos y bloquear el envío con una única fuente de validación
consistente.

#### Contrato Refit

**Decisión**: Ampliar `IPropertiesApi` con una operación `CreatePropertyAsync` marcada
como `POST` multipart. Construir los datos comerciales y el archivo opcional mediante
partes multipart sin usar `HttpClient` directo ni llamadas fuera de DI.

**Motivo**: Mantiene un único puerto tipado para el dominio Properties y coincide con
`multipart/form-data` publicado por `CreateProperty` en `v1.json`.

**Alternativas consideradas**: Enviar los datos como JSON e imagen por otro endpoint.
No aplica: `v1.json` define el alta como multipart y no existe otro contrato aprobado.

#### Errores del servicio

**Decisión**: Interpretar `ApiException` de Refit. Para `400`, leer el
`HttpValidationProblemDetails` publicado por el backend y asociar entradas `errors`
al campo correspondiente cuando se pueda identificar. Para `413`, `415`, `500` y otros
errores, mostrar un mensaje de operación comprensible sin confirmar éxito.

**Motivo**: La respuesta puede variar entre validación por campo, problema genérico y
fallo de comunicación. El diseño debe mostrar el detalle disponible sin depender de
un único código.

**Alternativas consideradas**: Mostrar el cuerpo HTTP completo. Se descartó por exponer
texto técnico y no ofrecer una asociación clara con los controles del formulario.

#### Envío y navegación

**Decisión**: Mantener un estado `isSubmitting`; deshabilitar el envío y reutilizar
una única ruta de ejecución hasta que termine la operación. Tras una respuesta exitosa,
navegar a `/` con el parámetro `?created=true`. El listado leerá ese parámetro al
inicializarse y mostrará una confirmación temporal de éxito distinta de sus estados de
error. No se podrá mostrar la confirmación si no existe una respuesta exitosa previa.

**Motivo**: Previene envíos duplicados y garantiza que solo una respuesta 201 comunique
éxito. El listado conserva el contexto posterior al alta.

**Alternativas consideradas**: Permanecer en el formulario después de crear. Se
descartó porque la spec exige volver al listado.

### Datos e interfaces

No se crean entidades persistidas ni migraciones. Las interfaces visibles son:

- Ruta frontend `/properties/create`.
- Acción visible `Crear inmueble` en el listado.
- Enlace `Crear inmueble` en la navegación lateral.
- Operación Refit existente `POST /api/properties` mediante `CreatePropertyAsync`.
- Respuesta exitosa con datos devueltos por `CreatePropertyResponse`.
- Respuestas `400`, `413`, `415`, `500` y fallos de transporte según el contrato OpenAPI.

### Validación y riesgos

Validaciones de diseño:

1. Compilar `app/frontend/src/RealtorWeb/RealtorWeb.csproj`.
2. Ejecutar `dotnet test app/frontend/test/RealtorWeb/RealtorWeb.Tests.csproj`.
3. Probar alta válida sin imagen y con una imagen PNG o JPG admisible.
4. Probar campos vacíos, límites máximos, números inválidos y estados fuera de catálogo.
5. Probar extensión incorrecta, contenido falso, tamaño superior a 5.242.880 bytes y
   MIME incompatible.
6. Probar 400 por campo, 413/415/500 y fallo de comunicación.
7. Confirmar que una operación en curso no permite segundo envío y que solo 201/éxito
   devuelve al listado con confirmación.

Riesgos principales:

- Las firmas o MIME reportados por el navegador pueden ser inconsistentes con el
  archivo real. La validación local debe tomar una decisión conservadora y el backend
  seguirá siendo autoridad final.
- Refit puede serializar partes nullable de forma distinta a la expectativa OpenAPI.
  El contrato debe comprobarse mediante el build y una prueba manual con imagen y sin
  imagen.
- El listado puede no reservar espacio para la acción cuando está vacío o cargando.
  La implementación deberá asegurar que el acceso sea visible sin depender de que
  existan propiedades.

## Verificación posterior al diseño

- Spec aprobada y alcance ordinario confirmado.
- Sin persistencia, backend, endpoints ni migraciones nuevos.
- Contrato existente identificado en `v1.json`.
- Arquitectura frontend alineada con Blazor, Razor Components, Refit, Lucide y CSS propio.
- Validaciones locales y errores de servicio definidos.
- Sin aclaraciones técnicas pendientes ni excepciones constitucionales.

## Complejidad

Ninguna. No existe una excepción constitucional que requiera justificación adicional.
