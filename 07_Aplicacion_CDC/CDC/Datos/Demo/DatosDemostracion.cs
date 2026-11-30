using CDC.Modelo;

namespace CDC.Datos.Demo;

/// <summary>
/// Conjunto de datos ficticio. Los correos y registros académicos son de demostración.
/// Las fechas se calculan desde el día de ejecución para que la demostración siempre tenga
/// actividades próximas y vencidas.
/// </summary>
internal static class DatosDemostracion
{
    public static void Cargar(AlmacenDemostracion a, DateTime hoy, bool definitiva = false)
    {
        const string carrera = "Ingeniería de Sistemas y Computación";

        // Usuarios ficticios por rol
        var ana = U(a, 1, definitiva ? "Giovanny Arpaia" : "Ana Rivera (demo)", Correo(definitiva ? "giovanny" : "ana.rivera"), Rol.Estudiante);
        var luis = U(a, 2, definitiva ? "David Delgado" : "Luis Castillo (demo)", Correo(definitiva ? "david" : "luis.castillo"), Rol.Estudiante);
        var maria = U(a, 3, definitiva ? "Vicente Cen" : "María Herrera (demo)", Correo(definitiva ? "vicente" : "maria.herrera"), Rol.Estudiante);
        var carlos = U(a, 4, definitiva ? "Luis Chung" : "Carlos Pérez (demo)", Correo(definitiva ? "luis" : "carlos.perez"), Rol.Estudiante);
        U(a, 10, definitiva ? "Gloria Bennett" : "Prof. Elena Morales (demo)", Correo(definitiva ? "gloria" : "elena.morales"), Rol.Docente);
        U(a, 11, definitiva ? "Misael Reyes" : "Prof. Ricardo Gómez (demo)", Correo(definitiva ? "misael" : "ricardo.gomez"), Rol.Docente);

        a.Estudiantes.AddRange([
            new Estudiante(1, ana, definitiva ? "CDC-DEF-001" : "DEMO-0001", carrera),
            new Estudiante(2, luis, definitiva ? "CDC-DEF-002" : "DEMO-0002", carrera),
            new Estudiante(3, maria, definitiva ? "CDC-DEF-003" : "DEMO-0003", carrera),
            new Estudiante(4, carlos, definitiva ? "CDC-DEF-004" : "DEMO-0004", carrera)]);

        if (definitiva)
        {
            var frida = U(a, 5, "Frida Leis", Correo("frida"), Rol.Estudiante);
            a.Estudiantes.Add(new Estudiante(5, frida, "CDC-DEF-005", carrera));
        }

        var isw = new Materia(1, "ISW-II", "Ingeniería de Software II", 4);
        var lp = new Materia(2, "LP-II", "Lenguaje de Programación II", 3);
        var circuitos = new Materia(3, "CL", "Circuitos Lógicos", 4);
        var ed = new Materia(4, "ED-I", "Estructuras de Datos I", 4);
        var hpa = new Materia(5, "HPA-III", "Herramientas de Programación Aplicada III", 4);
        a.Materias.AddRange([isw, lp, circuitos, ed, hpa]);

        a.Grupos.AddRange([
            new Grupo(1, isw, definitiva ? "CDC-DEF-01" : "1IL141", "2026-II", 10, "Lun y Mié 8:00–9:30", definitiva ? [1, 2, 3, 4, 5] : [1, 2, 3, 4]),
            new Grupo(2, lp, definitiva ? "CDC-DEF-02" : "1IL142", "2026-II", 11, "Mar y Jue 10:00–11:30", [1, 2, 3]),
            new Grupo(3, circuitos, definitiva ? "CDC-DEF-03" : "1IL131", "2026-II", definitiva ? 11 : 10, "Vie 13:00–16:00", [1, 4]),
            new Grupo(4, ed, definitiva ? "CDC-DEF-04" : "1IL132", "2026-II", 11, "Mar y Jue 14:00–15:30", [2, 3, 4]),
            new Grupo(5, hpa, definitiva ? "CDC-DEF-05" : "1IL143", "2026-II", 11, "Vie 9:00–12:00", definitiva ? [4, 5] : [4])]);

        a.ActividadesEstudio.AddRange([
            new ActividadEstudio(1, 1, "Repaso de casos de uso"), new ActividadEstudio(2, 1, "Diagramas UML"),
            new ActividadEstudio(3, 1, "Modelo 4+1"), new ActividadEstudio(4, 2, "Tipos y funciones"),
            new ActividadEstudio(5, 2, "Colecciones genéricas"), new ActividadEstudio(6, 3, "Álgebra de Boole"),
            new ActividadEstudio(7, 3, "Tablas de verdad"), new ActividadEstudio(8, 4, "Árboles y grafos"),
            new ActividadEstudio(9, 5, "Automatización de compilación")]);

        // CU-01 · Actividades académicas con seguimiento individual
        Actividad(a, 1, 10, "Especificación de casos de uso", "Redactar CU-01 a CU-05 con flujos alternos.",
                  TipoActividad.Tarea, hoy.AddDays(-12), hoy.AddDays(-4).AddHours(23.98),
                  (1, EstadoSeguimiento.Completada), (2, EstadoSeguimiento.Completada), (3, EstadoSeguimiento.EnProgreso));
        Actividad(a, 1, 10, "Diagramas UML de la arquitectura", "Vista lógica, de procesos y de despliegue (4+1).",
                  TipoActividad.Proyecto, hoy.AddDays(-6), hoy.AddDays(3).AddHours(23.98),
                  (1, EstadoSeguimiento.EnProgreso), (4, EstadoSeguimiento.EnProgreso));
        Actividad(a, 1, 10, "Sustentación del prototipo CDC", "Presentación del prototipo funcional en WinForms.",
                  TipoActividad.Examen, hoy.AddDays(-2), hoy.AddDays(9).AddHours(10));
        Actividad(a, 2, 11, "Laboratorio de tipos", "Implementar funciones sobre tipos genéricos.",
                  TipoActividad.Laboratorio, hoy.AddDays(-8), hoy.AddDays(-1).AddHours(18),
                  (1, EstadoSeguimiento.Completada), (2, EstadoSeguimiento.EnProgreso));
        Actividad(a, 2, 11, "Colecciones genéricas", "Resolver los ejercicios de listas y diccionarios.",
                  TipoActividad.Tarea, hoy.AddDays(-1), hoy.AddDays(5).AddHours(23.98));
        Actividad(a, 3, definitiva ? 11 : 10, "Tablas de verdad", "Construir las tablas de los circuitos de la guía.",
                  TipoActividad.Lectura, hoy.AddDays(-3), hoy.AddDays(2).AddHours(12),
                  (1, EstadoSeguimiento.Completada));
        Actividad(a, 4, 11, "Implementación de un árbol AVL", "Inserción, eliminación y rotaciones.",
                  TipoActividad.Proyecto, hoy.AddDays(-5), hoy.AddDays(14).AddHours(23.98),
                  (3, EstadoSeguimiento.EnProgreso));

        Actividad(a, 5, 11, "Automatizar compilación", "Preparar un flujo reproducible de compilación.",
                  TipoActividad.Laboratorio, hoy.AddDays(-2), hoy.AddDays(7).AddHours(18));

        // CU-02 · Avisos (uno histórico sin emisor, como en los datos legados de CU-02)
        Aviso(a, null, "Bienvenida a CDC", "Este es el espacio de avisos académicos del curso.", TipoAviso.Aviso,
              hoy.AddDays(-15), (1, true), (2, true), (3, false), (4, false));
        Aviso(a, 10, "Entrega de casos de uso", "Recuerden subir la especificación antes de la fecha límite.",
              TipoAviso.Entrega, hoy.AddDays(-6), (1, true), (2, false), (3, false), (4, false));
        Aviso(a, 11, "Cambio de aula", "El laboratorio de LP-II se realizará en el aula 3-201.",
              TipoAviso.Aviso, hoy.AddDays(-2), (1, false), (2, false), (3, true));
        Aviso(a, 11, "Calendario de sustentaciones", "El docente publicó las fechas de sustentación del semestre.",
              TipoAviso.Recordatorio, hoy.AddDays(-1), (1, false), (2, false), (3, false), (4, false));

        // CU-03 · Evaluaciones y respuestas (revisión manual)
        a.Evaluaciones.AddRange([
            new Evaluacion(1, 10, 1, "Cuestionario: patrón MVC",
                "Explique la responsabilidad del controlador en MVC.",
                "El controlador recibe las acciones de la vista, valida y coordina el modelo sin contener lógica de presentación."),
            new Evaluacion(2, 11, 2, "Cuestionario: colecciones genéricas",
                "¿Cuándo conviene usar un diccionario?",
                "Cuando se requiere localizar un valor mediante una clave única.")]);
        a.Respuestas.AddRange([
            new Respuesta(1, 1, 1, ana.Nombre, "Coordina las acciones de la vista con el modelo y aplica validaciones.",
                          hoy.AddDays(-3), EstadoRespuesta.Correcta,
                          new Calificacion(95, "Respuesta completa.", hoy.AddDays(-2))),
            new Respuesta(2, 1, 2, luis.Nombre, "Es la parte que dibuja los formularios.", hoy.AddDays(-3)),
            new Respuesta(3, 1, 3, maria.Nombre, "Recibe eventos, valida y delega en el modelo y la persistencia.", hoy.AddDays(-2)),
            new Respuesta(4, 1, 4, carlos.Nombre, "", hoy.AddDays(-2)),
            new Respuesta(5, 2, 1, ana.Nombre, "Cuando se desea recuperar un valor usando una clave.", hoy.AddDays(-1)),
            new Respuesta(6, 2, 2, luis.Nombre, "No debe tener valores repetidos.", hoy.AddDays(-1))]);

        if (definitiva)
        {
            Aviso(a, 10, "Material para la sustentación", "Revise la rúbrica y el orden de presentación.",
                  TipoAviso.Recordatorio, hoy.AddDays(-2), (1, false), (2, false), (3, false), (4, false), (5, false));
            a.Respuestas.Add(new Respuesta(7, 1, 5, "Frida Leis", "Coordina las acciones del usuario con el modelo.",
                hoy.AddDays(-3), EstadoRespuesta.Correcta, new Calificacion(92, "Identifica ambas responsabilidades.", hoy.AddDays(-2))));
            a.Evaluaciones.AddRange([
                new Evaluacion(3, 11, 3, "Ejercicio: tablas de verdad", "¿Cuándo es verdadera una conjunción?",
                    "Cuando ambas entradas son verdaderas."),
                new Evaluacion(4, 11, 4, "Ejercicio: árboles AVL", "¿Qué corrige una rotación?",
                    "El desequilibrio de alturas de un subárbol."),
                new Evaluacion(5, 11, 5, "Ejercicio: compilación reproducible", "¿Qué debe fijarse en el entorno?",
                    "Las versiones de las herramientas y dependencias.")]);
            a.Respuestas.AddRange([
                new Respuesta(8, 3, 4, carlos.Nombre, "Cuando las dos entradas valen uno.", hoy.AddDays(-1)),
                new Respuesta(9, 4, 3, maria.Nombre, "Corrige el desequilibrio del árbol.", hoy.AddDays(-1)),
                new Respuesta(10, 5, 5, "Frida Leis", "Las versiones del compilador y sus dependencias.", hoy.AddDays(-1))]);
            Habito(a, 3, 4, 8, hoy.AddDays(-4), "16:00", "17:15", "Recorrido de árboles", "Virtual", hoy);
            Habito(a, 5, 1, 3, hoy.AddDays(-3), "18:00", "19:15", "Preparar la vista de procesos", "Autodidacta", hoy);
        }

        // CU-04 · Hábitos de estudio
        Habito(a, 1, 1, 1, hoy.AddDays(-6), "19:00", "20:30", "Flujos alternos de CU-02", "Autodidacta", hoy);
        Habito(a, 1, 2, 5, hoy.AddDays(-5), "18:00", "19:00", "Listas y diccionarios", "Virtual", hoy);
        Habito(a, 1, 3, 7, hoy.AddDays(-4), "15:00", "17:00", "Simplificación de tablas de verdad", "Presencial", hoy);
        Habito(a, 1, 1, 2, hoy.AddDays(-2), "20:00", "21:15", "Diagrama de clases", "Autodidacta", hoy);
        Habito(a, 1, 2, 4, hoy.AddDays(-1), "07:00", "07:45", "Repaso de tipos genéricos", "Híbrida", hoy);
        Habito(a, 2, 4, 8, hoy.AddDays(-3), "16:00", "18:00", "Rotaciones AVL", "Presencial", hoy);
        Habito(a, 4, 5, 9, hoy.AddDays(-3), "19:00", "20:00", "Flujo de compilación", "Virtual", hoy);
    }

