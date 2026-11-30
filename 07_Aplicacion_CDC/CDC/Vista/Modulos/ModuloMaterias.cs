using CDC.Estilos;

namespace CDC.Vista.Modulos;

/// <summary>CU-06 · Consultar materias académicas (ampliación propuesta, D-21).</summary>
public partial class ModuloMaterias : ModuloBase
{
    private readonly ContenedorAplicacion app;

    public ModuloMaterias(ContenedorAplicacion app)
    {
        InitializeComponent();
        Diseno.PrepararVista(this);
        this.app = app;
    }

    public override async Task CargarAsync() =>
        Enlazar(tablaMaterias, await app.Materias.ObtenerMateriasAsync(), vacioMaterias);
}
