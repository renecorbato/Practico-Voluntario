# Plan técnico retrospectivo: Referencias compartidas para componentes de funcionalidades

**Rama**: `hotfix/import-razor-utils` | **Fecha**: 2026-12-03 | **Spec**:
[spec.md](./spec.md)

**Entrada**: Especificación ubicada en
`specs/014-feature-razor-imports/spec.md`.

## Resumen

Este plan documenta retrospectivamente el hotfix visible en la rama. El cambio de
código consiste en añadir un archivo de importaciones compartidas dentro del árbol
`Features`. Las importaciones ya existentes en `Components` solo cubren su propio
subárbol; no se heredan automáticamente desde el directorio hermano `Features`.

La adición replica las importaciones comunes ya usadas por los componentes de
`Components`, de modo que el subárbol de funcionalidades dispone del mismo contexto de
referencias. No modifica la lógica de los componentes, la interfaz en ejecución, las
rutas, los contratos, la persistencia ni las dependencias.

La revisión de Git encontró el archivo de `Features` como una adición sin seguimiento.
El diff versionado actual contiene cambios documentales en `.specify/feature.json` y
`.github/copilot-instructions.md`, que seleccionan esta iniciativa y su plan. No hay
cambios versionados de código de aplicación.

## Contexto técnico

**Lenguaje y versión**: .NET 11, SDK de la solución
`11.0.100-preview.5.26302.115`.

**Dependencias principales**: Blazor Web App con Razor Components. El hotfix no agrega
ni actualiza paquetes.

**Persistencia**: No aplica.

**Pruebas**: Compilación del proyecto `RealtorWeb` y pruebas unitarias xUnit existentes.
La persona solicitante confirma que también completó satisfactoriamente la regresión
manual de listado y detalle y recopiló evidencia; esa evidencia no se adjuntó a estos
documentos ni fue inspeccionada de forma independiente.

**Plataforma objetivo**: Proyecto frontend `RealtorWeb`, destino `net11.0`.

**Tipo de proyecto**: Frontend Blazor de la solución Realtor.

**Objetivos de rendimiento**: No aplica. El cambio afecta únicamente el contexto de
compilación.

**Restricciones**:

- Documentar el cambio existente sin rediseñarlo ni modificar código.
- No modificar comportamiento de interfaz, servicios, contratos ni endpoints.
- No introducir dependencias, persistencia o cambios en backend.
- Distinguir la validación manual reportada por la persona solicitante de la evidencia
  que no se adjuntó ni se inspeccionó de forma independiente.

**Escala y alcance**: Un archivo de contexto compartido para el subárbol de
funcionalidades y los componentes Razor existentes bajo ese subárbol.

## Causa raíz

Las importaciones de Razor se aplican al directorio donde se encuentran y a sus
descendientes, no a directorios hermanos. El archivo de importaciones existente en
`Components` no proporciona su contexto a los componentes ubicados en `Features`.
Consecuentemente, el subárbol de funcionalidades carecía de un ámbito propio para las
referencias compartidas que usan los componentes Razor.

La evidencia disponible permite identificar esta causa estructural y el propósito de la
adición. No se conserva una compilación del estado anterior al hotfix; por ello, no se
afirma que se haya reproducido un error concreto antes del cambio.

## Componentes afectados y solución aplicada

El único cambio de código identificado es
`app/frontend/src/RealtorWeb/Features/_Imports.razor`. Su ubicación extiende las
importaciones compartidas al subárbol de funcionalidades y su contenido coincide con el
de `app/frontend/src/RealtorWeb/Components/_Imports.razor`.

El alcance de ese subárbol incluye los componentes Razor existentes:

- `Features/Properties/List/PropertyList.razor`
- `Features/Properties/List/PropertyCard.razor`
- `Features/Properties/List/PropertyListState.razor`
- `Features/Properties/Detail/PropertyDetailView.razor`

Los archivos de código subyacente, páginas host, servicios, contratos Refit y
componentes fuera de `Features` no tienen cambios en este hotfix.

## Decisiones técnicas observadas

### Mantener el ámbito separado por subárbol

**Decisión aplicada**: Añadir el contexto de importaciones a `Features` sin alterar el
archivo existente en `Components`.

**Motivo**: Los dos directorios son subárboles hermanos. Mantener el alcance local evita
propagar importaciones de funcionalidades a otras áreas de la aplicación.

**Alternativas no aplicadas**: Añadir importaciones individualmente en cada componente
o moverlas a un ámbito superior. Se documentan solo para explicar el alcance observado;
este plan no propone cambiar la solución existente.

### Reutilizar el conjunto existente

**Decisión aplicada**: El nuevo archivo contiene las mismas importaciones que el archivo
de `Components`.

**Motivo**: La adición iguala el contexto de compilación de ambos subárboles sin añadir
paquetes ni modificar otros componentes.

**Riesgo asociado**: Al mantenerse dos copias, una modificación futura de las
importaciones de `Components` no se reflejaría automáticamente en `Features`.

### Sin cambios en ejecución

**Decisión aplicada**: No cambiar páginas, manejadores, servicios, llamadas Refit,
estilos ni configuración de ejecución.

**Evidencia**: La única adición de código en el árbol de trabajo es un archivo de
importaciones de Razor. El resultado actual compila y las pruebas unitarias existentes
pasan. La persona solicitante informa que la regresión manual de la interfaz terminó
satisfactoriamente y que recopiló evidencia; no se adjuntó un artefacto para su revisión
independiente.