    internal static string Correo(string alias) => $"{alias}@demo.cdc.local";

    private static Usuario U(AlmacenDemostracion a, int id, string nombre, string correo, Rol rol)
    {
        var u = new Usuario(id, nombre, correo, rol);
        a.Usuarios.Add(u);
        return u;
    }

    private static void Actividad(AlmacenDemostracion a, int idGrupo, int idDocente, string titulo, string descripcion,
                                  TipoActividad tipo, DateTime publicada, DateTime entrega,
                                  params (int idEstudiante, EstadoSeguimiento estado)[] avances)
    {
        var actividad = new ActividadAcademica(idGrupo, idDocente, titulo, descripcion, tipo, entrega, publicada);
        actividad.AsignarIdentificador(a.NuevoId());
        a.Actividades.Add(actividad);
        var grupo = a.Grupos.First(g => g.IdGrupo == idGrupo);
        foreach (int idEst in grupo.IdsEstudiantes)
        {
            var avance = avances.FirstOrDefault(x => x.idEstudiante == idEst);
            var estado = avance.idEstudiante == idEst ? avance.estado : EstadoSeguimiento.Pendiente;
            var fecha = estado == EstadoSeguimiento.Pendiente ? publicada : publicada.AddDays(2);
            a.Seguimientos.Add(new SeguimientoActividad(actividad.IdActividad, idEst, estado, fecha));
        }
    }

    private static void Aviso(AlmacenDemostracion a, int? idEmisor, string titulo, string mensaje, TipoAviso tipo,
                              DateTime fecha, params (int idEstudiante, bool leida)[] destinatarios)
    {
        var n = new Notificacion(idEmisor, titulo, mensaje, tipo, fecha);
        n.AsignarIdentificador(a.NuevoId());
        a.Notificaciones.Add(n);
        foreach (var (idEst, leida) in destinatarios)
            a.Asignaciones.Add(new NotificacionDestinatario(a.NuevoId(), n, idEst,
                leida ? EstadoAviso.Leida : EstadoAviso.Disponible, fecha, leida ? fecha.AddHours(5) : null));
    }

    private static void Habito(AlmacenDemostracion a, int idEst, int idMateria, int idActividad, DateTime fecha,
                               string inicio, string fin, string tema, string modalidad, DateTime hoy)
    {
        var h = new HabitoEstudio(idEst, idMateria, idActividad, fecha, TimeSpan.Parse(inicio), TimeSpan.Parse(fin),
                                  tema, modalidad, hoy);
        h.AsignarIdentificador(a.NuevoId());
        a.Habitos.Add(h);
    }
}
