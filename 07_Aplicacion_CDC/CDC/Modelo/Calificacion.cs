namespace CDC.Modelo;

/// <summary>Nota manual de una respuesta (CU-03). Regla de rango reutilizada del original.</summary>
public class Calificacion
{
    public const int LongitudMaximaObservacion = 500;

    private readonly decimal nota;
    private readonly string observacion;
    private readonly DateTime fechaRegistro;

    public Calificacion(decimal nota, string observacion, DateTime fechaRegistro)
    {
        if (nota < 0 || nota > 100) throw new ArgumentException("La nota debe estar entre 0 y 100.");
        observacion = (observacion ?? "").Trim();
        if (observacion.Length > LongitudMaximaObservacion)
            throw new ArgumentException($"La observación no puede superar {LongitudMaximaObservacion} caracteres.");
        this.nota = Math.Round(nota, 2);
        this.observacion = observacion;
        this.fechaRegistro = fechaRegistro;
    }

    public decimal Nota => nota;
    public string Observacion => observacion;
    public DateTime FechaRegistro => fechaRegistro;
}
