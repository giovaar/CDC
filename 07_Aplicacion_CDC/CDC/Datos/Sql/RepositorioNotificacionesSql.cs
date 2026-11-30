using System.Data;
using CDC.Modelo;
using CDC.Datos.Contratos;
using Microsoft.Data.SqlClient;

namespace CDC.Datos.Sql;

/// <summary>
/// CU-02 sobre las tablas Notificacion y NotificacionDestinatario, adaptado de RepositorioNotificacion
/// del proyecto original (consultas parametrizadas y envío transaccional). Cambios: se registra el
/// emisor (antes NULL) y las fechas se guardan en UTC y se presentan en hora local.
/// Probado en LocalDB; contra Azure SQL queda pendiente de autorización.
/// </summary>
public sealed class RepositorioNotificacionesSql(ConexionSql conexion) : IRepositorioNotificaciones
{
    private const string SelectAsignacion = """
        SELECT nd.idNotificacionDestinatario, nd.idNotificacion, nd.idEstudiante, nd.estado,
               nd.fechaDisponibilidad, nd.fechaLectura,
               n.idEmisor, n.titulo, n.mensaje, n.tipo, n.fechaCreacion
        FROM dbo.NotificacionDestinatario nd
        INNER JOIN dbo.Notificacion n ON nd.idNotificacion = n.idNotificacion
        """;

    public async Task<IReadOnlyList<NotificacionDestinatario>> ObtenerBandejaAsync(int idEstudiante)
    {
        const string sql = SelectAsignacion + """

            WHERE nd.idEstudiante = @idEstudiante AND nd.estado IN (N'Disponible', N'Leida')
            ORDER BY n.fechaCreacion DESC, nd.idNotificacionDestinatario DESC;
            """;
        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        await using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.Add("@idEstudiante", SqlDbType.Int).Value = idEstudiante;
        return await LeerAsignacionesAsync(cmd);
    }

    public async Task<NotificacionDestinatario?> ObtenerAsignacionAsync(int idNotificacionDestinatario)
    {
        const string sql = SelectAsignacion + "\nWHERE nd.idNotificacionDestinatario = @id;";
        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        await using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = idNotificacionDestinatario;
        return (await LeerAsignacionesAsync(cmd)).FirstOrDefault();
    }

    public async Task RegistrarLecturaAsync(NotificacionDestinatario asignacion)
    {
        const string sql = """
            UPDATE dbo.NotificacionDestinatario
            SET estado = N'Leida', fechaLectura = @fechaLectura
            WHERE idNotificacionDestinatario = @id AND idEstudiante = @idEstudiante
              AND estado = N'Disponible' AND fechaDisponibilidad IS NOT NULL;
            """;
        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        await using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = asignacion.IdNotificacionDestinatario;
        cmd.Parameters.Add("@idEstudiante", SqlDbType.Int).Value = asignacion.IdEstudiante;
        cmd.Parameters.Add("@fechaLectura", SqlDbType.DateTime2).Value = TiempoSql.AUtc(asignacion.FechaLectura ?? DateTime.Now);
        if (await cmd.ExecuteNonQueryAsync() != 1)
            throw new InvalidOperationException("El aviso ya no está disponible para marcarlo como leído.");
    }

