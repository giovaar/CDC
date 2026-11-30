using CDC.Modelo;

namespace CDC.Datos.Contratos;

// Contratos de persistencia. Las vistas nunca los conocen: los controladores dependen de ellos
// y la composición (Program) decide si se usan los repositorios de demostración o los de Azure SQL.

/// <summary>Identidades y catálogos académicos compartidos.</summary>
public interface IRepositorioCatalogo
{
    Task<IReadOnlyList<Usuario>> ObtenerUsuariosAsync();
    Task<Usuario?> ObtenerUsuarioAsync(int idUsuario);
    Task<IReadOnlyList<Estudiante>> ObtenerEstudiantesAsync();
    Task<Estudiante?> ObtenerEstudiantePorUsuarioAsync(int idUsuario);
    Task<IReadOnlyList<Materia>> ObtenerMateriasAsync();
    Task<IReadOnlyList<Grupo>> ObtenerGruposAsync();
    Task<IReadOnlyList<ActividadEstudio>> ObtenerActividadesEstudioAsync(int idMateria);
}

/// <summary>CU-01 · Actividades académicas y su seguimiento individual.</summary>
public interface IRepositorioActividades
{
    Task<IReadOnlyList<ActividadAcademica>> ObtenerPorGruposAsync(IReadOnlyCollection<int> idsGrupos);
    Task<ActividadAcademica?> ObtenerAsync(int idActividad);
    /// <summary>Registra la actividad y un seguimiento Pendiente por estudiante, en una sola operación.</summary>
    Task<int> RegistrarAsync(ActividadAcademica actividad, IReadOnlyCollection<int> idsEstudiantes);
    Task ActualizarAsync(ActividadAcademica actividad);
    Task<IReadOnlyList<SeguimientoActividad>> ObtenerSeguimientosAsync(int idActividad);
    Task<IReadOnlyList<SeguimientoActividad>> ObtenerSeguimientosEstudianteAsync(int idEstudiante);
    Task ActualizarSeguimientoAsync(SeguimientoActividad seguimiento);
}

/// <summary>CU-02 · Avisos académicos.</summary>
public interface IRepositorioNotificaciones
{
    Task<IReadOnlyList<NotificacionDestinatario>> ObtenerBandejaAsync(int idEstudiante);
    Task<NotificacionDestinatario?> ObtenerAsignacionAsync(int idNotificacionDestinatario);
    Task RegistrarLecturaAsync(NotificacionDestinatario asignacion);
    /// <summary>Guarda el aviso y todas sus asignaciones de forma atómica. Devuelve el ID del aviso.</summary>
    Task<int> RegistrarEnvioAsync(Notificacion notificacion, IReadOnlyCollection<int> idsEstudiantes, DateTime ahora);
    Task<IReadOnlyList<ResumenEnvio>> ObtenerEnviadasAsync(int idEmisor);
}

/// <summary>CU-03 · Evaluaciones y validación manual.</summary>
public interface IRepositorioEvaluaciones
{
    Task<IReadOnlyList<Evaluacion>> ObtenerPorDocenteAsync(int idDocente);
    Task<Evaluacion?> ObtenerAsync(int idEvaluacion);
    Task<IReadOnlyList<Respuesta>> ObtenerRespuestasAsync(int idEvaluacion);
    Task<Respuesta?> ObtenerRespuestaAsync(int idRespuesta);
    Task<IReadOnlyList<Respuesta>> ObtenerRespuestasEstudianteAsync(int idEstudiante);
    /// <summary>Guarda estado y nota en una sola transacción.</summary>
    Task GuardarValidacionAsync(Respuesta respuesta);
}

/// <summary>CU-04 · Hábitos de estudio.</summary>
public interface IRepositorioHabitos
{
    Task<IReadOnlyList<HabitoEstudio>> ObtenerPorEstudianteAsync(int idEstudiante);
    Task<int> RegistrarAsync(HabitoEstudio habito);
}
