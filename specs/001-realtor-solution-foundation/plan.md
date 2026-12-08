---
description: "Plan de implementación de la fundación de la solución Realtor"
---

# Plan de implementación: Fundación de la Solución Realtor

**Rama actual**: `main`  
**Rama de iniciativa indicada por setup-plan**: `001-realtor-solution-foundation`  
**Fecha**: 2026-11-10  
**Spec**: `specs/001-realtor-solution-foundation/spec.md`

**Entrada**: Especificación ubicada en `specs/001-realtor-solution-foundation/spec.md`.

> **Discrepancia de rama**: setup-plan identificó `001-realtor-solution-foundation` como rama de la iniciativa, pero la rama Git comprobada es `main`. Se conserva la rama actual; este plan no cambia de rama ni afirma que se esté trabajando en la rama de iniciativa.

## Resumen

Crear la solución compartida `app/Realtor.sln` con los cuatro proyectos fundacionales definidos en la spec: Minimal API, pruebas backend, Blazor Web App y pruebas frontend. Se conservará el SDK fijado en `global.json` (`11.0.100-preview.5.26302.115`), se eliminará cualquier contenido de ejemplo generado por las plantillas y no se añadirá comportamiento de producto, lógica de negocio, entidades de dominio ni persistencia. El arranque del backend se limitará al pipeline de plataforma y al punto inicial de composición de rutas Minimal API.

La carpeta `app/` no existe al momento de planificar, por lo que no hay proyectos fundacionales preexistentes que preservar. El SDK fijado por el repositorio está instalado y disponible para validar la solución.

## Contexto técnico

**Lenguaje y versión**: C# con .NET SDK `11.0.100-preview.5.26302.115`, seleccionado exclusivamente mediante el `global.json` existente.

**Dependencias principales**: ASP.NET Core Minimal APIs, Blazor Web App con Razor Components y xUnit para los proyectos de pruebas. Se utilizarán ProblemDetails y logging estructurado con las capacidades de ASP.NET Core. No se incorporarán dependencias de persistencia, validación de entradas ni comunicación HTTP entre aplicaciones porque esta iniciativa no implementa datos ni contratos de producto.

**Persistencia**: No aplica. No se configurarán PostgreSQL, Npgsql, EF Core, entidades ni migraciones en esta fundación sin un caso de uso aprobado.

**Pruebas**: Proyectos de pruebas unitarias .NET con xUnit para backend y frontend. No se añadirán pruebas de integración, pruebas de navegador ni dependencias de prueba de componentes; la spec no aprueba ese alcance. La verificación incluye compilación de la solución, ejecución de los proyectos de pruebas e inspección de la estructura y del código inicial.

**Plataforma objetivo**: Aplicación web ASP.NET Core ejecutable en plataformas compatibles con .NET 11. El despliegue no forma parte de esta iniciativa.

**Tipo de proyecto**: Solución web fullstack .NET en un único archivo de solución.

**Objetivos de rendimiento**: No aplica; la spec no establece objetivos de rendimiento ni implementa comportamiento de producto.

**Restricciones**:

- No crear ni modificar `global.json`; no instalar un SDK alternativo como sustitución.
- Mantener exactamente las rutas de proyectos aprobadas por la spec.
- Usar Minimal APIs sin controllers y Blazor Web App con Razor Components.
- `Program.cs` del backend solo contiene configuración base de servicios, middleware, logging estructurado, manejo de errores con ProblemDetails y composición de rutas; no aloja lógica de negocio.
- Mantener los estilos propios centralizados en `wwwroot/app.css`, sin frameworks CSS. Lucide se incorporará cuando una iniciativa aprobada introduzca iconografía.
- No crear funcionalidades de producto, lógica de negocio ni entidades de dominio.
- Excluir rutas, modelos y componentes de ejemplo que una plantilla pudiera generar.
- No crear archivos adicionales dentro de la iniciativa: esta fase actualiza únicamente `plan.md` (además del contexto del agente requerido por el flujo).

