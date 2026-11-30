using CDC.Controlador;
using CDC.Estilos;
using CDC.Modelo;

namespace CDC.Vista.Modulos;

/// <summary>CU-04 · Registrar hábitos de estudio con cálculo de duración en tiempo real.</summary>
public partial class ModuloHabitos : ModuloBase
{
    private const string SinActividad = "(Sin actividad específica)";
    private readonly ContenedorAplicacion app;

    public ModuloHabitos(ContenedorAplicacion app)
    {
        InitializeComponent();
        Diseno.PrepararVista(this);
        Diseno.AdaptarFormulario(flpFormulario);
        this.app = app;
        dtpFecha.MaxDate = app.Hoy.AddDays(1).AddTicks(-1);
        dtpFecha.Value = app.Hoy;
        dtpInicio.Value = app.Hoy.AddHours(18);
        dtpFin.Value = app.Hoy.AddHours(19).AddMinutes(30);
        cmbModalidad.DataSource = app.Habitos.Modalidades.ToList();
        ActualizarDuracion();
    }

    public override async Task CargarAsync()
    {
        cmbMateria.DataSource = (await app.Habitos.ObtenerMateriasAsync()).ToList();
        await CargarActividadesAsync();
        await CargarHistorialAsync();
    }

    private async Task CargarActividadesAsync()
    {
        var opciones = new List<object> { SinActividad };
        if (cmbMateria.SelectedItem is Materia m) opciones.AddRange(await app.Habitos.ObtenerActividadesAsync(m.IdMateria));
        cmbActividad.DataSource = opciones;
    }

    private async Task CargarHistorialAsync()
    {
        var filas = await app.Habitos.ObtenerHistorialAsync();
        Enlazar(tablaSesiones, filas, vacioSesiones);
        int total = filas.Sum(f => f.Minutos);
        lblTotal.Text = $"{filas.Count} sesiones · {total / 60} h {total % 60} min";
    }

    /// <summary>Texto de duración mostrado bajo el horario (expuesto para pruebas).</summary>
    public string TextoDuracion => lblDuracion.Text;

    private void ActualizarDuracion()
    {
        int minutos = ControladorHabitos.CalcularDuracion(dtpInicio.Value.TimeOfDay, dtpFin.Value.TimeOfDay);
        lblDuracion.ForeColor = minutos > 0 ? Tema.VerdePrincipal : Tema.Error;
        lblDuracion.Text = minutos > 0
            ? $"Duración calculada: {minutos / 60} h {minutos % 60} min ({minutos} min)"
            : "Horario no válido: la hora final debe ser posterior a la inicial.";
        btnRegistrar.Enabled = minutos > 0;
    }

    private async Task RegistrarAsync()
    {
        int idMateria = (cmbMateria.SelectedItem as Materia)?.IdMateria ?? 0;
        int? idActividad = (cmbActividad.SelectedItem as ActividadEstudio)?.IdActividad;
        int id = await app.Habitos.RegistrarAsync(idMateria, idActividad, dtpFecha.Value.Date, dtpInicio.Value.TimeOfDay,
                                                  dtpFin.Value.TimeOfDay, txtTema.Text, cmbModalidad.SelectedItem as string ?? "");
        await CargarHistorialAsync();
        Mensajes.Exito($"Sesión #{id} registrada: {lblDuracion.Text.Replace("Duración calculada: ", "")}.");
        txtTema.Clear();
    }

    // Acceso de las pruebas de interfaz a los controles de captura.
    internal void EstablecerHorario(TimeSpan inicio, TimeSpan fin)
    {
        dtpInicio.Value = app.Hoy.Add(inicio);
        dtpFin.Value = app.Hoy.Add(fin);
    }

    // ---------------------------------------------------------------- eventos del diseñador
    private async void cmbMateria_SelectedIndexChanged(object? sender, EventArgs e) => await Ejecutar(CargarActividadesAsync);

    private void Horario_ValueChanged(object? sender, EventArgs e) => ActualizarDuracion();

    private async void btnRegistrar_Click(object? sender, EventArgs e) => await Ejecutar(RegistrarAsync);

    private void btnLimpiar_Click(object? sender, EventArgs e)
    {
        txtTema.Clear();
        dtpFecha.Value = app.Hoy;
        if (cmbActividad.Items.Count > 0) cmbActividad.SelectedIndex = 0;
    }
}
