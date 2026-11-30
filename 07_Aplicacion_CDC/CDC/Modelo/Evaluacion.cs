namespace CDC.Modelo;

/// <summary>Evaluación de un docente (CU-03). Claves enteras en lugar de texto (I-03).</summary>
public class Evaluacion
{
    private readonly int idEvaluacion;
    private readonly int idDocente;
    private readonly int idGrupo;
    private readonly string titulo;
    private readonly string pregunta;
    private readonly string criterioReferencia;

    public Evaluacion(int idEvaluacion, int idDocente, int idGrupo, string titulo, string pregunta,
                      string criterioReferencia)
    {
        if (idEvaluacion <= 0 || idDocente <= 0) throw new ArgumentException("Identificadores no válidos.");
        if (string.IsNullOrWhiteSpace(titulo)) throw new ArgumentException("El título es obligatorio.");
        this.idEvaluacion = idEvaluacion;
        this.idDocente = idDocente;
        this.idGrupo = idGrupo;
        this.titulo = titulo.Trim();
        this.pregunta = (pregunta ?? "").Trim();
        this.criterioReferencia = (criterioReferencia ?? "").Trim();
    }

    public int IdEvaluacion => idEvaluacion;
    public int IdDocente => idDocente;
    public int IdGrupo => idGrupo;
    public string Titulo => titulo;
    public string Pregunta => pregunta;
    public string CriterioReferencia => criterioReferencia;

    public bool EstaAsignadaA(int idUsuarioDocente) => idDocente == idUsuarioDocente;
    public override string ToString() => titulo;
}