**Escala y alcance**: Una solución y cuatro proyectos iniciales. No se definen usuarios, datos de negocio, pantallas ni contratos de producto.

## Decisiones de diseño y preguntas resueltas

### SDK y preservación del repositorio

- **Pregunta**: ¿Qué versión de .NET se debe usar y qué hacer si no está instalada?
- **Decisión**: Usar `11.0.100-preview.5.26302.115`, exactamente como especifica el `global.json`; el SDK está instalado en el entorno inspeccionado.
- **Justificación**: RF-010 y RF-011 designan `global.json` como fuente de verdad y prohíben modificarlo.
- **Alternativas consideradas**: Usar .NET 10 estable o editar `global.json`; se descartan porque incumplen la spec.
- **Resultado de inspección**: `app/` no existe. No hay estructura de aplicación que sobrescribir o preservar.

### Solución y proyectos

- **Pregunta**: ¿Cómo representar los cuatro proyectos requeridos en una solución única?
- **Decisión**: Crear `app/Realtor.sln`, agregando un proyecto ASP.NET Core Minimal API, un proyecto de pruebas backend, una Blazor Web App y un proyecto de pruebas frontend en las rutas canónicas. El proyecto de pruebas frontend se llamará `RealtorWeb.Tests.csproj` dentro de la carpeta `app/frontend/test/RealtorWeb/`.
- **Justificación**: Satisface RF-001 a RF-005 y conserva el límite de una sola solución.
- **Alternativas consideradas**: Soluciones separadas por capa, una carpeta de pruebas genérica a nivel raíz o mover las pruebas frontend a `tests/`; se descartan porque contradicen las rutas aprobadas.

### Límites del backend y rutas HTTP

- **Pregunta**: ¿Qué contenido funcional debe incluir el arranque y qué rutas se deben exponer?
- **Decisión**: Usar Minimal APIs, mantener en `Program.cs` solo configuración base de servicios, middleware, logging estructurado con salida JSON, manejo de errores mediante ProblemDetails y el punto de composición de rutas; no registrar controllers ni rutas/modelos de ejemplo o de producto. No se introduce un endpoint de salud no solicitado por la spec.
- **Justificación**: Cumple RF-002, RF-006 y RF-007–RF-009 y las convenciones de plataforma de la constitución sin inventar contratos ni comportamiento. La API puede recibir endpoints en iniciativas aprobadas posteriores.
- **Alternativas consideradas**: Mantener un endpoint de muestra `WeatherForecast` o añadir `/health`; se descartan porque agregan modelos o una interfaz no requerida por esta iniciativa fundacional.
- **Errores y validación**: Preparar el manejo base de errores con ProblemDetails. No se registra FluentValidation mientras no existan entradas de casos de uso que validar.

### Interactividad del frontend

- **Pregunta**: ¿Qué modo de renderizado de Blazor usar sin pantallas ni requisitos de interacción aprobados?
- **Decisión**: Iniciar como Blazor Web App con Razor Components y renderizado estático del servidor, sin habilitar interactividad global. Una iniciativa de producto podrá elegir un modo interactivo para sus componentes cuando exista un requisito aprobado.
- **Justificación**: Es la opción mínima que cumple RF-004 sin incorporar estado, transporte o conducta de producto anticipada.
- **Alternativas consideradas**: Interactividad global de servidor, WebAssembly o Auto; se descartan por añadir mecanismos de ejecución que esta spec no necesita ni decide.
- **Estilos e iconos**: Mantener `wwwroot/app.css` como hoja propia centralizada y sin framework CSS. No se añade Lucide hasta que exista iconografía en una interfaz aprobada.

### Pruebas y dependencias del stack

