using CDC.Controlador;
using CDC.Estilos;
using CDC.Modelo;

namespace CDC.Vista.Modulos;

/// <summary>
/// CU-02 · Consulta de notificaciones. Estudiante: bandeja y lectura (tlpBandeja).
/// Docente: avisos enviados (pnlEnviados); el envío se hace en FrmNuevoAviso,
/// como en el proyecto original (frmNotificaciones y frmCrearNotificacion).
/// </summary>
public partial class ModuloNotificaciones : ModuloBase
{
    private readonly ContenedorAplicacion app;
    private readonly bool esEstudiante;
    private IReadOnlyList<FilaAviso> bandeja = [];

    public ModuloNotificaciones(ContenedorAplicacion app)
    {
        InitializeComponent();
        Diseno.PrepararVista(this);
        this.app = app;
        esEstudiante = app.Sesion.Rol == Rol.Estudiante;
        tlpBandeja.Visible = esEstudiante;
        pnlEnviados.Visible = !esEstudiante;
        if (!esEstudiante)
            Descripcion = "Consulte los avisos que ha enviado, su lectura, y emita avisos nuevos a estudiantes de su ámbito.";
        cmbFiltro.SelectedIndex = 0;
    }

    public override async Task CargarAsync()
    {
        if (esEstudiante)
        {
            bandeja = await app.Notificaciones.ObtenerBandejaAsync();
            Filtrar();
            return;
        }
        var enviados = await app.Notificaciones.ObtenerEnviadasAsync();
        Enlazar(tablaEnviados, enviados, vacioEnviados);
        int total = enviados.Sum(e => e.Destinatarios), leidas = enviados.Sum(e => e.Leidas);
        lblResumenEnviados.Text = enviados.Count == 0 ? "" : $"{enviados.Count} aviso(s) · {leidas} de {total} lecturas";
    }

    private void Filtrar()
    {
        var datos = cmbFiltro.SelectedIndex switch
        {
            1 => bandeja.Where(a => !a.Leida).ToList(),
            2 => bandeja.Where(a => a.Leida).ToList(),
            _ => bandeja.ToList()
        };
        Enlazar(tablaBandeja, datos, vacioBandeja);
        MostrarAviso();
    }

    private void MostrarAviso()
    {
        var a = HaySeleccion(tablaBandeja) ? Seleccionado<FilaAviso>(tablaBandeja) : null;
        lblAvisoTitulo.Text = a?.Titulo ?? "Seleccione un aviso";
        lblAvisoMeta.Text = a is null ? $"{bandeja.Count(x => !x.Leida)} sin leer de {bandeja.Count}" : $"{a.Tipo} · {a.Fecha:dd/MM/yyyy HH:mm} · {a.Estado}";
        txtMensaje.Text = a?.Mensaje ?? "";
        btnLeida.Enabled = a is { Leida: false };
    }

    private async Task MarcarLeidaAsync()
    {
        if (Seleccionado<FilaAviso>(tablaBandeja) is not { } a) throw new ArgumentException("Seleccione un aviso.");
        await app.Notificaciones.MarcarComoLeidaAsync(a.IdAsignacion);
        bandeja = await app.Notificaciones.ObtenerBandejaAsync();
        Filtrar();
        foreach (DataGridViewRow r in tablaBandeja.Rows)
            if (r.DataBoundItem is FilaAviso f && f.IdAsignacion == a.IdAsignacion) { r.Selected = true; tablaBandeja.CurrentCell = r.Cells[0]; }
        MostrarAviso();
    }

    private async Task AbrirNuevoAvisoAsync()
    {
        IReadOnlyList<Estudiante> destinatarios = [];
        if (!await Ejecutar(async () => destinatarios = await app.Notificaciones.ObtenerDestinatariosAsync())) return;
        string ambito = "estudiantes de sus grupos";
        using var formulario = new FrmNuevoAviso(destinatarios, ambito, async (titulo, mensaje, tipo, ids) =>
        {
            int id = await app.Notificaciones.EnviarAsync(titulo, mensaje, tipo, ids);
            await CargarAsync();
            Mensajes.Exito($"Aviso #{id} enviado a {ids.Count} estudiante(s).");
        });
        formulario.ShowDialog(FindForm());
    }

    // ---------------------------------------------------------------- eventos del diseñador
    private async void btnNuevoAviso_Click(object? sender, EventArgs e) => await AbrirNuevoAvisoAsync();

    private async void btnLeida_Click(object? sender, EventArgs e) => await Ejecutar(MarcarLeidaAsync);

    private void cmbFiltro_SelectedIndexChanged(object? sender, EventArgs e) => Filtrar();

    private void tablaBandeja_SelectionChanged(object? sender, EventArgs e) => MostrarAviso();

    private void tablaBandeja_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex >= 0 && tablaBandeja.Rows[e.RowIndex].DataBoundItem is FilaAviso { Leida: false } && e.CellStyle is not null)
            e.CellStyle.Font = Tema.Negrita;
    }

    private void tlpAviso_Resize(object? sender, EventArgs e) =>
        lblAvisoTitulo.MaximumSize = new Size(Math.Max(150, tlpAviso.ClientSize.Width - 8), 0);
}
