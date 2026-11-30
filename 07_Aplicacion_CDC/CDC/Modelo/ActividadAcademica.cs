namespace CDC.Modelo;

/// <summary>Actividad académica publicada por un docente en un grupo (CU-01, implementación nueva).</summary>
public class ActividadAcademica
{
    public const int LongitudMaximaTitulo = 150;
    public const int LongitudMaximaDescripcion = 1000;

    private int idActividad;
    private readonly int idGrupo;
    private readonly int idDocente;
    private string titulo = "";
    private string descripcion = "";
    private TipoActividad tipo;
    private DateTime fechaEntrega;
    private readonly DateTime fechaPublicacion;
    private DateTime fechaActualizacion;

    public ActividadAcademica(int idGrupo, int idDocente, string titulo, string descripcion,
                              TipoActividad tipo, DateTime fechaEntrega, DateTime fechaPublicacion)
    {
        if (idGrupo <= 0) throw new ArgumentException("Seleccione un grupo válido.");
        if (idDocente <= 0) throw new ArgumentException("El docente no es válido.");
        this.idGrupo = idGrupo;
        this.idDocente = idDocente;
        this.fechaPublicacion = fechaPublicacion;
        Actualizar(titulo, descripcion, tipo, fechaEntrega, fechaPublicacion);
    }

    public int IdActividad => idActividad;
    public int IdGrupo => idGrupo;
    public int IdDocente => idDocente;
    public string Titulo => titulo;
    public string Descripcion => descripcion;
    public TipoActividad Tipo => tipo;
    public DateTime FechaEntrega => fechaEntrega;
    public DateTime FechaPublicacion => fechaPublicacion;
    public DateTime FechaActualizacion => fechaActualizacion;

    /// <summary>Lo invoca la persistencia al registrar la actividad.</summary>
    public void AsignarIdentificador(int id)
    {
        if (idActividad != 0) throw new InvalidOperationException("La actividad ya tiene identificador.");
        if (id <= 0) throw new ArgumentException("Identificador no válido.");
        idActividad = id;
    }

    public void Actualizar(string nuevoTitulo, string nuevaDescripcion, TipoActividad nuevoTipo,
                           DateTime nuevaFechaEntrega, DateTime ahora)
    {
        nuevoTitulo = (nuevoTitulo ?? "").Trim();
        nuevaDescripcion = (nuevaDescripcion ?? "").Trim();
        if (nuevoTitulo.Length == 0) throw new ArgumentException("El título de la actividad es obligatorio.");
        if (nuevoTitulo.Length > LongitudMaximaTitulo)
            throw new ArgumentException($"El título no puede superar {LongitudMaximaTitulo} caracteres.");
        if (nuevaDescripcion.Length > LongitudMaximaDescripcion)
            throw new ArgumentException($"La descripción no puede superar {LongitudMaximaDescripcion} caracteres.");
        if (nuevaFechaEntrega.Date < fechaPublicacion.Date)
            throw new ArgumentException("La fecha de entrega no puede ser anterior a la publicación.");
        titulo = nuevoTitulo;
        descripcion = nuevaDescripcion;
        tipo = nuevoTipo;
        fechaEntrega = nuevaFechaEntrega;
        fechaActualizacion = ahora;
    }

    public bool PerteneceA(int idUsuarioDocente) => idDocente == idUsuarioDocente;
    public bool EstaVencida(DateTime ahora) => ahora > fechaEntrega;
}
