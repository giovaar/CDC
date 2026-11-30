using CDC.Estilos;

namespace CDC.Vista.Modulos;

/// <summary>CU-08 · Consultar estadísticas de estudio (ampliación propuesta, D-21), calculadas desde CU-04.</summary>
public partial class ModuloEstadisticas : ModuloBase
{
    private readonly ContenedorAplicacion app;

    public ModuloEstadisticas(ContenedorAplicacion app)
    {
        InitializeComponent();
        Diseno.PrepararVista(this);
        this.app = app;
        dtpHasta.Value = app.Hoy;
        dtpDesde.Value = app.Hoy.AddDays(-30);
    }

    public override async Task CargarAsync()
    {
        var r = await app.Estadisticas.ObtenerResumenAsync(dtpDesde.Value, dtpHasta.Value);
        indSesiones.Mostrar(r.Sesiones.ToString(), "en el período");
        indTiempo.Mostrar($"{r.MinutosTotales / 60} h {r.MinutosTotales % 60} m", $"{r.MinutosTotales} minutos");
        indPromedio.Mostrar($"{r.PromedioMinutos:0.#} min", "duración media");
        indMateria.Mostrar(r.PorMateria.Count == 0 ? "—" : $"{r.PorMateria[0].Minutos} min", r.MateriaPrincipal);
        grafico.Datos = r.PorMateria;
    }

    private async void btnActualizar_Click(object? sender, EventArgs e) => await Ejecutar(CargarAsync);
}
