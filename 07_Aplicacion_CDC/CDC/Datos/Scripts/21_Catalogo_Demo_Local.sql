-- Datos ficticios para bases sembradas por la versión previa de CDC.
-- Las bases nuevas reciben el catálogo directamente desde DatosDemostracion.
SET XACT_ABORT ON;
IF DB_NAME() = N'CDC_DB' THROW 50023, N'La siembra ficticia se limita a LocalDB.', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.Materia WHERE codigo=N'BD-II' AND nombreMateria=N'Base de Datos II')
   OR NOT EXISTS (SELECT 1 FROM dbo.Materia WHERE codigo=N'POO' AND nombreMateria=N'Programación Orientada a Objetos')
    RETURN;

DECLARE @nuevos TABLE (idGrupo INT PRIMARY KEY, codigo NVARCHAR(20) NOT NULL, idMateria INT NOT NULL, idDocente INT NOT NULL);
DECLARE @cursos TABLE (codigo NVARCHAR(20) PRIMARY KEY, materia NVARCHAR(120), creditos TINYINT,
    grupo NVARCHAR(20), horario NVARCHAR(80), docente NVARCHAR(150), tema NVARCHAR(150));
INSERT @cursos VALUES
    (N'LP-II', N'Lenguaje de Programación II', 3, N'1IL142', N'Mar y Jue 8:00–9:30', N'ricardo.gomez@demo.cdc.local', N'Colecciones genéricas'),
    (N'CL', N'Circuitos Lógicos', 4, N'1IL131', N'Vie 16:15–18:15', N'elena.morales@demo.cdc.local', N'Tablas de verdad'),
    (N'ED-I', N'Estructuras de Datos I', 4, N'1IL132', N'Lun y Mié 10:00–11:30', N'ricardo.gomez@demo.cdc.local', N'Árboles y grafos'),
    (N'HPA-III', N'Herramientas de Programación Aplicada III', 4, N'1IL143', N'Vie 9:00–12:00', N'ricardo.gomez@demo.cdc.local', N'Automatización de compilación');

DECLARE @inscritos TABLE (curso NVARCHAR(20), correo NVARCHAR(150), PRIMARY KEY (curso, correo));
INSERT @inscritos VALUES
    (N'LP-II', N'ana.rivera@demo.cdc.local'), (N'LP-II', N'luis.castillo@demo.cdc.local'), (N'LP-II', N'maria.herrera@demo.cdc.local'),
    (N'CL', N'ana.rivera@demo.cdc.local'), (N'CL', N'carlos.perez@demo.cdc.local'),
    (N'ED-I', N'luis.castillo@demo.cdc.local'), (N'ED-I', N'maria.herrera@demo.cdc.local'), (N'ED-I', N'carlos.perez@demo.cdc.local'),
    (N'HPA-III', N'carlos.perez@demo.cdc.local');

IF EXISTS (
    SELECT correo FROM dbo.Usuario
    WHERE correo IN (SELECT correo FROM @inscritos UNION SELECT docente FROM @cursos)
    GROUP BY correo HAVING COUNT(*) > 1
) THROW 50024, N'Los perfiles ficticios tienen correos duplicados.', 1;

BEGIN TRANSACTION;
DECLARE @resultado INT;
EXEC @resultado = sys.sp_getapplock @Resource=N'CDC.CatalogoAcademico.2026', @LockMode=N'Exclusive', @LockOwner=N'Transaction';
IF @resultado < 0 THROW 50025, N'No se pudo serializar la siembra académica.', 1;

INSERT dbo.Materia(codigo, nombreMateria, creditos)
    SELECT c.codigo, c.materia, c.creditos FROM @cursos c
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Materia m WHERE m.codigo=c.codigo OR m.nombreMateria=c.materia);

INSERT dbo.Grupo(idMateria, codigo, periodo, idDocente, horario)
    OUTPUT inserted.idGrupo, inserted.codigo, inserted.idMateria, inserted.idDocente INTO @nuevos
    SELECT m.idMateria, c.grupo, N'2026-II', u.idUsuario, c.horario
    FROM @cursos c JOIN dbo.Materia m ON m.codigo=c.codigo AND m.nombreMateria=c.materia
    JOIN dbo.Usuario u ON u.correo=c.docente AND u.rol=N'Docente' AND u.activo=1
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Grupo g WHERE g.idMateria=m.idMateria AND g.codigo=c.grupo AND g.periodo=N'2026-II');

