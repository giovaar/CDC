using System.Data;
using CDC.Datos.Contratos;
using CDC.Modelo;
using Microsoft.Data.SqlClient;

namespace CDC.Datos.Sql;

/// <summary>Utilidades de acceso a datos compartidas: consultas parametrizadas y lectura de filas.</summary>
internal static class AccesoSql
{
    public static async Task<List<T>> ConsultarAsync<T>(ConexionSql conexion, string sql,
        Action<SqlParameterCollection>? parametros, Func<SqlDataReader, T> mapear)
    {
        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        await using var cmd = new SqlCommand(sql, cn);
        parametros?.Invoke(cmd.Parameters);
        var lista = new List<T>();
        await using var dr = await cmd.ExecuteReaderAsync();
        while (await dr.ReadAsync()) lista.Add(mapear(dr));
        return lista;
    }

    /// <summary>Lista de parámetros @p0, @p1… para cláusulas IN sin concatenar valores.</summary>
    public static string ParametrosIn(SqlParameterCollection p, IReadOnlyCollection<int> valores, string prefijo)
    {
        int i = 0;
        var nombres = new List<string>();
        foreach (int v in valores)
        {
            string n = $"@{prefijo}{i++}";
            p.Add(n, SqlDbType.Int).Value = v;
            nombres.Add(n);
        }
        return nombres.Count == 0 ? "NULL" : string.Join(",", nombres);
    }

    public static bool EsViolacionUnica(SqlException ex) => ex.Number is 2601 or 2627;
}

/// <summary>Identidades y catálogos (Usuario, Estudiante, Materia, Grupo, Matricula, ActividadEstudio).</summary>
public sealed class RepositorioCatalogoSql(ConexionSql conexion) : IRepositorioCatalogo
{
    private static Usuario LeerUsuario(SqlDataReader dr, int i = 0) =>
        new(dr.GetInt32(i), dr.GetString(i + 1), dr.GetString(i + 2), Enum.Parse<Rol>(dr.GetString(i + 3)), dr.GetBoolean(i + 4));

    public async Task<IReadOnlyList<Usuario>> ObtenerUsuariosAsync() =>
        await AccesoSql.ConsultarAsync(conexion, "SELECT idUsuario, nombre, correo, rol, activo FROM dbo.Usuario;", null, dr => LeerUsuario(dr));

    public async Task<Usuario?> ObtenerUsuarioAsync(int idUsuario) =>
        (await AccesoSql.ConsultarAsync(conexion, "SELECT idUsuario, nombre, correo, rol, activo FROM dbo.Usuario WHERE idUsuario = @id;",
            p => p.Add("@id", SqlDbType.Int).Value = idUsuario, dr => LeerUsuario(dr))).FirstOrDefault();

    private const string SelectEstudiante = """
        SELECT e.idEstudiante, e.codigoEstudiante, e.carrera, u.idUsuario, u.nombre, u.correo, u.rol, u.activo
        FROM dbo.Estudiante e INNER JOIN dbo.Usuario u ON u.idUsuario = e.idUsuario
        """;

    private static Estudiante LeerEstudiante(SqlDataReader dr) =>
        new(dr.GetInt32(0), LeerUsuario(dr, 3), dr.GetString(1), dr.GetString(2));

    public async Task<IReadOnlyList<Estudiante>> ObtenerEstudiantesAsync() =>
        await AccesoSql.ConsultarAsync(conexion, SelectEstudiante + " WHERE u.rol = N'Estudiante';", null, LeerEstudiante);

    public async Task<Estudiante?> ObtenerEstudiantePorUsuarioAsync(int idUsuario) =>
        (await AccesoSql.ConsultarAsync(conexion, SelectEstudiante + " WHERE u.idUsuario = @id AND u.rol = N'Estudiante';",
            p => p.Add("@id", SqlDbType.Int).Value = idUsuario, LeerEstudiante)).FirstOrDefault();

    public async Task<IReadOnlyList<Materia>> ObtenerMateriasAsync() =>
        await AccesoSql.ConsultarAsync(conexion, "SELECT idMateria, codigo, nombreMateria, creditos, activa FROM dbo.Materia;", null,
            dr => new Materia(dr.GetInt32(0), dr.GetString(1), dr.GetString(2), dr.GetByte(3), dr.GetBoolean(4)));

