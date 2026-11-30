using CDC.Modelo;
using CDC.Datos.Contratos;

namespace CDC.Controlador;

// Ampliaciones propuestas CU-06 a CU-08 (D-21): desacopladas, de solo lectura y pendientes de
// confirmación docente. Pueden retirarse sin afectar a los cinco casos originales.

/// <summary>CU-06 · Consultar materias académicas del ámbito del usuario.</summary>
public class ControladorMaterias
{
    private readonly AmbitoAcademico ambito;
    private readonly IRepositorioCatalogo catalogo;

    public ControladorMaterias(AmbitoAcademico ambito, IRepositorioCatalogo catalogo)
    {
        this.ambito = ambito;
        this.catalogo = catalogo;
    }

    public async Task<IReadOnlyList<FilaMateria>> ObtenerMateriasAsync()
    {
        ambito.Sesion.ExigirRol(Rol.Estudiante, Rol.Docente);
        var docentes = (await catalogo.ObtenerUsuariosAsync()).ToDictionary(u => u.IdUsuario, u => u.Nombre);
        return (await ambito.ObtenerGruposAsync())
            .Where(g => g.Materia.Activa)
            .OrderBy(g => g.Materia.Nombre)
            .Select(g => new FilaMateria(g.Materia.Codigo, g.Materia.Nombre, g.Materia.Creditos, g.Codigo, g.Periodo,
                                         docentes.GetValueOrDefault(g.IdDocente, "Sin asignar"), g.Horario,
                                         g.IdsEstudiantes.Count))
            .ToList();
    }
}

/// <summary>CU-07 · Consultar calendario académico (fechas de entrega de actividades).</summary>
public class ControladorCalendario
{
    private readonly AmbitoAcademico ambito;
    private readonly IRepositorioActividades actividades;

    public ControladorCalendario(AmbitoAcademico ambito, IRepositorioActividades actividades)
    {
        this.ambito = ambito;
        this.actividades = actividades;
    }

    public async Task<IReadOnlyList<EventoCalendario>> ObtenerEventosAsync(int anio, int mes)
    {
        ambito.Sesion.ExigirRol(Rol.Estudiante, Rol.Docente);
        if (mes is < 1 or > 12) throw new ArgumentException("El mes no es válido.");
        var grupos = (await ambito.ObtenerGruposAsync()).ToDictionary(g => g.IdGrupo);
        return (await actividades.ObtenerPorGruposAsync(grupos.Keys.ToList()))
            .Where(a => a.FechaEntrega.Year == anio && a.FechaEntrega.Month == mes)
            .OrderBy(a => a.FechaEntrega)
            .Select(a => new EventoCalendario(a.FechaEntrega, grupos[a.IdGrupo].Materia.Nombre, a.Titulo, a.Tipo))
            .ToList();
    }
}

/// <summary>CU-08 · Consultar estadísticas de estudio a partir de los hábitos registrados.</summary>
public class ControladorEstadisticas
{
    private readonly AmbitoAcademico ambito;
    private readonly IRepositorioHabitos habitos;
    private readonly IRepositorioCatalogo catalogo;

    public ControladorEstadisticas(AmbitoAcademico ambito, IRepositorioHabitos habitos, IRepositorioCatalogo catalogo)
    {
        this.ambito = ambito;
        this.habitos = habitos;
        this.catalogo = catalogo;
    }

    public async Task<ResumenEstadisticas> ObtenerResumenAsync(DateTime desde, DateTime hasta)
    {
        ambito.Sesion.ExigirRol(Rol.Estudiante);
        int idEstudiante = ambito.Sesion.IdEstudianteActual;
        ControladorHistorial.ValidarPeriodo(desde, hasta);
        var materias = (await catalogo.ObtenerMateriasAsync()).ToDictionary(m => m.IdMateria, m => m.Nombre);
        var lista = (await habitos.ObtenerPorEstudianteAsync(idEstudiante))
            .Where(h => h.FechaEstudio >= desde.Date && h.FechaEstudio <= hasta.Date).ToList();
        if (lista.Count == 0) return new ResumenEstadisticas(0, 0, 0, "—", "—", []);

        var porMateria = lista.GroupBy(h => h.IdMateria)
            .Select(g => new EstadisticaMateria(materias.GetValueOrDefault(g.Key, ""), g.Count(), g.Sum(h => h.DuracionMinutos)))
            .OrderByDescending(e => e.Minutos).ToList();
        int total = lista.Sum(h => h.DuracionMinutos);
        string modalidad = lista.GroupBy(h => h.Modalidad).OrderByDescending(g => g.Count()).First().Key;
        return new ResumenEstadisticas(lista.Count, total, Math.Round((decimal)total / lista.Count, 1),
                                       porMateria[0].Materia, modalidad, porMateria);
    }
}
