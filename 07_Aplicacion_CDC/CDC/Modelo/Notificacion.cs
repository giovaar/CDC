namespace CDC.Modelo;

/// <summary>Aviso académico (dbo.Notificacion). Reglas reutilizadas de ControladorNotificacion de CU-02.</summary>
public class Notificacion
{
    public const int LongitudMaximaTitulo = 150;
    public const int LongitudMaximaMensaje = 1000;

    private int idNotificacion;
    private readonly int? idEmisor;
    private readonly string titulo;
    private readonly string mensaje;
    private readonly TipoAviso tipo;
    private readonly DateTime fechaCreacion;

    public Notificacion(int? idEmisor, string titulo, string mensaje, TipoAviso tipo, DateTime fechaCreacion)
    {
        titulo = (titulo ?? "").Trim();
        mensaje = (mensaje ?? "").Trim();
        if (titulo.Length == 0) throw new ArgumentException("El título de la notificación es obligatorio.");
        if (titulo.Length > LongitudMaximaTitulo)
            throw new ArgumentException($"El título no puede superar los {LongitudMaximaTitulo} caracteres.");
        if (mensaje.Length == 0) throw new ArgumentException("El mensaje de la notificación es obligatorio.");
        if (mensaje.Length > LongitudMaximaMensaje)
            throw new ArgumentException($"El mensaje no puede superar los {LongitudMaximaMensaje} caracteres.");
        this.idEmisor = idEmisor;
        this.titulo = titulo;
        this.mensaje = mensaje;
        this.tipo = tipo;
        this.fechaCreacion = fechaCreacion;
    }

    public int IdNotificacion => idNotificacion;
    /// <summary>Nulo solo en avisos históricos de CU-02 (emisor no registrado).</summary>
    public int? IdEmisor => idEmisor;
    public string Titulo => titulo;
    public string Mensaje => mensaje;
    public TipoAviso Tipo => tipo;
    public DateTime FechaCreacion => fechaCreacion;

    public void AsignarIdentificador(int id)
    {
        if (idNotificacion != 0) throw new InvalidOperationException("La notificación ya tiene identificador.");
        if (id <= 0) throw new ArgumentException("Identificador no válido.");
        idNotificacion = id;
    }
}
