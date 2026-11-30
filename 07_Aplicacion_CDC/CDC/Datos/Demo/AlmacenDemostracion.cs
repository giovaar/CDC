using CDC.Modelo;

namespace CDC.Datos.Demo;

/// <summary>
/// Almacén en memoria con datos FICTICIOS para la demostración. Se reinicia en cada ejecución.
/// No se conecta a ninguna base de datos.
/// </summary>
public class AlmacenDemostracion
{
    private int siguienteId = 1000;

    internal object Bloqueo { get; } = new();
    internal List<Usuario> Usuarios { get; } = [];
    internal List<Estudiante> Estudiantes { get; } = [];
    internal List<Materia> Materias { get; } = [];
    internal List<Grupo> Grupos { get; } = [];
    internal List<ActividadEstudio> ActividadesEstudio { get; } = [];
    internal List<ActividadAcademica> Actividades { get; } = [];
    internal List<SeguimientoActividad> Seguimientos { get; } = [];
    internal List<Notificacion> Notificaciones { get; } = [];
    internal List<NotificacionDestinatario> Asignaciones { get; } = [];
    internal List<Evaluacion> Evaluaciones { get; } = [];
    internal List<Respuesta> Respuestas { get; } = [];
    internal List<HabitoEstudio> Habitos { get; } = [];

    internal int NuevoId() => Interlocked.Increment(ref siguienteId);

    /// <summary>Crea un almacén con el conjunto de datos de demostración relativo a <paramref name="hoy"/>.</summary>
    public static AlmacenDemostracion CrearConDatos(DateTime hoy)
        => CrearConDatos(hoy, definitiva: false);

    internal static AlmacenDemostracion CrearConDatos(DateTime hoy, bool definitiva)
    {
        var almacen = new AlmacenDemostracion();
        DatosDemostracion.Cargar(almacen, hoy.Date, definitiva);
        return almacen;
    }
}
