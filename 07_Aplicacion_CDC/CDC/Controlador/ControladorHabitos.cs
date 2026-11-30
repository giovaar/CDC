using CDC.Modelo;
using CDC.Datos.Contratos;

namespace CDC.Controlador;

/// <summary>
/// CU-04 · Registrar hábitos de estudio. Reutiliza las reglas del original (duración, horario,
/// duplicados y pertenencia actividad–materia) sin crear ni modificar perfiles (D-05).
/// </summary>
public class ControladorHabitos
{
    private readonly AmbitoAcademico ambito;
    private readonly IRepositorioHabitos repositorio;
    private readonly IRepositorioCatalogo catalogo;
    private readonly TimeProvider reloj;

    public ControladorHabitos(AmbitoAcademico ambito, IRepositorioHabitos repositorio,
                              IRepositorioCatalogo catalogo, TimeProvider reloj)
    {
        this.ambito = ambito;
        this.repositorio = repositorio;
        this.catalogo = catalogo;
        this.reloj = reloj;
    }

    private SesionDemostracion Sesion => ambito.Sesion;

    public IReadOnlyList<string> Modalidades => HabitoEstudio.Modalidades;

    public static int CalcularDuracion(TimeSpan inicio, TimeSpan fin) => HabitoEstudio.CalcularDuracion(inicio, fin);

    public async Task<IReadOnlyList<Materia>> ObtenerMateriasAsync()
    {
        Sesion.ExigirRol(Rol.Estudiante);
        return (await ambito.ObtenerGruposAsync()).Select(g => g.Materia).Where(m => m.Activa)
            .DistinctBy(m => m.IdMateria).OrderBy(m => m.Nombre).ToList();
    }

    public async Task<IReadOnlyList<ActividadEstudio>> ObtenerActividadesAsync(int idMateria)
    {
        Sesion.ExigirRol(Rol.Estudiante);
        return await catalogo.ObtenerActividadesEstudioAsync(idMateria);
    }

    public async Task<int> RegistrarAsync(int idMateria, int? idActividad, DateTime fecha, TimeSpan inicio,
                                          TimeSpan fin, string tema, string modalidad)
    {
        int idEstudiante = Sesion.IdEstudianteActual;
        if (idMateria <= 0) throw new ArgumentException("Seleccione una materia.");
        if (!(await ObtenerMateriasAsync()).Any(m => m.IdMateria == idMateria))
            throw new UnauthorizedAccessException("La materia no corresponde a sus grupos.");
        if (idActividad is int id && !(await catalogo.ObtenerActividadesEstudioAsync(idMateria)).Any(a => a.IdActividad == id))
            throw new ArgumentException("La actividad no pertenece a la materia seleccionada.");

        var habito = new HabitoEstudio(idEstudiante, idMateria, idActividad, fecha, inicio, fin, tema, modalidad,
                                       reloj.GetLocalNow().DateTime);
        var existentes = await repositorio.ObtenerPorEstudianteAsync(idEstudiante);
        if (existentes.Any(e => e.EsMismaSesion(habito)))
            throw new InvalidOperationException("Esta sesión de estudio ya fue registrada.");
        if (existentes.Any(e => e.SeSolapaCon(habito)))
            throw new InvalidOperationException("El horario se solapa con otra sesión registrada ese día.");
        return await repositorio.RegistrarAsync(habito);
    }

    public async Task<IReadOnlyList<FilaHabito>> ObtenerHistorialAsync()
    {
        int idEstudiante = Sesion.IdEstudianteActual;
        var habitos = await repositorio.ObtenerPorEstudianteAsync(idEstudiante);
        var materias = (await catalogo.ObtenerMateriasAsync()).ToDictionary(m => m.IdMateria);
        var actividades = new Dictionary<int, string>();
        foreach (int idMateria in habitos.Select(h => h.IdMateria).Distinct())
            foreach (var a in await catalogo.ObtenerActividadesEstudioAsync(idMateria))
                actividades[a.IdActividad] = a.Nombre;

        return habitos.OrderByDescending(h => h.FechaEstudio).ThenByDescending(h => h.HoraInicio)
            .Select(h => new FilaHabito(h.IdHabito, h.FechaEstudio,
                materias.TryGetValue(h.IdMateria, out var m) ? m.Nombre : "",
                h.IdActividad is int ia && actividades.TryGetValue(ia, out var n) ? n : "—",
                $"{h.HoraInicio:hh\\:mm} – {h.HoraFin:hh\\:mm}", h.DuracionMinutos, h.TemaEstudiado, h.Modalidad))
            .ToList();
    }
}
