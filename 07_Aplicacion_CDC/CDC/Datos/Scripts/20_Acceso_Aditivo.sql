-- Aplicar en LocalDB. Para Azure, revisar el esquema y autorizar primero CDC_DB_Pruebas.
SET XACT_ABORT ON;
IF DB_NAME() = N'CDC_DB' THROW 50020, N'Aplicación en CDC_DB no autorizada.', 1;
BEGIN TRANSACTION;
DECLARE @resultado INT;
EXEC @resultado = sys.sp_getapplock @Resource=N'CDC.Acceso.DDL', @LockMode=N'Exclusive', @LockOwner=N'Transaction';
IF @resultado < 0 THROW 50021, N'No se pudo serializar el cambio de esquema.', 1;

IF OBJECT_ID(N'dbo.AccesoCuenta', N'U') IS NULL
CREATE TABLE dbo.AccesoCuenta (
    idUsuario INT NOT NULL CONSTRAINT PK_AccesoCuenta PRIMARY KEY
        CONSTRAINT FK_AccesoCuenta_Usuario REFERENCES dbo.Usuario(idUsuario),
    aliasNormalizado NVARCHAR(150) COLLATE Latin1_General_100_BIN2 NOT NULL CONSTRAINT UQ_AccesoCuenta_Alias UNIQUE,
    correoNormalizado NVARCHAR(150) COLLATE Latin1_General_100_BIN2 NOT NULL CONSTRAINT UQ_AccesoCuenta_Correo UNIQUE,
    salt BINARY(16) NULL,
    hashClave BINARY(32) NULL,
    iteraciones INT NOT NULL,
    huellaInvitacion BINARY(32) NULL,
    fallos INT NOT NULL CONSTRAINT DF_AccesoCuenta_Fallos DEFAULT 0,
    bloqueoHasta DATETIMEOFFSET NULL,
    version BIGINT NOT NULL CONSTRAINT DF_AccesoCuenta_Version DEFAULT 0,
    CONSTRAINT CK_AccesoCuenta_Identidad CHECK (aliasNormalizado NOT LIKE N'%@%' AND correoNormalizado LIKE N'%@%'),
    CONSTRAINT CK_AccesoCuenta_Material CHECK (
        (salt IS NOT NULL AND hashClave IS NOT NULL AND iteraciones BETWEEN 600000 AND 2000000 AND huellaInvitacion IS NULL)
        OR (salt IS NULL AND hashClave IS NULL AND iteraciones=0 AND huellaInvitacion IS NOT NULL)),
    CONSTRAINT CK_AccesoCuenta_Fallos CHECK (fallos BETWEEN 0 AND 5)
);
COMMIT;
