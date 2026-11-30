using CDC;
using CDC.Estilos;
using CDC.Vista;
using CDC.Vista.Modulos;

namespace CDC.Pruebas;

/// <summary>
/// Pruebas de la interfaz real: abre FrmPrincipal para cada rol, navega por todos sus módulos,
/// verifica que no aparezcan errores y guarda una captura de cada pantalla.
/// </summary>
internal static class PruebasInterfaz
{
    public static string CarpetaCapturas { get; set; } = Path.Combine(Path.GetTempPath(), "CDC_capturas");

    public static void Registrar(Ejecutor e)
    {
        var esperados = new Dictionary<int, string[]>
        {
            [1] = ["inicio", "actividades", "notificaciones", "habitos", "historial", "materias", "calendario", "estadisticas"],
            [10] = ["inicio", "actividades", "notificaciones", "validacion", "materias", "calendario"],
        };
        foreach (var (idUsuario, claves) in esperados)
            e.Agregar("Interfaz y navegación", $"Usuario {idUsuario}: menú por rol y {claves.Length} módulos sin errores", async () =>
            {
                var (app, frm, mensajes) = await AbrirAsync(idUsuario);
                try
                {
                    Afirmar.Verdadero(frm.ClavesVisibles.SequenceEqual(claves),
                        $"Menú esperado [{string.Join(", ", claves)}], obtenido [{string.Join(", ", frm.ClavesVisibles)}]");
                    foreach (string clave in claves)
                    {
                        await frm.NavegarAsync(clave);
                        await Esperar();
                        Afirmar.Igual(clave, frm.ClaveActual, "Módulo activo");
                        Afirmar.Verdadero(frm.ModuloActual is not null && frm.ModuloActual.Parent is not null, $"{clave} visible");
                        PruebasDisenador.ExigirContenido(frm.ModuloActual!, clave);
                        SeleccionarPrimeraFila(frm.ModuloActual!);
                        await Esperar();
                        Capturar(frm, $"{app.Sesion.Rol}_{clave}");
                        // Tamaño mínimo de ventana: sin barras horizontales en los contenedores.
                        frm.Size = frm.MinimumSize;
                        await Esperar();
                        SinDesbordeHorizontal(frm.ModuloActual!, clave);
                        frm.ClientSize = new Size(1360, 820);
                        await Esperar();
                    }
                    var errores = mensajes.Where(m => m.Tipo == "error").ToList();
                    Afirmar.Verdadero(errores.Count == 0, "Errores mostrados: " + string.Join(" | ", errores.Select(m => m.Texto)));
                }
                finally { frm.Close(); frm.Dispose(); }
            });

        e.Agregar("Interfaz y navegación", "Módulo no autorizado no se abre (estudiante → Validación)", async () =>
        {
            var (_, frm, mensajes) = await AbrirAsync(1);
            try
            {
                Afirmar.Verdadero(!frm.ClavesVisibles.Contains("validacion"), "Validación oculta para el estudiante");
                await frm.NavegarAsync("validacion");
                Afirmar.Igual("inicio", frm.ClaveActual, "Sigue en Inicio");
                Afirmar.Verdadero(mensajes.Any(m => m.Tipo == "advertencia"), "Se informó la restricción");
            }
            finally { frm.Close(); frm.Dispose(); }
        });

        e.Agregar("Interfaz y navegación", "Hábitos: la duración se recalcula en pantalla", async () =>
        {
            var (_, frm, _) = await AbrirAsync(1);
            try
            {
                await frm.NavegarAsync("habitos");
                var modulo = (ModuloHabitos)frm.ModuloActual!;
                modulo.EstablecerHorario(new(18, 0, 0), new(19, 30, 0));
                Afirmar.Verdadero(modulo.TextoDuracion.Contains("(90 min)"), "Texto: " + modulo.TextoDuracion);
                modulo.EstablecerHorario(new(20, 0, 0), new(19, 0, 0));
                Afirmar.Verdadero(modulo.TextoDuracion.StartsWith("Horario no válido"), "Texto: " + modulo.TextoDuracion);
            }
            finally { frm.Close(); frm.Dispose(); }
        });

        e.Agregar("Interfaz y navegación", "Historial: período inválido se informa como advertencia", async () =>
        {
            var (app, frm, mensajes) = await AbrirAsync(1);
            try
            {
                await frm.NavegarAsync("historial");
                var modulo = (ModuloHistorial)frm.ModuloActual!;
                modulo.EstablecerPeriodo(app.Hoy, app.Hoy.AddDays(-5));
                mensajes.Clear();
                bool ok = await Mensajes.EjecutarAsync(modulo.CargarAsync);
                Afirmar.Verdadero(!ok, "La consulta debía rechazarse");
                Afirmar.Verdadero(mensajes.Any(m => m.Tipo == "advertencia" && m.Texto.Contains("fecha inicial")), "Advertencia mostrada");
            }
            finally { frm.Close(); frm.Dispose(); }
        });

        e.Agregar("Interfaz y navegación", "Diálogos: selección de usuario, nueva actividad y nuevo aviso", async () =>
        {
            Mensajes.Interceptor = (_, _) => { };
            var app = new ContenedorAplicacion(new RelojFijo(PruebasControladores.Hoy));
            await MostrarYCapturar(new FrmSeleccionUsuario(app.ControladorSesion, app.DescripcionPersistencia), "Dialogo_SeleccionUsuario");
            await app.ControladorSesion.SeleccionarAsync(10);
            var grupos = await app.Actividades.ObtenerGruposAsync();
            await MostrarYCapturar(new FrmActividad(grupos, null, app.Hoy, _ => Task.CompletedTask), "Dialogo_NuevaActividad");
            var destinatarios = await app.Notificaciones.ObtenerDestinatariosAsync();
            await MostrarYCapturar(new FrmNuevoAviso(destinatarios, "estudiantes de sus grupos", (_, _, _, _) => Task.CompletedTask), "Dialogo_NuevoAviso");
        });

        e.Agregar("Interfaz y navegación", "Error inesperado se muestra sin detalles técnicos", async () =>
        {
            var mensajes = new List<(string Tipo, string Texto)>();
            Mensajes.Interceptor = (t, m) => mensajes.Add((t, m));
            bool ok = await Mensajes.EjecutarAsync(() => throw new NullReferenceException("detalle interno"));
            Afirmar.Verdadero(!ok, "Debía fallar");
            Afirmar.Verdadero(mensajes.Single().Tipo == "error" && !mensajes.Single().Texto.Contains("detalle interno"), "Mensaje genérico");
        });
    }

