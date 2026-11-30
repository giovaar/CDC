namespace CDC.Pruebas;

/// <summary>
/// Ejecuta todas las pruebas: reglas y permisos por caso de uso y recorrido de la interfaz.
/// Uso: dotnet run --project pruebas/CDC.Pruebas [carpeta_capturas]
/// Código de salida 0 si todas pasan.
/// </summary>
internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length > 0) PruebasInterfaz.CarpetaCapturas = args[0];
        // Formato regional de Panamá para fechas y números.
        var cultura = new System.Globalization.CultureInfo("es-PA");
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = cultura;
        System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = cultura;
        Thread.CurrentThread.CurrentCulture = cultura;
        Thread.CurrentThread.CurrentUICulture = cultura;
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var ejecutor = new Ejecutor();
        PruebasControladores.Registrar(ejecutor);
        PruebasInterfaz.Registrar(ejecutor);
        PruebasPersistencia.Registrar(ejecutor);
        PruebasCalidad.Registrar(ejecutor);
        PruebasDisenador.Registrar(ejecutor);
        PruebasAcceso.Registrar(ejecutor);

        int codigo = 1;
        using var anfitrion = new Form { ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-4000, 0), Size = new Size(10, 10) };
        anfitrion.Shown += async (_, _) =>
        {
            var (ok, fallos) = await ejecutor.EjecutarAsync();
            Console.WriteLine($"\nResultado: {ok} correctas, {fallos} fallidas.");
            Console.WriteLine($"Capturas: {PruebasInterfaz.CarpetaCapturas}");
            codigo = fallos == 0 ? 0 : 1;
            anfitrion.Close();
        };
        Application.Run(anfitrion);
        return codigo;
    }
}
