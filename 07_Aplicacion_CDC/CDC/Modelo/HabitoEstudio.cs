namespace CDC.Modelo;

/// <summary>
/// Sesión de estudio (CU-04). Reutiliza las reglas del original: intervalo del mismo día,
/// duración entre 1 y 1439 minutos, tema obligatorio de hasta 500 caracteres y modalidad cerrada.
/// </summary>
public class HabitoEstudio
{
    public const int LongitudMaximaTema = 500;
    public static readonly IReadOnlyList<string> Modalidades = ["Presencial", "Virtual", "Autodidacta", "Híbrida"];

    private int idHabito;
    private readonly int idEstudiante;
    private readonly int idMateria;
    private readonly int? idActividad;
    private readonly DateTime fechaEstudio;
    private readonly TimeSpan horaInicio;
    private readonly TimeSpan horaFin;
    private readonly string temaEstudiado;
    private readonly string modalidad;
    private readonly int duracionMinutos;

    public HabitoEstudio(int idEstudiante, int idMateria, int? idActividad, DateTime fechaEstudio,
                         TimeSpan horaInicio, TimeSpan horaFin, string temaEstudiado, string modalidad,
                         DateTime hoy)
    {
        temaEstudiado = (temaEstudiado ?? "").Trim();
        if (idEstudiante <= 0) throw new ArgumentException("El estudiante no es válido.");
        if (idMateria <= 0) throw new ArgumentException("Seleccione una materia.");
        if (idActividad is <= 0) throw new ArgumentException("La actividad seleccionada no es válida.");
        if (fechaEstudio == default) throw new ArgumentException("Indique la fecha de estudio.");
        if (fechaEstudio.Date > hoy.Date) throw new ArgumentException("La fecha de estudio no puede ser futura.");
        if (!ValidarHorario(horaInicio, horaFin))
            throw new ArgumentException("La hora final debe ser posterior a la hora inicial, dentro del mismo día.");
        if (temaEstudiado.Length == 0) throw new ArgumentException("Indique el tema estudiado.");
        if (temaEstudiado.Length > LongitudMaximaTema)
            throw new ArgumentException($"El tema no puede superar {LongitudMaximaTema} caracteres.");
        if (!Modalidades.Contains(modalidad)) throw new ArgumentException("Seleccione una modalidad válida.");

        this.idEstudiante = idEstudiante;
        this.idMateria = idMateria;
        this.idActividad = idActividad;
        this.fechaEstudio = fechaEstudio.Date;
        this.horaInicio = Truncar(horaInicio);
        this.horaFin = Truncar(horaFin);
        this.temaEstudiado = temaEstudiado;
        this.modalidad = modalidad;
        duracionMinutos = CalcularDuracion(this.horaInicio, this.horaFin);
    }

    public int IdHabito => idHabito;
    public int IdEstudiante => idEstudiante;
    public int IdMateria => idMateria;
    public int? IdActividad => idActividad;
    public DateTime FechaEstudio => fechaEstudio;
    public TimeSpan HoraInicio => horaInicio;
    public TimeSpan HoraFin => horaFin;
    public string TemaEstudiado => temaEstudiado;
    public string Modalidad => modalidad;
    public int DuracionMinutos => duracionMinutos;
    public decimal Horas => Math.Round(duracionMinutos / 60m, 2);

    public void AsignarIdentificador(int id)
    {
        if (idHabito != 0) throw new InvalidOperationException("El hábito ya tiene identificador.");
        idHabito = id;
    }

    /// <summary>Clave natural de sesión (UX_Habito_Sesion de CU-04).</summary>
    public bool EsMismaSesion(HabitoEstudio otro) =>
        otro.idEstudiante == idEstudiante && otro.idMateria == idMateria &&
        otro.fechaEstudio == fechaEstudio && otro.horaInicio == horaInicio &&
        otro.horaFin == horaFin && otro.idActividad == idActividad;

    public bool SeSolapaCon(HabitoEstudio otro) =>
        otro.idEstudiante == idEstudiante && otro.fechaEstudio == fechaEstudio &&
        horaInicio < otro.horaFin && otro.horaInicio < horaFin;

    public static bool ValidarHorario(TimeSpan inicio, TimeSpan fin) =>
        inicio >= TimeSpan.Zero && fin > inicio && fin < TimeSpan.FromDays(1) &&
        Truncar(fin) > Truncar(inicio);

    /// <summary>Duración en minutos; 0 si el horario no es válido.</summary>
    public static int CalcularDuracion(TimeSpan inicio, TimeSpan fin) =>
        ValidarHorario(inicio, fin) ? (int)(Truncar(fin) - Truncar(inicio)).TotalMinutes : 0;

    private static TimeSpan Truncar(TimeSpan t) => new(t.Hours, t.Minutes, 0);
}
