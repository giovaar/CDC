using CDC.Modelo;
using CDC.Datos.Contratos;

namespace CDC.Datos.Demo;

// Implementaciones en memoria de los contratos de CDC.Nucleo. Cada operación de escritura se
// ejecuta bajo un bloqueo para emular la atomicidad de las transacciones de Azure SQL.

public class RepositorioCatalogoDemo(AlmacenDemostracion almacen) : IRepositorioCatalogo
{
    public Task<IReadOnlyList<Usuario>> ObtenerUsuariosAsync() => Lista(almacen.Usuarios);
    public Task<Usuario?> ObtenerUsuarioAsync(int idUsuario) =>
        Task.FromResult(almacen.Usuarios.FirstOrDefault(u => u.IdUsuario == idUsuario));
    public Task<IReadOnlyList<Estudiante>> ObtenerEstudiantesAsync() => Lista(almacen.Estudiantes);
    public Task<Estudiante?> ObtenerEstudiantePorUsuarioAsync(int idUsuario) =>
        Task.FromResult(almacen.Estudiantes.FirstOrDefault(e => e.IdUsuario == idUsuario));
    public Task<IReadOnlyList<Materia>> ObtenerMateriasAsync() => Lista(almacen.Materias);
    public Task<IReadOnlyList<Grupo>> ObtenerGruposAsync() => Lista(almacen.Grupos);
    public Task<IReadOnlyList<ActividadEstudio>> ObtenerActividadesEstudioAsync(int idMateria) =>
        Lista(almacen.ActividadesEstudio.Where(a => a.PerteneceA(idMateria)));

    internal static Task<IReadOnlyList<T>> Lista<T>(IEnumerable<T> origen) =>
        Task.FromResult<IReadOnlyList<T>>(origen.ToList());
}

public class RepositorioActividadesDemo(AlmacenDemostracion almacen) : IRepositorioActividades
{
    public Task<IReadOnlyList<ActividadAcademica>> ObtenerPorGruposAsync(IReadOnlyCollection<int> idsGrupos) =>
        RepositorioCatalogoDemo.Lista(almacen.Actividades.Where(a => idsGrupos.Contains(a.IdGrupo)));

    public Task<ActividadAcademica?> ObtenerAsync(int idActividad) =>
        Task.FromResult(almacen.Actividades.FirstOrDefault(a => a.IdActividad == idActividad));

    public Task<int> RegistrarAsync(ActividadAcademica actividad, IReadOnlyCollection<int> idsEstudiantes)
    {
        lock (almacen.Bloqueo)
        {
            actividad.AsignarIdentificador(almacen.NuevoId());
            almacen.Actividades.Add(actividad);
            foreach (int idEst in idsEstudiantes.Distinct())
                almacen.Seguimientos.Add(new SeguimientoActividad(actividad.IdActividad, idEst,
                    EstadoSeguimiento.Pendiente, actividad.FechaPublicacion));
            return Task.FromResult(actividad.IdActividad);
        }
    }

    public Task ActualizarAsync(ActividadAcademica actividad) => Task.CompletedTask; // misma instancia en memoria

    public Task<IReadOnlyList<SeguimientoActividad>> ObtenerSeguimientosAsync(int idActividad) =>
        RepositorioCatalogoDemo.Lista(almacen.Seguimientos.Where(s => s.IdActividad == idActividad));

    public Task<IReadOnlyList<SeguimientoActividad>> ObtenerSeguimientosEstudianteAsync(int idEstudiante) =>
        RepositorioCatalogoDemo.Lista(almacen.Seguimientos.Where(s => s.IdEstudiante == idEstudiante));

    public Task ActualizarSeguimientoAsync(SeguimientoActividad seguimiento) => Task.CompletedTask;
}

public class RepositorioNotificacionesDemo(AlmacenDemostracion almacen) : IRepositorioNotificaciones
{
    public Task<IReadOnlyList<NotificacionDestinatario>> ObtenerBandejaAsync(int idEstudiante) =>
        RepositorioCatalogoDemo.Lista(almacen.Asignaciones.Where(a => a.IdEstudiante == idEstudiante));