## Datos e interfaces

No se introducen entidades, datos persistentes, migraciones, endpoints ni contratos
externos. El cambio solo afecta qué referencias están disponibles al compilar
componentes Razor bajo `Features`.

No se espera un cambio observable para las personas usuarias. Las vistas y controles del
listado y del detalle permanecen en sus componentes existentes. La persona solicitante
confirma que su recorrido manual no observó regresiones; la evidencia correspondiente
no se adjuntó ni fue revisada independientemente.

## Riesgos y posibles efectos secundarios

- **Divergencia de importaciones**: los archivos de `Components` y `Features` pueden
  quedar desincronizados si se modifica solo uno.
- **Resolución de nombres**: las importaciones se aplican a todos los componentes
  descendientes de `Features`; una referencia adicional podría hacer ambiguo un nombre
  en componentes futuros.
- **Dependencias menos explícitas**: un componente podría compilar por una importación
  compartida sin declarar localmente de qué espacio de nombres depende.
- **Cobertura limitada**: las pruebas unitarias existentes no verifican de forma
  específica el alcance de importaciones. La validación manual fue reportada como
  satisfactoria por la persona solicitante, pero su evidencia no está adjunta para una
  revisión independiente.
- **Causa previa no reproducida**: no hay evidencia de una compilación previa al hotfix
  que demuestre un error concreto; la causa se deriva del alcance de directorios y de la
  adición encontrada.
- **Advertencia de paquete**: `dotnet test` reportó NU1902 para
  `Microsoft.AspNetCore.Components` 7.0.3. No forma parte del cambio y no se modificaron
  dependencias.

## Validación realizada

Las comprobaciones realizadas con el archivo de importaciones presente fueron:

| Comprobación | Resultado |
|---|---|
| `dotnet build app/frontend/src/RealtorWeb/RealtorWeb.csproj --no-restore` | Correcta; 0 advertencias y 0 errores. |
| `dotnet test app/frontend/test/RealtorWeb/RealtorWebTests.csproj --no-restore` | Correcta; 11 pruebas aprobadas, 0 fallidas. Emitió NU1902 para el paquete existente indicado arriba. |
| Recorrido manual de listado y detalle en navegador | La persona solicitante confirma que se completó satisfactoriamente y que recopiló evidencia. El artefacto no se adjuntó ni se inspeccionó independientemente. |

Las pruebas existentes verifican reglas del detalle y la detección del componente
principal. No contienen una prueba específica que falle si se elimina el archivo de
importaciones de `Features`. La validación manual reportada cubre el comportamiento de
la aplicación, pero no sustituye una prueba automatizada del alcance de importaciones.

## Verificación de la constitución

- [ ] La iniciativa deriva de una spec aprobada y sus cambios son trazables a tareas.
  La spec permanece en estado `Borrador`; este plan es retrospectivo y no autoriza
  implementación. La aprobación y la trazabilidad a tareas corresponden a las fases
  siguientes si se solicitan.
- [x] El backend usa Minimal APIs y cortes verticales cuando forma parte del alcance.
  No forma parte del alcance.
- [x] La UI usa Blazor y consume el backend mediante contratos tipados y Refit cuando
  aplica. No se cambian consumo ni contratos.
- [x] Los cambios de persistencia siguen el flujo aprobado de EF Core y migraciones.
  No hay cambios de persistencia.
- [x] Se definen pruebas y validaciones proporcionales al comportamiento modificado. Se
  compilaron el frontend y se ejecutó la suite unitaria; la persona solicitante confirma
  que la regresión manual se completó satisfactoriamente y recopiló evidencia, que no
  está adjunta para revisión independiente.
- [x] No se introducen dependencias o patrones prohibidos por la constitución.

**Excepciones y justificación**: La persona solicitante indica que el hotfix se
implementó antes de crear esta documentación y solicita un registro retrospectivo. Esta
justificación documenta la secuencia histórica, pero no cambia el estado `Borrador`, no
convierte las tareas retrospectivas en autorización de implementación y no afirma que
se cumpla la excepción constitucional de regularización, limitada a iniciativas
`Implementada` sin `tasks.md`. Cualquier uso de este registro como trazabilidad formal
debe resolverse en el flujo de gobernanza; el estado no se modifica manualmente.

## Estructura del proyecto

### Documentación de la iniciativa

```text
specs/014-feature-razor-imports/
├── spec.md
├── plan.md
├── tasks.md
└── checklists/
    └── requirements.md
```

### Código fuente observado

```text
app/frontend/src/RealtorWeb/
├── Components/
│   └── _Imports.razor
└── Features/
    ├── _Imports.razor (adición observada)
    └── Properties/
        ├── List/
        │   ├── PropertyList.razor
        │   ├── PropertyCard.razor
        │   └── PropertyListState.razor
        └── Detail/
            └── PropertyDetailView.razor
```

**Decisión de estructura**: El único cambio de código encontrado está en el ámbito de
`Features`. No hay cambios en el backend ni en los componentes host de `Components`.

## Verificación posterior al diseño

- La solución y sus límites corresponden al contenido observado en la rama.
- El plan registra la causa estructural, el alcance real y la ausencia de cambios en
  ejecución.
- No se proponen cambios de arquitectura ni implementación adicional.
- El build y las pruebas unitarias tienen resultados observados; la prueba manual se
  registra según la confirmación de la persona solicitante, sin evidencia adjunta para
  revisión independiente.

## Complejidad

Ninguna.
