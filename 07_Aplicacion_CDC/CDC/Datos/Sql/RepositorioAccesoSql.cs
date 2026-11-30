using System.Data;
using CDC.Datos.Contratos;
using Microsoft.Data.SqlClient;

namespace CDC.Datos.Sql;

internal sealed class RepositorioAccesoSql(ConexionSql conexion) : IRepositorioAcceso
{
    public async Task<CredencialAcceso?> ObtenerAsync(string identificador)
    {
        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        await using var cmd = new SqlCommand("""
            SELECT idUsuario, aliasNormalizado, correoNormalizado, salt, hashClave, iteraciones,
                   huellaInvitacion, fallos, bloqueoHasta, version
            FROM dbo.AccesoCuenta WHERE aliasNormalizado=@identidad OR correoNormalizado=@identidad;
            """, cn);
        cmd.Parameters.Add("@identidad", SqlDbType.NVarChar, 150).Value = identificador;
        await using var fila = await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow);
        if (!await fila.ReadAsync()) return null;
        byte[]? Bytes(int i) => fila.IsDBNull(i) ? null : fila.GetFieldValue<byte[]>(i);
        return new(fila.GetInt32(0), fila.GetString(1), fila.GetString(2), Bytes(3), Bytes(4), fila.GetInt32(5),
            Bytes(6), fila.GetInt32(7), fila.IsDBNull(8) ? null : fila.GetFieldValue<DateTimeOffset>(8), fila.GetInt64(9));
    }

    public async Task<bool> CrearAsync(CredencialAcceso entrada)
    {
        try
        {
            return await EjecutarAsync("""
                INSERT dbo.AccesoCuenta (idUsuario, aliasNormalizado, correoNormalizado, salt, hashClave, iteraciones, huellaInvitacion)
                SELECT idUsuario, @alias, @correo, @salt, @hash, @iteraciones, @invitacion
                FROM dbo.Usuario WHERE idUsuario=@id AND activo=1 AND rol IN (N'Estudiante', N'Docente')
                AND (@invitacion IS NULL OR rol=N'Estudiante');
                """, p =>
            {
                p.Add("@id", SqlDbType.Int).Value = entrada.IdUsuario;
                p.Add("@alias", SqlDbType.NVarChar, 150).Value = entrada.Alias;
                p.Add("@correo", SqlDbType.NVarChar, 150).Value = entrada.Correo;
                p.Add("@invitacion", SqlDbType.Binary, 32).Value = (object?)entrada.Invitacion ?? DBNull.Value;
                AgregarMaterial(p, entrada.Salt, entrada.Hash, entrada.Iteraciones);
            });
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627) { return false; }
    }

    public Task<bool> ActualizarIntentosAsync(CredencialAcceso anterior, int fallos, DateTimeOffset? bloqueoHasta) =>
        EjecutarAsync("""
            UPDATE a SET fallos=@fallos, bloqueoHasta=@bloqueo, version=version+1
            FROM dbo.AccesoCuenta a INNER JOIN dbo.Usuario u ON u.idUsuario=a.idUsuario
            WHERE a.idUsuario=@id AND version=@version AND u.activo=1 AND u.rol IN (N'Estudiante', N'Docente');
            """, p =>
        {
            AgregarVersion(p, anterior);
            p.Add("@fallos", SqlDbType.Int).Value = fallos;
            p.Add("@bloqueo", SqlDbType.DateTimeOffset).Value = (object?)bloqueoHasta ?? DBNull.Value;
        });

    public Task<bool> ActivarAsync(CredencialAcceso anterior, byte[] salt, byte[] hash, int iteraciones) =>
        EjecutarAsync("""
            UPDATE a SET salt=@salt, hashClave=@hash, iteraciones=@iteraciones, huellaInvitacion=NULL,
                         fallos=0, bloqueoHasta=NULL, version=version+1
            FROM dbo.AccesoCuenta a INNER JOIN dbo.Usuario u ON u.idUsuario=a.idUsuario
            INNER JOIN dbo.Estudiante e ON e.idUsuario=u.idUsuario
            WHERE a.idUsuario=@id AND version=@version AND a.hashClave IS NULL
                AND a.huellaInvitacion IS NOT NULL AND u.activo=1 AND u.rol=N'Estudiante';
            """, p =>
        {
            AgregarVersion(p, anterior);
            AgregarMaterial(p, salt, hash, iteraciones);
        });

    private async Task<bool> EjecutarAsync(string sentencia, Action<SqlParameterCollection> agregar)
    {
        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        await using var cmd = new SqlCommand(sentencia, cn);
        agregar(cmd.Parameters);
        return await cmd.ExecuteNonQueryAsync() == 1;
    }

    private static void AgregarVersion(SqlParameterCollection p, CredencialAcceso anterior)
    {
        p.Add("@id", SqlDbType.Int).Value = anterior.IdUsuario;
        p.Add("@version", SqlDbType.BigInt).Value = anterior.Version;
    }

    private static void AgregarMaterial(SqlParameterCollection p, byte[]? salt, byte[]? hash, int iteraciones)
    {
        p.Add("@salt", SqlDbType.Binary, 16).Value = (object?)salt ?? DBNull.Value;
        p.Add("@hash", SqlDbType.Binary, 32).Value = (object?)hash ?? DBNull.Value;
        p.Add("@iteraciones", SqlDbType.Int).Value = iteraciones;
    }
}
