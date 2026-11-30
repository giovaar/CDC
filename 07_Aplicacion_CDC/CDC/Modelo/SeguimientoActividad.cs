namespace CDC.Modelo;

/// <summary>Estado individual de un estudiante frente a una actividad académica (CU-01).</summary>
public class SeguimientoActividad
{
    private readonly int idActividad;
    private readonly int idEstudiante;
    private EstadoSeguimiento estado;
    private DateTime fechaActualizacion;

    public SeguimientoActividad(int idActividad, int idEstudiante, EstadoSeguimiento estado, DateTime fecha)
    {
        if (idActividad <= 0 || idEstudiante <= 0) throw new ArgumentException("Identificadores no válidos.");
        this.idActividad = idActividad;
        this.idEstudiante = idEstudiante;
        this.estado = estado;
        fechaActualizacion = fecha;
    }

    public int IdActividad => idActividad;
    public int IdEstudiante => idEstudiante;
    public EstadoSeguimiento Estado => estado;
    public DateTime FechaActualizacion => fechaActualizacion;

    public void CambiarEstado(EstadoSeguimiento nuevoEstado, DateTime ahora)
    {
        if (nuevoEstado == estado)
            throw new InvalidOperationException("La actividad ya se encuentra en ese estado.");
        estado = nuevoEstado;
        fechaActualizacion = ahora;
    }
}