INSERT dbo.Matricula(idEstudiante, idGrupo)
    SELECT e.idEstudiante, g.idGrupo FROM @nuevos g JOIN @cursos c ON c.grupo=g.codigo
    JOIN @inscritos i ON i.curso=c.codigo JOIN dbo.Usuario u ON u.correo=i.correo AND u.activo=1 AND u.rol=N'Estudiante'
    JOIN dbo.Estudiante e ON e.idUsuario=u.idUsuario;

INSERT dbo.ActividadEstudio(idMateria, nombreActividad)
    SELECT g.idMateria, c.tema FROM @nuevos g JOIN @cursos c ON c.grupo=g.codigo
    WHERE NOT EXISTS (SELECT 1 FROM dbo.ActividadEstudio x WHERE x.idMateria=g.idMateria AND x.nombreActividad=c.tema);

DECLARE @actividades TABLE (idActividad INT PRIMARY KEY, idGrupo INT);
DECLARE @ahora DATETIME2(0) = SYSUTCDATETIME();
INSERT dbo.ActividadAcademica(idGrupo,idDocente,titulo,descripcion,tipo,fechaEntrega,fechaPublicacion,fechaActualizacion)
    OUTPUT inserted.idActividad, inserted.idGrupo INTO @actividades
    SELECT g.idGrupo,g.idDocente,c.tema,N'Completar la guía de práctica de la materia.',N'Laboratorio',DATEADD(day,7,@ahora),@ahora,@ahora
    FROM @nuevos g JOIN @cursos c ON c.grupo=g.codigo;
INSERT dbo.SeguimientoActividad(idActividad,idEstudiante,estado,fechaActualizacion)
    SELECT a.idActividad,m.idEstudiante,N'Pendiente',@ahora FROM @actividades a JOIN dbo.Matricula m ON m.idGrupo=a.idGrupo;

DECLARE @avisos TABLE (idNotificacion INT PRIMARY KEY, titulo NVARCHAR(150), idDocente INT);
INSERT dbo.Notificacion(idEmisor,titulo,mensaje,tipo,fechaCreacion)
    OUTPUT inserted.idNotificacion, inserted.titulo, inserted.idEmisor INTO @avisos
    SELECT g.idDocente,N'Práctica: '+c.tema,N'Revise la guía de práctica en las actividades del grupo.',N'Actividad',@ahora
    FROM @nuevos g JOIN @cursos c ON c.grupo=g.codigo;
INSERT dbo.NotificacionDestinatario(idNotificacion,idEstudiante,estado,fechaDisponibilidad)
    SELECT a.idNotificacion,m.idEstudiante,N'Disponible',@ahora FROM @avisos a
    JOIN @cursos c ON a.titulo=N'Práctica: '+c.tema
    JOIN @nuevos g ON g.codigo=c.grupo AND g.idDocente=a.idDocente
    JOIN dbo.Matricula m ON m.idGrupo=g.idGrupo;

INSERT dbo.Evaluacion(idDocente,idGrupo,titulo,pregunta,criterioReferencia)
    SELECT g.idDocente,g.idGrupo,N'Cuestionario: '+c.tema,N'Describa una aplicación de '+c.tema+N'.',
        N'Explica una aplicación coherente y justifica su uso.' FROM @nuevos g JOIN @cursos c ON c.grupo=g.codigo;

INSERT dbo.HabitoEstudio(idEstudiante,idMateria,idActividad,fechaEstudio,horaInicio,horaFin,temaEstudiado,modalidad)
    SELECT m.idEstudiante,g.idMateria,x.idActividad,CONVERT(date,DATEADD(day,-9,@ahora)),
        CONVERT(time,N'19:00'),CONVERT(time,N'20:00'),c.tema,N'Autodidacta'
    FROM @nuevos g JOIN @cursos c ON c.codigo=N'HPA-III' AND c.grupo=g.codigo
    JOIN dbo.Matricula m ON m.idGrupo=g.idGrupo
    JOIN dbo.ActividadEstudio x ON x.idMateria=g.idMateria AND x.nombreActividad=c.tema
    WHERE NOT EXISTS (SELECT 1 FROM dbo.HabitoEstudio h WHERE h.idEstudiante=m.idEstudiante AND h.fechaEstudio=CONVERT(date,DATEADD(day,-9,@ahora))
        AND h.horaInicio<CONVERT(time,N'20:00') AND h.horaFin>CONVERT(time,N'19:00'));
COMMIT;
