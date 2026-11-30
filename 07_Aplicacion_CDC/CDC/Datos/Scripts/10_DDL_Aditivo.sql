/* =====================================================================
   CDC · Migración M3 · DDL ADITIVO (PLAN_MIGRACION.md)
   ---------------------------------------------------------------------
   Objetivo   : crear las tablas de CU-01, CU-03 y CU-04 y ampliar CU-02
                sin modificar ni borrar tablas, columnas o registros existentes.
   Base       : CDC_DB_Pruebas (copia). NO ejecutar en CDC_DB sin autorización.
   Supuestos verificados por el código de CU-02 (no por el script de
   inspección completo, cuya exportación está pendiente):
     dbo.Usuario(idUsuario INT), dbo.Estudiante(idEstudiante INT),
     dbo.Notificacion(idNotificacion), dbo.NotificacionDestinatario.
   Idempotente: cada objeto se crea solo si no existe.
   Reversión  : 10_DDL_Aditivo_REVERTIR.sql
   ===================================================================== */
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET XACT_ABORT ON;
SET NOCOUNT ON;

-- Protección: aborta si se ejecuta sobre la base productiva.
IF DB_NAME() = N'CDC_DB'
BEGIN
    RAISERROR(N'Este script debe probarse primero en CDC_DB_Pruebas (D-15). Ejecución detenida.', 16, 1);
    SET NOEXEC ON;
END;
GO

-- Requisitos previos confirmados por CU-02
IF OBJECT_ID(N'dbo.Usuario', N'U') IS NULL OR OBJECT_ID(N'dbo.Estudiante', N'U') IS NULL
BEGIN
    RAISERROR(N'Faltan dbo.Usuario o dbo.Estudiante. Revise la base seleccionada.', 16, 1);
    SET NOEXEC ON;
END;
GO

BEGIN TRANSACTION;

/* ---------- Catálogos (origen CU-04) ---------- */
IF OBJECT_ID(N'dbo.Materia', N'U') IS NULL
CREATE TABLE dbo.Materia (
    idMateria     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Materia PRIMARY KEY,
    codigo        NVARCHAR(20)  NOT NULL,
    nombreMateria NVARCHAR(120) NOT NULL,
    creditos      TINYINT       NOT NULL CONSTRAINT DF_Materia_Creditos DEFAULT 0,
    activa        BIT           NOT NULL CONSTRAINT DF_Materia_Activa DEFAULT 1,
    CONSTRAINT UQ_Materia_Nombre UNIQUE (nombreMateria),
    CONSTRAINT UQ_Materia_Codigo UNIQUE (codigo)
);

-- Actividad de estudio (dbo.Actividad de CU-04, renombrada por D-16)
IF OBJECT_ID(N'dbo.ActividadEstudio', N'U') IS NULL
CREATE TABLE dbo.ActividadEstudio (
    idActividad     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ActividadEstudio PRIMARY KEY,
    idMateria       INT           NOT NULL CONSTRAINT FK_ActividadEstudio_Materia REFERENCES dbo.Materia(idMateria),
    nombreActividad NVARCHAR(150) NOT NULL,
    CONSTRAINT UQ_ActividadEstudio_Materia_Nombre UNIQUE (idMateria, nombreActividad),
    -- Par único que permite validar actividad–materia en HabitoEstudio mediante FK compuesta
    CONSTRAINT UQ_ActividadEstudio_Id_Materia UNIQUE (idActividad, idMateria)
);

/* ---------- Ámbito académico (grupo, asignación y matrícula) ---------- */
IF OBJECT_ID(N'dbo.Grupo', N'U') IS NULL
CREATE TABLE dbo.Grupo (
    idGrupo   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Grupo PRIMARY KEY,
    idMateria INT          NOT NULL CONSTRAINT FK_Grupo_Materia REFERENCES dbo.Materia(idMateria),
    codigo    NVARCHAR(20) NOT NULL,
    periodo   NVARCHAR(10) NOT NULL,
    idDocente INT          NOT NULL CONSTRAINT FK_Grupo_Docente REFERENCES dbo.Usuario(idUsuario),
    horario   NVARCHAR(80) NULL,
    CONSTRAINT UQ_Grupo_Materia_Periodo_Codigo UNIQUE (idMateria, periodo, codigo)
);

IF OBJECT_ID(N'dbo.Matricula', N'U') IS NULL
CREATE TABLE dbo.Matricula (
    idEstudiante INT NOT NULL CONSTRAINT FK_Matricula_Estudiante REFERENCES dbo.Estudiante(idEstudiante),
    idGrupo      INT NOT NULL CONSTRAINT FK_Matricula_Grupo REFERENCES dbo.Grupo(idGrupo),
    vigente      BIT NOT NULL CONSTRAINT DF_Matricula_Vigente DEFAULT 1,
    CONSTRAINT PK_Matricula PRIMARY KEY (idEstudiante, idGrupo)
);