    public async Task<IReadOnlyList<Grupo>> ObtenerGruposAsync()
    {
        var materias = (await ObtenerMateriasAsync()).ToDictionary(m => m.IdMateria);
        var matriculas = (await AccesoSql.ConsultarAsync(conexion,
                "SELECT idGrupo, idEstudiante FROM dbo.Matricula WHERE vigente = 1;", null,
                dr => (Grupo: dr.GetInt32(0), Estudiante: dr.GetInt32(1))))
            .ToLookup(m => m.Grupo, m => m.Estudiante);
        return await AccesoSql.ConsultarAsync(conexion,
            "SELECT idGrupo, idMateria, codigo, periodo, idDocente, ISNULL(horario, N'') FROM dbo.Grupo;", null,
            dr => new Grupo(dr.GetInt32(0), materias[dr.GetInt32(1)], dr.GetString(2), dr.GetString(3), dr.GetInt32(4),
                            dr.GetString(5), matriculas[dr.GetInt32(0)]));
    }

    public async Task<IReadOnlyList<ActividadEstudio>> ObtenerActividadesEstudioAsync(int idMateria) =>
        await AccesoSql.ConsultarAsync(conexion,
            "SELECT idActividad, idMateria, nombreActividad FROM dbo.ActividadEstudio WHERE idMateria = @id;",
            p => p.Add("@id", SqlDbType.Int).Value = idMateria,
            dr => new ActividadEstudio(dr.GetInt32(0), dr.GetInt32(1), dr.GetString(2)));
}

/// <summary>CU-01 · ActividadAcademica y SeguimientoActividad.</summary>
public sealed class RepositorioActividadesSql(ConexionSql conexion) : IRepositorioActividades
{
    private const string SelectActividad = """
        SELECT idActividad, idGrupo, idDocente, titulo, descripcion, tipo, fechaEntrega, fechaPublicacion, fechaActualizacion
        FROM dbo.ActividadAcademica
        """;

    private static ActividadAcademica LeerActividad(SqlDataReader dr)
    {
        var tipo = Enum.Parse<TipoActividad>(dr.GetString(5));
        DateTime entrega = TiempoSql.ALocal(dr.GetDateTime(6)), publicacion = TiempoSql.ALocal(dr.GetDateTime(7)),
                 actualizacion = TiempoSql.ALocal(dr.GetDateTime(8));
        var a = new ActividadAcademica(dr.GetInt32(1), dr.GetInt32(2), dr.GetString(3), dr.GetString(4), tipo, entrega, publicacion);
        if (actualizacion != publicacion) a.Actualizar(a.Titulo, a.Descripcion, tipo, entrega, actualizacion);
        a.AsignarIdentificador(dr.GetInt32(0));
        return a;
    }

    private static SeguimientoActividad LeerSeguimiento(SqlDataReader dr) =>
        new(dr.GetInt32(0), dr.GetInt32(1), Enum.Parse<EstadoSeguimiento>(dr.GetString(2)), TiempoSql.ALocal(dr.GetDateTime(3)));

    public async Task<IReadOnlyList<ActividadAcademica>> ObtenerPorGruposAsync(IReadOnlyCollection<int> idsGrupos)
    {
        if (idsGrupos.Count == 0) return [];
        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        await using var cmd = new SqlCommand { Connection = cn };
        cmd.CommandText = SelectActividad + $" WHERE idGrupo IN ({AccesoSql.ParametrosIn(cmd.Parameters, idsGrupos, "g")});";
        var lista = new List<ActividadAcademica>();
        await using var dr = await cmd.ExecuteReaderAsync();
        while (await dr.ReadAsync()) lista.Add(LeerActividad(dr));
        return lista;
    }

    public async Task<ActividadAcademica?> ObtenerAsync(int idActividad) =>
        (await AccesoSql.ConsultarAsync(conexion, SelectActividad + " WHERE idActividad = @id;",
            p => p.Add("@id", SqlDbType.Int).Value = idActividad, LeerActividad)).FirstOrDefault();

