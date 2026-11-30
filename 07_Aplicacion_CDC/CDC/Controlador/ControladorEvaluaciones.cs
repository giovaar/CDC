using CDC.Modelo;
using CDC.Datos.Contratos;

namespace CDC.Controlador;

/// <summary>
/// CU-03 · Revisar y validar respuestas de evaluaciones. Reutiliza el flujo manual del original
/// (estado final, nota 0–100, observación, confirmar o modificar). Sin análisis automático.
/// </summary>
public class ControladorEvaluaciones
{
    private readonly IRepositorioEvaluaciones repositorio;
    private readonly SesionDemostracion sesion;
    private readonly TimeProvider reloj;

    public ControladorEvaluaciones(IRepositorioEvaluaciones repositorio, SesionDemostracion sesion, TimeProvider reloj)
    {
        this.repositorio = repositorio;
        this.sesion = sesion;
        this.reloj = reloj;
    }

    public static IReadOnlyList<EstadoRespuesta> EstadosFinales { get; } =
        [EstadoRespuesta.Correcta, EstadoRespuesta.ParcialmenteCorrecta, EstadoRespuesta.Incorrecta];

    public async Task<IReadOnlyList<Evaluacion>> ObtenerEvaluacionesAsync()
    {
        sesion.ExigirRol(Rol.Docente);
        return await repositorio.ObtenerPorDocenteAsync(sesion.Usuario.IdUsuario);
    }

    public async Task<IReadOnlyList<Respuesta>> ObtenerRespuestasAsync(int idEvaluacion)
    {
        sesion.ExigirRol(Rol.Docente);
        await ExigirEvaluacionPropiaAsync(idEvaluacion);
        return await repositorio.ObtenerRespuestasAsync(idEvaluacion);
    }

    public async Task ValidarAsync(int idRespuesta, EstadoRespuesta estadoFinal, decimal nota, string observacion,
                                   bool modificar)
    {
        sesion.ExigirRol(Rol.Docente);
        var respuesta = await repositorio.ObtenerRespuestaAsync(idRespuesta)
                        ?? throw new ArgumentException("Seleccione una respuesta.");
        await ExigirEvaluacionPropiaAsync(respuesta.IdEvaluacion);
        var calificacion = new Calificacion(nota, observacion, reloj.GetLocalNow().DateTime);
        respuesta.RegistrarValidacion(estadoFinal, calificacion, modificar);
        await repositorio.GuardarValidacionAsync(respuesta);
    }

    private async Task<Evaluacion> ExigirEvaluacionPropiaAsync(int idEvaluacion)
    {
        var evaluacion = await repositorio.ObtenerAsync(idEvaluacion)
                         ?? throw new ArgumentException("Seleccione una evaluación.");
        if (!evaluacion.EstaAsignadaA(sesion.Usuario.IdUsuario))
            throw new UnauthorizedAccessException("La evaluación no está asignada a su cuenta.");
        return evaluacion;
    }
}