/* ---------- CU-01 · Actividades académicas ---------- */
IF OBJECT_ID(N'dbo.ActividadAcademica', N'U') IS NULL
CREATE TABLE dbo.ActividadAcademica (
    idActividad        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ActividadAcademica PRIMARY KEY,
    idGrupo            INT            NOT NULL CONSTRAINT FK_ActividadAcademica_Grupo REFERENCES dbo.Grupo(idGrupo),
    idDocente          INT            NOT NULL CONSTRAINT FK_ActividadAcademica_Docente REFERENCES dbo.Usuario(idUsuario),
    titulo             NVARCHAR(150)  NOT NULL,
    descripcion        NVARCHAR(1000) NOT NULL CONSTRAINT DF_ActividadAcademica_Descripcion DEFAULT N'',
    tipo               NVARCHAR(20)   NOT NULL,
    fechaEntrega       DATETIME2(0)   NOT NULL,
    fechaPublicacion   DATETIME2(0)   NOT NULL CONSTRAINT DF_ActividadAcademica_Publicacion DEFAULT SYSUTCDATETIME(),
    fechaActualizacion DATETIME2(0)   NOT NULL CONSTRAINT DF_ActividadAcademica_Actualizacion DEFAULT SYSUTCDATETIME(),
    CONSTRAINT CK_ActividadAcademica_Titulo CHECK (LEN(TRIM(titulo)) > 0),
    CONSTRAINT CK_ActividadAcademica_Tipo CHECK (tipo IN (N'Tarea', N'Laboratorio', N'Proyecto', N'Examen', N'Lectura')),
    CONSTRAINT CK_ActividadAcademica_Fechas CHECK (CAST(fechaEntrega AS DATE) >= CAST(fechaPublicacion AS DATE))
);

IF OBJECT_ID(N'dbo.SeguimientoActividad', N'U') IS NULL
CREATE TABLE dbo.SeguimientoActividad (
    idActividad        INT          NOT NULL CONSTRAINT FK_Seguimiento_Actividad REFERENCES dbo.ActividadAcademica(idActividad),
    idEstudiante       INT          NOT NULL CONSTRAINT FK_Seguimiento_Estudiante REFERENCES dbo.Estudiante(idEstudiante),
    estado             NVARCHAR(15) NOT NULL CONSTRAINT DF_Seguimiento_Estado DEFAULT N'Pendiente',
    fechaActualizacion DATETIME2(0) NOT NULL CONSTRAINT DF_Seguimiento_Fecha DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_SeguimientoActividad PRIMARY KEY (idActividad, idEstudiante),
    CONSTRAINT CK_Seguimiento_Estado CHECK (estado IN (N'Pendiente', N'EnProgreso', N'Completada'))
);

/* ---------- CU-03 · Evaluaciones (claves enteras, sin columnas de IA: D-18) ---------- */
IF OBJECT_ID(N'dbo.Evaluacion', N'U') IS NULL
CREATE TABLE dbo.Evaluacion (
    idEvaluacion       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Evaluacion PRIMARY KEY,
    idDocente          INT            NOT NULL CONSTRAINT FK_Evaluacion_Docente REFERENCES dbo.Usuario(idUsuario),
    idGrupo            INT            NULL     CONSTRAINT FK_Evaluacion_Grupo REFERENCES dbo.Grupo(idGrupo),
    titulo             NVARCHAR(150)  NOT NULL,
    pregunta           NVARCHAR(1000) NOT NULL,
    criterioReferencia NVARCHAR(1000) NOT NULL
);

IF OBJECT_ID(N'dbo.Respuesta', N'U') IS NULL
CREATE TABLE dbo.Respuesta (
    idRespuesta  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Respuesta PRIMARY KEY,
    idEvaluacion INT            NOT NULL CONSTRAINT FK_Respuesta_Evaluacion REFERENCES dbo.Evaluacion(idEvaluacion),
    idEstudiante INT            NOT NULL CONSTRAINT FK_Respuesta_Estudiante REFERENCES dbo.Estudiante(idEstudiante),
    contenido    NVARCHAR(MAX)  NOT NULL CONSTRAINT DF_Respuesta_Contenido DEFAULT N'',
    fechaEnvio   DATETIME2(0)   NOT NULL CONSTRAINT DF_Respuesta_Fecha DEFAULT SYSUTCDATETIME(),
    estado       NVARCHAR(25)   NOT NULL CONSTRAINT DF_Respuesta_Estado DEFAULT N'Pendiente',
    CONSTRAINT CK_Respuesta_Estado CHECK (estado IN (N'Pendiente', N'Correcta', N'Parcialmente correcta', N'Incorrecta'))
);

