-- Reversión de esquema vacío. Las cuentas se conservan y requieren un plan autorizado aparte.
SET XACT_ABORT ON;
IF DB_NAME() = N'CDC_DB' THROW 50020, N'Reversión en CDC_DB no autorizada.', 1;
IF OBJECT_ID(N'dbo.AccesoCuenta', N'U') IS NOT NULL
BEGIN
    BEGIN TRANSACTION;
    IF EXISTS (SELECT 1 FROM dbo.AccesoCuenta WITH (TABLOCKX, HOLDLOCK))
        THROW 50022, N'La tabla contiene cuentas. La reversión se canceló para conservarlas.', 1;
    DROP TABLE dbo.AccesoCuenta;
    COMMIT;
END;
