/* =====================================================================
   CDC · Fase 3.1 · Inspección de esquema de Azure SQL (SOLO LECTURA)
   ---------------------------------------------------------------------
   Base objetivo : CDC_DB (o una copia de pruebas)
   Ejecución     : SSMS o Azure Data Studio, conectado a la base objetivo
                   (no a master). Resultados → "Results to Grid" y
                   exportar cada bloque, o "Results to File" (Ctrl+Shift+F).
   Permisos      : VIEW DEFINITION y SELECT bastan. db_datareader
                   recomendado; no requiere db_owner.
   Garantías     : - Solo consulta vistas de catálogo (sys.*) y recuentos.
                   - No devuelve filas de datos personales: los bloques
                     10 y 11 entregan únicamente totales agregados.
                   - No contiene INSERT, UPDATE, DELETE, MERGE, DDL ni
                     EXEC de procedimientos de usuario.
                   - La transacción final se revierte por precaución.
   No pegar cadenas de conexión ni contraseñas en los resultados.
   ===================================================================== */
SET NOCOUNT ON;
SET TRANSACTION ISOLATION LEVEL READ COMMITTED;
BEGIN TRANSACTION;  -- se revierte al final (ROLLBACK)

/* 0 · Contexto del servidor y de la base ------------------------------ */
SELECT DB_NAME()                                   AS BaseDatos,
       CAST(SERVERPROPERTY('Edition') AS nvarchar(60))        AS Edicion,
       CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(30)) AS Version,
       DATABASEPROPERTYEX(DB_NAME(),'ServiceObjective')        AS NivelServicio,
       d.compatibility_level                        AS NivelCompatibilidad,
       d.collation_name                             AS Intercalacion,
       d.is_read_committed_snapshot_on              AS RCSI,
       d.snapshot_isolation_state_desc              AS SnapshotIsolation,
       SYSUTCDATETIME()                             AS FechaInspeccionUTC
FROM sys.databases d
WHERE d.database_id = DB_ID();

/* 1 · Esquemas y tablas con recuento aproximado de filas -------------- */
SELECT s.name AS Esquema, t.name AS Tabla, t.create_date AS Creada,
       t.modify_date AS Modificada, t.temporal_type_desc AS Temporal,
       SUM(CASE WHEN p.index_id IN (0,1) THEN p.rows ELSE 0 END) AS Filas
FROM sys.tables t
JOIN sys.schemas s ON s.schema_id = t.schema_id
JOIN sys.partitions p ON p.object_id = t.object_id
WHERE t.is_ms_shipped = 0
GROUP BY s.name, t.name, t.create_date, t.modify_date, t.temporal_type_desc
ORDER BY s.name, t.name;

/* 2 · Columnas, tipos, nulabilidad, identity, default y calculadas ---- */
SELECT s.name AS Esquema, t.name AS Tabla, c.column_id AS Orden,
       c.name AS Columna,
       TYPE_NAME(c.user_type_id)
         + CASE
             WHEN TYPE_NAME(c.user_type_id) IN ('nvarchar','nchar')
               THEN '(' + IIF(c.max_length=-1,'max',CAST(c.max_length/2 AS varchar(5))) + ')'
             WHEN TYPE_NAME(c.user_type_id) IN ('varchar','char','varbinary','binary')
               THEN '(' + IIF(c.max_length=-1,'max',CAST(c.max_length AS varchar(5))) + ')'
             WHEN TYPE_NAME(c.user_type_id) IN ('decimal','numeric')
               THEN '(' + CAST(c.precision AS varchar(3)) + ',' + CAST(c.scale AS varchar(3)) + ')'
             WHEN TYPE_NAME(c.user_type_id) IN ('datetime2','time','datetimeoffset')
               THEN '(' + CAST(c.scale AS varchar(2)) + ')'
             ELSE '' END                        AS TipoCompleto,
       c.is_nullable AS PermiteNull, c.is_identity AS EsIdentity,
       dc.definition AS ValorDefault, cc.definition AS Calculada,
       c.collation_name AS Intercalacion