- **Pregunta**: ¿Qué nivel y herramientas de prueba corresponden a una base sin comportamiento?
- **Decisión**: Crear proyectos de pruebas unitarias xUnit para backend y frontend y validar su ejecución con `dotnet test`. No agregar bUnit ni pruebas de integración.
- **Justificación**: La constitución solo permite pruebas unitarias salvo aprobación explícita de otro tipo; la spec limita las pruebas a estructura base y excluye comportamiento de producto.
- **Alternativas consideradas**: Pruebas end-to-end, integración con base de datos o pruebas de componentes; se descartan por falta de aprobación en la spec y porque no hay comportamiento que verificar.
- **Aplicabilidad de dependencias**: EF Core/Npgsql/PostgreSQL no aplican sin persistencia; Refit no aplica sin llamadas del frontend al backend; FluentValidation no aplica sin entradas de casos de uso. No se sustituye ninguna tecnología obligatoria por otra: su incorporación se decidirá cuando una spec aprobada introduzca esos límites.

### Estado de aprobación y rama

- **Pregunta**: ¿Cómo registrar el estado de la spec y la diferencia entre rama esperada y rama activa?
- **Decisión**: Este plan se deriva de la spec existente, que actualmente indica `Borrador`; no se altera ese estado ni se afirma aprobación. La aprobación de la spec es un prerrequisito antes de generar tareas o implementar código. La rama real comprobada es `main`, aunque setup-plan indica la rama de iniciativa `001-realtor-solution-foundation`; no se cambia la rama.
- **Justificación**: Mantiene la trazabilidad y evita representar como aprobada una spec que no lo declara, así como evita una operación de Git no solicitada.
- **Alternativas consideradas**: Cambiar el estado de la spec o cambiar de rama; se descartan porque quedan fuera del alcance de planificación solicitado y requieren una decisión explícita.

## Verificación de la constitución

**Punto de control previo al diseño — resultado: ERROR / BLOQUEADO para continuar.**

- [ ] La spec de origen existe y el alcance de este plan se vincula a RF-001–RF-012 y CE-001–CE-004, pero figura como `Borrador`; no cumple todavía la condición constitucional de partir de una spec aprobada.
- [x] El backend previsto usa Minimal APIs. No hay casos de uso que organizar en cortes verticales en esta fundación y no se crearán controllers.
- [x] La UI prevista usa Blazor Web App y Razor Components. No hay consumo de API ni contratos tipados que requieran Refit en el alcance actual.
- [x] No hay cambios de persistencia, EF Core, Npgsql ni migraciones; no son aplicables sin datos o casos de uso aprobados.
- [x] La validación es proporcional al alcance: compilación, ejecución de proyectos de pruebas unitarias e inspecciones estructurales.
- [x] No se introducen frameworks o patrones prohibidos; se omiten integraciones no aplicables y no se proponen alternativas al stack obligatorio.
- [ ] La iniciativa contiene actualmente un archivo adicional `specs/001-realtor-solution-foundation/checklists/requirements.md`; por tanto, no satisface la regla constitucional de exactamente tres archivos. Se deja intacto por la instrucción de no modificar otros artefactos de la iniciativa.

**Excepciones y justificación**: No se declara ninguna excepción. El estado `Borrador` y el archivo adicional son condiciones observadas que bloquean la aprobación del gate; no se modifican sin autorización.

## Estructura del proyecto

### Documentación de la iniciativa

```text
specs/001-realtor-solution-foundation/
├── spec.md
├── plan.md
└── tasks.md
```

En esta fase solo se crea o actualiza `plan.md`. `tasks.md` corresponde a la fase posterior y no se crea ahora. Se observó el archivo adicional `checklists/requirements.md`; esta ejecución no lo creó ni lo modificó.

### Código fuente previsto

```text
app/
├── Realtor.sln
├── backend/
│   ├── src/
│   │   └── RealtorApi/
│   │       └── RealtorApi.csproj
│   └── tests/
│       └── RealtorApiTests/
│           └── RealtorApiTests.csproj
└── frontend/
    ├── src/
    │   └── RealtorWeb/
    │       └── RealtorWeb.csproj
    └── test/
        └── RealtorWeb/
            └── RealtorWeb.Tests.csproj
```

