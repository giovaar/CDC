using CDC.Estilos;
using CDC.Modelo;

namespace CDC.Vista.Modulos;

/// <summary>
/// CU-02.1 · Formulario de creación y envío de un aviso (equivale a frmCrearNotificacion del original).
/// Solo captura datos; el controlador valida y guarda mediante la función <c>enviar</c>.
/// </summary>
public partial class FrmNuevoAviso : Form
{
    private readonly Func<string, string, TipoAviso, IReadOnlyCollection<int>, Task> enviar = (_, _, _, _) => Task.CompletedTask;

    /// <summary>Constructor para el Diseñador de Visual Studio.</summary>
    public FrmNuevoAviso()
    {
        InitializeComponent();
    }

    public FrmNuevoAviso(IReadOnlyList<Estudiante> destinatarios, string ambito,
                         Func<string, string, TipoAviso, IReadOnlyCollection<int>, Task> enviar) : this()
    {
        Diseno.PrepararVista(this);
        Diseno.AdaptarFormulario(flpFormulario);
        this.enviar = enviar;
        cmbTipo.DataSource = Enum.GetValues<TipoAviso>();
        lblDestinatarios.Text = $"Destinatarios * ({ambito})";
        lstDestinatarios.DataSource = destinatarios.ToList();
        lblContador.Text = $"0 / {Notificacion.LongitudMaximaMensaje}";
    }

    private void txtMensaje_TextChanged(object? sender, EventArgs e) =>
        lblContador.Text = $"{txtMensaje.TextLength} / {Notificacion.LongitudMaximaMensaje}";

    private void chkTodos_CheckedChanged(object? sender, EventArgs e)
    {
        for (int i = 0; i < lstDestinatarios.Items.Count; i++) lstDestinatarios.SetItemChecked(i, chkTodos.Checked);
    }

    private async void btnEnviar_Click(object? sender, EventArgs e)
    {
        var ids = lstDestinatarios.CheckedItems.Cast<Estudiante>().Select(x => x.IdEstudiante).ToList();
        if (ids.Count > 0 && !Mensajes.Confirmar($"¿Enviar el aviso a {ids.Count} estudiante(s)?")) return;
        btnEnviar.Enabled = false;
        bool ok = await Mensajes.EjecutarAsync(() => enviar(txtTitulo.Text, txtMensaje.Text, (TipoAviso)cmbTipo.SelectedItem!, ids));
        btnEnviar.Enabled = true;
        if (ok) { DialogResult = DialogResult.OK; Close(); }
    }

    private void btnCancelar_Click(object? sender, EventArgs e) => Close();
}