    private static async Task<(ContenedorAplicacion, FrmPrincipal, List<(string Tipo, string Texto)>)> AbrirAsync(int idUsuario)
    {
        var mensajes = new List<(string Tipo, string Texto)>();
        Mensajes.Interceptor = (t, m) => mensajes.Add((t, m));
        var app = new ContenedorAplicacion(new RelojFijo(PruebasControladores.Hoy));
        await app.ControladorSesion.SeleccionarAsync(idUsuario);
        var frm = new FrmPrincipal(app) { WindowState = FormWindowState.Normal, StartPosition = FormStartPosition.Manual, Location = new Point(-4000, 0), ShowInTaskbar = false };
        frm.Show();
        for (int i = 0; i < 100 && frm.ClaveActual is null; i++) await Esperar();
        Afirmar.Igual("inicio", frm.ClaveActual, "Pantalla inicial");
        return (app, frm, mensajes);
    }

    private static async Task Esperar()
    {
        await Task.Delay(30);
        Application.DoEvents();
    }

    private static void SeleccionarPrimeraFila(Control raiz)
    {
        var tabla = Todos(raiz).OfType<DataGridView>().FirstOrDefault(t => t.Visible && t.Rows.Count > 0);
        if (tabla is null) return;
        tabla.CurrentCell = tabla.Rows[0].Cells[0];
        tabla.Rows[0].Selected = true;
    }

    private static IEnumerable<Control> Todos(Control raiz) =>
        raiz.Controls.Cast<Control>().SelectMany(c => new[] { c }.Concat(Todos(c)));

    private static void SinDesbordeHorizontal(Control raiz, string modulo)
    {
        foreach (var c in Todos(raiz).OfType<ScrollableControl>().Where(c => c.Visible && c.AutoScroll))
            Afirmar.Verdadero(!c.HorizontalScroll.Visible, $"{modulo}: barra horizontal en {c.GetType().Name} (ancho {c.ClientSize.Width}) al tamaño mínimo; " +
                string.Join(", ", c.Controls.Cast<Control>().Where(h => h.Right > c.ClientSize.Width).Select(h => $"{h.GetType().Name} «{h.Text}» {h.Width}px")));
    }

    private static async Task MostrarYCapturar(Form dialogo, string nombre)
    {
        dialogo.StartPosition = FormStartPosition.Manual;
        dialogo.Location = new Point(-4000, 0);
        dialogo.ShowInTaskbar = false;
        dialogo.Show();
        for (int i = 0; i < 5; i++) await Esperar();
        Capturar(dialogo, nombre);
        dialogo.Close();
        dialogo.Dispose();
    }

    private static void Capturar(Form frm, string nombre)
    {
        Directory.CreateDirectory(CarpetaCapturas);
        using var bmp = new Bitmap(frm.Width, frm.Height);
        frm.DrawToBitmap(bmp, new Rectangle(Point.Empty, frm.Size));
        bmp.Save(Path.Combine(CarpetaCapturas, nombre + ".png"), System.Drawing.Imaging.ImageFormat.Png);
    }
}
