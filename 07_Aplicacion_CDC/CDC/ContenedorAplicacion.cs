using CDC.Controlador;
using CDC.Datos;
using CDC.Modelo;

namespace CDC;

/// <summary>
/// Raíz de composición: une los repositorios elegidos por <see cref="FabricaPersistencia"/> con los
/// controladores. Es el único punto que conoce la persistencia concreta; las vistas solo reciben
/// controladores.
/// </summary>
public sealed class ContenedorAplicacion
{
    /// <summary>Contenedor con persistencia en memoria (usado por las pruebas).</summary>
    public ContenedorAplicacion(TimeProvider? reloj = null)
        : this(FabricaPersistencia.Memoria((reloj ?? TimeProvider.System).GetLocalNow().DateTime), reloj)
    {
    }

    public ContenedorAplicacion(FuentesDatos fuentes, TimeProvider? reloj = null)
        : this(fuentes, reloj, true) { }

    internal ContenedorAplicacion(FuentesDatos fuentes, TimeProvider? reloj, bool permitirSeleccionDemo)
    {
        Reloj = reloj ?? TimeProvider.System;
        Fuentes = fuentes;
        Sesion = new SesionDemostracion();
        var ambito = new AmbitoAcademico(fuentes.Catalogo, Sesion);
        ControladorSesion = new ControladorSesion(fuentes.Catalogo, Sesion, fuentes.Acceso, Reloj, permitirSeleccionDemo,
            demostracionLocal: fuentes.Modo is ModoPersistencia.Memoria or ModoPersistencia.LocalDb);
        Actividades = new ControladorActividades(ambito, fuentes.Actividades, fuentes.Catalogo, Reloj);
        Notificaciones = new ControladorNotificaciones(ambito, fuentes.Notificaciones, fuentes.Catalogo, Reloj);
        Evaluaciones = new ControladorEvaluaciones(fuentes.Evaluaciones, Sesion, Reloj);
        Habitos = new ControladorHabitos(ambito, fuentes.Habitos, fuentes.Catalogo, Reloj);
        Historial = new ControladorHistorial(ambito, fuentes.Actividades, fuentes.Habitos, fuentes.Evaluaciones, fuentes.Catalogo);
        Inicio = new ControladorInicio(ambito, Actividades, fuentes.Notificaciones, fuentes.Habitos, fuentes.Evaluaciones, Reloj);
        Materias = new ControladorMaterias(ambito, fuentes.Catalogo);
        Calendario = new ControladorCalendario(ambito, fuentes.Actividades);
        Estadisticas = new ControladorEstadisticas(ambito, fuentes.Habitos, fuentes.Catalogo);
    }

    public TimeProvider Reloj { get; }
    public FuentesDatos Fuentes { get; }
    public string DescripcionPersistencia => Fuentes.Descripcion;
    public SesionDemostracion Sesion { get; }
    public ControladorSesion ControladorSesion { get; }
    public ControladorInicio Inicio { get; }
    public ControladorActividades Actividades { get; }
    public ControladorNotificaciones Notificaciones { get; }
    public ControladorEvaluaciones Evaluaciones { get; }
    public ControladorHabitos Habitos { get; }
    public ControladorHistorial Historial { get; }
    public ControladorMaterias Materias { get; }
    public ControladorCalendario Calendario { get; }
    public ControladorEstadisticas Estadisticas { get; }

    public DateTime Hoy => Reloj.GetLocalNow().Date;
}
