using CDC.Modelo;
using CDC.Datos.Contratos;

namespace CDC.Controlador;

/// <summary>Panel académico de inicio: indicadores breves según el rol actual.</summary>
public class ControladorInicio
{
    private readonly AmbitoAcademico ambito;
    private readonly ControladorActividades actividades;
    private readonly IRepositorioNotificaciones notificaciones;
    private readonly IRepositorioHabitos habitos;
    private readonly IRepositorioEvaluaciones evaluaciones;
    private readonly TimeProvider reloj;

    public ControladorInicio(AmbitoAcademico ambito, ControladorActividades actividades,
                             IRepositorioNotificaciones notificaciones, IRepositorioHabitos habitos,
                             IRepositorioEvaluaciones evaluaciones, TimeProvider reloj)
    {
        this.ambito = ambito;
        this.actividades = actividades;
        this.notificaciones = notificaciones;
        this.habitos = habitos;
        this.evaluaciones = evaluaciones;
        this.reloj = reloj;
    }

    public async Task<ResumenInicio> ObtenerResumenAsync()
    {
        var sesion = ambito.Sesion;
        DateTime hoy = reloj.GetLocalNow().Date;
        switch (sesion.Rol)
        {
            case Rol.Estudiante:
            {
                int id = sesion.IdEstudianteActual;
                var lista = await actividades.ObtenerActividadesAsync();
                var pendientes = lista.Where(a => a.Estado != TextosEnumeraciones.Texto(EstadoSeguimiento.Completada)).ToList();
                int sinLeer = (await notificaciones.ObtenerBandejaAsync(id)).Count(a => a.Estado == EstadoAviso.Disponible);
                int minutos = (await habitos.ObtenerPorEstudianteAsync(id))
                    .Where(h => h.FechaEstudio > hoy.AddDays(-7)).Sum(h => h.DuracionMinutos);
                return new ResumenInicio(pendientes.Count, sinLeer, minutos, 0, 0,
                    pendientes.Where(a => !a.Vencida).Take(5).ToList());
            }
            case Rol.Docente:
            {
                var lista = await actividades.ObtenerActividadesAsync();
                int porValidar = 0;
                foreach (var ev in await evaluaciones.ObtenerPorDocenteAsync(sesion.Usuario.IdUsuario))
                    porValidar += (await evaluaciones.ObtenerRespuestasAsync(ev.IdEvaluacion)).Count(r => !r.EstaCalificada);
                int enviados = (await notificaciones.ObtenerEnviadasAsync(sesion.Usuario.IdUsuario)).Count;
                return new ResumenInicio(lista.Count(a => !a.Vencida), 0, 0, porValidar, enviados,
                    lista.Where(a => !a.Vencida).Take(5).ToList());
            }
            default:
                throw new UnauthorizedAccessException("El rol actual no puede consultar el panel de inicio.");
        }
    }
}
