using CDC.Controlador;
using CDC.Estilos;
using CDC.Modelo;

namespace CDC.Vista.Modulos;

/// <summary>CU-03 · Revisar y validar respuestas de evaluaciones (revisión manual, sin IA).</summary>
public partial class ModuloValidacion : ModuloBase
{
    private readonly ContenedorAplicacion app;
    private bool cargando;

    public ModuloValidacion(ContenedorAplicacion app)
    {
        InitializeComponent();
        Diseno.PrepararVista(this);
        Diseno.AdaptarFormulario(flpFormulario);
        this.app = app;
        numNota.Maximum = 100;
        cmbEstado.DataSource = ControladorEvaluaciones.EstadosFinales
            .Select(e => new KeyValuePair<EstadoRespuesta, string>(e, TextosEnumeraciones.Texto(e))).ToList();
        cmbEstado.DisplayMember = "Value";
        cmbEstado.ValueMember = "Key";
    }

    public override async Task CargarAsync()
    {
        cargando = true;
        cmbEvaluacion.DataSource = (await app.Evaluaciones.ObtenerEvaluacionesAsync()).ToList();
        cargando = false;
        await CargarRespuestasAsync();
    }

    private async Task CargarRespuestasAsync(int? seleccionar)
    {
        if (cmbEvaluacion.SelectedItem is not Evaluacion ev)
        {
            lblPregunta.Text = "No tiene evaluaciones asignadas.";
            lblCriterio.Text = "";
            Enlazar(tablaRespuestas, Array.Empty<FilaRespuesta>(), vacioRespuestas);
            return;
        }
        lblPregunta.Text = "Pregunta: " + ev.Pregunta;
        lblCriterio.Text = "Criterio de referencia: " + ev.CriterioReferencia;
        var filas = (await app.Evaluaciones.ObtenerRespuestasAsync(ev.IdEvaluacion))
            .Select(r => new FilaRespuesta(r, r.NombreEstudiante, TextosEnumeraciones.Texto(r.Estado),
                                           r.Calificacion is null ? "—" : r.Calificacion.Nota.ToString("0.##"), r.FechaEnvio))
            .ToList();
        Enlazar(tablaRespuestas, filas, vacioRespuestas);
        if (seleccionar is int id)
            foreach (DataGridViewRow fila in tablaRespuestas.Rows)
                if (fila.DataBoundItem is FilaRespuesta f && f.Origen.IdRespuesta == id) { fila.Selected = true; tablaRespuestas.CurrentCell = fila.Cells[0]; }
        MostrarRespuesta();
    }

    private Task CargarRespuestasAsync() => CargarRespuestasAsync(null);

    private void MostrarRespuesta()
    {
        var f = HaySeleccion(tablaRespuestas) ? Seleccionado<FilaRespuesta>(tablaRespuestas) : null;
        if (f is null)
        {
            lblEstudiante.Text = "Seleccione una respuesta";
            txtContenido.Text = txtObservacion.Text = "";
            numNota.Value = 0;
            btnConfirmar.Enabled = btnModificar.Enabled = false;
            return;
        }
        var r = f.Origen;
        lblEstudiante.Text = r.NombreEstudiante;
        txtContenido.Text = string.IsNullOrWhiteSpace(r.Contenido) ? "(Respuesta vacía: requiere revisión manual)" : r.Contenido;
        if (r.Estado != EstadoRespuesta.Pendiente) cmbEstado.SelectedValue = r.Estado;
        numNota.Value = r.Calificacion?.Nota ?? 0;
        txtObservacion.Text = r.Calificacion?.Observacion ?? "";
        btnConfirmar.Enabled = !r.EstaCalificada;
        btnModificar.Enabled = r.EstaCalificada;
    }

    private async Task GuardarAsync(bool modificar)
    {
        if (Seleccionado<FilaRespuesta>(tablaRespuestas) is not { } f) throw new ArgumentException("Seleccione una respuesta.");
        await app.Evaluaciones.ValidarAsync(f.Origen.IdRespuesta, (EstadoRespuesta)cmbEstado.SelectedValue!, numNota.Value,
                                            txtObservacion.Text, modificar);
        await CargarRespuestasAsync(f.Origen.IdRespuesta);
        Mensajes.Exito(modificar ? "La validación se modificó correctamente." : "La validación se registró correctamente.");
    }

    // ---------------------------------------------------------------- eventos del diseñador
    private async void cmbEvaluacion_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!cargando) await Ejecutar(CargarRespuestasAsync);
    }

    private void tablaRespuestas_SelectionChanged(object? sender, EventArgs e) => MostrarRespuesta();

    private async void btnConfirmar_Click(object? sender, EventArgs e) => await Ejecutar(() => GuardarAsync(false));

    private async void btnModificar_Click(object? sender, EventArgs e) => await Ejecutar(() => GuardarAsync(true));
}
