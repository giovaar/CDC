/* =====================================================================
   CDC · Esquema base LOCAL (LocalDB) · tablas compartidas y de CU-02.
   ---------------------------------------------------------------------
   Reproduce las tablas existentes en CDC_DB según las columnas que usa
   el código de CU-02 y el DDL reconstruido (02_..._REFERENCIA). NO es la
   exportación del esquema de Azure (pendiente). Solo para la base local
   de demostración. La aplicación lo ejecuta automáticamente al crear la
   base en (localdb)\MSSQLLocalDB; también puede ejecutarse con sqlcmd.
   IncidenciaNotificacion no se reproduce: sus columnas no están verificadas.
   ===================================================================== */
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;

IF DB_NAME() = N'CDC_DB'
BEGIN
    RAISERROR(N'Este script es solo para bases locales de demostración.', 16, 1);
    SET NOEXEC ON;
END;
GO

IF OBJECT_ID(N'dbo.Usuario', N'U') IS NULL
CREATE TABLE dbo.Usuario (
    idUsuario INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Usuario PRIMARY KEY,
    nombre    NVARCHAR(120) NOT NULL,
    correo    NVARCHAR(150) NOT NULL,
    rol       NVARCHAR(20)  NOT NULL,
    activo    BIT           NOT NULL CONSTRAINT DF_Usuario_Activo DEFAULT 1,
    CONSTRAINT CK_Usuario_Rol CHECK (rol IN (N'Estudiante', N'Docente', N'Administrativo'))
);

IF OBJECT_ID(N'dbo.Estudiante', N'U') IS NULL
CREATE TABLE dbo.Estudiante (
    idEstudiante     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Estudiante PRIMARY KEY,
    idUsuario        INT NOT NULL CONSTRAINT FK_Estudiante_Usuario REFERENCES dbo.Usuario(idUsuario),
    codigoEstudiante NVARCHAR(20)  NOT NULL,
    carrera          NVARCHAR(120) NOT NULL,
    CONSTRAINT UQ_Estudiante_Usuario UNIQUE (idUsuario)
);

IF OBJECT_ID(N'dbo.Notificacion', N'U') IS NULL
CREATE TABLE dbo.Notificacion (
    idNotificacion INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Notificacion PRIMARY KEY,
    idEmisor       INT NULL CONSTRAINT FK_Notificacion_Emisor REFERENCES dbo.Usuario(idUsuario),
    titulo         NVARCHAR(150)  NOT NULL,
    mensaje        NVARCHAR(1000) NOT NULL,
    tipo           NVARCHAR(30)   NOT NULL,
    fechaCreacion  DATETIME2 NOT NULL CONSTRAINT DF_Notificacion_Fecha DEFAULT SYSUTCDATETIME(),
    CONSTRAINT CK_Notificacion_Tipo CHECK (tipo IN (N'Aviso', N'Recordatorio', N'Entrega', N'Actividad')),
    CONSTRAINT CK_Notificacion_Titulo CHECK (LEN(TRIM(titulo)) > 0),
    CONSTRAINT CK_Notificacion_Mensaje CHECK (LEN(TRIM(mensaje)) > 0)
);

IF OBJECT_ID(N'dbo.NotificacionDestinatario', N'U') IS NULL
CREATE TABLE dbo.NotificacionDestinatario (
    idNotificacionDestinatario INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_NotificacionDestinatario PRIMARY KEY,
    idNotificacion      INT NOT NULL CONSTRAINT FK_ND_Notificacion REFERENCES dbo.Notificacion(idNotificacion),
    idEstudiante        INT NOT NULL CONSTRAINT FK_ND_Estudiante REFERENCES dbo.Estudiante(idEstudiante),
    estado              NVARCHAR(20) NOT NULL CONSTRAINT DF_ND_Estado DEFAULT N'Pendiente',
    fechaDisponibilidad DATETIME2 NULL,
    fechaLectura        DATETIME2 NULL,
    CONSTRAINT CK_ND_Estado CHECK (estado IN (N'Pendiente', N'Disponible', N'Leida')),
    CONSTRAINT CK_ND_Fechas CHECK (
        (estado = N'Pendiente'  AND fechaDisponibilidad IS NULL     AND fechaLectura IS NULL)
     OR (estado = N'Disponible' AND fechaDisponibilidad IS NOT NULL AND fechaLectura IS NULL)
     OR (estado = N'Leida'      AND fechaDisponibilidad IS NOT NULL AND fechaLectura IS NOT NULL))
);
GO
SET NOEXEC OFF;
