using CDC.Estilos;
using CDC.Modelo;

namespace CDC.Vista.Modulos;

/// <summary>Panel académico de inicio con indicadores por rol. Controles en ModuloInicio.Designer.cs.</summary>
public partial class ModuloInicio : ModuloBase
{
    private readonly ContenedorAplicacion app;

    public ModuloInicio(ContenedorAplicacion app)
    {
        InitializeComponent();
        Diseno.PrepararVista(this);
        this.app = app;
        var rol = app.Sesion.Rol;
        Titulo = $"Hola, {app.Sesion.Usuario.Nombre}";
        Descripcion = rol switch
        {
            Rol.Estudiante => "Organice sus actividades, revise sus avisos y registre sus sesiones de estudio.",
            _ => "Gestione las actividades de sus grupos, emita avisos y valide respuestas de evaluaciones."
        };
        if (rol == Rol.Docente)
        {
            Indicador(indicador1, "Actividades vigentes", "");
            Indicador(indicador2, "Respuestas por validar", "");
            Indicador(indicador3, "Avisos enviados", "");
        }
    }

    private static void Indicador(TarjetaIndicador t, string titulo, string icono)
    {
        t.Titulo = titulo;
        t.Icono = icono;
    }

    public override async Task CargarAsync()
    {
        var r = await app.Inicio.ObtenerResumenAsync();
        switch (app.Sesion.Rol)
        {
            case Rol.Estudiante:
                indicador1.Mostrar(r.ActividadesPendientes.ToString(), "sin completar en sus grupos");
                indicador2.Mostrar(r.AvisosSinLeer.ToString(), "en su bandeja académica");
                indicador3.Mostrar($"{r.MinutosSemana / 60} h {r.MinutosSemana % 60} min", "registrados en CU-04");
                break;
            case Rol.Docente:
                indicador1.Mostrar(r.ActividadesPendientes.ToString(), "con entrega pendiente");
                indicador2.Mostrar(r.RespuestasPorValidar.ToString(), "sin calificación manual");
                indicador3.Mostrar(r.AvisosEnviados.ToString(), "a estudiantes de sus grupos");
                break;
            default:
                throw new InvalidOperationException("Rol no soportado en el panel de inicio.");
        }
        Enlazar(tablaProximas, r.Proximas, vacioProximas);
    }
}