FROM sys.tables t
JOIN sys.schemas s ON s.schema_id = t.schema_id
JOIN sys.columns c ON c.object_id = t.object_id
LEFT JOIN sys.default_constraints dc ON dc.object_id = c.default_object_id
LEFT JOIN sys.computed_columns cc ON cc.object_id = c.object_id AND cc.column_id = c.column_id
WHERE t.is_ms_shipped = 0
ORDER BY s.name, t.name, c.column_id;

/* 3 · Claves primarias y restricciones UNIQUE ------------------------- */
SELECT OBJECT_SCHEMA_NAME(kc.parent_object_id) AS Esquema,
       OBJECT_NAME(kc.parent_object_id) AS Tabla,
       kc.name AS Restriccion, kc.type_desc AS Tipo,
       STRING_AGG(c.name, ', ') WITHIN GROUP (ORDER BY ic.key_ordinal) AS Columnas
FROM sys.key_constraints kc
JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
GROUP BY kc.parent_object_id, kc.name, kc.type_desc
ORDER BY Tabla, Tipo, Restriccion;

/* 4 · Claves foráneas con acciones y estado --------------------------- */
SELECT fk.name AS Relacion,
       OBJECT_SCHEMA_NAME(fk.parent_object_id) + '.' + OBJECT_NAME(fk.parent_object_id) AS TablaOrigen,
       STRING_AGG(pc.name, ', ') WITHIN GROUP (ORDER BY fkc.constraint_column_id) AS ColumnasOrigen,
       OBJECT_SCHEMA_NAME(fk.referenced_object_id) + '.' + OBJECT_NAME(fk.referenced_object_id) AS TablaDestino,
       STRING_AGG(rc.name, ', ') WITHIN GROUP (ORDER BY fkc.constraint_column_id) AS ColumnasDestino,
       fk.delete_referential_action_desc AS AlEliminar,
       fk.update_referential_action_desc AS AlActualizar,
       fk.is_disabled AS Deshabilitada, fk.is_not_trusted AS NoConfiable
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
JOIN sys.columns pc ON pc.object_id = fkc.parent_object_id AND pc.column_id = fkc.parent_column_id
JOIN sys.columns rc ON rc.object_id = fkc.referenced_object_id AND rc.column_id = fkc.referenced_column_id
GROUP BY fk.name, fk.parent_object_id, fk.referenced_object_id,
         fk.delete_referential_action_desc, fk.update_referential_action_desc,
         fk.is_disabled, fk.is_not_trusted
ORDER BY TablaOrigen, Relacion;

/* 5 · Restricciones CHECK y DEFAULT ------------------------------------ */
SELECT OBJECT_NAME(cc.parent_object_id) AS Tabla, cc.name AS Restriccion,
       'CHECK' AS Tipo, COL_NAME(cc.parent_object_id, cc.parent_column_id) AS Columna,
       cc.definition AS Definicion, cc.is_disabled AS Deshabilitada, cc.is_not_trusted AS NoConfiable
FROM sys.check_constraints cc
UNION ALL
SELECT OBJECT_NAME(dc.parent_object_id), dc.name, 'DEFAULT',
       COL_NAME(dc.parent_object_id, dc.parent_column_id), dc.definition, 0, 0
FROM sys.default_constraints dc
ORDER BY Tabla, Tipo, Restriccion;

/* 6 · Índices (incluye los que respaldan PK y UQ) --------------------- */
SELECT OBJECT_SCHEMA_NAME(i.object_id) AS Esquema, OBJECT_NAME(i.object_id) AS Tabla,
       i.name AS Indice, i.type_desc AS Tipo, i.is_unique AS Unico,
       i.is_primary_key AS EsPK, i.is_unique_constraint AS EsUQ,
       STRING_AGG(CASE WHEN ic.is_included_column = 0
                       THEN c.name + IIF(ic.is_descending_key = 1,' DESC','') END, ', ')
         WITHIN GROUP (ORDER BY ic.key_ordinal) AS ColumnasClave,
       STRING_AGG(CASE WHEN ic.is_included_column = 1 THEN c.name END, ', ') AS Incluidas,
       i.filter_definition AS Filtro, i.is_disabled AS Deshabilitado
