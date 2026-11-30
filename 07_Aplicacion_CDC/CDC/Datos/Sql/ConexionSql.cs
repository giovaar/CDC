using Microsoft.Data.SqlClient;

namespace CDC.Datos.Sql;

/// <summary>
/// Fábrica de conexiones SQL Server. Nunca contiene contraseñas: LocalDB usa la identidad de
/// Windows y Azure SQL toma su cadena de la variable de entorno CDC_SQL_CONEXION.
/// </summary>
public sealed class ConexionSql
{
    public const string ServidorLocal = @"(localdb)\MSSQLLocalDB";
    public const string VariableAzure = "CDC_SQL_CONEXION";

    private readonly string cadena;
    private readonly string servidor;
    private readonly string baseDatos;

    private ConexionSql(SqlConnectionStringBuilder datos)
    {
        cadena = datos.ConnectionString;
        servidor = datos.DataSource;
        baseDatos = datos.InitialCatalog;
    }

    public string Servidor => servidor;
    public string BaseDatos => baseDatos;
    public bool EsLocal => string.Equals(servidor, ServidorLocal, StringComparison.OrdinalIgnoreCase);

    /// <summary>Base de demostración en LocalDB con autenticación integrada de Windows.</summary>
    public static ConexionSql LocalDb(string baseDatos) => new(new SqlConnectionStringBuilder
    {
        DataSource = ServidorLocal,
        InitialCatalog = baseDatos,
        IntegratedSecurity = true,
        Encrypt = SqlConnectionEncryptOption.Optional,
        ConnectTimeout = 30,
        ApplicationName = "CDC"
    });

    public static bool AzureConfigurada =>
        !string.IsNullOrWhiteSpace(LeerVariable());

    /// <summary>Azure SQL: la cadena viene de la variable de entorno; se exige cifrado validado.</summary>
    public static ConexionSql DesdeVariableAzure()
    {
        string valor = LeerVariable()
                       ?? throw new InvalidOperationException($"No está configurada la variable de entorno {VariableAzure}.");
        return new ConexionSql(new SqlConnectionStringBuilder(valor)
        {
            Encrypt = SqlConnectionEncryptOption.Mandatory,
            TrustServerCertificate = false,
            ApplicationName = "CDC"
        });
    }

    public SqlConnection Crear() => new(cadena);

    /// <summary>Conexión a la base master del mismo servidor (solo para crear la base local).</summary>
    internal SqlConnection CrearMaster() =>
        new(new SqlConnectionStringBuilder(cadena) { InitialCatalog = "master" }.ConnectionString);

    private static string? LeerVariable()
    {
        string? v = Environment.GetEnvironmentVariable(VariableAzure, EnvironmentVariableTarget.User)
                    ?? Environment.GetEnvironmentVariable(VariableAzure);
        return string.IsNullOrWhiteSpace(v) ? null : v;
    }
}

/// <summary>Conversión de fechas: las columnas DATETIME2 guardan UTC (convención de CU-02).</summary>
internal static class TiempoSql
{
    public static DateTime AUtc(DateTime local) => DateTime.SpecifyKind(local, DateTimeKind.Local).ToUniversalTime();
    public static DateTime ALocal(DateTime utc) =>
        DateTime.SpecifyKind(DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime(), DateTimeKind.Unspecified);
}
