using CDC.Controlador;
using CDC.Estilos;
using CDC.Modelo;

namespace CDC.Vista;

/// <summary>
/// Selección de usuario ficticio para la DEMOSTRACIÓN. No es un inicio de sesión ni un control
/// de seguridad: no solicita credenciales y solo define el rol con que se muestra la interfaz.
/// </summary>
public partial class FrmSeleccionUsuario : Form
{
    private readonly ControladorSesion? controlador;

    /// <summary>Constructor para el Diseñador de Visual Studio.</summary>
    public FrmSeleccionUsuario()
    {
        InitializeComponent();
    }

    public FrmSeleccionUsuario(ControladorSesion controlador, string persistencia = "") : this()
    {
        Diseno.PrepararVista(this);
        this.controlador = controlador;
        lblPersistencia.Text = persistencia;
        lblPersistencia.Visible = persistencia.Length > 0;
    }

    private async Task EntrarAsync()
    {
        if (controlador is null || lstUsuarios.SelectedItem is not Usuario u) return;
        if (await Mensajes.EjecutarAsync(() => controlador.SeleccionarAsync(u.IdUsuario)))
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    // ---------------------------------------------------------------- eventos del diseñador
    private async void FrmSeleccionUsuario_Load(object? sender, EventArgs e)
    {
        if (controlador is null) return;
        await Mensajes.EjecutarAsync(async () =>
        {
            lstUsuarios.DataSource = (await controlador.ObtenerUsuariosDemoAsync()).ToList();
            if (lstUsuarios.Items.Count > 0) lstUsuarios.SelectedIndex = 0;
        });
    }

    private async void btnEntrar_Click(object? sender, EventArgs e) => await EntrarAsync();

    private async void lstUsuarios_DoubleClick(object? sender, EventArgs e) => await EntrarAsync();

    private void lstUsuarios_SelectedIndexChanged(object? sender, EventArgs e) => btnEntrar.Enabled = lstUsuarios.SelectedItem is Usuario;

    private void btnSalir_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void lstUsuarios_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || lstUsuarios.Items[e.Index] is not Usuario u) return;
        bool sel = (e.State & DrawItemState.Selected) != 0;
        var g = e.Graphics;
        using (var fondo = new SolidBrush(sel ? Tema.VerdeSuave : Tema.PanelBlanco)) g.FillRectangle(fondo, e.Bounds);
        if (sel) using (var barra = new SolidBrush(Tema.VerdePrincipal)) g.FillRectangle(barra, e.Bounds.X, e.Bounds.Y, 4, e.Bounds.Height);
        TextRenderer.DrawText(g, u.Nombre, Tema.Negrita, new Point(e.Bounds.X + 16, e.Bounds.Y + 7), Tema.TextoPrincipal);
        TextRenderer.DrawText(g, u.Correo, Tema.Pequena, new Point(e.Bounds.X + 16, e.Bounds.Y + 28), Tema.TextoSecundario);
        string rol = u.Rol.ToString().ToUpperInvariant();
        var tam = TextRenderer.MeasureText(rol, Tema.Pequena);
        var r = new Rectangle(e.Bounds.Right - tam.Width - 28, e.Bounds.Y + 14, tam.Width + 16, 24);
        using (var b = new SolidBrush(u.Rol switch
               {
                   Rol.Estudiante => Tema.VerdeSuave,
                   Rol.Docente => ColorTranslator.FromHtml("#DCEBFA"),
                   _ => Tema.AdvertenciaSuave
               }))
            g.FillRectangle(b, r);
        TextRenderer.DrawText(g, rol, Tema.Pequena, r, Tema.VerdeOscuro,
                              TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        using var linea = new Pen(Tema.Borde);
        g.DrawLine(linea, e.Bounds.X, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
    }
}
