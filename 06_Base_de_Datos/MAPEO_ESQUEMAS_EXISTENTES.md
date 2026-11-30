# Mapeo de esquemas existentes

Fase 2 · Comparación basada en la auditoría de Fase 0. «Reutilizable» indica una estructura candidata sujeta a verificación y compatibilidad.

| Origen | Estructura observada | Destino y conflicto |
|---|---|---|
| CU-02 · referencia Azure SQL | `Usuario`, `Estudiante` unidos por idUsuario | Reutilizar como base de identidad lógica si las claves, cardinalidad y datos coinciden. Agregar vínculo al principal autenticado, separar permisos de catálogo y resolver ámbito desde grupos y matrículas de fuente autorizada. |
| CU-02 · DDL de referencia | `Notificacion`, `NotificacionDestinatario` con PK artificial en la asignación y emisor opcional | Reutilizar avisos, estados y fechas. Verificar duplicados por aviso y estudiante, emisores nulos, restricciones y datos. Incorporar clave de solicitud para nuevos envíos. Conservar la PK artificial si otras referencias la requieren. |
| CU-03 · SQL de repositorio LocalDB | `Docente`, `Evaluacion`, `Formulario`, `Respuesta`, `Estudiante`, `Calificacion` | Mapear docente a Usuario y estudiante al perfil compartido. Identificadores de docente, formulario y respuesta se leen como texto; usar correspondencias estables por origen. Reutilizar las estructuras compatibles tras verificar DDL, notas, dependencias, cantidad de formularios por evaluación y cardinalidad de calificación. Excluir similitud y sugerencias del destino futuro sin borrar datos originales. |
| CU-04 · DDL SQL separado | `Facultad`, `Carrera`, `Materia`, `Actividad` | Reutilizar catálogos cuando tengan equivalencia verificada. Acordar quién es dueño de las claves de materia y grupo. Mapear `Actividad` a `ActividadEstudio` hasta validar el significado del término en CU-01. |
| CU-04 · DDL y repositorio | `Estudiante`, `HabitoEstudio` | El perfil nace de cédula, nombres y carrera, mientras CU-02 lo vincula a Usuario. Usar un cruce institucional verificado y mantener la cédula como dato restringido. Reasociar hábitos con titular y catálogos antes de aplicar unicidad y validar actividad–materia. El registro integrado no modifica el perfil. |
| CU-01 y CU-05 · pendientes | Sin evidencia de esquema | Reservar integración por identidad, grupo, materia y período. Confirmar estados y fuentes antes de introducir entidades o consultas definitivas. |

## Reconciliación previa a integración

1. Obtener autorización de lectura y registrar metadatos de tablas, tipos, nullabilidad, claves, restricciones e índices. Verificar si el DDL de referencia de CU-02 concuerda con Azure SQL.
2. Preparar correspondencias por módulo, entidad, clave original y clave destino. Conservar asignaciones validadas y excepciones. Las coincidencias por nombre o por IDs iguales entre bases requieren una clave o validación adicional.
3. Evaluar colisiones, registros huérfanos, destinatarios duplicados, calificadores repetidos y hábitos que incumplan sus catálogos. Conservar evidencia desidentificada para revisión.
4. Comparar recuentos por caso y por estado en una base aislada y validar el plan de recuperación. Los mecanismos de migración y el entorno destino requieren aprobación antes de su ejecución.

La conexión actual de cada proyecto y su versión de SqlClient se mantienen como evidencia en la [auditoría](../AUDITORIA_TECNICA.md).
