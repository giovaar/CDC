# Catálogo de casos de uso de CDC

**Versión:** Consolidación para entrega final · 29 de noviembre de 2026  
**Solución oficial:** `07_Aplicacion_CDC/CDC.sln`  
**Actores activos:** Estudiante, Docente

---

## 1. Casos de uso originales implementados

| ID | Nombre | Casos específicos | Actor principal | Estado |
|---|---|---|---|---|
| CU-01 | Gestionar actividades académicas | CU-01.1 Publicar o actualizar una actividad<br>CU-01.2 Consultar actividades y actualizar avance | Estudiante / Docente | Implementado (nuevo, D-24) |
| CU-02 | Gestionar notificaciones académicas | CU-02.1 Enviar un aviso académico<br>CU-02.2 Consultar la bandeja académica<br>CU-02.3 Marcar un aviso como leído | Estudiante / Docente | Implementado (reutiliza CU-02) |
| CU-03 | Revisar y validar respuestas de evaluaciones, sin IA | CU-03.1 Validar una respuesta de evaluación | Docente | Implementado (reutiliza CU-03, sin IA) |
| CU-04 | Registrar hábitos de estudio | CU-04.1 Registrar una sesión de estudio<br>CU-04.2 Consultar el historial de hábitos | Estudiante | Implementado (reutiliza CU-04) |
| CU-05 | Consultar historial de actividades | CU-05.1 Consultar el historial de actividades | Estudiante | Implementado (nuevo, D-24) |

## 2. Ampliaciones propuestas implementadas

| ID | Nombre | Casos específicos | Actor principal | Estado |
|---|---|---|---|---|
| CU-06 | Consultar materias académicas | CU-06.1 Consultar materias del ámbito | Estudiante / Docente | Implementado como ampliación propuesta (D-21) |
| CU-07 | Consultar calendario académico | CU-07.1 Consultar eventos de un mes/año | Estudiante / Docente | Implementado como ampliación propuesta (D-21) |
| CU-08 | Consultar estadísticas de estudio | CU-08.1 Consultar resumen de hábitos | Estudiante | Implementado como ampliación propuesta (D-21) |

## 3. Casos transversales implementados

| ID | Nombre | Actor | Estado |
|---|---|---|---|
| CU-T01 | Iniciar sesión | Estudiante / Docente | Implementado en Memoria y LocalDB (D-41, D-44). Azure SQL pendiente. |
| CU-T02 | Cerrar sesión | Estudiante / Docente | Implementado en Memoria y LocalDB (D-41). Azure SQL pendiente. |
| CU-T03 | Registrar estudiante | Estudiante | Implementado en Memoria y LocalDB mediante invitación individual de un solo uso (D-42). Azure SQL pendiente. |

## 4. Relaciones UML

- **«extend».** CU-02.3 extiende CU-02.2 en el punto «detalle de aviso disponible». La consulta termina tras mostrar el detalle; la extensión ocurre cuando el destinatario decide marcarlo explícitamente como leído.
- **«include».** No se propone `include` transversal. La sesión se expresa como precondición de los casos protegidos y las comprobaciones de permisos forman parte de cada flujo.
- **Generalización.** No se aplica generalización entre actores. Estudiante y Docente comparten casos de consulta (CU-01.2, CU-06, CU-07) mediante asociaciones directas.

## 5. Caso central recomendado para la defensa

**CU-02.1 · Enviar un aviso académico.** Tiene un objetivo claro, un formulario existente (`FrmNuevoAviso`) y un flujo completo vista–controlador–repositorio. Permite ilustrar validación, guardado, ámbito de destinatarios y registro del emisor.

## 6. Referencias

- `04_Documentacion_Final/05_ESPECIFICACIONES_CASOS_DE_USO.md`
- `04_Documentacion_Final/06_MATRIZ_TRAZABILIDAD.md`
- `04_Documentacion_Final/14_INVENTARIO_TECNICO.md`
- `DECISIONES.md` (D-21, D-24, D-26, D-39)
