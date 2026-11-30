using CDC.Modelo;
using CDC.Datos.Contratos;

namespace CDC.Controlador;

/// <summary>
/// CU-01 · Gestionar actividades académicas (implementación nueva a partir de CU-01.1 y CU-01.2).
/// El docente publica y actualiza actividades propias en sus grupos; el estudiante consulta las de
/// sus grupos y lleva su seguimiento individual.
/// </summary>
public class ControladorActividades
{
    private readonly AmbitoAcademico ambito;
    private readonly IRepositorioActividades repositorio;
    private readonly IRepositorioCatalogo catalogo;
    private readonly TimeProvider reloj;

    public ControladorActividades(AmbitoAcademico ambito, IRepositorioActividades repositorio,
                                  IRepositorioCatalogo catalogo, TimeProvider reloj)
    {
        this.ambito = ambito;
        this.repositorio = repositorio;
        this.catalogo = catalogo;
        this.reloj = reloj;
    }

    private SesionDemostracion Sesion => ambito.Sesion;
    private DateTime Ahora => reloj.GetLocalNow().DateTime;

    public async Task<IReadOnlyList<Grupo>> ObtenerGruposAsync()
    {
        Sesion.ExigirRol(Rol.Estudiante, Rol.Docente);
        return await ambito.ObtenerGruposAsync();
    }

    public async Task<IReadOnlyList<FilaActividad>> ObtenerActividadesAsync(int? idGrupo = null)
    {
        var grupos = await ObtenerGruposAsync();
        if (idGrupo is int id)
        {
            grupos = grupos.Where(g => g.IdGrupo == id).ToList();
            if (grupos.Count == 0) throw new UnauthorizedAccessException("El grupo seleccionado está fuera de su ámbito.");
        }

        var porGrupo = grupos.ToDictionary(g => g.IdGrupo);
        var actividades = await repositorio.ObtenerPorGruposAsync(porGrupo.Keys.ToList());
        bool esEstudiante = Sesion.Rol == Rol.Estudiante;
        var propios = esEstudiante
            ? (await repositorio.ObtenerSeguimientosEstudianteAsync(Sesion.IdEstudianteActual)).ToDictionary(s => s.IdActividad)
            : new Dictionary<int, SeguimientoActividad>();

        var filas = new List<FilaActividad>();
        foreach (var a in actividades.OrderBy(a => a.FechaEntrega))
        {
            string estado;
            if (esEstudiante)
                estado = TextosEnumeraciones.Texto(propios.TryGetValue(a.IdActividad, out var s) ? s.Estado : EstadoSeguimiento.Pendiente);
            else
            {
                var seguimientos = await repositorio.ObtenerSeguimientosAsync(a.IdActividad);
                estado = $"{seguimientos.Count(x => x.Estado == EstadoSeguimiento.Completada)}/{seguimientos.Count} completadas";
            }
            var g = porGrupo[a.IdGrupo];
            filas.Add(new FilaActividad(a.IdActividad, a.IdGrupo, g.Materia.Nombre, g.Codigo, a.Titulo, a.Descripcion,
                                        a.Tipo, a.FechaEntrega, estado, a.EstaVencida(Ahora),
                                        a.PerteneceA(Sesion.Usuario.IdUsuario)));
        }
        return filas;
    }

    public async Task<int> PublicarAsync(int idGrupo, string titulo, string descripcion, TipoActividad tipo,
                                         DateTime fechaEntrega)
    {
        Sesion.ExigirRol(Rol.Docente);
        var grupo = await ambito.ExigirGrupoAsync(idGrupo);
        var actividad = new ActividadAcademica(grupo.IdGrupo, Sesion.Usuario.IdUsuario, titulo, descripcion,
                                               tipo, fechaEntrega, Ahora);
        return await repositorio.RegistrarAsync(actividad, grupo.IdsEstudiantes.ToList());
    }

    public async Task ActualizarAsync(int idActividad, string titulo, string descripcion, TipoActividad tipo,
                                      DateTime fechaEntrega)
    {
        Sesion.ExigirRol(Rol.Docente);
        var actividad = await ExigirActividadPropiaAsync(idActividad);
        actividad.Actualizar(titulo, descripcion, tipo, fechaEntrega, Ahora);
        await repositorio.ActualizarAsync(actividad);
    }

    /// <summary>Seguimiento individual de los estudiantes del grupo (vista del docente).</summary>
    public async Task<IReadOnlyList<FilaSeguimiento>> ObtenerSeguimientoAsync(int idActividad)
    {
        Sesion.ExigirRol(Rol.Docente);
        await ExigirActividadPropiaAsync(idActividad);
        var estudiantes = (await catalogo.ObtenerEstudiantesAsync()).ToDictionary(e => e.IdEstudiante);
        return (await repositorio.ObtenerSeguimientosAsync(idActividad))
            .Select(s => estudiantes.TryGetValue(s.IdEstudiante, out var e)
                ? new FilaSeguimiento(e.Nombre, e.CodigoEstudiante, TextosEnumeraciones.Texto(s.Estado), s.FechaActualizacion)
                : new FilaSeguimiento($"Estudiante {s.IdEstudiante}", "", TextosEnumeraciones.Texto(s.Estado), s.FechaActualizacion))
            .OrderBy(f => f.Estudiante)
            .ToList();
    }

    /// <summary>El estudiante actualiza su propio avance en una actividad.</summary>
    public async Task CambiarMiEstadoAsync(int idActividad, EstadoSeguimiento nuevoEstado)
    {
        int idEstudiante = Sesion.IdEstudianteActual;
        var actividad = await repositorio.ObtenerAsync(idActividad)
                        ?? throw new ArgumentException("La actividad seleccionada no existe.");
        await ambito.ExigirGrupoAsync(actividad.IdGrupo);
        var seguimiento = (await repositorio.ObtenerSeguimientosEstudianteAsync(idEstudiante))
                          .FirstOrDefault(s => s.IdActividad == idActividad)
                          ?? throw new InvalidOperationException("No existe un seguimiento para esta actividad.");
        seguimiento.CambiarEstado(nuevoEstado, Ahora);
        await repositorio.ActualizarSeguimientoAsync(seguimiento);
    }

    private async Task<ActividadAcademica> ExigirActividadPropiaAsync(int idActividad)
    {
        var actividad = await repositorio.ObtenerAsync(idActividad)
                        ?? throw new ArgumentException("La actividad seleccionada no existe.");
        if (!actividad.PerteneceA(Sesion.Usuario.IdUsuario))
            throw new UnauthorizedAccessException("Solo puede modificar actividades propias.");
        await ambito.ExigirGrupoAsync(actividad.IdGrupo);
        return actividad;
    }
}
