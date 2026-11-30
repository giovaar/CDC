using System.Data;
using System.Reflection;
using System.Text.RegularExpressions;
using CDC.Datos.Demo;
using CDC.Modelo;
using Microsoft.Data.SqlClient;

namespace CDC.Datos.Sql;

/// <summary>
/// Crea y siembra la base de DEMOSTRACIÓN en LocalDB: ejecuta los scripts del proyecto y carga el
/// conjunto ficticio de <see cref="AlmacenDemostracion"/>. Solo opera sobre (localdb)\MSSQLLocalDB;
/// nunca sobre Azure SQL.
/// </summary>
public sealed partial class InicializadorBaseLocal
{
    private static readonly string[] Scripts = ["01_Esquema_Base_Local.sql", "10_DDL_Aditivo.sql", "20_Acceso_Aditivo.sql"];
    private readonly ConexionSql conexion;

    public InicializadorBaseLocal(ConexionSql conexion)
    {
        if (!conexion.EsLocal)
            throw new InvalidOperationException("El inicializador solo puede usarse con LocalDB.");
        this.conexion = conexion;
    }

    /// <summary>Crea la base si no existe, aplica los scripts (idempotentes) y siembra si está vacía.</summary>
    public Task<bool> PrepararAsync(DateTime hoy) => PrepararAsync(hoy, definitiva: false);