IF OBJECT_ID(N'dbo.Calificacion', N'U') IS NULL
CREATE TABLE dbo.Calificacion (
    idRespuesta   INT           NOT NULL CONSTRAINT PK_Calificacion PRIMARY KEY
                                CONSTRAINT FK_Calificacion_Respuesta REFERENCES dbo.Respuesta(idRespuesta),
    nota          DECIMAL(5,2)  NOT NULL,
    observacion   NVARCHAR(500) NOT NULL CONSTRAINT DF_Calificacion_Observacion DEFAULT N'',
    fechaRegistro DATETIME2(0)  NOT NULL CONSTRAINT DF_Calificacion_Fecha DEFAULT SYSUTCDATETIME(),
    CONSTRAINT CK_Calificacion_Nota CHECK (nota BETWEEN 0 AND 100)
);

/* ---------- CU-04 · Hábitos (reglas del DDL original de CU-04) ---------- */
IF OBJECT_ID(N'dbo.HabitoEstudio', N'U') IS NULL
CREATE TABLE dbo.HabitoEstudio (
    idHabito        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HabitoEstudio PRIMARY KEY,
    idEstudiante    INT           NOT NULL CONSTRAINT FK_Habito_Estudiante REFERENCES dbo.Estudiante(idEstudiante),
    idMateria       INT           NOT NULL CONSTRAINT FK_Habito_Materia REFERENCES dbo.Materia(idMateria),
    idActividad     INT           NULL,
    fechaEstudio    DATE          NOT NULL,
    horaInicio      TIME(0)       NOT NULL,
    horaFin         TIME(0)       NOT NULL,
    temaEstudiado   NVARCHAR(500) NOT NULL,
    modalidad       NVARCHAR(20)  NOT NULL,
    duracionMinutos AS DATEDIFF(MINUTE, horaInicio, horaFin) PERSISTED,
    -- La actividad, si existe, debe pertenecer a la misma materia (I-07 / modelo conceptual)
    CONSTRAINT FK_Habito_ActividadMateria FOREIGN KEY (idActividad, idMateria)
        REFERENCES dbo.ActividadEstudio(idActividad, idMateria),
    CONSTRAINT CK_Habito_Horario CHECK (horaFin > horaInicio),
    CONSTRAINT CK_Habito_Duracion CHECK (DATEDIFF(MINUTE, horaInicio, horaFin) BETWEEN 1 AND 1439),
    CONSTRAINT CK_Habito_Tema CHECK (LEN(TRIM(temaEstudiado)) > 0),
    CONSTRAINT CK_Habito_Modalidad CHECK (modalidad IN (N'Presencial', N'Virtual', N'Autodidacta', N'Híbrida'))
);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Habito_Sesion' AND object_id = OBJECT_ID(N'dbo.HabitoEstudio'))
    CREATE UNIQUE INDEX UX_Habito_Sesion
        ON dbo.HabitoEstudio (idEstudiante, idMateria, fechaEstudio, horaInicio, horaFin, idActividad);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Habito_Estudiante_Fecha' AND object_id = OBJECT_ID(N'dbo.HabitoEstudio'))
    CREATE INDEX IX_Habito_Estudiante_Fecha ON dbo.HabitoEstudio (idEstudiante, fechaEstudio DESC);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ActividadAcademica_Grupo_Entrega' AND object_id = OBJECT_ID(N'dbo.ActividadAcademica'))
    CREATE INDEX IX_ActividadAcademica_Grupo_Entrega ON dbo.ActividadAcademica (idGrupo, fechaEntrega);

/* ---------- CU-02 · Ampliaciones aditivas ---------- */
-- Clave de solicitud para envíos nuevos (nulable: los avisos históricos se conservan).
IF COL_LENGTH(N'dbo.Notificacion', N'idSolicitud') IS NULL
    ALTER TABLE dbo.Notificacion ADD idSolicitud UNIQUEIDENTIFIER NULL;

COMMIT TRANSACTION;
GO

-- Índices que dependen de la columna recién creada (lote separado).
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Notificacion_Emisor_Solicitud' AND object_id = OBJECT_ID(N'dbo.Notificacion'))
    CREATE UNIQUE INDEX UX_Notificacion_Emisor_Solicitud
        ON dbo.Notificacion (idEmisor, idSolicitud) WHERE idSolicitud IS NOT NULL;

-- Un destinatario por aviso: solo si los datos actuales lo permiten (I-01 / bloque 11 de la inspección).
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_ND_Notificacion_Estudiante' AND object_id = OBJECT_ID(N'dbo.NotificacionDestinatario'))
BEGIN
    IF EXISTS (SELECT idNotificacion, idEstudiante FROM dbo.NotificacionDestinatario
               GROUP BY idNotificacion, idEstudiante HAVING COUNT(*) > 1)
        PRINT N'AVISO: existen pares aviso–estudiante duplicados; UX_ND_Notificacion_Estudiante no se creó.';
    ELSE
        CREATE UNIQUE INDEX UX_ND_Notificacion_Estudiante
            ON dbo.NotificacionDestinatario (idNotificacion, idEstudiante);
END;
GO

SET NOEXEC OFF;
PRINT N'10_DDL_Aditivo finalizado.';
