# Plan de consolidación, respaldo, migración y reversión

**Fase 3.1 · 26 de noviembre de 2026 · Propuesta: ninguna etapa está autorizada para ejecución**

## Principios

1. **Una base central:** `CDC_DB` en Azure SQL. CU-03 (LocalDB) y CU-04 (`CDC_CU04_MVC`) se incorporan a ella.
2. **Solo cambios aditivos** sobre las tablas de CU-02: columnas nulables nuevas, tablas nuevas y restricciones `WITH NOCHECK` cuando existan datos legados. No se renombran ni eliminan columnas en uso.
3. **Primero en copia:** cada script se prueba en `CDC_DB_Pruebas` antes de tocar `CDC_DB`.
4. **Scripts numerados e idempotentes** (`IF OBJECT_ID … IS NULL`, `IF COL_LENGTH … IS NULL`), cada uno con su script de reversión.
5. **Sin datos personales reales** en la demostración. Identidades de prueba marcadas como tales.
6. **Sin IA:** las columnas `similitud` y `sugerenciaIA` no se migran.

## Respaldo

| Mecanismo | Uso | Responsable |
|---|---|---|
| Restauración a un punto en el tiempo (PITR) de Azure | Red de seguridad automática: 7 días en el nivel básico. Anotar la hora UTC antes de cada etapa | Administrador del servidor |
| `CREATE DATABASE CDC_DB_Pruebas AS COPY OF CDC_DB` | Entorno de ensayo idéntico y punto de reversión inmediato | Administrador |
| Exportación BACPAC a almacenamiento | Respaldo portable previo a la etapa M4 | Administrador |
| Copia de `CDC_CU04_MVC` y de la base LocalDB de CU-03 (`.bak` o BACPAC) | Conservar los orígenes sin modificar | Responsables de CU-03 y CU-04 |

## Etapas

| Etapa | Acción | Entrada | Salida y criterio de aceptación | Reversión |
|---|---|---|---|---|
| M0 | Respaldo y anotación de la hora UTC | Autorización | Copia `CDC_DB_Pruebas` en línea, BACPAC guardado | No aplica |
| M1 | Ejecutar [00_Inspeccion_Esquema.sql](00_Inspeccion_Esquema.sql) en `CDC_DB` | Usuario de lectura | Resultados en `resultados/` y [auditoría](AUDITORIA_AZURE_SQL.md) completada | No aplica (lectura) |
| M2 | Ajustar la [comparación](COMPARACION_ESQUEMAS.md) con los resultados reales | M1 | Incompatibilidades I-01 a I-12 confirmadas o descartadas | No aplica (documental) |
| M3 | DDL aditivo en la copia: `Facultad`, `Carrera`, `Materia`, `ActividadEstudio`, `HabitoEstudio`, `Evaluacion`, `Formulario`, `Respuesta`, `Calificacion`; `Estudiante.idCarrera` nulable; `Notificacion.idSolicitud` nulable; UQ del par en `NotificacionDestinatario` | M2 | Script `10_DDL_Aditivo.sql` sin errores; los flujos de CU-02 siguen funcionando | `10_DDL_Aditivo_REVERTIR.sql`: elimina solo los objetos creados, en orden inverso de FK |
| M4 | Carga de datos en la copia con tablas de correspondencia `migracion.Mapeo*` (clave origen → clave destino): catálogos, perfiles, evaluaciones, hábitos | M3 y orígenes respaldados | Recuentos origen = destino por tabla y estado; cero huérfanos; cero duplicados (bloque 11) | Truncar las tablas cargadas desde `migracion.Mapeo*` o recrear la copia |
| M5 | Datos de demostración identificados como prueba | M3 | Usuarios de prueba por rol: Estudiante, Docente, Administrativo | `DELETE` acotado a los IDs registrados en `migracion.DatosPrueba` |
| M6 | Repetir M3–M5 en `CDC_DB` | Aprobación de M3–M5 en la copia | Mismos criterios y prueba funcional de los cinco casos | PITR a la hora anotada en M0 o reversión por script |
| M7 | Endurecer: FK `WITH CHECK`, `idEmisor` obligatorio para avisos nuevos, permisos mínimos por principal | M6 estable | Sin restricciones `is_not_trusted` | Deshabilitar la restricción afectada |

## Correspondencias de identidad

| Origen | Clave original | Destino | Regla de cruce |
|---|---|---|---|
| CU-03 `Docente.id` (texto) | valor textual | `Usuario.idUsuario` con `rol = 'Docente'` | Correspondencia manual validada; nunca por coincidencia de nombre únicamente |
| CU-03 `Estudiante.idEstudiante` | int | `Estudiante.idEstudiante` | Tabla de mapeo; los IDs iguales entre bases no implican la misma persona |
| CU-04 `Estudiante` (cédula) | `cedula` | `Estudiante` + `Usuario` | Cruce por identificador institucional verificado; si no existe, crear usuario de prueba |
| CU-02 `Estudiante.carrera` (texto) | texto | `Carrera.idCarrera` | Normalización asistida y revisión humana |

## Estrategia para la demostración de mañana

Ejecutar migraciones en `CDC_DB` antes de mañana no es seguro: no hay resultados de inspección ni autorización. Se propone:

1. Demostrar CU-02 sobre `CDC_DB` tal como funciona hoy.
2. Si se autoriza, aplicar M0, M3 y M5 **solo en `CDC_DB_Pruebas`** para mostrar CU-03 y CU-04 con datos de prueba sobre la base central.
3. Si no se autoriza, demostrar CU-03 y CU-04 con sus bases originales e informar a la profesora del plan de consolidación.
4. Las correcciones del fin de semana se incorporan en M2 y M3 antes de M6.

## Riesgos

| Riesgo | Mitigación |
|---|---|
| `cdc_app` con privilegios excesivos | Confirmar en el bloque 8; separar un principal para migración y otro para la aplicación |
| Credencial de respaldo expuesta en la entrega original de CU-02 | Rotarla antes de M0 si sigue vigente |
| Nivel de servicio con poca retención PITR | Hacer siempre la copia y el BACPAC de M0 |
| Datos legados que incumplen las nuevas restricciones | `WITH NOCHECK` hasta M7 y lista de excepciones desidentificada |
| Divergencia de SqlClient (7.1.2 frente a 6.1.3) | Unificar al integrar código. Queda fuera de esta fase |
