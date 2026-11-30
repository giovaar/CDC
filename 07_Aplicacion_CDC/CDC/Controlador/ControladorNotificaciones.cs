using CDC.Modelo;
using CDC.Datos.Contratos;

namespace CDC.Controlador;

/// <summary>
/// CU-02 · Gestionar notificaciones académicas. Reutiliza el flujo de CU-02 (bandeja, lectura,
/// creación y distribución) y añade emisor verificado y ámbito de destinatarios.
/// </summary>
public class ControladorNotificaciones
{
    private readonly AmbitoAcademico ambito;
    private readonly IRepositorioNotificaciones repositorio;
    private readonly IRepositorioCatalogo catalogo;
    private readonly TimeProvider reloj;

    public ControladorNotificaciones(AmbitoAcademico ambito, IRepositorioNotificaciones repositorio,
                                     IRepositorioCatalogo catalogo, TimeProvider reloj)
    {
        this.ambito = ambito;
        this.repositorio = repositorio;
        this.catalogo = catalogo;
        this.reloj = reloj;
    }

    private SesionDemostracion Sesion => ambito.Sesion;
    private DateTime Ahora => reloj.GetLocalNow().DateTime;

    public async Task<IReadOnlyList<FilaAviso>> ObtenerBandejaAsync()
    {
        int idEstudiante = Sesion.IdEstudianteActual;
        return (await repositorio.ObtenerBandejaAsync(idEstudiante))
            .Where(a => a.Estado != EstadoAviso.Pendiente)
            .OrderByDescending(a => a.FechaDisponibilidad ?? a.Notificacion.FechaCreacion)
            .Select(a => new FilaAviso(a.IdNotificacionDestinatario, a.Notificacion.Titulo, a.Notificacion.Mensaje,
                                       a.Notificacion.Tipo, a.FechaDisponibilidad ?? a.Notificacion.FechaCreacion,
                                       TextosEnumeraciones.Texto(a.Estado), a.EstaLeida))
            .ToList();
    }

    public async Task MarcarComoLeidaAsync(int idAsignacion)
    {
        int idEstudiante = Sesion.IdEstudianteActual;
        if (idAsignacion <= 0) throw new ArgumentException("Debe seleccionar una notificación válida.");
        var asignacion = await repositorio.ObtenerAsignacionAsync(idAsignacion)
                         ?? throw new ArgumentException("La notificación seleccionada no existe.");
        if (asignacion.IdEstudiante != idEstudiante)
            throw new UnauthorizedAccessException("La notificación no pertenece a su bandeja.");
        asignacion.MarcarComoLeida(Ahora);
        await repositorio.RegistrarLecturaAsync(asignacion);
    }

    /// <summary>Docente: estudiantes de sus grupos asignados.</summary>
    public async Task<IReadOnlyList<Estudiante>> ObtenerDestinatariosAsync()
    {
        Sesion.ExigirRol(Rol.Docente);
        var estudiantes = (await catalogo.ObtenerEstudiantesAsync()).Where(e => e.Activo);
        var permitidos = (await ambito.ObtenerGruposAsync()).SelectMany(g => g.IdsEstudiantes).ToHashSet();
        return estudiantes.Where(e => permitidos.Contains(e.IdEstudiante)).OrderBy(e => e.Nombre).ToList();
    }

    public async Task<int> EnviarAsync(string titulo, string mensaje, TipoAviso tipo, IReadOnlyCollection<int> idsEstudiantes)
    {
        Sesion.ExigirRol(Rol.Docente);
        if (idsEstudiantes is null || idsEstudiantes.Count == 0)
            throw new ArgumentException("Debes seleccionar al menos un estudiante.");
        var destinatarios = idsEstudiantes.Distinct().ToList();
        if (destinatarios.Any(id => id <= 0)) throw new ArgumentException("Uno o más destinatarios son inválidos.");
        var permitidos = (await ObtenerDestinatariosAsync()).Select(e => e.IdEstudiante).ToHashSet();
        if (destinatarios.Any(id => !permitidos.Contains(id)))
            throw new UnauthorizedAccessException("Uno o más destinatarios están fuera de su ámbito.");

        var notificacion = new Notificacion(Sesion.Usuario.IdUsuario, titulo, mensaje, tipo, Ahora);
        return await repositorio.RegistrarEnvioAsync(notificacion, destinatarios, Ahora);
    }

    public async Task<IReadOnlyList<ResumenEnvio>> ObtenerEnviadasAsync()
    {
        Sesion.ExigirRol(Rol.Docente);
        return (await repositorio.ObtenerEnviadasAsync(Sesion.Usuario.IdUsuario))
            .OrderByDescending(r => r.Fecha).ToList();
    }
}
