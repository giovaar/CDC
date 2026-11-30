using CDC.Estilos;
using CDC.Modelo;

namespace CDC.Vista.Modulos;

/// <summary>CU-05 · Consultar historial de actividades por período, materia y estado (solo lectura).</summary>
public partial class ModuloHistorial : ModuloBase
{
    private readonly ContenedorAplicacion app;
    private bool cargandoFiltros = true;

    public ModuloHistorial(ContenedorAplicacion app)
    {
        InitializeComponent();
        Diseno.PrepararVista(this);
        this.app = app;
        dtpHasta.Value = app.Hoy;
        dtpDesde.Value = app.Hoy.AddDays(-30);
        cmbEstado.DataSource = new List<KeyValuePair<EstadoSeguimiento?, string>> { new(null, "Todos los registros") }
            .Concat(Enum.GetValues<EstadoSeguimiento>().Select(e => new KeyValuePair<EstadoSeguimiento?, string>(e, "Actividades: " + TextosEnumeraciones.Texto(e))))
            .ToList();
        cmbEstado.DisplayMember = "Value";
        cmbEstado.ValueMember = "Key";
    }

    internal void EstablecerPeriodo(DateTime desde, DateTime hasta)
    {
        dtpDesde.Value = desde;
        dtpHasta.Value = hasta;
    }

    public override async Task CargarAsync()
    {
        if (cmbMateria.DataSource is null)
        {
            cargandoFiltros = true;
            cmbMateria.DataSource = new List<KeyValuePair<int, string>> { new(0, "Todas las materias") }
                .Concat((await app.Historial.ObtenerMateriasAsync()).Select(m => new KeyValuePair<int, string>(m.IdMateria, m.Nombre)))
                .ToList();
            cmbMateria.DisplayMember = "Value";
            cmbMateria.ValueMember = "Key";
        }
        cargandoFiltros = false;
        int? idMateria = cmbMateria.SelectedValue is int id && id > 0 ? id : null;
        var estado = (cmbEstado.SelectedItem as KeyValuePair<EstadoSeguimiento?, string>?)?.Key;
        var registros = await app.Historial.ConsultarAsync(dtpDesde.Value, dtpHasta.Value, idMateria, estado);
        Enlazar(tablaRegistros, registros, vacioRegistros);
        lblResumen.Text = registros.Count == 0 ? "" :
            string.Join(" · ", registros.GroupBy(r => r.Tipo).Select(g => $"{g.Count()} {g.Key.ToLowerInvariant()}"));
    }

    // ---------------------------------------------------------------- eventos del diseñador
    private async void btnConsultar_Click(object? sender, EventArgs e) => await Ejecutar(CargarAsync);

    /// <summary>Accesos rápidos: la etiqueta (Tag) de cada botón indica los días hacia atrás.</summary>
    private async void btnRango_Click(object? sender, EventArgs e)
    {
        if (sender is not Button { Tag: string t } || !int.TryParse(t, out int dias)) return;
        dtpHasta.Value = app.Hoy;
        dtpDesde.Value = app.Hoy.AddDays(-dias);
        await Ejecutar(CargarAsync);
    }

    private async void Filtro_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!cargandoFiltros) await Ejecutar(CargarAsync);
    }
}