FROM sys.indexes i
JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
WHERE OBJECTPROPERTY(i.object_id,'IsMsShipped') = 0 AND i.type > 0
GROUP BY i.object_id, i.name, i.type_desc, i.is_unique, i.is_primary_key,
         i.is_unique_constraint, i.filter_definition, i.is_disabled
ORDER BY Tabla, Indice;

/* 7 · Vistas, procedimientos, funciones y triggers -------------------- */
SELECT OBJECT_SCHEMA_NAME(o.object_id) AS Esquema, o.name AS Objeto,
       o.type_desc AS Tipo, OBJECT_NAME(o.parent_object_id) AS TablaPadre,
       o.create_date AS Creado, o.modify_date AS Modificado,
       IIF(m.definition IS NULL, 1, 0) AS DefinicionNoVisible
FROM sys.objects o
LEFT JOIN sys.sql_modules m ON m.object_id = o.object_id
WHERE o.is_ms_shipped = 0
  AND o.type IN ('V','P','FN','IF','TF','TR')
ORDER BY Tipo, Objeto;

-- 7.1 · Triggers con eventos y estado
SELECT tr.name AS TriggerNombre, OBJECT_NAME(tr.parent_id) AS Tabla,
       tr.is_disabled AS Deshabilitado, tr.is_instead_of_trigger AS EsInsteadOf,
       STRING_AGG(te.type_desc, ', ') AS Eventos
FROM sys.triggers tr
LEFT JOIN sys.trigger_events te ON te.object_id = tr.object_id
WHERE tr.is_ms_shipped = 0
GROUP BY tr.name, tr.parent_id, tr.is_disabled, tr.is_instead_of_trigger;

-- 7.2 · Definiciones de vistas, procedimientos y triggers (revisar antes
--       de compartir: no deberían contener secretos, pero verificarlo).
SELECT OBJECT_SCHEMA_NAME(m.object_id) AS Esquema, OBJECT_NAME(m.object_id) AS Objeto,
       o.type_desc AS Tipo, m.definition AS Definicion
FROM sys.sql_modules m
JOIN sys.objects o ON o.object_id = m.object_id
WHERE o.is_ms_shipped = 0
ORDER BY Tipo, Objeto;

-- 7.3 · Dependencias de módulos hacia tablas y columnas
SELECT OBJECT_NAME(d.referencing_id) AS Objeto, o.type_desc AS Tipo,
       d.referenced_schema_name AS EsquemaRef, d.referenced_entity_name AS EntidadRef,
       IIF(d.referenced_id IS NULL, 1, 0) AS ReferenciaRota
FROM sys.sql_expression_dependencies d
JOIN sys.objects o ON o.object_id = d.referencing_id
ORDER BY Objeto, EntidadRef;

/* 8 · Seguridad del principal actual (sin listar credenciales) -------- */
SELECT USER_NAME() AS UsuarioBase, ORIGINAL_LOGIN() AS LoginOrigen,
       dp.type_desc AS TipoPrincipal, dp.authentication_type_desc AS Autenticacion
FROM sys.database_principals dp WHERE dp.principal_id = USER_ID();

SELECT r.name AS RolBase
FROM sys.database_role_members rm
JOIN sys.database_principals r ON r.principal_id = rm.role_principal_id
WHERE rm.member_principal_id = USER_ID();

SELECT permission_name AS PermisoEfectivo
FROM fn_my_permissions(NULL, 'DATABASE')
ORDER BY permission_name;

-- Resumen de principals por tipo (solo recuentos, sin nombres)
SELECT type_desc AS TipoPrincipal, authentication_type_desc AS Autenticacion, COUNT(*) AS Total
FROM sys.database_principals
WHERE principal_id > 4 AND is_fixed_role = 0
GROUP BY type_desc, authentication_type_desc;

/* 9 · Presencia de tablas esperadas por módulo ------------------------ */
SELECT e.Modulo, e.Tabla,
       IIF(OBJECT_ID(N'dbo.' + e.Tabla, N'U') IS NULL, 'AUSENTE', 'PRESENTE') AS EnBase