    public async Task<int> RegistrarAsync(ActividadAcademica actividad, IReadOnlyCollection<int> idsEstudiantes)
    {
        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        await using var tx = (SqlTransaction)await cn.BeginTransactionAsync();
        try
        {
            int id;
            await using (var cmd = new SqlCommand("""
                INSERT INTO dbo.ActividadAcademica (idGrupo, idDocente, titulo, descripcion, tipo, fechaEntrega, fechaPublicacion, fechaActualizacion)
                OUTPUT INSERTED.idActividad
                VALUES (@grupo, @docente, @titulo, @descripcion, @tipo, @entrega, @publicacion, @publicacion);
                """, cn, tx))
            {
                cmd.Parameters.Add("@grupo", SqlDbType.Int).Value = actividad.IdGrupo;
                cmd.Parameters.Add("@docente", SqlDbType.Int).Value = actividad.IdDocente;
                cmd.Parameters.Add("@titulo", SqlDbType.NVarChar, 150).Value = actividad.Titulo;
                cmd.Parameters.Add("@descripcion", SqlDbType.NVarChar, 1000).Value = actividad.Descripcion;
                cmd.Parameters.Add("@tipo", SqlDbType.NVarChar, 20).Value = actividad.Tipo.ToString();
                cmd.Parameters.Add("@entrega", SqlDbType.DateTime2).Value = TiempoSql.AUtc(actividad.FechaEntrega);
                cmd.Parameters.Add("@publicacion", SqlDbType.DateTime2).Value = TiempoSql.AUtc(actividad.FechaPublicacion);
                id = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
            foreach (int idEst in idsEstudiantes.Distinct())
            {
                await using var seg = new SqlCommand("""
                    INSERT INTO dbo.SeguimientoActividad (idActividad, idEstudiante, estado, fechaActualizacion)
                    VALUES (@actividad, @estudiante, N'Pendiente', @fecha);
                    """, cn, tx);
                seg.Parameters.Add("@actividad", SqlDbType.Int).Value = id;
                seg.Parameters.Add("@estudiante", SqlDbType.Int).Value = idEst;
                seg.Parameters.Add("@fecha", SqlDbType.DateTime2).Value = TiempoSql.AUtc(actividad.FechaPublicacion);
                await seg.ExecuteNonQueryAsync();
            }
            await tx.CommitAsync();
            actividad.AsignarIdentificador(id);
            return id;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task ActualizarAsync(ActividadAcademica actividad)
    {
        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        await using var cmd = new SqlCommand("""
            UPDATE dbo.ActividadAcademica
            SET titulo = @titulo, descripcion = @descripcion, tipo = @tipo, fechaEntrega = @entrega, fechaActualizacion = @fecha
            WHERE idActividad = @id AND idDocente = @docente;
            """, cn);
        cmd.Parameters.Add("@titulo", SqlDbType.NVarChar, 150).Value = actividad.Titulo;
        cmd.Parameters.Add("@descripcion", SqlDbType.NVarChar, 1000).Value = actividad.Descripcion;
        cmd.Parameters.Add("@tipo", SqlDbType.NVarChar, 20).Value = actividad.Tipo.ToString();
        cmd.Parameters.Add("@entrega", SqlDbType.DateTime2).Value = TiempoSql.AUtc(actividad.FechaEntrega);
        cmd.Parameters.Add("@fecha", SqlDbType.DateTime2).Value = TiempoSql.AUtc(actividad.FechaActualizacion);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = actividad.IdActividad;
        cmd.Parameters.Add("@docente", SqlDbType.Int).Value = actividad.IdDocente;
        if (await cmd.ExecuteNonQueryAsync() != 1) throw new InvalidOperationException("La actividad no se pudo actualizar.");
    }

    public async Task<IReadOnlyList<SeguimientoActividad>> ObtenerSeguimientosAsync(int idActividad) =>
        await AccesoSql.ConsultarAsync(conexion,
            "SELECT idActividad, idEstudiante, estado, fechaActualizacion FROM dbo.SeguimientoActividad WHERE idActividad = @id;",
            p => p.Add("@id", SqlDbType.Int).Value = idActividad, LeerSeguimiento);

    public async Task<IReadOnlyList<SeguimientoActividad>> ObtenerSeguimientosEstudianteAsync(int idEstudiante) =>
        await AccesoSql.ConsultarAsync(conexion,
            "SELECT idActividad, idEstudiante, estado, fechaActualizacion FROM dbo.SeguimientoActividad WHERE idEstudiante = @id;",
            p => p.Add("@id", SqlDbType.Int).Value = idEstudiante, LeerSeguimiento);

    public async Task ActualizarSeguimientoAsync(SeguimientoActividad seguimiento)
    {
        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        // Clave compuesta: solo cambia el avance de ESTE estudiante en ESTA actividad.
        await using var cmd = new SqlCommand("""
            UPDATE dbo.SeguimientoActividad SET estado = @estado, fechaActualizacion = @fecha
            WHERE idActividad = @actividad AND idEstudiante = @estudiante;
            """, cn);
        cmd.Parameters.Add("@estado", SqlDbType.NVarChar, 15).Value = seguimiento.Estado.ToString();
        cmd.Parameters.Add("@fecha", SqlDbType.DateTime2).Value = TiempoSql.AUtc(seguimiento.FechaActualizacion);
        cmd.Parameters.Add("@actividad", SqlDbType.Int).Value = seguimiento.IdActividad;
        cmd.Parameters.Add("@estudiante", SqlDbType.Int).Value = seguimiento.IdEstudiante;
        if (await cmd.ExecuteNonQueryAsync() != 1) throw new InvalidOperationException("No existe el seguimiento indicado.");
    }
}

/// <summary>CU-03 · Evaluacion, Respuesta y Calificacion (sin columnas de IA).</summary>
public sealed class RepositorioEvaluacionesSql(ConexionSql conexion) : IRepositorioEvaluaciones
{
    private const string SelectEvaluacion =
        "SELECT idEvaluacion, idDocente, ISNULL(idGrupo, 0), titulo, pregunta, criterioReferencia FROM dbo.Evaluacion";

    private const string SelectRespuesta = """
        SELECT r.idRespuesta, r.idEvaluacion, r.idEstudiante, u.nombre, r.contenido, r.fechaEnvio, r.estado,
               c.nota, c.observacion, c.fechaRegistro
        FROM dbo.Respuesta r
        INNER JOIN dbo.Estudiante e ON e.idEstudiante = r.idEstudiante
        INNER JOIN dbo.Usuario u ON u.idUsuario = e.idUsuario
        LEFT JOIN dbo.Calificacion c ON c.idRespuesta = r.idRespuesta
        """;

    private static Evaluacion LeerEvaluacion(SqlDataReader dr) =>
        new(dr.GetInt32(0), dr.GetInt32(1), dr.GetInt32(2), dr.GetString(3), dr.GetString(4), dr.GetString(5));

    internal static EstadoRespuesta EstadoDesdeTexto(string texto) =>
        Enum.GetValues<EstadoRespuesta>().First(e => TextosEnumeraciones.Texto(e) == texto);

    private static Respuesta LeerRespuesta(SqlDataReader dr)
    {
        Calificacion? calificacion = dr.IsDBNull(7) ? null
            : new Calificacion(dr.GetDecimal(7), dr.GetString(8), TiempoSql.ALocal(dr.GetDateTime(9)));
        return new Respuesta(dr.GetInt32(0), dr.GetInt32(1), dr.GetInt32(2), dr.GetString(3), dr.GetString(4),
                             TiempoSql.ALocal(dr.GetDateTime(5)), EstadoDesdeTexto(dr.GetString(6)), calificacion);
    }

    public async Task<IReadOnlyList<Evaluacion>> ObtenerPorDocenteAsync(int idDocente) =>
        await AccesoSql.ConsultarAsync(conexion, SelectEvaluacion + " WHERE idDocente = @id;",
            p => p.Add("@id", SqlDbType.Int).Value = idDocente, LeerEvaluacion);

    public async Task<Evaluacion?> ObtenerAsync(int idEvaluacion) =>
        (await AccesoSql.ConsultarAsync(conexion, SelectEvaluacion + " WHERE idEvaluacion = @id;",
            p => p.Add("@id", SqlDbType.Int).Value = idEvaluacion, LeerEvaluacion)).FirstOrDefault();

    public async Task<IReadOnlyList<Respuesta>> ObtenerRespuestasAsync(int idEvaluacion) =>
        await AccesoSql.ConsultarAsync(conexion, SelectRespuesta + " WHERE r.idEvaluacion = @id ORDER BY r.idRespuesta;",
            p => p.Add("@id", SqlDbType.Int).Value = idEvaluacion, LeerRespuesta);

    public async Task<Respuesta?> ObtenerRespuestaAsync(int idRespuesta) =>
        (await AccesoSql.ConsultarAsync(conexion, SelectRespuesta + " WHERE r.idRespuesta = @id;",
            p => p.Add("@id", SqlDbType.Int).Value = idRespuesta, LeerRespuesta)).FirstOrDefault();

    public async Task<IReadOnlyList<Respuesta>> ObtenerRespuestasEstudianteAsync(int idEstudiante) =>
        await AccesoSql.ConsultarAsync(conexion, SelectRespuesta + " WHERE r.idEstudiante = @id;",
            p => p.Add("@id", SqlDbType.Int).Value = idEstudiante, LeerRespuesta);

    public async Task GuardarValidacionAsync(Respuesta respuesta)
    {
        var c = respuesta.Calificacion ?? throw new InvalidOperationException("La respuesta no tiene calificación.");
        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        await using var tx = (SqlTransaction)await cn.BeginTransactionAsync();
        try
        {
            await using (var estado = new SqlCommand("UPDATE dbo.Respuesta SET estado = @estado WHERE idRespuesta = @id;", cn, tx))
            {
                estado.Parameters.Add("@estado", SqlDbType.NVarChar, 25).Value = TextosEnumeraciones.Texto(respuesta.Estado);
                estado.Parameters.Add("@id", SqlDbType.Int).Value = respuesta.IdRespuesta;
                await estado.ExecuteNonQueryAsync();
            }
            await using (var nota = new SqlCommand("""
                IF EXISTS (SELECT 1 FROM dbo.Calificacion WHERE idRespuesta = @id)
                    UPDATE dbo.Calificacion SET nota = @nota, observacion = @obs, fechaRegistro = @fecha WHERE idRespuesta = @id;
                ELSE
                    INSERT INTO dbo.Calificacion (idRespuesta, nota, observacion, fechaRegistro) VALUES (@id, @nota, @obs, @fecha);
                """, cn, tx))
            {
                nota.Parameters.Add("@id", SqlDbType.Int).Value = respuesta.IdRespuesta;
                nota.Parameters.Add(new SqlParameter("@nota", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = c.Nota });
                nota.Parameters.Add("@obs", SqlDbType.NVarChar, 500).Value = c.Observacion;
                nota.Parameters.Add("@fecha", SqlDbType.DateTime2).Value = TiempoSql.AUtc(c.FechaRegistro);
                await nota.ExecuteNonQueryAsync();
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

/// <summary>CU-04 · HabitoEstudio (la duración la calcula también la base como columna persistida).</summary>
public sealed class RepositorioHabitosSql(ConexionSql conexion) : IRepositorioHabitos
{
    public async Task<IReadOnlyList<HabitoEstudio>> ObtenerPorEstudianteAsync(int idEstudiante) =>
        await AccesoSql.ConsultarAsync(conexion, """
            SELECT idHabito, idEstudiante, idMateria, idActividad, fechaEstudio, horaInicio, horaFin, temaEstudiado, modalidad
            FROM dbo.HabitoEstudio WHERE idEstudiante = @id;
            """,
            p => p.Add("@id", SqlDbType.Int).Value = idEstudiante,
            dr =>
            {
                DateTime fecha = dr.GetDateTime(4);
                var h = new HabitoEstudio(dr.GetInt32(1), dr.GetInt32(2), dr.IsDBNull(3) ? null : dr.GetInt32(3), fecha,
                                          dr.GetTimeSpan(5), dr.GetTimeSpan(6), dr.GetString(7), dr.GetString(8), fecha);
                h.AsignarIdentificador(dr.GetInt32(0));
                return h;
            });

    public async Task<int> RegistrarAsync(HabitoEstudio habito)
    {
        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        await using var cmd = new SqlCommand("""
            INSERT INTO dbo.HabitoEstudio (idEstudiante, idMateria, idActividad, fechaEstudio, horaInicio, horaFin, temaEstudiado, modalidad)
            OUTPUT INSERTED.idHabito
            VALUES (@estudiante, @materia, @actividad, @fecha, @inicio, @fin, @tema, @modalidad);
            """, cn);
        cmd.Parameters.Add("@estudiante", SqlDbType.Int).Value = habito.IdEstudiante;
        cmd.Parameters.Add("@materia", SqlDbType.Int).Value = habito.IdMateria;
        cmd.Parameters.Add("@actividad", SqlDbType.Int).Value = (object?)habito.IdActividad ?? DBNull.Value;
        cmd.Parameters.Add("@fecha", SqlDbType.Date).Value = habito.FechaEstudio;
        cmd.Parameters.Add("@inicio", SqlDbType.Time).Value = habito.HoraInicio;
        cmd.Parameters.Add("@fin", SqlDbType.Time).Value = habito.HoraFin;
        cmd.Parameters.Add("@tema", SqlDbType.NVarChar, 500).Value = habito.TemaEstudiado;
        cmd.Parameters.Add("@modalidad", SqlDbType.NVarChar, 20).Value = habito.Modalidad;
        try
        {
            int id = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            habito.AsignarIdentificador(id);
            return id;
        }
        catch (SqlException ex) when (AccesoSql.EsViolacionUnica(ex))
        {
            throw new InvalidOperationException("Esta sesión de estudio ya fue registrada.");
        }
    }
}
