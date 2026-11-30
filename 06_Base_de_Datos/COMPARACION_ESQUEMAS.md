# Comparación de esquemas

**Fase 3.1 · 26 de noviembre de 2026**

Contrasta los esquemas de los tres módulos recibidos con el [modelo conceptual](MODELO_CONCEPTUAL_DATOS.md). Las columnas de CU-02 y CU-03 se infieren de su SQL; las de CU-04 provienen de su DDL. Las celdas marcadas **(verificar)** se confirman con el bloque indicado de [00_Inspeccion_Esquema.sql](00_Inspeccion_Esquema.sql).

## Entidades compartidas

| Entidad | CU-02 · `CDC_DB` | CU-03 · LocalDB | CU-04 · `CDC_CU04_MVC` | Modelo conceptual | Resolución propuesta |
|---|---|---|---|---|---|
| **Usuario** | `idUsuario`, `nombre`, `correo`, `rol`, `activo` | — | — | Usuario con rol y estado | Canónica. Ampliar sin alterar las columnas existentes. |
| **Estudiante** | `idEstudiante`, `idUsuario`, `codigoEstudiante`, `carrera` (texto) | `idEstudiante`, `nombre` | `idEstudiante`, `nombre`, `apellido`, `cedula` UQ, `idCarrera` FK | Perfil 0..1 por Usuario, `idCarrera` FK | Forma canónica de CU-02. El nombre se toma de `Usuario`. Agregar `idCarrera` nulable junto a `carrera` y retirar el texto cuando todo esté mapeado. `cedula` opcional y restringida. |
| **Docente** | Usuario con `rol = 'Docente'` (verificar bloque 11) | Tabla propia, `id` **texto** | — | Usuario con rol Docente | Sustituir por Usuario. Mapear `Docente.id` → `idUsuario` con una tabla de correspondencias. |
| **Materia** | — | — | `idMateria`, `nombreMateria` UQ | Materia con estado activo | Adoptar la de CU-04 y agregar `activa`. Compartida con CU-01, CU-06 y CU-07. |
| **Facultad / Carrera** | — (carrera como texto) | — | FK Carrera → Facultad, UQ (facultad, nombre) | Igual que CU-04 | Adoptar CU-04. |
| **Actividad** | — | — | `Actividad` (actividad de estudio por materia) | `ActividadEstudio` | **Conflicto de nombre** con CU-01 «actividades académicas». Renombrar en destino a `ActividadEstudio`. Reservar `ActividadAcademica` para CU-01. |

## Entidades por módulo

| Módulo | Tablas | Compatibilidad con el destino |
|---|---|---|
| CU-02 | `Notificacion`, `NotificacionDestinatario`, `IncidenciaNotificacion` (verificar) | Alta. Faltan `idSolicitud` y UQ (`idNotificacion`, `idEstudiante`); `idEmisor` hoy es NULL. Cambios aditivos. |
| CU-03 | `Evaluacion`, `Formulario`, `Respuesta`, `Calificacion` | Media. Requiere tipos enteros en las claves, FK y exclusión de las columnas de IA. |
| CU-04 | `HabitoEstudio` | Alta en reglas: CHECK de horario, duración y modalidad e índice único de sesión. Requiere reasociar `idEstudiante` y validar actividad–materia. |
| CU-01, CU-05 | Sin entrega | Sin evidencia. CU-05 se plantea como consulta sobre tablas existentes. |
| CU-06 a CU-08 | Ampliaciones pendientes de confirmación | Solo lectura sobre `Materia`, `Grupo`, actividades y `HabitoEstudio`. No requieren tablas nuevas salvo `Grupo` y un eventual calendario. Mantener desacopladas. |

## Incompatibilidades

| # | Incompatibilidad | Origen | Impacto | Tratamiento |
|---|---|---|---|---|
| I-01 | Tres formas distintas de `Estudiante` con el mismo nombre de tabla | CU-02/03/04 | No pueden coexistir en `dbo` | Forma CU-02 canónica + correspondencias por módulo |
| I-02 | Nombre del estudiante en `Usuario` (CU-02) frente a `Estudiante` (CU-03/04); CU-04 separa nombre y apellido | CU-02/03/04 | Consultas de CU-03 y CU-04 fallan contra `CDC_DB` | Proyección de lectura en el repositorio; columna de apellido en `Usuario` solo si se aprueba |
| I-03 | `Docente.id`, `Evaluacion.docenteId` y `Formulario.idFormulario` leídos como **texto** (`GetString`) | CU-03 | No hay FK posible hacia `Usuario.idUsuario` (int) | Claves enteras en destino, correspondencia de los valores originales |
| I-04 | `Respuesta.similitud` y `Respuesta.sugerenciaIA` | CU-03 | Contradice la exclusión de IA (D-04) | No crearlas en destino. Conservar los datos originales fuera de la base integrada |
| I-05 | `Estudiante.carrera` texto (CU-02) frente a `idCarrera` FK (CU-04) | CU-02/04 | Valores libres sin catálogo | Columna FK nueva y mapeo texto → catálogo con revisión manual |
| I-06 | `Actividad` (estudio) frente a actividad académica de CU-01 | CU-04/CU-01 | Ambigüedad de dominio | `ActividadEstudio` en destino (D-16) |
| I-07 | La CU-04 crea o actualiza el estudiante al guardar un hábito | CU-04 | Escritura de perfil desde un caso que no le corresponde | El registro de hábitos solo referencia perfiles existentes (D-05) |
| I-08 | El índice único de sesión incluye `idActividad` nulable | CU-04 | En SQL Server un índice único trata los NULL como iguales, así que dos sesiones idénticas sin actividad sí colisionan. Esto cumple la regla del modelo, pero difiere de otros motores | Conservar el índice y documentarlo; probarlo en la copia |
| I-09 | `CREATE DATABASE` y `USE` en el DDL de CU-04 | CU-04 | No ejecutable en Azure SQL Database | Script adaptado para `CDC_DB`, sin cambiar de base |
| I-10 | Evaluación con varios formularios repite filas en la consulta de CU-03 | CU-03 | Duplicados en la vista | Verificar en el bloque 11; regla 1 formulario por evaluación o consulta agrupada |
| I-11 | `IncidenciaNotificacion` sin uso en el código | CU-02 | Tabla de propósito desconocido | Inspeccionar en los bloques 1–4 antes de decidir |
| I-12 | Identidades de demostración sin autenticación | Todos | No hay sesión real | Usar usuarios y estudiantes de prueba identificados como tales; sin datos personales reales |

## Coincidencias con el modelo conceptual

- Se mantienen: `Usuario` como raíz de identidad, `Notificacion` + `NotificacionDestinatario`, catálogos de CU-04, `Calificacion` con clave `idRespuesta` y reglas de hábitos.
- Entidades del modelo sin origen en el código: `Grupo`, `Matricula`, `AsignacionDocente`, `AmbitoEmisionAdministrativo`. Son necesarias para los permisos, pero no para la demostración. Se difieren.
- La PK artificial `idNotificacionDestinatario` se conserva, conforme al modelo, añadiendo UQ del par.
