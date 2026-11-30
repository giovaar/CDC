using System.Text.Json;
using CDC.Datos.Contratos;
using CDC.Datos.Demo;
using CDC.Datos.Sql;

namespace CDC.Datos;

/// <summary>Modalidades de persistencia disponibles.</summary>
public enum ModoPersistencia
{
    /// <summary>Datos ficticios en memoria; se pierden al cerrar.</summary>
    Memoria,
    /// <summary>Base local de demostración en LocalDB con datos ficticios; se conservan entre ejecuciones.</summary>
    LocalDb,
    /// <summary>Azure SQL (CDC_DB). Preparado, sin probar: requiere migración y autorización.</summary>
    AzureSql
}

/// <summary>
/// Configuración centralizada de persistencia. Se lee de cdc.config.json (junto al ejecutable) y la
/// variable de entorno CDC_PERSISTENCIA puede reemplazar el modo. Nunca contiene credenciales.
/// </summary>
public sealed class ConfiguracionPersistencia
{
    public const string Archivo = "cdc.config.json";
    public const string VariableModo = "CDC_PERSISTENCIA";

    public ConfiguracionPersistencia(ModoPersistencia modo, string baseLocal = "CDC_Demo_Local")
    {
        if (string.IsNullOrWhiteSpace(baseLocal) || baseLocal.Equals("CDC_DB", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("El nombre de la base local no es válido.");
        Modo = modo;
        BaseLocal = baseLocal;
    }

    public ModoPersistencia Modo { get; }
    public string BaseLocal { get; }

    public static ConfiguracionPersistencia Cargar(string carpeta)
    {
        var modo = ModoPersistencia.LocalDb;
        string baseLocal = "CDC_Demo_Local";
        string ruta = Path.Combine(carpeta, Archivo);
        if (File.Exists(ruta))
        {
            using var json = JsonDocument.Parse(File.ReadAllText(ruta));
            if (json.RootElement.TryGetProperty("modo", out var m) && Enum.TryParse(m.GetString(), true, out ModoPersistencia leido))
                modo = leido;
            if (json.RootElement.TryGetProperty("baseLocal", out var b) && !string.IsNullOrWhiteSpace(b.GetString()))
                baseLocal = b.GetString()!;
        }
        if (Enum.TryParse(Environment.GetEnvironmentVariable(VariableModo), true, out ModoPersistencia entorno))
            modo = entorno;
        return new ConfiguracionPersistencia(modo, baseLocal);
    }
}

/// <summary>Repositorios elegidos para una ejecución y su descripción visible en la barra de estado.</summary>
public sealed record FuentesDatos(IRepositorioCatalogo Catalogo, IRepositorioActividades Actividades,
                                  IRepositorioNotificaciones Notificaciones, IRepositorioEvaluaciones Evaluaciones,
                                  IRepositorioHabitos Habitos, ModoPersistencia Modo, string Descripcion)
{
    internal IRepositorioAcceso? Acceso { get; init; }
}

/// <summary>Crea las fuentes de datos según la configuración, con respaldo en memoria si la base no está disponible.</summary>
public static class FabricaPersistencia
{
    public static FuentesDatos Memoria(DateTime hoy, string? motivo = null)
        => Memoria(hoy, motivo, definitiva: false);

    internal static FuentesDatos Memoria(DateTime hoy, string? motivo, bool definitiva)
    {
        var almacen = AlmacenDemostracion.CrearConDatos(hoy, definitiva);
        return new FuentesDatos(new RepositorioCatalogoDemo(almacen), new RepositorioActividadesDemo(almacen),
            new RepositorioNotificacionesDemo(almacen), new RepositorioEvaluacionesDemo(almacen),
            new RepositorioHabitosDemo(almacen), ModoPersistencia.Memoria,
            "Persistencia: memoria (demostración, datos ficticios; se pierden al cerrar)" + (motivo is null ? "" : $" · {motivo}")) { Acceso = new RepositorioAccesoDemo() };
    }

    public static FuentesDatos Sql(ConexionSql conexion, ModoPersistencia modo, string descripcion) =>
        new(new RepositorioCatalogoSql(conexion), new RepositorioActividadesSql(conexion),
            new RepositorioNotificacionesSql(conexion), new RepositorioEvaluacionesSql(conexion),
            new RepositorioHabitosSql(conexion), modo, descripcion)
        { Acceso = conexion.EsLocal ? new RepositorioAccesoSql(conexion) : null };

    public static Task<FuentesDatos> CrearAsync(ConfiguracionPersistencia cfg, DateTime hoy)
        => CrearAsync(cfg, hoy, definitiva: false);

    internal static async Task<FuentesDatos> CrearAsync(ConfiguracionPersistencia cfg, DateTime hoy, bool definitiva)
    {
        switch (cfg.Modo)
        {
            case ModoPersistencia.LocalDb:
                try
                {
                    var conexion = ConexionSql.LocalDb(cfg.BaseLocal);
                    await new InicializadorBaseLocal(conexion).PrepararAsync(hoy, definitiva);
                    return Sql(conexion, ModoPersistencia.LocalDb,
                        $"Persistencia: SQL Server LocalDB · base local «{cfg.BaseLocal}» · datos ficticios · no es Azure SQL");
                }
                catch (Exception ex) when (ex is Microsoft.Data.SqlClient.SqlException or InvalidOperationException)
                {
                    return Memoria(hoy, "LocalDB no disponible", definitiva);
                }
            case ModoPersistencia.AzureSql:
                if (!ConexionSql.AzureConfigurada) return Memoria(hoy, "Azure SQL sin configurar");
                var azure = ConexionSql.DesdeVariableAzure();
                if (!await VerificadorEsquema.EsquemaCompletoAsync(azure))
                    return Memoria(hoy, "Azure SQL sin el esquema migrado (PLAN_MIGRACION M3–M6)");
                return Sql(azure, ModoPersistencia.AzureSql, $"Persistencia: Azure SQL · {azure.BaseDatos}");
            default:
                return Memoria(hoy, null, definitiva);
        }
    }
}
