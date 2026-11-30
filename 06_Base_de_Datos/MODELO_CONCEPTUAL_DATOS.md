# Modelo conceptual de datos de CDC

Fase 2 · Diseño de destino. Las claves y restricciones aquí descritas son propuestas. Su correspondencia con Azure SQL desplegado queda pendiente de comprobar.

## Entidades y claves

`PK` indica clave primaria, `FK` clave foránea y `UQ` unicidad. Los IDs de dominio se proponen como enteros y la clave de solicitud como GUID. Las claves dependientes son obligatorias, salvo indicación expresa.

| Entidad | PK | FK y restricciones de destino |
|---|---|---|
| Usuario | idUsuario | Identificador binario del principal de la base UQ, correo y nombre de consulta, cuenta habilitada y rol de la lista autorizada. Permiso de catálogo aplicable al rol Administrativo. Las credenciales quedan bajo control del motor. |
| Facultad | idFacultad | Nombre UQ. |
| Carrera | idCarrera | idFacultad → Facultad. UQ por facultad y nombre. |
| Estudiante | idEstudiante | idUsuario → Usuario UQ. idCarrera → Carrera. Código académico UQ sujeto a confirmar su alcance. Cédula opcional según mapeo y acceso restringido. |
| Materia | idMateria | Nombre UQ como regla inicial, estado activo. Desactivación lógica para conservar historial. |
| Grupo | idGrupo | idMateria → Materia. UQ por materia, período y código, sujeto a verificar la fuente institucional. |
| Matricula | idEstudiante, idGrupo | idEstudiante → Estudiante, idGrupo → Grupo. Estado de vigencia. |
| AsignacionDocente | idUsuario, idGrupo | idUsuario → Usuario, idGrupo → Grupo. Exige rol Docente y vigencia. |
| AmbitoEmisionAdministrativo | idUsuario, idGrupo | idUsuario → Usuario, idGrupo → Grupo. Exige rol Administrativo y vigencia. |
| ActividadEstudio | idActividad | idMateria → Materia. UQ por materia y nombre. Se origina en el catálogo de CU-04. |
| Notificacion | idNotificacion | idEmisor → Usuario. tipo en catálogo cerrado y título y mensaje no vacíos. Para nuevos envíos, idSolicitud obligatorio y UQ (idEmisor, idSolicitud); una fecha de creación UTC. |
| NotificacionDestinatario | idNotificacion, idEstudiante | idNotificacion → Notificacion, idEstudiante → Estudiante. Una fila por destinatario. Si la tabla existente tiene PK artificial, puede conservarse con UQ del mismo par. |
| Evaluacion | idEvaluacion | idDocente → Usuario con rol Docente. Título, pregunta y criterio. |
| Formulario | idFormulario | idEvaluacion → Evaluacion. El nombre identifica el formulario para presentación. |
| Respuesta | idRespuesta | idFormulario → Formulario, idEstudiante → Estudiante. Contenido y estado de revisión manual. La regla de intentos queda pendiente. |
| Calificacion | idRespuesta | PK y FK → Respuesta. Nota decimal entre 0 y 100 y observación opcional. Acordar precisión con el origen. |
| HabitoEstudio | idHabito | idEstudiante → Estudiante, idMateria → Materia, idActividad opcional → ActividadEstudio. Validar pertenencia a materia mediante FK compuesta sobre par único o regla equivalente. |

Las asociaciones nombradas y los extremos están en el [modelo de clases](../04_Documentacion_Final/09_MODELO_DE_CLASES.md). Las tres entidades de unión dan lugar a relaciones muchos a muchos. La asociación Usuario–Estudiante admite a lo sumo un perfil por cuenta y lo exige para iniciar sesión como estudiante. Una calificación usa la clave de respuesta para asegurar `0..1`. La transacción garantiza al menos un destinatario para un aviso nuevo. Los enlaces de actividad académica y las fuentes de historial de CU-01 y CU-05 quedan por definir. CU-05 se plantea inicialmente como una consulta propia, sujeta a la entrega.

## Integridad de negocio

- Avisos nuevos con emisor verificado y destinatarios disponibles desde el envío. Disponibilidad y lectura en UTC. Un estado Disponible exige fecha de disponibilidad y lectura vacía. Leída exige ambas fechas y orden consistente. Pendiente histórico puede conservarse sin fechas. Los emisores desconocidos se mantienen como legado pendiente de resolución sin fabricar identidades. La obligación de emisor y solicitud aplica a datos nuevos. Definir la compatibilidad física tras inspeccionar el esquema.
- Hábitos con intervalo del mismo día, precisión de minutos y duración entre 1 y 1439. Conservar duración calculada a partir del intervalo o validar que un valor legado coincida. La clave natural de sesión es estudiante, materia, fecha, inicio, fin y actividad. La unicidad debe cubrir expresamente el caso sin actividad. El registro no crea ni modifica perfiles.
- Revisión y calificación manual en una transacción. Confirmar el estado final, la pertenencia a la evaluación del docente y el modo de corrección antes de cambiar nota y respuesta.
- Las FK protegen referencias históricas. Deshabilitar cuentas o catálogos según su ciclo de vida; validar antes de diseñar borrado o cascadas. Los valores de rol, vigencia y autorización se comprueban también dentro de cada operación SQL.
- Las firmas de CU-02.1 son contratos conceptuales, sin SQL ejecutable. `ListarDestinatariosElegibles(): filas(idEstudiante:int, nombre:string, codigo:string)`. `RegistrarEnvio(solicitudId:Guid, titulo:string, mensaje:string, tipo:TipoAviso, idsEstudiantes:conjunto<int>): (codigo:CodigoResultado, idNotificacion:int?)`. El conjunto viaja parametrizado. El motor deriva la identidad, controla la transacción y devuelve el ID en éxito.

Véase el [mapeo de esquemas](MAPEO_ESQUEMAS_EXISTENTES.md) para decidir reutilización y cambios posteriores.