FROM (VALUES
  (N'Compartida',N'Usuario'),            (N'Compartida',N'Estudiante'),
  (N'CU-02',N'Notificacion'),            (N'CU-02',N'NotificacionDestinatario'),
  (N'CU-02',N'IncidenciaNotificacion'),
  (N'CU-03',N'Docente'),                 (N'CU-03',N'Evaluacion'),
  (N'CU-03',N'Formulario'),              (N'CU-03',N'Respuesta'),
  (N'CU-03',N'Calificacion'),
  (N'CU-04',N'Facultad'),                (N'CU-04',N'Carrera'),
  (N'CU-04',N'Materia'),                 (N'CU-04',N'Actividad'),
  (N'CU-04',N'HabitoEstudio'),
  (N'Destino',N'Grupo'),                 (N'Destino',N'Matricula'),
  (N'Destino',N'AsignacionDocente'),     (N'Destino',N'ActividadEstudio')
) AS e(Modulo, Tabla)
ORDER BY e.Modulo, e.Tabla;

-- 9.1 · Columnas esperadas por el código que no existen en la base
SELECT x.Tabla, x.Columna, x.UsadaPor
FROM (VALUES
  (N'Usuario',N'idUsuario',N'CU-02'), (N'Usuario',N'nombre',N'CU-02'),
  (N'Usuario',N'correo',N'CU-02'),    (N'Usuario',N'rol',N'CU-02'),
  (N'Usuario',N'activo',N'CU-02'),
  (N'Estudiante',N'idEstudiante',N'CU-02/03/04'), (N'Estudiante',N'idUsuario',N'CU-02'),
  (N'Estudiante',N'codigoEstudiante',N'CU-02'),   (N'Estudiante',N'carrera',N'CU-02'),
  (N'Estudiante',N'nombre',N'CU-03/04'),          (N'Estudiante',N'apellido',N'CU-04'),
  (N'Estudiante',N'cedula',N'CU-04'),             (N'Estudiante',N'idCarrera',N'CU-04'),
  (N'Notificacion',N'idEmisor',N'CU-02'),         (N'Notificacion',N'tipo',N'CU-02'),
  (N'NotificacionDestinatario',N'estado',N'CU-02'),
  (N'Docente',N'id',N'CU-03'),          (N'Docente',N'nombre',N'CU-03'),
  (N'Evaluacion',N'docenteId',N'CU-03'),(N'Evaluacion',N'criterioReferencia',N'CU-03'),
  (N'Formulario',N'idFormulario',N'CU-03'), (N'Formulario',N'idEvaluacion',N'CU-03'),
  (N'Respuesta',N'idFormulario',N'CU-03'),  (N'Respuesta',N'idEstudiante',N'CU-03'),
  (N'Respuesta',N'similitud',N'CU-03'),     (N'Respuesta',N'sugerenciaIA',N'CU-03'),
  (N'Calificacion',N'idRespuesta',N'CU-03'),(N'Calificacion',N'nota',N'CU-03'),
  (N'HabitoEstudio',N'duracionMinutos',N'CU-04')
) AS x(Tabla, Columna, UsadaPor)
WHERE OBJECT_ID(N'dbo.' + x.Tabla, N'U') IS NOT NULL
  AND COL_LENGTH(N'dbo.' + x.Tabla, x.Columna) IS NULL
ORDER BY x.Tabla, x.Columna;

/* 10 · Columnas homónimas con tipos distintos entre tablas ----------- */
SELECT c.name AS Columna,
       STRING_AGG(OBJECT_NAME(c.object_id) + ':' + TYPE_NAME(c.user_type_id), ', ') AS TablasYTipos
FROM sys.columns c
JOIN sys.tables t ON t.object_id = c.object_id AND t.is_ms_shipped = 0
WHERE c.name LIKE 'id%' OR c.name IN ('docenteId','nombre','estado','carrera')
GROUP BY c.name
HAVING COUNT(DISTINCT TYPE_NAME(c.user_type_id)) > 1;

