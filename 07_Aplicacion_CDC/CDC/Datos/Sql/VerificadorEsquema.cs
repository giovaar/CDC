using Microsoft.Data.SqlClient;

namespace CDC.Datos.Sql;

/// <summary>Comprobación de solo lectura de que existen las tablas que usa la aplicación.</summary>
public static class VerificadorEsquema
{
    public static readonly IReadOnlyList<string> TablasRequeridas =
    [
        "Usuario", "Estudiante", "Notificacion", "NotificacionDestinatario", "Materia", "Grupo", "Matricula",
        "ActividadEstudio", "ActividadAcademica", "SeguimientoActividad", "Evaluacion", "Respuesta", "Calificacion",
        "HabitoEstudio"
    ];

    public static async Task<IReadOnlyList<string>> TablasFaltantesAsync(ConexionSql conexion)
    {
        await using var cn = conexion.Crear();
        await cn.OpenAsync();
        var existentes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using var cmd = new SqlCommand("SELECT name FROM sys.tables WHERE schema_id = SCHEMA_ID('dbo');", cn);
        await using var dr = await cmd.ExecuteReaderAsync();
        while (await dr.ReadAsync()) existentes.Add(dr.GetString(0));
        return TablasRequeridas.Where(t => !existentes.Contains(t)).ToList();
    }

    public static async Task<bool> EsquemaCompletoAsync(ConexionSql conexion)
    {
        try { return (await TablasFaltantesAsync(conexion)).Count == 0; }
        catch (SqlException) { return false; }
    }
}
