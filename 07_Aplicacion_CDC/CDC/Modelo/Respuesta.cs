namespace CDC.Modelo;

/// <summary>
/// Respuesta de un estudiante a una evaluación (CU-03). Revisión exclusivamente manual:
/// se excluyen similitud y sugerencias automáticas (D-04, D-18).
/// </summary>
public class Respuesta
{
    private readonly int idRespuesta;
    private readonly int idEvaluacion;
    private readonly int idEstudiante;
    private readonly string nombreEstudiante;
    private readonly string contenido;
    private readonly DateTime fechaEnvio;
    private EstadoRespuesta estado;
    private Calificacion? calificacion;

    public Respuesta(int idRespuesta, int idEvaluacion, int idEstudiante, string nombreEstudiante,
                     string contenido, DateTime fechaEnvio, EstadoRespuesta estado = EstadoRespuesta.Pendiente,
                     Calificacion? calificacion = null)
    {
        if (idRespuesta <= 0 || idEvaluacion <= 0 || idEstudiante <= 0)
            throw new ArgumentException("Identificadores no válidos.");
        this.idRespuesta = idRespuesta;
        this.idEvaluacion = idEvaluacion;
        this.idEstudiante = idEstudiante;
        this.nombreEstudiante = nombreEstudiante ?? "";
        this.contenido = contenido ?? "";
        this.fechaEnvio = fechaEnvio;
        this.estado = estado;
        this.calificacion = calificacion;
    }

    public int IdRespuesta => idRespuesta;
    public int IdEvaluacion => idEvaluacion;
    public int IdEstudiante => idEstudiante;
    public string NombreEstudiante => nombreEstudiante;
    public string Contenido => contenido;
    public DateTime FechaEnvio => fechaEnvio;
    public EstadoRespuesta Estado => estado;
    public Calificacion? Calificacion => calificacion;
    public bool EstaCalificada => calificacion is not null;

    /// <summary>Confirma (primera vez) o modifica (corrección explícita) la validación manual.</summary>
    public void RegistrarValidacion(EstadoRespuesta estadoFinal, Calificacion nuevaCalificacion, bool modificar)
    {
        ArgumentNullException.ThrowIfNull(nuevaCalificacion);
        if (estadoFinal == EstadoRespuesta.Pendiente)
            throw new ArgumentException("Seleccione un estado final válido.");
        if (EstaCalificada && !modificar)
            throw new InvalidOperationException("Esta respuesta ya tiene una nota. Utilice «Modificar validación».");
        if (!EstaCalificada && modificar)
            throw new InvalidOperationException("La respuesta aún no tiene una validación que modificar.");
        estado = estadoFinal;
        calificacion = nuevaCalificacion;
    }
}