/* 11 · Calidad de datos (solo totales; se omite si falta la tabla) ---- */
DECLARE @q nvarchar(max) = N'';
IF OBJECT_ID(N'dbo.NotificacionDestinatario',N'U') IS NOT NULL
  SET @q += N'SELECT ''ND · pares aviso-estudiante duplicados'' AS Verificacion, COUNT(*) AS Total
  FROM (SELECT idNotificacion, idEstudiante FROM dbo.NotificacionDestinatario
        GROUP BY idNotificacion, idEstudiante HAVING COUNT(*) > 1) d;
  SELECT ''ND · filas por estado'' AS Verificacion, estado, COUNT(*) AS Total
  FROM dbo.NotificacionDestinatario GROUP BY estado;
  SELECT ''ND · huérfanos de estudiante'' AS Verificacion, COUNT(*) AS Total
  FROM dbo.NotificacionDestinatario nd
  WHERE NOT EXISTS (SELECT 1 FROM dbo.Estudiante e WHERE e.idEstudiante = nd.idEstudiante);';
IF OBJECT_ID(N'dbo.Notificacion',N'U') IS NOT NULL
  SET @q += N'SELECT ''Notificacion · sin emisor'' AS Verificacion, COUNT(*) AS Total
  FROM dbo.Notificacion WHERE idEmisor IS NULL;
  SELECT ''Notificacion · sin destinatarios'' AS Verificacion, COUNT(*) AS Total
  FROM dbo.Notificacion n WHERE NOT EXISTS
    (SELECT 1 FROM dbo.NotificacionDestinatario nd WHERE nd.idNotificacion = n.idNotificacion);';
IF OBJECT_ID(N'dbo.Usuario',N'U') IS NOT NULL AND COL_LENGTH(N'dbo.Usuario',N'rol') IS NOT NULL
  SET @q += N'SELECT ''Usuario · por rol y estado'' AS Verificacion, rol, activo, COUNT(*) AS Total
  FROM dbo.Usuario GROUP BY rol, activo;';
IF OBJECT_ID(N'dbo.Estudiante',N'U') IS NOT NULL AND COL_LENGTH(N'dbo.Estudiante',N'idUsuario') IS NOT NULL
  SET @q += N'SELECT ''Estudiante · cuentas con más de un perfil'' AS Verificacion, COUNT(*) AS Total
  FROM (SELECT idUsuario FROM dbo.Estudiante GROUP BY idUsuario HAVING COUNT(*) > 1) d;';
IF OBJECT_ID(N'dbo.Calificacion',N'U') IS NOT NULL
  SET @q += N'SELECT ''Calificacion · respuestas con más de una nota'' AS Verificacion, COUNT(*) AS Total
  FROM (SELECT idRespuesta FROM dbo.Calificacion GROUP BY idRespuesta HAVING COUNT(*) > 1) d;';
IF OBJECT_ID(N'dbo.Formulario',N'U') IS NOT NULL
  SET @q += N'SELECT ''Formulario · evaluaciones con más de un formulario'' AS Verificacion, COUNT(*) AS Total
  FROM (SELECT idEvaluacion FROM dbo.Formulario GROUP BY idEvaluacion HAVING COUNT(*) > 1) d;';
IF OBJECT_ID(N'dbo.HabitoEstudio',N'U') IS NOT NULL AND OBJECT_ID(N'dbo.Actividad',N'U') IS NOT NULL
  SET @q += N'SELECT ''Habito · actividad de otra materia'' AS Verificacion, COUNT(*) AS Total
  FROM dbo.HabitoEstudio h JOIN dbo.Actividad a ON a.idActividad = h.idActividad
  WHERE a.idMateria <> h.idMateria;
  SELECT ''Habito · duración no coincide con intervalo'' AS Verificacion, COUNT(*) AS Total
  FROM dbo.HabitoEstudio WHERE duracionMinutos <> DATEDIFF(MINUTE, horaInicio, horaFin);';
IF @q <> N'' EXEC sys.sp_executesql @q;

ROLLBACK TRANSACTION;  -- no hay cambios que revertir; cierre preventivo
/* Fin de la inspección. Exportar resultados y adjuntarlos a
   06_Base_de_Datos/resultados/ (sin credenciales ni datos personales). */
