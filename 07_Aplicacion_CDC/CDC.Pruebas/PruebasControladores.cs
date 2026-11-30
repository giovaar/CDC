using CDC.Controlador;
using CDC.Datos.Demo;
using CDC.Modelo;
using CDC;

namespace CDC.Pruebas;

/// <summary>Pruebas de reglas de negocio, permisos y persistencia de demostración, por caso de uso.</summary>
internal static class PruebasControladores
{
    public static readonly DateTime Hoy = new(2026, 11, 27, 10, 0, 0);

    // IDs de usuarios ficticios del conjunto de demostración
    private const int Ana = 1, Luis = 2, Elena = 10, Ricardo = 11;

    private static async Task<ContenedorAplicacion> Como(int idUsuario)
    {
        var app = new ContenedorAplicacion(new RelojFijo(Hoy));
        await app.ControladorSesion.SeleccionarAsync(idUsuario);
        return app;
    }

    public static void Registrar(Ejecutor e)
    {
        // ---------- Sesión de demostración ----------
        e.Agregar("Sesión de demostración", "Seis usuarios ficticios y selección por rol", async () =>
        {
            var app = new ContenedorAplicacion(new RelojFijo(Hoy));
            var usuarios = await app.ControladorSesion.ObtenerUsuariosDemoAsync();
            Afirmar.Igual(6, usuarios.Count, "Usuarios de demostración");
            foreach (var u in usuarios)
            {
                await app.ControladorSesion.SeleccionarAsync(u.IdUsuario);
                Afirmar.Igual(u.Rol, app.Sesion.Rol, $"Rol de {u.Nombre}");
                Afirmar.Verdadero((u.Rol == Rol.Estudiante) == (app.Sesion.PerfilEstudiante is not null), "Perfil de estudiante");
            }
        });
        e.Agregar("Sesión de demostración", "Usuario inexistente rechazado", async () =>
        {
            var app = new ContenedorAplicacion(new RelojFijo(Hoy));
            await Afirmar.LanzaAsync<ArgumentException>(() => app.ControladorSesion.SeleccionarAsync(999), "Usuario 999");
        });
        e.Agregar("Sesión de demostración", "Usuario administrativo no aparece en la selección", async () =>
        {
            var almacen = AlmacenDemostracion.CrearConDatos(Hoy);
            almacen.Usuarios.Add(new Usuario(20, "Patricia Núñez (histórico)", "secretaria@demo.cdc.local", Rol.Administrativo));
            var catalogo = new CDC.Datos.Demo.RepositorioCatalogoDemo(almacen);
            var ctrl = new ControladorSesion(catalogo, new SesionDemostracion());
            var usuarios = await ctrl.ObtenerUsuariosDemoAsync();
            Afirmar.Igual(6, usuarios.Count, "Solo Estudiante y Docente");
            Afirmar.Verdadero(usuarios.All(u => u.Rol != Rol.Administrativo), "Sin administrativos");
        });
        e.Agregar("Sesión de demostración", "Selección de administrativo rechazada", async () =>
        {
            var almacen = AlmacenDemostracion.CrearConDatos(Hoy);
            almacen.Usuarios.Add(new Usuario(20, "Patricia Núñez (histórico)", "secretaria@demo.cdc.local", Rol.Administrativo));
            var catalogo = new CDC.Datos.Demo.RepositorioCatalogoDemo(almacen);
            var ctrl = new ControladorSesion(catalogo, new SesionDemostracion());
            await Afirmar.LanzaAsync<InvalidOperationException>(() => ctrl.SeleccionarAsync(20), "Administrativo rechazado");
        });

        // ---------- CU-01 ----------
        e.Agregar("CU-01 Actividades", "Docente publica en su grupo y se crea un seguimiento por estudiante", async () =>
        {
            var app = await Como(Elena);
            int id = await app.Actividades.PublicarAsync(1, "Informe final", "Entrega del documento", TipoActividad.Proyecto, Hoy.AddDays(5));
            var seguimiento = await app.Actividades.ObtenerSeguimientoAsync(id);
            Afirmar.Igual(4, seguimiento.Count, "Seguimientos del grupo 1IL141");
            Afirmar.Verdadero(seguimiento.All(s => s.Estado == "Pendiente"), "Estado inicial Pendiente");
            var fila = (await app.Actividades.ObtenerActividadesAsync(1)).Single(f => f.IdActividad == id);
            Afirmar.Igual("0/4 completadas", fila.Estado, "Avance del grupo");
        });
        e.Agregar("CU-01 Actividades", "Validaciones: título vacío, título largo y fecha anterior", async () =>
        {
            var app = await Como(Elena);
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Actividades.PublicarAsync(1, "  ", "", TipoActividad.Tarea, Hoy.AddDays(1)), "Título vacío");
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Actividades.PublicarAsync(1, new string('x', 151), "", TipoActividad.Tarea, Hoy.AddDays(1)), "Título > 150");
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Actividades.PublicarAsync(1, "Tarea", "", TipoActividad.Tarea, Hoy.AddDays(-1)), "Entrega en el pasado");
        });
        e.Agregar("CU-01 Actividades", "Ámbito: grupo ajeno, actividad ajena y rol estudiante denegados", async () =>
        {
            var elena = await Como(Elena);
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => elena.Actividades.PublicarAsync(2, "Tarea", "", TipoActividad.Tarea, Hoy.AddDays(2)), "Grupo de otro docente");
            var ajena = (await (await Como(Ricardo)).Actividades.ObtenerActividadesAsync()).First();
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => elena.Actividades.ActualizarAsync(ajena.IdActividad, "X", "", TipoActividad.Tarea, Hoy.AddDays(2)), "Actividad de otro docente");
            var ana = await Como(Ana);
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => ana.Actividades.PublicarAsync(1, "Tarea", "", TipoActividad.Tarea, Hoy.AddDays(2)), "Estudiante publicando");
        });
        e.Agregar("CU-01 Actividades", "Docente actualiza su actividad", async () =>
        {
            var app = await Como(Elena);
            var propia = (await app.Actividades.ObtenerActividadesAsync(1)).First(f => f.EsPropia && !f.Vencida);
            await app.Actividades.ActualizarAsync(propia.IdActividad, "Título actualizado", "Nueva descripción", TipoActividad.Laboratorio, propia.FechaEntrega.AddDays(1));
            var fila = (await app.Actividades.ObtenerActividadesAsync(1)).Single(f => f.IdActividad == propia.IdActividad);
            Afirmar.Igual("Título actualizado", fila.Titulo, "Título");
            Afirmar.Igual(TipoActividad.Laboratorio, fila.Tipo, "Tipo");
        });
        e.Agregar("CU-01 Actividades", "Seguimiento individual del estudiante visible para el docente", async () =>
        {
            var app = await Como(Ana);
            var fila = (await app.Actividades.ObtenerActividadesAsync()).First(f => f.Estado == "Pendiente");
            await app.Actividades.CambiarMiEstadoAsync(fila.IdActividad, EstadoSeguimiento.EnProgreso);
            Afirmar.Igual("En progreso", (await app.Actividades.ObtenerActividadesAsync()).Single(f => f.IdActividad == fila.IdActividad).Estado, "Estado propio");
            await Afirmar.LanzaAsync<InvalidOperationException>(() => app.Actividades.CambiarMiEstadoAsync(fila.IdActividad, EstadoSeguimiento.EnProgreso), "Mismo estado");
            await app.ControladorSesion.SeleccionarAsync(fila.Materia == "Lenguaje de Programación II" ? Ricardo : Elena);
            var seguimiento = await app.Actividades.ObtenerSeguimientoAsync(fila.IdActividad);
            Afirmar.Igual("En progreso", seguimiento.Single(s => s.Estudiante.StartsWith("Ana")).Estado, "Seguimiento visto por el docente");
        });
        e.Agregar("CU-01 Actividades", "Estudiante solo ve actividades de sus grupos", async () =>
        {
            var app = await Como(Ana);
            var materias = (await app.Actividades.ObtenerActividadesAsync()).Select(f => f.Materia).Distinct().ToList();
            Afirmar.Verdadero(!materias.Contains("Estructuras de Datos"), "Ana no está matriculada en Estructuras de Datos");
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => app.Actividades.ObtenerActividadesAsync(4), "Filtro por grupo ajeno");
        });

        // ---------- CU-02 ----------
        e.Agregar("CU-02 Notificaciones", "Envío con emisor registrado y recepción en bandeja", async () =>
        {
            var app = await Como(Elena);
            int id = await app.Notificaciones.EnviarAsync("Recordatorio de entrega", "Mañana vence el informe.", TipoAviso.Recordatorio, [Ana, Luis]);
            var enviada = (await app.Notificaciones.ObtenerEnviadasAsync()).Single(r => r.IdNotificacion == id);
            Afirmar.Igual(2, enviada.Destinatarios, "Destinatarios");
            Afirmar.Igual(0, enviada.Leidas, "Leídas al enviar");
            await app.ControladorSesion.SeleccionarAsync(Ana);
            var aviso = (await app.Notificaciones.ObtenerBandejaAsync()).First(a => a.Titulo == "Recordatorio de entrega");
            Afirmar.Igual("Disponible", aviso.Estado, "Estado inicial");
        });
        e.Agregar("CU-02 Notificaciones", "Marcar como leída, repetir y propiedad del aviso", async () =>
        {
            var app = await Como(Ana);
            var aviso = (await app.Notificaciones.ObtenerBandejaAsync()).First(a => !a.Leida);
            await app.Notificaciones.MarcarComoLeidaAsync(aviso.IdAsignacion);
            Afirmar.Verdadero((await app.Notificaciones.ObtenerBandejaAsync()).Single(a => a.IdAsignacion == aviso.IdAsignacion).Leida, "Quedó leída");
            await Afirmar.LanzaAsync<InvalidOperationException>(() => app.Notificaciones.MarcarComoLeidaAsync(aviso.IdAsignacion), "Volver a marcar");
            await app.ControladorSesion.SeleccionarAsync(Luis);
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => app.Notificaciones.MarcarComoLeidaAsync(aviso.IdAsignacion), "Aviso de otra persona");
        });
        e.Agregar("CU-02 Notificaciones", "Validaciones de título, mensaje, tipo y destinatarios", async () =>
        {
            var app = await Como(Elena);
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Notificaciones.EnviarAsync("", "Mensaje", TipoAviso.Aviso, [Ana]), "Título vacío");
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Notificaciones.EnviarAsync(new string('t', 151), "Mensaje", TipoAviso.Aviso, [Ana]), "Título > 150");
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Notificaciones.EnviarAsync("Título", " ", TipoAviso.Aviso, [Ana]), "Mensaje vacío");
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Notificaciones.EnviarAsync("Título", new string('m', 1001), TipoAviso.Aviso, [Ana]), "Mensaje > 1000");
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Notificaciones.EnviarAsync("Título", "Mensaje", TipoAviso.Aviso, []), "Sin destinatarios");
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => app.Notificaciones.EnviarAsync("Título", "Mensaje", TipoAviso.Aviso, [999]), "Destinatario fuera de ámbito");
        });
        e.Agregar("CU-02 Notificaciones", "Estudiante no emite; docente envía a sus grupos", async () =>
        {
            var ana = await Como(Ana);
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => ana.Notificaciones.EnviarAsync("T", "M", TipoAviso.Aviso, [Luis]), "Estudiante emitiendo");
            var elena = await Como(Elena);
            var destinatarios = (await elena.Notificaciones.ObtenerDestinatariosAsync()).Select(x => x.IdEstudiante).ToList();
            Afirmar.Igual(4, destinatarios.Count, "Estudiantes de los grupos de Elena");
            await elena.Notificaciones.EnviarAsync("Aviso de clase", "Mensaje general", TipoAviso.Aviso, destinatarios);
            Afirmar.Igual(2, (await elena.Notificaciones.ObtenerEnviadasAsync()).Count, "Avisos enviados por Elena");
        });
        e.Agregar("CU-02 Notificaciones", "Aviso histórico reasignado a docente aparece en enviadas y bandeja", async () =>
        {
            var ricardo = await Como(Ricardo);
            var enviadas = await ricardo.Notificaciones.ObtenerEnviadasAsync();
            Afirmar.Verdadero(enviadas.Any(r => r.Titulo == "Calendario de sustentaciones"), "Aviso histórico en enviadas de Ricardo");
            await ricardo.ControladorSesion.SeleccionarAsync(Ana);
            var aviso = (await ricardo.Notificaciones.ObtenerBandejaAsync()).First(a => a.Titulo == "Calendario de sustentaciones");
            Afirmar.Verdadero(!aviso.Leida, "Aviso histórico disponible para Ana");
        });
        e.Agregar("CU-02 Notificaciones", "Docente no envía fuera de sus grupos", async () =>
        {
            var ricardo = await Como(Ricardo);
            var permitidos = (await ricardo.Notificaciones.ObtenerDestinatariosAsync()).Select(x => x.IdEstudiante).ToHashSet();
            Afirmar.Igual(4, permitidos.Count, "Solo estudiantes de grupos de Ricardo");
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => ricardo.Notificaciones.EnviarAsync("Fuera", "Ámbito", TipoAviso.Aviso, [999]), "Destinatario inexistente");
        });

        // ---------- CU-03 ----------
        e.Agregar("CU-03 Validación", "Docente ve solo sus evaluaciones y confirma una validación", async () =>
        {
            var app = await Como(Elena);
            var evals = await app.Evaluaciones.ObtenerEvaluacionesAsync();
            Afirmar.Igual(1, evals.Count, "Evaluaciones de Elena");
            var respuesta = (await app.Evaluaciones.ObtenerRespuestasAsync(evals[0].IdEvaluacion)).First(r => !r.EstaCalificada);
            await app.Evaluaciones.ValidarAsync(respuesta.IdRespuesta, EstadoRespuesta.ParcialmenteCorrecta, 72.5m, "Falta mencionar la delegación.", false);
            var guardada = (await app.Evaluaciones.ObtenerRespuestasAsync(evals[0].IdEvaluacion)).Single(r => r.IdRespuesta == respuesta.IdRespuesta);
            Afirmar.Igual(72.5m, guardada.Calificacion!.Nota, "Nota guardada");
            Afirmar.Igual(EstadoRespuesta.ParcialmenteCorrecta, guardada.Estado, "Estado guardado");
        });
        e.Agregar("CU-03 Validación", "Confirmar dos veces exige «Modificar»; modificar funciona", async () =>
        {
            var app = await Como(Elena);
            var r = (await app.Evaluaciones.ObtenerRespuestasAsync(1)).First(x => x.EstaCalificada);
            await Afirmar.LanzaAsync<InvalidOperationException>(() => app.Evaluaciones.ValidarAsync(r.IdRespuesta, EstadoRespuesta.Correcta, 90, "", false), "Confirmar ya calificada");
            await app.Evaluaciones.ValidarAsync(r.IdRespuesta, EstadoRespuesta.Correcta, 88, "Corregida", true);
            Afirmar.Igual(88m, r.Calificacion!.Nota, "Nota modificada");
            var pendiente = (await app.Evaluaciones.ObtenerRespuestasAsync(1)).First(x => !x.EstaCalificada);
            await Afirmar.LanzaAsync<InvalidOperationException>(() => app.Evaluaciones.ValidarAsync(pendiente.IdRespuesta, EstadoRespuesta.Correcta, 90, "", true), "Modificar sin calificación");
        });
        e.Agregar("CU-03 Validación", "Rango de nota, estado final y evaluación ajena", async () =>
        {
            var app = await Como(Elena);
            var r = (await app.Evaluaciones.ObtenerRespuestasAsync(1)).First(x => !x.EstaCalificada);
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Evaluaciones.ValidarAsync(r.IdRespuesta, EstadoRespuesta.Correcta, 100.5m, "", false), "Nota > 100");
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Evaluaciones.ValidarAsync(r.IdRespuesta, EstadoRespuesta.Correcta, -1, "", false), "Nota < 0");
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Evaluaciones.ValidarAsync(r.IdRespuesta, EstadoRespuesta.Pendiente, 50, "", false), "Estado Pendiente");
            var ricardo = await Como(Ricardo);
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => ricardo.Evaluaciones.ValidarAsync(r.IdRespuesta, EstadoRespuesta.Correcta, 90, "", false), "Evaluación de otro docente");
            var ana = await Como(Ana);
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => ana.Evaluaciones.ObtenerEvaluacionesAsync(), "Estudiante revisando");
        });

        // ---------- CU-04 ----------
        e.Agregar("CU-04 Hábitos", "Cálculo de duración", () =>
        {
            Afirmar.Igual(90, ControladorHabitos.CalcularDuracion(new(18, 0, 0), new(19, 30, 0)), "18:00–19:30");
            Afirmar.Igual(59, ControladorHabitos.CalcularDuracion(new(23, 0, 0), new(23, 59, 0)), "23:00–23:59");
            Afirmar.Igual(1, ControladorHabitos.CalcularDuracion(new(7, 0, 0), new(7, 1, 0)), "Un minuto");
            Afirmar.Igual(0, ControladorHabitos.CalcularDuracion(new(19, 0, 0), new(18, 0, 0)), "Fin antes de inicio");
            Afirmar.Igual(0, ControladorHabitos.CalcularDuracion(new(9, 0, 0), new(9, 0, 30)), "Menos de un minuto");
            return Task.CompletedTask;
        });
        e.Agregar("CU-04 Hábitos", "Registro válido aparece en el historial con su duración", async () =>
        {
            var app = await Como(Ana);
            int antes = (await app.Habitos.ObtenerHistorialAsync()).Count;
            int id = await app.Habitos.RegistrarAsync(1, 3, Hoy.Date, new(8, 0, 0), new(9, 45, 0), "Vistas del modelo 4+1", "Virtual");
            var historial = await app.Habitos.ObtenerHistorialAsync();
            Afirmar.Igual(antes + 1, historial.Count, "Sesiones");
            var fila = historial.Single(h => h.IdHabito == id);
            Afirmar.Igual(105, fila.Minutos, "Duración");
            Afirmar.Igual("Modelo 4+1", fila.Actividad, "Actividad");
        });
        e.Agregar("CU-04 Hábitos", "Duplicado, solapamiento y actividad de otra materia", async () =>
        {
            var app = await Como(Ana);
            await app.Habitos.RegistrarAsync(1, null, Hoy.Date, new(14, 0, 0), new(15, 0, 0), "Repaso", "Presencial");
            await Afirmar.LanzaAsync<InvalidOperationException>(() => app.Habitos.RegistrarAsync(1, null, Hoy.Date, new(14, 0, 0), new(15, 0, 0), "Repaso", "Presencial"), "Duplicado");
            await Afirmar.LanzaAsync<InvalidOperationException>(() => app.Habitos.RegistrarAsync(2, null, Hoy.Date, new(14, 30, 0), new(15, 30, 0), "SQL", "Virtual"), "Solapamiento");
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Habitos.RegistrarAsync(1, 4, Hoy.Date, new(16, 0, 0), new(17, 0, 0), "X", "Virtual"), "Actividad de LP-II en ISW-II");
        });
        e.Agregar("CU-04 Hábitos", "Validaciones de formulario y ámbito", async () =>
        {
            var app = await Como(Ana);
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Habitos.RegistrarAsync(1, null, Hoy.Date.AddDays(1), new(8, 0, 0), new(9, 0, 0), "X", "Virtual"), "Fecha futura");
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Habitos.RegistrarAsync(1, null, Hoy.Date, new(10, 0, 0), new(9, 0, 0), "X", "Virtual"), "Horario inválido");
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Habitos.RegistrarAsync(1, null, Hoy.Date, new(8, 0, 0), new(9, 0, 0), "   ", "Virtual"), "Tema vacío");
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Habitos.RegistrarAsync(1, null, Hoy.Date, new(8, 0, 0), new(9, 0, 0), "X", "Remota"), "Modalidad inválida");
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Habitos.RegistrarAsync(0, null, Hoy.Date, new(8, 0, 0), new(9, 0, 0), "X", "Virtual"), "Sin materia");
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => app.Habitos.RegistrarAsync(4, null, Hoy.Date, new(8, 0, 0), new(9, 0, 0), "X", "Virtual"), "Materia no matriculada");
            var docente = await Como(Elena);
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => docente.Habitos.ObtenerHistorialAsync(), "Docente consultando hábitos");
        });
        e.Agregar("CU-04 Hábitos", "El historial es solo del estudiante actual", async () =>
        {
            var luis = await Como(Luis);
            var historial = await luis.Habitos.ObtenerHistorialAsync();
            Afirmar.Igual(1, historial.Count, "Sesiones de Luis");
        });

        // ---------- CU-05 ----------
        e.Agregar("CU-05 Historial", "Historial del período reúne actividades, sesiones y evaluaciones", async () =>
        {
            var app = await Como(Ana);
            var registros = await app.Historial.ConsultarAsync(Hoy.AddDays(-30), Hoy);
            var tipos = registros.Select(r => r.Tipo).Distinct().ToList();
            foreach (string t in new[] { "Actividad académica", "Sesión de estudio", "Evaluación" })
                Afirmar.Verdadero(tipos.Contains(t), $"Incluye «{t}»");
            Afirmar.Verdadero(registros.SequenceEqual(registros.OrderByDescending(r => r.Fecha)), "Orden descendente por fecha");
        });
        e.Agregar("CU-05 Historial", "Período inválido, período vacío y rol no autorizado", async () =>
        {
            var app = await Como(Ana);
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Historial.ConsultarAsync(Hoy, Hoy.AddDays(-1)), "Desde > hasta");
            await Afirmar.LanzaAsync<ArgumentException>(() => app.Historial.ConsultarAsync(Hoy.AddDays(-400), Hoy), "Más de un año");
            Afirmar.Igual(0, (await app.Historial.ConsultarAsync(Hoy.AddYears(-3), Hoy.AddYears(-3).AddDays(10))).Count, "Período sin registros");
            var docente = await Como(Elena);
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => docente.Historial.ConsultarAsync(Hoy.AddDays(-7), Hoy), "Docente");
        });

        // ---------- Permisos negativos entre casos de uso ----------
        e.Agregar("Permisos", "Estudiante no accede a funciones exclusivas del docente", async () =>
        {
            var ana = await Como(Ana);
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => ana.Notificaciones.ObtenerEnviadasAsync(), "Estudiante consultando enviadas");
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => ana.Evaluaciones.ObtenerEvaluacionesAsync(), "Estudiante consultando evaluaciones");
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => ana.Evaluaciones.ObtenerRespuestasAsync(1), "Estudiante consultando respuestas");
        });
        e.Agregar("Permisos", "Docente no accede a funciones exclusivas del estudiante", async () =>
        {
            var elena = await Como(Elena);
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => elena.Habitos.ObtenerHistorialAsync(), "Docente consultando hábitos");
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => elena.Historial.ConsultarAsync(Hoy.AddDays(-7), Hoy), "Docente consultando historial");
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => elena.Estadisticas.ObtenerResumenAsync(Hoy.AddDays(-7), Hoy), "Docente consultando estadísticas");
        });

        // ---------- Ampliaciones ----------
        e.Agregar("CU-06/07/08 Ampliaciones", "Materias, calendario y estadísticas del estudiante", async () =>
        {
            var app = await Como(Ana);
            Afirmar.Igual(3, (await app.Materias.ObtenerMateriasAsync()).Count, "Materias de Ana");
            var eventos = await app.Calendario.ObtenerEventosAsync(Hoy.Year, Hoy.Month);
            Afirmar.Verdadero(eventos.All(ev => ev.Fecha.Month == Hoy.Month), "Eventos del mes");
            var r = await app.Estadisticas.ObtenerResumenAsync(Hoy.AddDays(-30), Hoy);
            Afirmar.Igual(5, r.Sesiones, "Sesiones de Ana");
            Afirmar.Igual(90 + 60 + 120 + 75 + 45, r.MinutosTotales, "Minutos totales");
            Afirmar.Igual("Ingeniería de Software II", r.MateriaPrincipal, "Materia principal");
        });

        // ---------- Comportamientos añadidos en la fase final ----------
        e.Agregar("CU-01 Actividades", "El avance de un estudiante no modifica el de los demás", async () =>
        {
            var app = await Como(Ana);
            var fila = (await app.Actividades.ObtenerActividadesAsync(1)).First(f => f.Estado == "Pendiente");
            await app.Actividades.CambiarMiEstadoAsync(fila.IdActividad, EstadoSeguimiento.Completada);
            await app.ControladorSesion.SeleccionarAsync(Elena);
            var seguimiento = await app.Actividades.ObtenerSeguimientoAsync(fila.IdActividad);
            Afirmar.Igual("Completada", seguimiento.Single(x => x.Estudiante.StartsWith("Ana")).Estado, "Ana");
            Afirmar.Verdadero(seguimiento.Where(x => !x.Estudiante.StartsWith("Ana")).All(x => x.Estado == "Pendiente"), "Los demás siguen pendientes");
        });
        e.Agregar("CU-05 Historial", "Filtros por materia y por estado", async () =>
        {
            var app = await Como(Ana);
            var materias = await app.Historial.ObtenerMateriasAsync();
            Afirmar.Igual(3, materias.Count, "Materias del filtro");
            var lenguaje = materias.Single(m => m.Nombre == "Lenguaje de Programación II");
            var soloLenguaje = await app.Historial.ConsultarAsync(Hoy.AddDays(-30), Hoy.AddDays(30), lenguaje.IdMateria);
            Afirmar.Verdadero(soloLenguaje.Count > 0 && soloLenguaje.All(r => r.Materia == "Lenguaje de Programación II"), "Solo Lenguaje de Programación II");
            var completadas = await app.Historial.ConsultarAsync(Hoy.AddDays(-30), Hoy.AddDays(30), null, EstadoSeguimiento.Completada);
            Afirmar.Verdadero(completadas.Count > 0 && completadas.All(r => r.Tipo == "Actividad académica" && r.Estado == "Completada"), "Solo completadas");
        });
        e.Agregar("CU-06 Materias", "El docente ve solo los grupos que tiene asignados", async () =>
        {
            var app = await Como(Elena);
            var filas = await app.Materias.ObtenerMateriasAsync();
            Afirmar.Igual(2, filas.Count, "Grupos de Elena");
            Afirmar.Verdadero(filas.All(f => f.Docente.StartsWith("Prof. Elena")), "Todos asignados a Elena");
        });
        e.Agregar("CU-07 Calendario", "Las entregas provienen de CU-01 y reflejan actividades nuevas", async () =>
        {
            var app = await Como(Elena);
            int antes = (await app.Calendario.ObtenerEventosAsync(Hoy.Year, Hoy.Month)).Count;
            await app.Actividades.PublicarAsync(1, "Entrega de calendario", "", TipoActividad.Tarea, Hoy.Date.AddHours(20));
            Afirmar.Igual(antes + 1, (await app.Calendario.ObtenerEventosAsync(Hoy.Year, Hoy.Month)).Count, "Evento nuevo en el mes");
        });
        e.Agregar("CU-08 Estadísticas", "Se recalculan a partir de los registros de CU-04", async () =>
        {
            var app = await Como(Ana);
            var antes = await app.Estadisticas.ObtenerResumenAsync(Hoy.AddDays(-30), Hoy);
            await app.Habitos.RegistrarAsync(3, null, Hoy.Date, new(6, 0, 0), new(7, 0, 0), "Repaso de circuitos", "Virtual");
            var despues = await app.Estadisticas.ObtenerResumenAsync(Hoy.AddDays(-30), Hoy);
            Afirmar.Igual(antes.Sesiones + 1, despues.Sesiones, "Sesiones");
            Afirmar.Igual(antes.MinutosTotales + 60, despues.MinutosTotales, "Minutos");
            var vacio = await app.Estadisticas.ObtenerResumenAsync(Hoy.AddYears(-2), Hoy.AddYears(-2).AddDays(5));
            Afirmar.Igual(0, vacio.Sesiones, "Período sin registros");
        });
    }
}
