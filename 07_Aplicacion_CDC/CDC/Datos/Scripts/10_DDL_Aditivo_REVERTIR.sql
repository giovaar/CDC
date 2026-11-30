/* =====================================================================
   CDC · Reversión de 10_DDL_Aditivo.sql
   Elimina SOLO los objetos creados por la migración aditiva, en orden
   inverso de dependencias. No toca Usuario, Estudiante ni los datos
   existentes de Notificacion y NotificacionDestinatario.
   ADVERTENCIA: borra los datos cargados en las tablas nuevas. Ejecutar
   únicamente en CDC_DB_Pruebas o con autorización y respaldo previo (M0).
   ===================================================================== */
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET XACT_ABORT ON;
SET NOCOUNT ON;

IF DB_NAME() = N'CDC_DB'
BEGIN
    RAISERROR(N'Reversión bloqueada en CDC_DB: use la restauración a un punto en el tiempo (M0) o autorice explícitamente.', 16, 1);
    SET NOEXEC ON;
END;
GO

BEGIN TRANSACTION;

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_ND_Notificacion_Estudiante' AND object_id = OBJECT_ID(N'dbo.NotificacionDestinatario'))
    DROP INDEX UX_ND_Notificacion_Estudiante ON dbo.NotificacionDestinatario;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Notificacion_Emisor_Solicitud' AND object_id = OBJECT_ID(N'dbo.Notificacion'))
    DROP INDEX UX_Notificacion_Emisor_Solicitud ON dbo.Notificacion;
IF COL_LENGTH(N'dbo.Notificacion', N'idSolicitud') IS NOT NULL
    ALTER TABLE dbo.Notificacion DROP COLUMN idSolicitud;

DROP TABLE IF EXISTS dbo.HabitoEstudio;
DROP TABLE IF EXISTS dbo.Calificacion;
DROP TABLE IF EXISTS dbo.Respuesta;
DROP TABLE IF EXISTS dbo.Evaluacion;
DROP TABLE IF EXISTS dbo.SeguimientoActividad;
DROP TABLE IF EXISTS dbo.ActividadAcademica;
DROP TABLE IF EXISTS dbo.Matricula;
DROP TABLE IF EXISTS dbo.Grupo;
DROP TABLE IF EXISTS dbo.ActividadEstudio;
DROP TABLE IF EXISTS dbo.Materia;

COMMIT TRANSACTION;
GO
SET NOEXEC OFF;
PRINT N'Reversión de 10_DDL_Aditivo finalizada.';
