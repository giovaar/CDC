using CDC.Controlador;
using CDC.Estilos;

namespace CDC.Vista.Modulos;

/// <summary>CU-07 · Consultar calendario académico (ampliación propuesta, D-21). Fechas tomadas de CU-01.</summary>
public partial class ModuloCalendario : ModuloBase
{
    private readonly ContenedorAplicacion app;
    private IReadOnlyList<EventoCalendario> eventos = [];
    private DateTime mesCargado;

    public ModuloCalendario(ContenedorAplicacion app)
    {
        InitializeComponent();
        Diseno.PrepararVista(this);
        this.app = app;
        calendario.TodayDate = app.Hoy;
        calendario.SetDate(app.Hoy);
    }

    public override Task CargarAsync() => CargarMesAsync(new DateTime(app.Hoy.Year, app.Hoy.Month, 1));

    private async Task CargarMesAsync(DateTime mes)
    {
        eventos = await app.Calendario.ObtenerEventosAsync(mes.Year, mes.Month);
        mesCargado = mes;
        calendario.BoldedDates = eventos.Select(e => e.Fecha.Date).Distinct().ToArray();
        MostrarDia(null);
    }

    private void MostrarDia(DateTime? dia)
    {
        var lista = dia is null ? eventos : eventos.Where(e => e.Fecha.Date == dia.Value.Date).ToList();
        Enlazar(tablaEntregas, lista, vacioEntregas);
        lblMes.Text = dia is null ? $"{mesCargado:MMMM yyyy} · {eventos.Count} entrega(s)" : $"{dia:dddd dd 'de' MMMM} · {lista.Count} entrega(s)";
    }

    // ---------------------------------------------------------------- eventos del diseñador
    private async void calendario_DateChanged(object? sender, DateRangeEventArgs e)
    {
        if (app is null) return;   // eventos durante la construcción
        var mes = new DateTime(e.Start.Year, e.Start.Month, 1);
        if (mes != mesCargado) await Ejecutar(() => CargarMesAsync(mes));
        else MostrarDia(e.Start);
    }

    private void btnVerMes_Click(object? sender, EventArgs e) => MostrarDia(null);
}
