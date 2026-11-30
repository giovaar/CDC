using CDC.Estilos;
using CDC.Modelo;
using CDC.Vista.Modulos;

namespace CDC.Vista;

/// <summary>
/// Ventana principal: menú lateral adaptado al rol, encabezado institucional, área de contenido
/// y barra de estado con el tipo de persistencia. La estructura está en FrmPrincipal.Designer.cs;
/// los botones del menú se crean en ejecución porque dependen del rol del usuario.
/// </summary>
public partial class FrmPrincipal : Form
{
    private readonly ContenedorAplicacion? app;
    private readonly List<DefinicionModulo> modulos = [];
    private readonly Dictionary<string, BotonMenu> botones = [];

    /// <summary>Constructor para el Diseñador de Visual Studio.</summary>
    public FrmPrincipal()
    {
        InitializeComponent();
    }

    public FrmPrincipal(ContenedorAplicacion app) : this()
    {
        this.app = app;
        lblEstado.Text = "  " + app.DescripcionPersistencia;
        Rol[] est = [Rol.Estudiante], doc = [Rol.Docente], estDoc = [Rol.Estudiante, Rol.Docente];
        modulos =
        [
            new("inicio", "Inicio", "", estDoc, false, () => new ModuloInicio(app)),
            new("actividades", "Actividades", "", estDoc, false, () => new ModuloActividades(app)),
            new("notificaciones", "Notificaciones", "", estDoc, false, () => new ModuloNotificaciones(app)),
            new("validacion", "Validar respuestas", "", doc, false, () => new ModuloValidacion(app)),
            new("habitos", "Hábitos de estudio", "", est, false, () => new ModuloHabitos(app)),
            new("historial", "Historial", "", est, false, () => new ModuloHistorial(app)),
            new("materias", "Materias", "", estDoc, true, () => new ModuloMaterias(app)),
            new("calendario", "Calendario", "", estDoc, true, () => new ModuloCalendario(app)),
            new("estadisticas", "Estadísticas", "", est, true, () => new ModuloEstadisticas(app)),
        ];
    }

    public ModuloBase? ModuloActual { get; private set; }
    public string? ClaveActual { get; private set; }

    /// <summary>Claves de los módulos visibles para el rol actual.</summary>
    public IReadOnlyList<string> ClavesVisibles =>
        app is null ? [] : modulos.Where(m => app.Sesion.HayUsuario && m.Roles.Contains(app.Sesion.Rol)).Select(m => m.Clave).ToList();

    public async Task AplicarRolAsync()
    {
        if (app is null) return;
        var sesion = app.Sesion;
        flpMenu.SuspendLayout();
        flpMenu.Controls.Clear();
        botones.Clear();
        foreach (var m in modulos.Where(m => m.Roles.Contains(sesion.Rol)))
        {
            var b = new BotonMenu(m.Texto, m.Icono, m.Ampliacion);
            b.Click += async (_, _) => await NavegarAsync(m.Clave);
            botones[m.Clave] = b;
            flpMenu.Controls.Add(b);
        }
        flpMenu.ResumeLayout();

        lblUsuario.Text = sesion.Usuario.Nombre;
        flpInsignias.Controls.Clear();
        flpInsignias.Controls.Add(new Insignia(sesion.Rol.ToString().ToUpperInvariant(), Tema.VerdeSuave, Tema.VerdeOscuro));
        flpInsignias.Controls.Add(new Insignia("DEMOSTRACIÓN · DATOS FICTICIOS", Tema.AdvertenciaSuave, Tema.Advertencia));
        await NavegarAsync("inicio");
    }

    public async Task NavegarAsync(string clave)
    {
        if (app is null) return;
        var definicion = modulos.FirstOrDefault(m => m.Clave == clave);
        if (definicion is null || !definicion.Roles.Contains(app.Sesion.Rol))
        {
            Mensajes.Advertencia("El módulo solicitado no está disponible para su rol.");
            return;
        }
        foreach (var (k, b) in botones) b.Activo = k == clave;

        var nuevo = definicion.Crear();
        nuevo.Dock = DockStyle.Fill;
        pnlContenido.SuspendLayout();
        var anterior = ModuloActual;
        pnlContenido.Controls.Add(nuevo);
        if (anterior is not null) { pnlContenido.Controls.Remove(anterior); anterior.Dispose(); }
        pnlContenido.ResumeLayout();
        ModuloActual = nuevo;
        ClaveActual = clave;
        await Mensajes.EjecutarAsync(nuevo.CargarAsync);
    }

    internal bool VolverAlAcceso { get; private set; }

    // ---------------------------------------------------------------- eventos del diseñador
    private async void FrmPrincipal_Shown(object? sender, EventArgs e) => await AplicarRolAsync();

    private async void btnCambiarUsuario_Click(object? sender, EventArgs e)
    {
        if (app is null) return;
        await app.ControladorSesion.CerrarAsync();
        VolverAlAcceso = true;
        Close();
    }

    private void encabezado_Resize(object? sender, EventArgs e) =>
        flpUsuario.Location = new Point(encabezado.Width - flpUsuario.Width - 28, 10);
}