**Decisión de estructura**: Se respetan las cuatro rutas canónicas de la spec. El backend comienza como Minimal API sin carpetas artificiales para funcionalidades inexistentes; cuando se aprueben casos de uso, se organizarán por feature y caso de uso según la arquitectura de la constitución. El frontend comienza como Blazor Web App. Los dos proyectos de pruebas permanecen junto a sus capas en las rutas exactas aprobadas.

La aplicación frontend incluirá `wwwroot/app.css` como hoja de estilos propia centralizada; no se incorporará un framework CSS.

### Datos y validación

No hay entidades, relaciones, estados de dominio, reglas de validación de negocio ni transiciones de estado. No se configura almacenamiento ni se crean migraciones. Los proyectos iniciales de pruebas no incorporan fixtures o datos de negocio.

### Interfaces y límites de integración

- **Interfaz de desarrollo**: `app/Realtor.sln` es la solución para compilación y pruebas con el SDK fijado.
- **Backend**: ASP.NET Core Minimal APIs con manejo base de errores ProblemDetails y logging estructurado. No se define contrato HTTP de producto ni se registran rutas de negocio en esta iniciativa.
- **Frontend**: Blazor Web App con Razor Components y renderizado estático del servidor. No realiza llamadas al backend; los estilos propios se centralizan en `wwwroot/app.css`.
- **Integraciones externas**: No aplican; no hay persistencia, API externa ni comunicación frontend-backend.

## Validación y verificación

Ejecutar desde la raíz del repositorio, con el SDK fijado por `global.json`:

1. `dotnet --version` — debe imprimir `11.0.100-preview.5.26302.115`.
2. `dotnet sln app/Realtor.sln list` — debe mostrar exactamente los cuatro proyectos previstos.
3. `dotnet build app/Realtor.sln` — debe finalizar correctamente.
4. `dotnet test app/Realtor.sln` — los proyectos de pruebas deben compilar y la ejecución debe finalizar sin fallos.
5. Inspección estructural — confirmar las cuatro rutas y proyectos, que el backend no contiene controllers ni rutas/modelos de ejemplo, que `Program.cs` solo configura plataforma y rutas y que no hay lógica de negocio, funcionalidades de producto o entidades de dominio.
6. Inspección de configuración — confirmar que `global.json` no se modificó y que no se seleccionó una versión de SDK distinta.

No se ejecutan pruebas de integración, contra PostgreSQL o de navegador porque no forman parte del alcance aprobado.

## Verificación de la constitución posterior al diseño

**Punto de control posterior al diseño — resultado: ERROR / BLOQUEADO para continuar.**

- [ ] El plan mantiene trazabilidad directa con RF-001–RF-012 y CE-001–CE-004, pero la spec sigue en estado `Borrador` y no se ha confirmado su aprobación.
- [x] Minimal APIs y Blazor son las tecnologías de aplicación previstas; no se anticipan cortes verticales sin casos de uso.
- [x] No hay consumo HTTP del backend desde la UI, persistencia ni migraciones en esta iniciativa; Refit y EF Core/Npgsql no son aplicables al alcance actual.
- [x] Se establecen verificaciones reproducibles y se restringen las pruebas a unitarias.
- [x] No hay dependencias o patrones prohibidos, soluciones paralelas ni modificación de `global.json`.
- [ ] La carpeta contiene `checklists/requirements.md` además de `spec.md` y `plan.md`, en incumplimiento de la regla de exactamente tres archivos. No se elimina ni modifica por el límite de alcance solicitado.

**Condiciones de salida**: Confirmar la aprobación de `spec.md` y resolver mediante decisión humana la presencia del archivo adicional antes de avanzar a `speckit.tasks` o implementación. Resolver por separado la discrepancia de rama si el flujo de trabajo de Git exige que la iniciativa se ejecute en `001-realtor-solution-foundation`; este plan no cambia de `main`.

**Excepciones y justificación**: Ninguna.

## Complejidad

Ninguna.