    internal async Task<bool> PrepararAsync(DateTime hoy, bool definitiva)
    {
        bool nueva = false;
        await using (var master = conexion.CrearMaster())
        {
            await master.OpenAsync();
            await using var existe = new SqlCommand("SELECT DB_ID(@db);", master);
            existe.Parameters.Add("@db", SqlDbType.NVarChar, 128).Value = conexion.BaseDatos;
            if (await existe.ExecuteScalarAsync() is DBNull or null)
            {
                await using var crear = new SqlCommand($"CREATE DATABASE [{conexion.BaseDatos.Replace("]", "]]")}];", master);
                try
                {
                    await crear.ExecuteNonQueryAsync();
                    nueva = true;
                }
                catch (SqlException ex) when (ex.Number == 1801)
                {
                    // Otra ejecución creó la base después de la consulta.
                }
            }
        }

        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        await using var bloqueo = new SqlCommand("""
            DECLARE @resultado int;
            EXEC @resultado = sys.sp_getapplock @Resource=N'CDC.PreparacionLocal',
                @LockMode=N'Exclusive', @LockOwner=N'Session', @LockTimeout=30000;
            IF @resultado < 0 THROW 50026, N'No se pudo serializar la preparación local.', 1;
            """, cn) { CommandTimeout = 35 };
        await bloqueo.ExecuteNonQueryAsync();
        try
        {
            foreach (string script in Scripts)
                foreach (string lote in Lotes(LeerScript(script)))
                {
                    await using var cmd = new SqlCommand(lote, cn) { CommandTimeout = 120 };
                    await cmd.ExecuteNonQueryAsync();
                }

            await using var usuarios = new SqlCommand("SELECT TOP (1) 1 FROM dbo.Usuario;", cn);
            bool hayUsuarios = await usuarios.ExecuteScalarAsync() is not null;
            if (hayUsuarios)
            {
                await using var academicos = new SqlCommand(LeerScript("21_Catalogo_Demo_Local.sql"), cn);
                await academicos.ExecuteNonQueryAsync();
            }
            if (definitiva || !hayUsuarios)
                await SembrarAsync(cn, AlmacenDemostracion.CrearConDatos(hoy, definitiva), definitiva);
            return nueva;
        }
        finally
        {
            await using var liberar = new SqlCommand("EXEC sys.sp_releaseapplock @Resource=N'CDC.PreparacionLocal', @LockOwner=N'Session';", cn);
            if (cn.State == ConnectionState.Open) await liberar.ExecuteNonQueryAsync();
        }
    }

    /// <summary>Elimina la base local de demostración (solo LocalDB) para restablecer los datos ficticios.</summary>
    public async Task EliminarAsync()
    {
        SqlConnection.ClearAllPools();
        await using var master = conexion.CrearMaster();
        await master.OpenAsync();
        string db = conexion.BaseDatos.Replace("]", "]]");
        await using var cmd = new SqlCommand(
            $"IF DB_ID(N'{db.Replace("'", "''")}') IS NOT NULL BEGIN ALTER DATABASE [{db}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{db}]; END;",
            master);
        await cmd.ExecuteNonQueryAsync();
    }

    internal static string LeerScript(string nombre)
    {
        var asm = Assembly.GetExecutingAssembly();
        string recurso = asm.GetManifestResourceNames().Single(n => n.EndsWith(nombre, StringComparison.OrdinalIgnoreCase));
        using var lector = new StreamReader(asm.GetManifestResourceStream(recurso)!);
        return lector.ReadToEnd();
    }

    [GeneratedRegex(@"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private static partial Regex SeparadorGo();

    internal static IEnumerable<string> Lotes(string script) =>
        SeparadorGo().Split(script).Where(l => !string.IsNullOrWhiteSpace(l));

    /// <summary>Copia el conjunto ficticio en una transacción. La migración definitiva resuelve las claves locales.</summary>
    private static async Task SembrarAsync(SqlConnection cn, AlmacenDemostracion a, bool definitiva)
    {
        await using var tx = (SqlTransaction)await cn.BeginTransactionAsync();
        var usuarios = new Dictionary<int, int>();
        var estudiantes = new Dictionary<int, int>();
        var materias = new Dictionary<int, int>();
        var actividadesEstudio = new Dictionary<int, int>();
        var grupos = new Dictionary<int, int>();
        var actividades = new Dictionary<int, int>();
        var avisos = new Dictionary<int, int>();
        var evaluaciones = new Dictionary<int, int>();
        var respuestas = new Dictionary<int, int>();
        int Id(Dictionary<int, int> mapa, int id) => definitiva ? mapa[id] : id;

        async Task Insertar(string tabla, string identidad, string columnas, string valores,
                            IEnumerable<Action<SqlParameterCollection>> filas,
                            Dictionary<int, int>? mapa = null, string? buscar = null)
        {
            if (definitiva)
            {
                string insercion = $"INSERT dbo.{tabla} ({columnas}) OUTPUT inserted.{identidad} VALUES ({valores});";
                foreach (var fila in filas)
                {
                    await using var cmd = new SqlCommand(insercion, cn, tx);
                    fila(cmd.Parameters);
                    int idOrigen = (int)cmd.Parameters["@id"].Value;
                    cmd.Parameters.RemoveAt("@id");
                    object? id = null;
                    if (buscar is not null)
                    {
                        await using var consulta = new SqlCommand(buscar, cn, tx);
                        foreach (SqlParameter parametro in cmd.Parameters)
                            consulta.Parameters.AddWithValue(parametro.ParameterName, parametro.Value);
                        id = await consulta.ExecuteScalarAsync();
                    }
                    id ??= await cmd.ExecuteScalarAsync();
                    mapa?.Add(idOrigen, Convert.ToInt32(id));
                }
                return;
            }
            string sql = $"INSERT dbo.{tabla} ({identidad}, {columnas}) VALUES (@id, {valores});";
            await using (var on = new SqlCommand($"SET IDENTITY_INSERT dbo.{tabla} ON;", cn, tx)) await on.ExecuteNonQueryAsync();
            foreach (var fila in filas)
            {
                await using var cmd = new SqlCommand(sql, cn, tx);
                fila(cmd.Parameters);
                await cmd.ExecuteNonQueryAsync();
            }
            await using (var off = new SqlCommand($"SET IDENTITY_INSERT dbo.{tabla} OFF;", cn, tx)) await off.ExecuteNonQueryAsync();
        }
        async Task Ejecutar(string sql, IEnumerable<Action<SqlParameterCollection>> filas)
        {
            foreach (var fila in filas)
            {
                await using var cmd = new SqlCommand(sql, cn, tx);
                fila(cmd.Parameters);
                await cmd.ExecuteNonQueryAsync();
            }
        }
        static object Utc(DateTime? d) => d is DateTime v ? TiempoSql.AUtc(v) : DBNull.Value;

        try
        {
            if (definitiva)
            {
                await using var migracion = new SqlCommand("""
                    IF OBJECT_ID(N'dbo.CdcMigracionDemo', N'U') IS NULL
                        CREATE TABLE dbo.CdcMigracionDemo (version int NOT NULL PRIMARY KEY);
                    """, cn, tx);
                await migracion.ExecuteNonQueryAsync();
                await using var aplicada = new SqlCommand("SELECT version FROM dbo.CdcMigracionDemo WHERE version=1;", cn, tx);
                if (await aplicada.ExecuteScalarAsync() is not null)
                {
                    await tx.CommitAsync();
                    return;
                }
            }
            if (definitiva)
            {
                foreach (var usuario in a.Usuarios)
                {
                    await using var coincidencia = new SqlCommand("SELECT TOP (1) 1 FROM dbo.Usuario WHERE correo=@correo;", cn, tx);
                    coincidencia.Parameters.Add("@correo", SqlDbType.NVarChar, 150).Value = usuario.Correo;
                    if (await coincidencia.ExecuteScalarAsync() is not null)
                        throw new InvalidOperationException("Un perfil de demostración coincide con un usuario existente.");
                }
            }
            await Insertar("Usuario", "idUsuario",
                "nombre, correo, rol, activo", "@n, @c, @r, @a",
                a.Usuarios.Select<Usuario, Action<SqlParameterCollection>>(u => p =>
                {
                    p.AddWithValue("@id", u.IdUsuario); p.AddWithValue("@n", u.Nombre); p.AddWithValue("@c", u.Correo);
                    p.AddWithValue("@r", u.Rol.ToString()); p.AddWithValue("@a", u.Activo);
                }), usuarios);
            await Insertar("Estudiante", "idEstudiante",
                "idUsuario, codigoEstudiante, carrera", "@u, @c, @k",
                a.Estudiantes.Select<Estudiante, Action<SqlParameterCollection>>(e => p =>
                {
                    p.AddWithValue("@id", e.IdEstudiante); p.AddWithValue("@u", Id(usuarios, e.IdUsuario));
                    p.AddWithValue("@c", e.CodigoEstudiante); p.AddWithValue("@k", e.Carrera);
                }), estudiantes);
            await Insertar("Materia", "idMateria",
                "codigo, nombreMateria, creditos, activa", "@c, @n, @k, @a",
                a.Materias.Select<Materia, Action<SqlParameterCollection>>(m => p =>
                {
                    p.AddWithValue("@id", m.IdMateria); p.AddWithValue("@c", m.Codigo); p.AddWithValue("@n", m.Nombre);
                    p.AddWithValue("@k", (byte)m.Creditos); p.AddWithValue("@a", m.Activa);
                }), materias, "SELECT idMateria FROM dbo.Materia WHERE codigo=@c AND nombreMateria=@n;");
            await Insertar("ActividadEstudio", "idActividad",
                "idMateria, nombreActividad", "@m, @n",
                a.ActividadesEstudio.Select<ActividadEstudio, Action<SqlParameterCollection>>(x => p =>
                {
                    p.AddWithValue("@id", x.IdActividad); p.AddWithValue("@m", Id(materias, x.IdMateria)); p.AddWithValue("@n", x.Nombre);
                }), actividadesEstudio, "SELECT idActividad FROM dbo.ActividadEstudio WHERE idMateria=@m AND nombreActividad=@n;");
            await Insertar("Grupo", "idGrupo",
                "idMateria, codigo, periodo, idDocente, horario", "@m, @c, @p, @d, @h",
                a.Grupos.Select<Grupo, Action<SqlParameterCollection>>(g => p =>
                {
                    p.AddWithValue("@id", g.IdGrupo); p.AddWithValue("@m", Id(materias, g.Materia.IdMateria)); p.AddWithValue("@c", g.Codigo);
                    p.AddWithValue("@p", g.Periodo); p.AddWithValue("@d", Id(usuarios, g.IdDocente)); p.AddWithValue("@h", g.Horario);
                }), grupos);
            await Ejecutar("INSERT dbo.Matricula (idEstudiante, idGrupo) VALUES (@e, @g);",
                a.Grupos.SelectMany(g => g.IdsEstudiantes.Select<int, Action<SqlParameterCollection>>(e => p =>
                {
                    p.AddWithValue("@e", Id(estudiantes, e)); p.AddWithValue("@g", Id(grupos, g.IdGrupo));
                })));
            await Insertar("ActividadAcademica", "idActividad",
                "idGrupo, idDocente, titulo, descripcion, tipo, fechaEntrega, fechaPublicacion, fechaActualizacion", "@g, @d, @t, @x, @k, @e, @p, @u",
                a.Actividades.Select<ActividadAcademica, Action<SqlParameterCollection>>(x => p =>
                {
                    p.AddWithValue("@id", x.IdActividad); p.AddWithValue("@g", Id(grupos, x.IdGrupo)); p.AddWithValue("@d", Id(usuarios, x.IdDocente));
                    p.AddWithValue("@t", x.Titulo); p.AddWithValue("@x", x.Descripcion); p.AddWithValue("@k", x.Tipo.ToString());
                    p.AddWithValue("@e", Utc(x.FechaEntrega)); p.AddWithValue("@p", Utc(x.FechaPublicacion)); p.AddWithValue("@u", Utc(x.FechaActualizacion));
                }), actividades);
            await Ejecutar("INSERT dbo.SeguimientoActividad (idActividad, idEstudiante, estado, fechaActualizacion) VALUES (@a, @e, @s, @f);",
                a.Seguimientos.Select<SeguimientoActividad, Action<SqlParameterCollection>>(s => p =>
                {
                    p.AddWithValue("@a", Id(actividades, s.IdActividad)); p.AddWithValue("@e", Id(estudiantes, s.IdEstudiante));
                    p.AddWithValue("@s", s.Estado.ToString()); p.AddWithValue("@f", Utc(s.FechaActualizacion));
                }));
            await Insertar("Notificacion", "idNotificacion",
                "idEmisor, titulo, mensaje, tipo, fechaCreacion", "@e, @t, @m, @k, @f",
                a.Notificaciones.Select<Notificacion, Action<SqlParameterCollection>>(n => p =>
                {
                    p.AddWithValue("@id", n.IdNotificacion); p.AddWithValue("@e", n.IdEmisor is int emisor ? Id(usuarios, emisor) : (object)DBNull.Value);
                    p.AddWithValue("@t", n.Titulo); p.AddWithValue("@m", n.Mensaje); p.AddWithValue("@k", n.Tipo.ToString());
                    p.AddWithValue("@f", Utc(n.FechaCreacion));
                }), avisos);
            await Insertar("NotificacionDestinatario", "idNotificacionDestinatario",
                "idNotificacion, idEstudiante, estado, fechaDisponibilidad, fechaLectura", "@n, @e, @s, @d, @l",
                a.Asignaciones.Select<NotificacionDestinatario, Action<SqlParameterCollection>>(x => p =>
                {
                    p.AddWithValue("@id", x.IdNotificacionDestinatario); p.AddWithValue("@n", Id(avisos, x.Notificacion.IdNotificacion));
                    p.AddWithValue("@e", Id(estudiantes, x.IdEstudiante)); p.AddWithValue("@s", x.Estado.ToString());
                    p.AddWithValue("@d", Utc(x.FechaDisponibilidad)); p.AddWithValue("@l", Utc(x.FechaLectura));
                }));
            await Insertar("Evaluacion", "idEvaluacion",
                "idDocente, idGrupo, titulo, pregunta, criterioReferencia", "@d, @g, @t, @p, @c",
                a.Evaluaciones.Select<Evaluacion, Action<SqlParameterCollection>>(e => p =>
                {
                    p.AddWithValue("@id", e.IdEvaluacion); p.AddWithValue("@d", Id(usuarios, e.IdDocente)); p.AddWithValue("@g", Id(grupos, e.IdGrupo));
                    p.AddWithValue("@t", e.Titulo); p.AddWithValue("@p", e.Pregunta); p.AddWithValue("@c", e.CriterioReferencia);
                }), evaluaciones);
            await Insertar("Respuesta", "idRespuesta",
                "idEvaluacion, idEstudiante, contenido, fechaEnvio, estado", "@v, @e, @c, @f, @s",
                a.Respuestas.Select<Respuesta, Action<SqlParameterCollection>>(r => p =>
                {
                    p.AddWithValue("@id", r.IdRespuesta); p.AddWithValue("@v", Id(evaluaciones, r.IdEvaluacion)); p.AddWithValue("@e", Id(estudiantes, r.IdEstudiante));
                    p.AddWithValue("@c", r.Contenido); p.AddWithValue("@f", Utc(r.FechaEnvio)); p.AddWithValue("@s", TextosEnumeraciones.Texto(r.Estado));
                }), respuestas);
            await Ejecutar("INSERT dbo.Calificacion (idRespuesta, nota, observacion, fechaRegistro) VALUES (@id, @n, @o, @f);",
                a.Respuestas.Where(r => r.Calificacion is not null).Select<Respuesta, Action<SqlParameterCollection>>(r => p =>
                {
                    p.AddWithValue("@id", Id(respuestas, r.IdRespuesta)); p.AddWithValue("@n", r.Calificacion!.Nota);
                    p.AddWithValue("@o", r.Calificacion.Observacion); p.AddWithValue("@f", Utc(r.Calificacion.FechaRegistro));
                }));
            await Insertar("HabitoEstudio", "idHabito",
                "idEstudiante, idMateria, idActividad, fechaEstudio, horaInicio, horaFin, temaEstudiado, modalidad", "@e, @m, @a, @f, @i, @t, @tema, @mod",
                a.Habitos.Select<HabitoEstudio, Action<SqlParameterCollection>>(h => p =>
                {
                    p.AddWithValue("@id", h.IdHabito); p.AddWithValue("@e", Id(estudiantes, h.IdEstudiante)); p.AddWithValue("@m", Id(materias, h.IdMateria));
                    p.AddWithValue("@a", h.IdActividad is int actividad ? Id(actividadesEstudio, actividad) : (object)DBNull.Value); p.Add("@f", SqlDbType.Date).Value = h.FechaEstudio;
                    p.Add("@i", SqlDbType.Time).Value = h.HoraInicio; p.Add("@t", SqlDbType.Time).Value = h.HoraFin;
                    p.AddWithValue("@tema", h.TemaEstudiado); p.AddWithValue("@mod", h.Modalidad);
                }));
            if (definitiva)
            {
                await using var finalizar = new SqlCommand("INSERT dbo.CdcMigracionDemo (version) VALUES (1);", cn, tx);
                await finalizar.ExecuteNonQueryAsync();
            }
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }
}
