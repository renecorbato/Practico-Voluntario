---
description: "Plantilla del plan de implementación"
---

# Plan de implementación: [NOMBRE DE LA INICIATIVA]

**Rama**: `[###-nombre-de-iniciativa]` | **Fecha**: [FECHA] | **Spec**: [enlace]

**Entrada**: Especificación ubicada en `specs/[###-nombre-de-iniciativa]/spec.md`

**Tipo de iniciativa**: [Ordinaria / Retrospectiva; justificar la retrospectiva en spec.md]

## Resumen

[Resume el objetivo aprobado y la estrategia técnica que lo satisface.]

## Contexto técnico

**Lenguaje y versión**: .NET 11

**Dependencias principales**: ASP.NET Core Minimal APIs, Blazor Web App con Razor
Components, EF Core, Npgsql y Refit, según aplique al alcance.

**Persistencia**: PostgreSQL con Npgsql, si la iniciativa requiere persistencia; de lo
contrario, indicar «No aplica».

**Pruebas**: [Indicar herramientas y niveles de prueba aplicables.]

**Plataforma objetivo**: [Entorno de ejecución y despliegue.]

**Tipo de proyecto**: Solución web fullstack .NET, salvo que el alcance aprobado indique
lo contrario.

**Objetivos de rendimiento**: [Incluir objetivos medibles solo si la spec los requiere.]

**Restricciones**: [Restricciones relevantes descritas por la spec y la constitución.]

**Escala y alcance**: [Usuarios, datos, pantallas u otras dimensiones relevantes.]

## Verificación de la constitución

**Punto de control**: validar antes de la investigación y volver a validar después del
diseño. Para cada principio aplicable, indicar cómo lo satisface el plan. Toda excepción
requiere justificación explícita y aprobación en la spec.

- [ ] La iniciativa deriva de una spec aprobada y sus cambios son trazables a tareas.
- [ ] El backend usa Minimal APIs y cortes verticales cuando forma parte del alcance.
- [ ] La UI usa Blazor y consume el backend mediante contratos tipados y Refit cuando aplica.
- [ ] Los cambios de persistencia siguen el flujo aprobado de EF Core y migraciones.
- [ ] Se definen pruebas y validaciones proporcionales al comportamiento modificado.
- [ ] No se introducen dependencias o patrones prohibidos por la constitución.

**Excepciones y justificación**: [Indicar «Ninguna» o documentar cada excepción.]

**Artefactos operativos opcionales**: [Enumerar solo los que aporten trazabilidad o
evidencia y su tarea de creación o mantenimiento: `research.md`, `data-model.md`,
`quickstart.md`, `contracts/` o `checklists/`.]

Para una iniciativa retrospectiva, describir aquí cómo `quickstart.md` recogerá evidencia
verificable de los criterios de aceptación, sin requerir cambios de código de aplicación.

## Estructura del proyecto

### Documentación de la iniciativa

```text
specs/[###-nombre-de-iniciativa]/
├── spec.md
├── plan.md
└── tasks.md
```

Los artefactos opcionales se crean únicamente si la constitución y una tarea aprobada lo
permiten expresamente.

### Código fuente

```text
app/
├── backend/
│   └── src/
│       └── [ProyectoApi]/
│           └── Features/
│               └── [Feature]/
│                   └── [CasoDeUso]/
├── frontend/
│   └── [ProyectoBlazor]/
└── tests/
    ├── backend/
    └── frontend/
```

**Decisión de estructura**: [Describe las rutas reales afectadas. En el backend, cada
corte vertical debe quedar organizado junto al caso de uso correspondiente.]

## Complejidad

Completar solo cuando exista una excepción a la constitución. Si no hay excepciones,
indicar «Ninguna».

| Excepción | Motivo necesario | Alternativa más simple descartada y por qué |
|---|---|---|
| [Excepción] | [Necesidad concreta] | [Justificación basada en requisitos] |
