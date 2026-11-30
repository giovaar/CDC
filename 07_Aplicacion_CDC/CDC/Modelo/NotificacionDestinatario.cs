namespace CDC.Modelo;

/// <summary>
/// Estado de un aviso para un estudiante (dbo.NotificacionDestinatario).
/// Mantiene la regla CK_ND_Fechas: Disponible exige fecha de disponibilidad;
/// Leída exige ambas fechas en orden.
/// </summary>
public class NotificacionDestinatario
{
    private int idNotificacionDestinatario;
    private readonly Notificacion notificacion;
    private readonly int idEstudiante;
    private EstadoAviso estado;
    private DateTime? fechaDisponibilidad;
    private DateTime? fechaLectura;

    public NotificacionDestinatario(int idNotificacionDestinatario, Notificacion notificacion, int idEstudiante,
                                    EstadoAviso estado, DateTime? fechaDisponibilidad, DateTime? fechaLectura)
    {
        ArgumentNullException.ThrowIfNull(notificacion);
        if (idEstudiante <= 0) throw new ArgumentException("El destinatario no es válido.");
        bool fechasValidas = estado switch
        {
            EstadoAviso.Pendiente => fechaDisponibilidad is null && fechaLectura is null,
            EstadoAviso.Disponible => fechaDisponibilidad is not null && fechaLectura is null,
            _ => fechaDisponibilidad is not null && fechaLectura is not null && fechaLectura >= fechaDisponibilidad
        };
        if (!fechasValidas) throw new ArgumentException("Las fechas no corresponden al estado del aviso.");
        this.idNotificacionDestinatario = idNotificacionDestinatario;
        this.notificacion = notificacion;
        this.idEstudiante = idEstudiante;
        this.estado = estado;
        this.fechaDisponibilidad = fechaDisponibilidad;
        this.fechaLectura = fechaLectura;
    }

    /// <summary>Crea la asignación de un aviso nuevo, disponible desde el envío.</summary>
    public static NotificacionDestinatario CrearDisponible(Notificacion notificacion, int idEstudiante, DateTime ahora)
        => new(0, notificacion, idEstudiante, EstadoAviso.Disponible, ahora, null);

    public int IdNotificacionDestinatario => idNotificacionDestinatario;
    public Notificacion Notificacion => notificacion;
    public int IdEstudiante => idEstudiante;
    public EstadoAviso Estado => estado;
    public DateTime? FechaDisponibilidad => fechaDisponibilidad;
    public DateTime? FechaLectura => fechaLectura;
    public bool EstaLeida => estado == EstadoAviso.Leida;

    public void AsignarIdentificador(int id)
    {
        if (idNotificacionDestinatario != 0) throw new InvalidOperationException("La asignación ya tiene identificador.");
        idNotificacionDestinatario = id;
    }

    public void MarcarComoLeida(DateTime ahora)
    {
        if (estado == EstadoAviso.Leida) throw new InvalidOperationException("El aviso ya fue marcado como leído.");
        if (estado == EstadoAviso.Pendiente) throw new InvalidOperationException("El aviso todavía no está disponible.");
        estado = EstadoAviso.Leida;
        fechaLectura = ahora < fechaDisponibilidad ? fechaDisponibilidad : ahora;
    }
}
