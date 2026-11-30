using CDC.Modelo;
using CDC.Datos.Contratos;

namespace CDC.Controlador;

/// <summary>
/// CU-05 · Consultar historial de actividades (implementación nueva a partir de CU-05.1).
/// Reúne, para el estudiante actual y un período, sus actividades académicas, sesiones de estudio
/// y evaluaciones calificadas. Solo lectura.
/// </summary>
public class ControladorHistorial
{
    public const int DiasMaximosPeriodo = 366;

    private readonly AmbitoAcademico ambito;
    private readonly IRepositorioActividades actividades;
    private readonly IRepositorioHabitos habitos;
    private readonly IRepositorioEvaluaciones evaluaciones;
    private readonly IRepositorioCatalogo catalogo;

    public ControladorHistorial(AmbitoAcademico ambito, IRepositorioActividades actividades, IRepositorioHabitos habitos,
                                IRepositorioEvaluaciones evaluaciones, IRepositorioCatalogo catalogo)
    {
        this.ambito = ambito;
        this.actividades = actividades;
        this.habitos = habitos;
        this.evaluaciones = evaluaciones;
        this.catalogo = catalogo;
    }

    private SesionDemostracion Sesion => ambito.Sesion;

    public static void ValidarPeriodo(DateTime desde, DateTime hasta)
    {
        if (desde.Date > hasta.Date) throw new ArgumentException("La fecha inicial no puede ser posterior a la final.");
        if ((hasta.Date - desde.Date).TotalDays > DiasMaximosPeriodo)
            throw new ArgumentException("El período de consulta no puede superar un año.");
    }

    /// <summary>Materias de los grupos del estudiante, para el filtro por materia.</summary>
    public async Task<IReadOnlyList<Materia>> ObtenerMateriasAsync()
    {
        Sesion.ExigirRol(Rol.Estudiante);
        return (await ambito.ObtenerGruposAsync()).Select(g => g.Materia).DistinctBy(m => m.IdMateria)
            .OrderBy(m => m.Nombre).ToList();
    }

    /// <summary>
    /// Historial propio del período. Filtros opcionales: materia y estado de seguimiento (este último
    /// solo aplica a actividades académicas, que son las que tienen estado en CU-01).
    /// </summary>
    public async Task<IReadOnlyList<RegistroHistorial>> ConsultarAsync(DateTime desde, DateTime hasta,
                                                                      int? idMateria = null, EstadoSeguimiento? estado = null)
    {
        int idEstudiante = Sesion.IdEstudianteActual;
        ValidarPeriodo(desde, hasta);
        bool EnPeriodo(DateTime f) => f.Date >= desde.Date && f.Date <= hasta.Date;
        bool DeMateria(int id) => idMateria is null || idMateria == id;

        var registros = new List<RegistroHistorial>();
        var grupos = (await ambito.ObtenerGruposAsync()).ToDictionary(g => g.IdGrupo);
        var propios = (await actividades.ObtenerSeguimientosEstudianteAsync(idEstudiante)).ToDictionary(s => s.IdActividad);

        // Actividades académicas: se leen de CU-01 (no se copian); la fecha es la entrega o el último avance.
        foreach (var a in await actividades.ObtenerPorGruposAsync(grupos.Keys.ToList()))
        {
            var g = grupos[a.IdGrupo];
            var estadoPropio = propios.TryGetValue(a.IdActividad, out var s) ? s.Estado : EstadoSeguimiento.Pendiente;
            DateTime fecha = estadoPropio == EstadoSeguimiento.Pendiente ? a.FechaEntrega : s!.FechaActualizacion;
            if (EnPeriodo(fecha) && DeMateria(g.Materia.IdMateria) && (estado is null || estado == estadoPropio))
                registros.Add(new RegistroHistorial(fecha, "Actividad académica", g.Materia.Nombre,
                                                    $"{a.Tipo}: {a.Titulo}", TextosEnumeraciones.Texto(estadoPropio)));
        }
        if (estado is not null) return registros.OrderByDescending(r => r.Fecha).ToList();

        var materias = (await catalogo.ObtenerMateriasAsync()).ToDictionary(m => m.IdMateria, m => m.Nombre);
        foreach (var h in await habitos.ObtenerPorEstudianteAsync(idEstudiante))
            if (EnPeriodo(h.FechaEstudio) && DeMateria(h.IdMateria))
                registros.Add(new RegistroHistorial(h.FechaEstudio.Add(h.HoraInicio), "Sesión de estudio",
                    materias.GetValueOrDefault(h.IdMateria, ""), $"{h.TemaEstudiado} ({h.DuracionMinutos} min)", h.Modalidad));

        foreach (var r in await evaluaciones.ObtenerRespuestasEstudianteAsync(idEstudiante))
        {
            if (r.Calificacion is null || !EnPeriodo(r.Calificacion.FechaRegistro)) continue;
            var ev = await evaluaciones.ObtenerAsync(r.IdEvaluacion);
            if (ev is null || !grupos.TryGetValue(ev.IdGrupo, out var g) || !DeMateria(g.Materia.IdMateria)) continue;
            registros.Add(new RegistroHistorial(r.Calificacion.FechaRegistro, "Evaluación", g.Materia.Nombre, ev.Titulo,
                $"{TextosEnumeraciones.Texto(r.Estado)} · {r.Calificacion.Nota:0.##}"));
        }

        return registros.OrderByDescending(r => r.Fecha).ToList();
    }
}
