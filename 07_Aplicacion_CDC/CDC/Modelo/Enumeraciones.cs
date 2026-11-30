namespace CDC.Modelo;

/// <summary>Actores de CDC (02_ACTORES_Y_PERMISOS).</summary>
public enum Rol { Estudiante, Docente, Administrativo }

/// <summary>Tipos de aviso admitidos por CK_Notificacion_Tipo en Azure SQL.</summary>
public enum TipoAviso { Aviso, Recordatorio, Entrega, Actividad }

/// <summary>Estados de NotificacionDestinatario admitidos por CK_ND_Estado.</summary>
public enum EstadoAviso { Pendiente, Disponible, Leida }

/// <summary>Seguimiento individual de una actividad académica (CU-01).</summary>
public enum EstadoSeguimiento { Pendiente, EnProgreso, Completada }

/// <summary>Tipos de actividad académica (CU-01, implementación nueva).</summary>
public enum TipoActividad { Tarea, Laboratorio, Proyecto, Examen, Lectura }

/// <summary>Estados de revisión manual de una respuesta (CU-03).</summary>
public enum EstadoRespuesta { Pendiente, Correcta, ParcialmenteCorrecta, Incorrecta }

/// <summary>Textos de presentación de las enumeraciones.</summary>
public static class TextosEnumeraciones
{
    public static string Texto(EstadoSeguimiento e) => e switch
    {
        EstadoSeguimiento.EnProgreso => "En progreso",
        EstadoSeguimiento.Completada => "Completada",
        _ => "Pendiente"
    };

    public static string Texto(EstadoRespuesta e) => e switch
    {
        EstadoRespuesta.Correcta => "Correcta",
        EstadoRespuesta.ParcialmenteCorrecta => "Parcialmente correcta",
        EstadoRespuesta.Incorrecta => "Incorrecta",
        _ => "Pendiente"
    };

    public static string Texto(EstadoAviso e) => e == EstadoAviso.Leida ? "Leída" : e.ToString();

    public static string Texto(Rol r) => r.ToString();
}
