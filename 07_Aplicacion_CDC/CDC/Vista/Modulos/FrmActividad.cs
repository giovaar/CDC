using CDC.Controlador;
using CDC.Estilos;
using CDC.Modelo;

namespace CDC.Vista.Modulos;

/// <summary>
/// CU-01.1 · Formulario de publicación o actualización de una actividad. Solo captura datos;
/// la validación y el guardado los realiza el controlador mediante la función <c>guardar</c>.
/// </summary>
public partial class FrmActividad : Form
{
    private readonly Func<DatosActividad, Task> guardar = _ => Task.CompletedTask;

    /// <summary>Constructor para el Diseñador de Visual Studio.</summary>
    public FrmActividad()
    {
        InitializeComponent();
    }

    public FrmActividad(IReadOnlyList<Grupo> grupos, FilaActividad? existente, DateTime hoy, Func<DatosActividad, Task> guardar) : this()
    {
        Diseno.PrepararVista(this);
        Diseno.AdaptarFormulario(flpFormulario);
        this.guardar = guardar;
        cmbGrupo.DataSource = grupos.ToList();
        cmbTipo.DataSource = Enum.GetValues<TipoActividad>();
        dtpEntrega.Value = hoy.AddDays(7).AddHours(23).AddMinutes(59);
        if (existente is null) return;

        Text = "Editar actividad académica";
        btnGuardar.Text = "Guardar cambios";
        cmbGrupo.SelectedItem = grupos.FirstOrDefault(g => g.IdGrupo == existente.IdGrupo);
        cmbGrupo.Enabled = false;
        txtTitulo.Text = existente.Titulo;
        cmbTipo.SelectedItem = existente.Tipo;
        dtpEntrega.Value = existente.FechaEntrega;
        txtDescripcion.Text = existente.Descripcion;
    }

    private async void btnGuardar_Click(object? sender, EventArgs e)
    {
        btnGuardar.Enabled = false;
        bool ok = await Mensajes.EjecutarAsync(() => guardar(new DatosActividad(
            (cmbGrupo.SelectedItem as Grupo)?.IdGrupo ?? 0, txtTitulo.Text, txtDescripcion.Text,
            (TipoActividad)cmbTipo.SelectedItem!, dtpEntrega.Value)));
        btnGuardar.Enabled = true;
        if (ok) { DialogResult = DialogResult.OK; Close(); }
    }

    private void btnCancelar_Click(object? sender, EventArgs e) => Close();
}
