# Alcance y prioridades de CDC

**Versión:** Consolidación para entrega final · 29 de noviembre de 2026  
**Solución oficial:** `07_Aplicacion_CDC/CDC.sln`  
**Actores activos:** Estudiante, Docente

---

## 1. Clasificación de funcionalidades

| Funcionalidad | Clasificación | Prioridad y límite |
|---|---|---|
| CU-01 · Actividades | Implementada (nuevo, D-24) | Alta. Publicar, actualizar, consultar y seguimiento individual en grupos asignados/matriculados. |
| CU-02 · Notificaciones | Implementada (reutiliza CU-02) | Alta. Envío, bandeja y lectura con emisor y ámbito verificados. Caso central de la defensa. |
| CU-03 · Validación de respuestas | Implementada (reutiliza CU-03, sin IA) | Alta. Revisión y calificación manual; exclusión de IA. |
| CU-04 · Hábitos de estudio | Implementada (reutiliza CU-04) | Alta. Registro e historial propio; validación de duplicados y solapamientos. |
| CU-05 · Historial de actividades | Implementada (nuevo, D-24) | Alta. Consulta por período con actividades, hábitos y evaluaciones calificadas. |
| CU-06 · Materias | Implementada como ampliación propuesta (D-21) | Media. Consulta de materias matriculadas/asignadas. Pendiente de aprobación académica. |
| CU-07 · Calendario | Implementada como ampliación propuesta (D-21) | Media. Vista de actividades con fecha. Pendiente de aprobación académica. |
| CU-08 · Estadísticas | Implementada como ampliación propuesta (D-21) | Media. Métricas de hábitos. Pendiente de aprobación académica. |
| Inicio/cierre de sesión local | Implementado | Alta. Autenticación con alias o correo y contraseña en Memoria y LocalDB (D-41, D-44). Azure SQL pendiente. |
| Registro de estudiante por invitación | Implementado | Alta. Activación por invitación individual de un solo uso en Memoria y LocalDB (D-42). Azure SQL pendiente. |
| Gestión de materias por administrativo | Fuera del alcance activo | El actor Administrativo fue retirado (D-39). |
| Metas académicas | Fuera del alcance activo | Diferir hasta que exista un objetivo funcional aprobado. |
| Perfil de usuario editable | Fuera del alcance activo | La identidad se usa en los casos protegidos; edición de datos requiere definir origen y responsable. |
| Sustitución de Moodle, integración directa con Moodle o Microsoft Forms, IA | Fuera del alcance | CDC mantiene su función complementaria (D-04, D-06, D-18). |

## 2. Fuentes y faltantes

- Proyectos originales de CU-02, CU-03 y CU-04 revisados y reutilizados desde `03_Proyectos_Originales/`.
- Proyectos originales de CU-01 y CU-05 no han sido recibidos; sus funcionalidades son implementaciones nuevas basadas en especificaciones (D-24).
- `01_Material_Profesora` y `02_Documentacion_Anterior` están vacías al 28 de noviembre de 2026.
- No se localizaron la consigna o rúbrica oficial del semestral, la rúbrica original del Parcial 3, una especificación consolidada previa de los cinco casos ni un informe independiente de CU-03.
- Azure SQL está preparado en código pero no conectado ni probado (D-14).

## 3. Caso central recomendado para la defensa

**CU-02.1 · Enviar un aviso académico.** Es el caso con flujo completo y objetivo claro: el docente abre `FrmNuevoAviso`, selecciona estudiantes de sus grupos, completa título/mensaje/tipo y confirma. Permite ilustrar validación de ámbito, guardado atómico, registro del emisor y manejo de errores.

## 4. Orden propuesto para la entrega final

1. Confirmar el enunciado oficial, los límites de los roles y el estatus de CU-06 a CU-08 con la profesora.
2. Revisar en Visual Studio las 14 pantallas en el Diseñador de Windows Forms.
3. Ejecutar las 58 pruebas automatizadas en Windows con .NET 10.
4. Ensayar el recorrido de demostración con estudiante y docente.
5. Actualizar los diagramas UML para reflejar dos actores activos (D-39) y regenerar los documentos Word cuando se autorice.

## 5. Decisiones pendientes

| ID | Decisión | Impacto |
|---|---|---|
| D-09 | Formato y contenido de CU-02.1 para la defensa | Afecta guion y diagramas de proceso |
| D-21 | Aprobación académica de CU-06, CU-07 y CU-08 | Determina si se presentan como ampliaciones o funcionalidades finales |
| D-34 | Separación formal de CU-02 en subcasos | Afecta catálogo y diagramas de casos de uso |

## 6. Referencias

- `04_Documentacion_Final/01_DOCUMENTO_VISION.md`
- `04_Documentacion_Final/04_CATALOGO_CASOS_DE_USO.md`
- `04_Documentacion_Final/06_MATRIZ_TRAZABILIDAD.md`
- `08_Sustentacion/RECORRIDO_DEMOSTRACION.md`
- `DECISIONES.md`