    public async Task<int> RegistrarEnvioAsync(Notificacion notificacion, IReadOnlyCollection<int> idsEstudiantes,
                                               DateTime ahora)
    {
        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        await using var tx = (SqlTransaction)await cn.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            foreach (int idEst in idsEstudiantes)
            {
                await using var validar = new SqlCommand("""
                    SELECT COUNT(*) FROM dbo.Estudiante e
                    INNER JOIN dbo.Usuario u ON e.idUsuario = u.idUsuario
                    WHERE e.idEstudiante = @id AND u.rol = N'Estudiante' AND u.activo = 1;
                    """, cn, tx);
                validar.Parameters.Add("@id", SqlDbType.Int).Value = idEst;
                if (Convert.ToInt32(await validar.ExecuteScalarAsync()) != 1)
                    throw new InvalidOperationException("Uno o más destinatarios no existen o no están activos.");
            }

            int idNotificacion;
            await using (var insertar = new SqlCommand("""
                INSERT INTO dbo.Notificacion (idEmisor, titulo, mensaje, tipo, fechaCreacion)
                OUTPUT INSERTED.idNotificacion
                VALUES (@idEmisor, @titulo, @mensaje, @tipo, @fecha);
                """, cn, tx))
            {
                insertar.Parameters.Add("@idEmisor", SqlDbType.Int).Value = (object?)notificacion.IdEmisor ?? DBNull.Value;
                insertar.Parameters.Add("@titulo", SqlDbType.NVarChar, 150).Value = notificacion.Titulo;
                insertar.Parameters.Add("@mensaje", SqlDbType.NVarChar, 1000).Value = notificacion.Mensaje;
                insertar.Parameters.Add("@tipo", SqlDbType.NVarChar, 30).Value = notificacion.Tipo.ToString();
                insertar.Parameters.Add("@fecha", SqlDbType.DateTime2).Value = TiempoSql.AUtc(notificacion.FechaCreacion);
                idNotificacion = Convert.ToInt32(await insertar.ExecuteScalarAsync());
            }

            foreach (int idEst in idsEstudiantes.Distinct())
            {
                await using var destino = new SqlCommand("""
                    INSERT INTO dbo.NotificacionDestinatario
                        (idNotificacion, idEstudiante, estado, fechaDisponibilidad, fechaLectura)
                    VALUES (@idNotificacion, @idEstudiante, N'Disponible', @fecha, NULL);
                    """, cn, tx);
                destino.Parameters.Add("@idNotificacion", SqlDbType.Int).Value = idNotificacion;
                destino.Parameters.Add("@idEstudiante", SqlDbType.Int).Value = idEst;
                destino.Parameters.Add("@fecha", SqlDbType.DateTime2).Value = TiempoSql.AUtc(ahora);
                await destino.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
            notificacion.AsignarIdentificador(idNotificacion);
            return idNotificacion;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<IReadOnlyList<ResumenEnvio>> ObtenerEnviadasAsync(int idEmisor)
    {
        const string sql = """
            SELECT n.idNotificacion, n.titulo, n.tipo, n.fechaCreacion,
                   COUNT(nd.idNotificacionDestinatario) AS destinatarios,
                   SUM(CASE WHEN nd.estado = N'Leida' THEN 1 ELSE 0 END) AS leidas
            FROM dbo.Notificacion n
            LEFT JOIN dbo.NotificacionDestinatario nd ON nd.idNotificacion = n.idNotificacion
            WHERE n.idEmisor = @idEmisor
            GROUP BY n.idNotificacion, n.titulo, n.tipo, n.fechaCreacion;
            """;
        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        await using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.Add("@idEmisor", SqlDbType.Int).Value = idEmisor;
        var lista = new List<ResumenEnvio>();
        await using var dr = await cmd.ExecuteReaderAsync();
        while (await dr.ReadAsync())
            lista.Add(new ResumenEnvio(dr.GetInt32(0), dr.GetString(1), Enum.Parse<TipoAviso>(dr.GetString(2)),
                                       TiempoSql.ALocal(dr.GetDateTime(3)), dr.GetInt32(4), dr.IsDBNull(5) ? 0 : dr.GetInt32(5)));
        return lista;
    }

    private static async Task<IReadOnlyList<NotificacionDestinatario>> LeerAsignacionesAsync(SqlCommand cmd)
    {
        var lista = new List<NotificacionDestinatario>();
        var avisos = new Dictionary<int, Notificacion>();
        await using var dr = await cmd.ExecuteReaderAsync();
        while (await dr.ReadAsync())
        {
            int idNotificacion = dr.GetInt32(1);
            if (!avisos.TryGetValue(idNotificacion, out var aviso))
            {
                aviso = new Notificacion(dr.IsDBNull(6) ? null : dr.GetInt32(6), dr.GetString(7), dr.GetString(8),
                                         Enum.Parse<TipoAviso>(dr.GetString(9)), TiempoSql.ALocal(dr.GetDateTime(10)));
                aviso.AsignarIdentificador(idNotificacion);
                avisos[idNotificacion] = aviso;
            }
            lista.Add(new NotificacionDestinatario(dr.GetInt32(0), aviso, dr.GetInt32(2),
                Enum.Parse<EstadoAviso>(dr.GetString(3)),
                dr.IsDBNull(4) ? null : TiempoSql.ALocal(dr.GetDateTime(4)),
                dr.IsDBNull(5) ? null : TiempoSql.ALocal(dr.GetDateTime(5))));
        }
        return lista;
    }

}
