using CDC.Datos;
using CDC.Datos.Sql;
using CDC.Datos.Demo;
using CDC.Estilos;
using CDC.Vista;

namespace CDC;

internal static class Program
{
    /// <summary>
    /// Punto de entrada único de CDC.
    /// Argumento opcional --restablecer-demo: elimina y vuelve a crear la base LOCAL de demostración.
    /// </summary>
    [STAThread]
    private static void Main(string[] args)
    {
        // Formato regional de Panamá para fechas y números.
        var cultura = new System.Globalization.CultureInfo("es-PA");
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = cultura;
        System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = cultura;
        Thread.CurrentThread.CurrentCulture = cultura;
        Thread.CurrentThread.CurrentUICulture = cultura;
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
        {
            Mensajes.Registrar(e.Exception);
            Mensajes.Error("Ocurrió un error inesperado. La operación se canceló.");
        };

        var configuracion = ConfiguracionPersistencia.Cargar(AppContext.BaseDirectory);
        bool provisionar = args.Contains("--provisionar-demo");
        if (provisionar && args.Contains("--restablecer-demo"))
        {
            Mensajes.Error("No se puede combinar el aprovisionamiento con el restablecimiento de la base.");
            return;
        }
        DateTime hoy = DateTime.Now;
        FuentesDatos fuentes;
        Cursor.Current = Cursors.WaitCursor;
        try
        {
            if (args.Contains("--restablecer-demo") && configuracion.Modo == ModoPersistencia.LocalDb)
                new InicializadorBaseLocal(ConexionSql.LocalDb(configuracion.BaseLocal)).EliminarAsync().GetAwaiter().GetResult();
            fuentes = configuracion.Modo == ModoPersistencia.AzureSql
                ? FabricaPersistencia.Memoria(hoy, "integración de acceso con Azure SQL pendiente", definitiva: true)
                : FabricaPersistencia.CrearAsync(configuracion, hoy, definitiva: true).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Mensajes.Registrar(ex);
            fuentes = FabricaPersistencia.Memoria(hoy, "no se pudo preparar la base", definitiva: true);
        }
        finally { Cursor.Current = Cursors.Default; }


        if (provisionar && configuracion.Modo != fuentes.Modo)
        {
            Mensajes.Error("El aprovisionamiento persistente requiere LocalDB disponible.");
            return;
        }

        if (fuentes.Modo is ModoPersistencia.LocalDb or ModoPersistencia.Memoria)
        {
            try
            {
                var preparacion = new ContenedorAplicacion(fuentes, null, false);
                var controlador = preparacion.ControladorSesion;
                var individuales = provisionar || fuentes.Modo == ModoPersistencia.Memoria
                    ? Task.Run(() => ProvisionarDemostracionAsync(controlador, definitiva: true)).GetAwaiter().GetResult()
                    : default;
                if (provisionar && individuales.Solicitados > 0)
                {
                    Mensajes.Exito($"Accesos individuales nuevos: {individuales.Creados} de {individuales.Solicitados}.");
                    if (fuentes.Modo == ModoPersistencia.LocalDb) return;
                }
                else if (provisionar || (fuentes.Modo == ModoPersistencia.Memoria && individuales.Creados == 0))
                {
                    string? clave = FrmInicioSesion.CapturarClaveDemostracion(controlador, preparacion.DescripcionPersistencia);
                    if (clave is null) return;
                    int creados = Task.Run(() => ProvisionarClaveComunAsync(controlador, clave)).GetAwaiter().GetResult();
                    if (fuentes.Modo == ModoPersistencia.LocalDb)
                    {
                        Mensajes.Exito($"Accesos nuevos: {creados} de {AliasDefinitivos.Length}. Se conservaron las cuentas existentes.");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Mensajes.Registrar(ex);
                Mensajes.Error("No se pudo preparar el acceso de demostración.");
                return;
            }
        }

        bool volver;
        do
        {
            var app = new ContenedorAplicacion(fuentes, null, false);
            using (var ingreso = new FrmInicioSesion(app.ControladorSesion, app.DescripcionPersistencia))
                if (ingreso.ShowDialog() != DialogResult.OK) return;

            try
            {
                using var principal = new FrmPrincipal(app);
                Application.Run(principal);
                volver = principal.VolverAlAcceso;
            }
            finally { app.ControladorSesion.CerrarAsync().GetAwaiter().GetResult(); }
        } while (volver);
    }

    private static readonly string[] AliasDefinitivos = ["giovanny", "david", "vicente", "luis", "frida", "gloria", "misael"];

    internal static async Task<int> ProvisionarClaveComunAsync(Controlador.ControladorSesion controlador, string clave)
    {
        if (!controlador.EsClaveValida(clave)) return 0;
        int creados = 0;
        foreach (string alias in AliasDefinitivos)
            if (await controlador.ProvisionarAsync(DatosDemostracion.Correo(alias), clave, false).ConfigureAwait(false))
                creados++;
        return creados;
    }

    internal static async Task<(int Creados, int Solicitados)> ProvisionarDemostracionAsync(
        Controlador.ControladorSesion controlador, bool definitiva = false)
    {
        (string Sufijo, string Alias, bool Estudiante)[] perfiles = definitiva
            ? AliasDefinitivos.Select((alias, indice) => (alias.ToUpperInvariant(), alias, indice < 5)).ToArray()
            :
        [
            ("ANA", "ana.rivera", true), ("LUIS", "luis.castillo", true),
            ("MARIA", "maria.herrera", true), ("CARLOS", "carlos.perez", true),
            ("ELENA", "elena.morales", false), ("RICARDO", "ricardo.gomez", false)
        ];
        int creados = 0, solicitados = 0;
        foreach (var (sufijo, alias, estudiante) in perfiles)
        {
            string? clave = LeerSecreto("CDC_CLAVE_DEMO_" + sufijo);
            string? codigo = LeerSecreto("CDC_INVITACION_DEMO_" + sufijo);
            if (clave is null && codigo is null) continue;
            solicitados++;
            if (clave is not null && codigo is not null || codigo is not null && !estudiante) continue;
            if (await controlador.ProvisionarAsync(DatosDemostracion.Correo(alias), (clave ?? codigo)!, codigo is not null)
                .ConfigureAwait(false))
                creados++;
        }
        return (creados, solicitados);
    }

    private static string? LeerSecreto(string variable)
    {
        string? valor = Environment.GetEnvironmentVariable(variable, EnvironmentVariableTarget.Process);
        Environment.SetEnvironmentVariable(variable, null, EnvironmentVariableTarget.Process);
        return valor;
    }
}