    public Task<NotificacionDestinatario?> ObtenerAsignacionAsync(int idNotificacionDestinatario) =>
        Task.FromResult(almacen.Asignaciones.FirstOrDefault(a => a.IdNotificacionDestinatario == idNotificacionDestinatario));

    public Task RegistrarLecturaAsync(NotificacionDestinatario asignacion) => Task.CompletedTask;

    public Task<int> RegistrarEnvioAsync(Notificacion notificacion, IReadOnlyCollection<int> idsEstudiantes, DateTime ahora)
    {
        lock (almacen.Bloqueo)
        {
            var desconocidos = idsEstudiantes.Where(id => almacen.Estudiantes.All(e => e.IdEstudiante != id)).ToList();
            if (desconocidos.Count > 0)
                throw new InvalidOperationException("Uno o más destinatarios no existen. No se guardó el aviso.");
            notificacion.AsignarIdentificador(almacen.NuevoId());
            almacen.Notificaciones.Add(notificacion);
            foreach (int idEst in idsEstudiantes.Distinct())
            {
                var asignacion = NotificacionDestinatario.CrearDisponible(notificacion, idEst, ahora);
                asignacion.AsignarIdentificador(almacen.NuevoId());
                almacen.Asignaciones.Add(asignacion);
            }
            return Task.FromResult(notificacion.IdNotificacion);
        }
    }

    public Task<IReadOnlyList<ResumenEnvio>> ObtenerEnviadasAsync(int idEmisor) =>
        RepositorioCatalogoDemo.Lista(almacen.Notificaciones.Where(n => n.IdEmisor == idEmisor).Select(n =>
        {
            var asignaciones = almacen.Asignaciones.Where(a => a.Notificacion == n).ToList();
            return new ResumenEnvio(n.IdNotificacion, n.Titulo, n.Tipo, n.FechaCreacion,
                                    asignaciones.Count, asignaciones.Count(a => a.EstaLeida));
        }));
}

public class RepositorioEvaluacionesDemo(AlmacenDemostracion almacen) : IRepositorioEvaluaciones
{
    public Task<IReadOnlyList<Evaluacion>> ObtenerPorDocenteAsync(int idDocente) =>
        RepositorioCatalogoDemo.Lista(almacen.Evaluaciones.Where(e => e.EstaAsignadaA(idDocente)));

    public Task<Evaluacion?> ObtenerAsync(int idEvaluacion) =>
        Task.FromResult(almacen.Evaluaciones.FirstOrDefault(e => e.IdEvaluacion == idEvaluacion));

    public Task<IReadOnlyList<Respuesta>> ObtenerRespuestasAsync(int idEvaluacion) =>
        RepositorioCatalogoDemo.Lista(almacen.Respuestas.Where(r => r.IdEvaluacion == idEvaluacion));

    public Task<Respuesta?> ObtenerRespuestaAsync(int idRespuesta) =>
        Task.FromResult(almacen.Respuestas.FirstOrDefault(r => r.IdRespuesta == idRespuesta));

    public Task<IReadOnlyList<Respuesta>> ObtenerRespuestasEstudianteAsync(int idEstudiante) =>
        RepositorioCatalogoDemo.Lista(almacen.Respuestas.Where(r => r.IdEstudiante == idEstudiante));

    public Task GuardarValidacionAsync(Respuesta respuesta) => Task.CompletedTask;
}

public class RepositorioHabitosDemo(AlmacenDemostracion almacen) : IRepositorioHabitos
{
    public Task<IReadOnlyList<HabitoEstudio>> ObtenerPorEstudianteAsync(int idEstudiante) =>
        RepositorioCatalogoDemo.Lista(almacen.Habitos.Where(h => h.IdEstudiante == idEstudiante));

    public Task<int> RegistrarAsync(HabitoEstudio habito)
    {
        lock (almacen.Bloqueo)
        {
            if (almacen.Habitos.Any(h => h.EsMismaSesion(habito)))
                throw new InvalidOperationException("Esta sesión de estudio ya fue registrada.");
            habito.AsignarIdentificador(almacen.NuevoId());
            almacen.Habitos.Add(habito);
            return Task.FromResult(habito.IdHabito);
        }
    }
}
