using CDC.Controlador;
using CDC.Datos.Contratos;
using CDC.Datos.Demo;
using CDC.Datos.Sql;
using CDC.Estilos;
using CDC.Modelo;
using CDC.Vista;
using CDC.Vista.Modulos;
using R = CDC.Documentacion.TipoRelacion;

namespace CDC.Documentacion;

/// <summary>Un diagrama generado: archivo PNG y su tamaño lógico.</summary>
public sealed record Generado(string Clave, string Titulo, string Png, string Fuente, int Ancho, int Alto);

/// <summary>Definición de todos los diagramas a partir de las clases reales de CDC.</summary>
public static class Diagramas
{
    private static Participante Actor(string n) => new(n, null, "");
    private static Participante V<T>() => new("", typeof(T), "Vista");
    private static Participante C<T>() => new("", typeof(T), "Controlador");
    private static Participante M<T>() => new("", typeof(T), "Modelo");
    private static Participante P<T>() => new("", typeof(T), "Persistencia (contrato)");

    private static Relacion A<TO, TD>(string nombre, string mo = "", string md = "1") => new(typeof(TO), typeof(TD), R.Asociacion, nombre, mo, md);
    private static Relacion D<TO, TD>(string nombre = "") => new(typeof(TO), typeof(TD), R.Dependencia, nombre);
    private static Relacion Re<TO, TD>() => new(typeof(TO), typeof(TD), R.Realizacion);
    private static Relacion H<TO, TD>() => new(typeof(TO), typeof(TD), R.Generalizacion);

    public static List<Generado> GenerarTodos(string carpeta)
    {
        var lista = new List<Generado>();
        void Clases(string clave, DiagramaClases d, Detalle det)
        {
            string png = Path.Combine(carpeta, "png", clave + ".png"), src = Path.Combine(carpeta, "fuentes", clave + ".puml");
            Directory.CreateDirectory(Path.GetDirectoryName(src)!);
            var (w, h) = DibujoClases.Dibujar(d, det, png, src);
            lista.Add(new Generado(clave, d.Titulo, png, src, w, h));
        }
        void Seq(string clave, DiagramaSecuencia d)
        {
            string png = Path.Combine(carpeta, "png", clave + ".png"), src = Path.Combine(carpeta, "fuentes", clave + ".puml");
            Directory.CreateDirectory(Path.GetDirectoryName(src)!);
            DibujoSecuencia.Dibujar(d, png, src);
            using var img = Image.FromFile(png);
            lista.Add(new Generado(clave, d.Titulo, png, src, (int)(img.Width / Lienzo.Escala), (int)(img.Height / Lienzo.Escala)));
        }
        void Libre(string clave, DiagramaLibre d)
        {
            string png = Path.Combine(carpeta, "png", clave + ".png"), src = Path.Combine(carpeta, "fuentes", clave + ".puml");
            Directory.CreateDirectory(Path.GetDirectoryName(src)!);
            d.Dibujar(png, src);
            lista.Add(new Generado(clave, d.Titulo, png, src, d.Ancho, d.Alto));
        }

        Libre("CU_General", CasosDeUso());

        // ---------------- CU-01 ----------------
        var cu01 = new DiagramaClases("CU-01 · Gestionar actividades académicas")
            .Clase(typeof(FrmActividad), 0, 0).Clase(typeof(ModuloActividades), 1, 0)
            .Clase(typeof(AmbitoAcademico), 0, 1).Clase(typeof(ControladorActividades), 1, 1).Clase(typeof(IRepositorioActividades), 2, 1)
            .Contexto(typeof(Grupo), 0, 2).Clase(typeof(ActividadAcademica), 1, 2).Clase(typeof(SeguimientoActividad), 2, 2)
            .Rel(D<ModuloActividades, FrmActividad>("create"))
            .Rel(D<ModuloActividades, ControladorActividades>("call"))
            .Rel(A<ControladorActividades, AmbitoAcademico>("valida ámbito con"))
            .Rel(D<ControladorActividades, ActividadAcademica>("create"))
            .Rel(A<SeguimientoActividad, ActividadAcademica>("registra avance de", "*", "1"))
            .Rel(A<ControladorActividades, IRepositorioActividades>("persiste mediante"))
            .Rel(A<ActividadAcademica, Grupo>("se publica en", "*", "1"));
        Clases("CU01_Participantes", Copia(cu01, "CU-01 · Clases participantes (análisis)"), Detalle.Participantes);
        Clases("CU01_Diseno_A", ParteVistaControlador(cu01, "CU-01 · Clases de diseño (a) Vista y Controlador"), Detalle.Diseno);
        Clases("CU01_Diseno_B", ParteModeloPersistencia(cu01, "CU-01 · Clases de diseño (b) Controlador, Modelo y Persistencia"), Detalle.Diseno);
        Seq("CU01_Secuencia_Publicar", SecuenciaCu01Publicar());
        Seq("CU01_Secuencia_Avance", SecuenciaCu01Avance());

        // ---------------- CU-02 ----------------
        var cu02 = new DiagramaClases("CU-02 · Gestionar notificaciones académicas")
            .Clase(typeof(FrmNuevoAviso), 0, 0).Clase(typeof(ModuloNotificaciones), 1, 0)
            .Contexto(typeof(AmbitoAcademico), 0, 1).Clase(typeof(ControladorNotificaciones), 1, 1).Clase(typeof(IRepositorioNotificaciones), 2, 1)
            .Clase(typeof(Notificacion), 1, 2).Clase(typeof(NotificacionDestinatario), 2, 2)
            .Contexto(typeof(Estudiante), 2, 3)
            .Rel(D<ModuloNotificaciones, FrmNuevoAviso>("create"))
            .Rel(D<ModuloNotificaciones, ControladorNotificaciones>("call"))
            .Rel(A<ControladorNotificaciones, AmbitoAcademico>("valida ámbito con"))
            .Rel(D<ControladorNotificaciones, Notificacion>("create"))
            .Rel(A<NotificacionDestinatario, Notificacion>("asigna", "1..*", "1"))
            .Rel(A<ControladorNotificaciones, IRepositorioNotificaciones>("persiste mediante"))
            .Rel(A<NotificacionDestinatario, Estudiante>("recibe", "*", "1"));
        Clases("CU02_Participantes", Copia(cu02, "CU-02 · Clases participantes (análisis)"), Detalle.Participantes);
        Clases("CU02_Diseno_A", ParteVistaControlador(cu02, "CU-02 · Clases de diseño (a) Vista y Controlador"), Detalle.Diseno);
        Clases("CU02_Diseno_B", ParteModeloPersistencia(cu02, "CU-02 · Clases de diseño (b) Controlador, Modelo y Persistencia"), Detalle.Diseno);
        Seq("CU02_Secuencia_Enviar", SecuenciaCu02Enviar());
        Seq("CU02_Secuencia_Bandeja", SecuenciaCu02Bandeja());

        // ---------------- CU-03 ----------------
        var cu03 = new DiagramaClases("CU-03 · Revisar y validar respuestas de evaluaciones")
            .Clase(typeof(ModuloValidacion), 1, 0)
            .Clase(typeof(ControladorEvaluaciones), 1, 1).Clase(typeof(IRepositorioEvaluaciones), 2, 1)
            .Clase(typeof(Calificacion), 0, 2).Clase(typeof(Respuesta), 1, 2).Clase(typeof(Evaluacion), 2, 2)
            .Rel(D<ModuloValidacion, ControladorEvaluaciones>("call"))
            .Rel(A<ControladorEvaluaciones, IRepositorioEvaluaciones>("persiste mediante"))
            .Rel(A<Respuesta, Evaluacion>("responde a", "*", "1"))
            .Rel(A<Respuesta, Calificacion>("se califica con", "1", "0..1"))
            .Rel(D<ControladorEvaluaciones, Calificacion>("create"));
        Clases("CU03_Participantes", Copia(cu03, "CU-03 · Clases participantes (análisis)"), Detalle.Participantes);
        Clases("CU03_Diseno_A", ParteVistaControlador(cu03, "CU-03 · Clases de diseño (a) Vista y Controlador"), Detalle.Diseno);
        Clases("CU03_Diseno_B", ParteModeloPersistencia(cu03, "CU-03 · Clases de diseño (b) Controlador, Modelo y Persistencia"), Detalle.Diseno);
        Seq("CU03_Secuencia_Validar", SecuenciaCu03());

        // ---------------- CU-04 ----------------
        var cu04 = new DiagramaClases("CU-04 · Registrar hábitos de estudio")
            .Clase(typeof(ModuloHabitos), 1, 0)
            .Contexto(typeof(IRepositorioCatalogo), 0, 1).Clase(typeof(ControladorHabitos), 1, 1).Clase(typeof(IRepositorioHabitos), 2, 1)
            .Clase(typeof(HabitoEstudio), 1, 2).Clase(typeof(ActividadEstudio), 2, 2)
            .Contexto(typeof(Materia), 1, 3)
            .Rel(D<ModuloHabitos, ControladorHabitos>("call"))
            .Rel(A<ControladorHabitos, IRepositorioHabitos>("persiste mediante"))
            .Rel(A<ControladorHabitos, IRepositorioCatalogo>("consulta catálogos en"))
            .Rel(D<ControladorHabitos, HabitoEstudio>("create"))
            .Rel(A<HabitoEstudio, ActividadEstudio>("se relaciona con", "*", "0..1"))
            .Rel(A<HabitoEstudio, Materia>("estudia", "*", "1"))
            .Rel(A<ActividadEstudio, Materia>("pertenece a", "*", "1"));
        Clases("CU04_Participantes", Copia(cu04, "CU-04 · Clases participantes (análisis)"), Detalle.Participantes);
        Clases("CU04_Diseno_A", ParteVistaControlador(cu04, "CU-04 · Clases de diseño (a) Vista y Controlador"), Detalle.Diseno);
        Clases("CU04_Diseno_B", ParteModeloPersistencia(cu04, "CU-04 · Clases de diseño (b) Controlador, Modelo y Persistencia"), Detalle.Diseno);
        Seq("CU04_Secuencia_Registrar", SecuenciaCu04());

        // ---------------- CU-05 ----------------
        var cu05 = new DiagramaClases("CU-05 · Consultar historial de actividades")
            .Clase(typeof(ModuloHistorial), 1, 0)
            .Contexto(typeof(AmbitoAcademico), 0, 1).Clase(typeof(ControladorHistorial), 1, 1).Clase(typeof(RegistroHistorial), 2, 1)
            .Contexto(typeof(IRepositorioActividades), 0, 2).Contexto(typeof(IRepositorioHabitos), 1, 2).Contexto(typeof(IRepositorioEvaluaciones), 2, 2)
            .Rel(D<ModuloHistorial, ControladorHistorial>("call"))
            .Rel(D<ControladorHistorial, RegistroHistorial>("create"))
            .Rel(A<ControladorHistorial, AmbitoAcademico>("valida ámbito con"))
            .Rel(A<ControladorHistorial, IRepositorioActividades>("lee actividades de"))
            .Rel(A<ControladorHistorial, IRepositorioHabitos>("lee sesiones de"))
            .Rel(A<ControladorHistorial, IRepositorioEvaluaciones>("lee calificaciones de"));
        Clases("CU05_Participantes", Copia(cu05, "CU-05 · Clases participantes (análisis)"), Detalle.Participantes);
        Clases("CU05_Diseno", Copia(cu05, "CU-05 · Diagrama de clases de diseño"), Detalle.Diseno);
        Seq("CU05_Secuencia_Consultar", SecuenciaCu05());

        // ---------------- Ampliaciones ----------------
        var cu06 = new DiagramaClases("CU-06 · Consultar materias académicas (ampliación)")
            .Clase(typeof(ModuloMaterias), 0, 0).Clase(typeof(ControladorMaterias), 1, 0)
            .Clase(typeof(FilaMateria), 0, 1).Clase(typeof(Grupo), 1, 1).Clase(typeof(Materia), 2, 1)
            .Rel(D<ModuloMaterias, ControladorMaterias>("call"))
            .Rel(D<ControladorMaterias, FilaMateria>("create"))
            .Rel(D<ControladorMaterias, Grupo>("read"))
            .Rel(A<Grupo, Materia>("imparte", "*", "1"));
        Clases("CU06_Participantes", Copia(cu06, "CU-06 · Clases participantes (análisis)"), Detalle.Participantes);
        Clases("CU06_Diseno", Copia(cu06, "CU-06 · Diagrama de clases de diseño"), Detalle.Diseno);
        Seq("CU06_Secuencia_Consultar", SecuenciaCu06());

        var cu07 = new DiagramaClases("CU-07 · Consultar calendario académico (ampliación)")
            .Clase(typeof(ModuloCalendario), 0, 0).Clase(typeof(ControladorCalendario), 1, 0)
            .Clase(typeof(EventoCalendario), 0, 1).Contexto(typeof(IRepositorioActividades), 1, 1).Contexto(typeof(ActividadAcademica), 2, 1)
            .Rel(D<ModuloCalendario, ControladorCalendario>("call"))
            .Rel(D<ControladorCalendario, EventoCalendario>("create"))
            .Rel(A<ControladorCalendario, IRepositorioActividades>("lee entregas de"))
            .Rel(D<IRepositorioActividades, ActividadAcademica>());
        Clases("CU07_Participantes", Copia(cu07, "CU-07 · Clases participantes (análisis)"), Detalle.Participantes);
        Clases("CU07_Diseno", Copia(cu07, "CU-07 · Diagrama de clases de diseño"), Detalle.Diseno);
        Seq("CU07_Secuencia_Consultar", SecuenciaCu07());

        var cu08 = new DiagramaClases("CU-08 · Consultar estadísticas de estudio (ampliación)")
            .Clase(typeof(ModuloEstadisticas), 0, 0).Clase(typeof(ControladorEstadisticas), 1, 0)
            .Clase(typeof(ResumenEstadisticas), 0, 1).Clase(typeof(EstadisticaMateria), 1, 1).Contexto(typeof(IRepositorioHabitos), 2, 0)
            .Rel(D<ModuloEstadisticas, ControladorEstadisticas>("call"))
            .Rel(D<ControladorEstadisticas, ResumenEstadisticas>("create"))
            .Rel(A<ResumenEstadisticas, EstadisticaMateria>("detalla", "1", "*"))
            .Rel(A<ControladorEstadisticas, IRepositorioHabitos>("lee sesiones de"));
        Clases("CU08_Participantes", Copia(cu08, "CU-08 · Clases participantes (análisis)"), Detalle.Participantes);
        Clases("CU08_Diseno", Copia(cu08, "CU-08 · Diagrama de clases de diseño"), Detalle.Diseno);
        Seq("CU08_Secuencia_Consultar", SecuenciaCu08());

        // ---------------- Arquitectura 4+1 ----------------
        Clases("Logica_Modelo", ModeloDominio(), Detalle.Diseno);
        Clases("Logica_Persistencia", Persistencia(), Detalle.Diseno);
        Libre("Logica_Paquetes", Paquetes());
        Libre("Procesos_Comunicacion_CU02", ComunicacionCu02());
        Libre("Desarrollo_Componentes", Componentes());
        Libre("Fisica_Despliegue_Demostracion", DespliegueDemo());
        Libre("Fisica_Despliegue_Objetivo", DespliegueObjetivo());
        return lista;
    }

    /// <summary>Parte (a): filas 0 y 1 (vistas y controlador, este último completo).</summary>
    private static DiagramaClases ParteVistaControlador(DiagramaClases d, string titulo)
    {
        var c = new DiagramaClases(titulo);
        c.Clases.AddRange(d.Clases.Where(x => x.Fila <= 1));
        var tipos = c.Clases.Select(x => x.Tipo).ToHashSet();
        c.Relaciones.AddRange(d.Relaciones.Where(r => tipos.Contains(r.Origen) && tipos.Contains(r.Destino)));
        return c;
    }

    /// <summary>Parte (b): fila 1 en adelante; las clases de la fila 1 se muestran como contexto.</summary>
    private static DiagramaClases ParteModeloPersistencia(DiagramaClases d, string titulo)
    {
        var c = new DiagramaClases(titulo);
        foreach (var x in d.Clases.Where(x => x.Fila >= 1))
            c.Clases.Add((x.Tipo, x.Col, x.Fila - 1, x.Fila == 1 && !x.Tipo.IsInterface || x.Compacta));
        var tipos = c.Clases.Select(x => x.Tipo).ToHashSet();
        c.Relaciones.AddRange(d.Relaciones.Where(r => tipos.Contains(r.Origen) && tipos.Contains(r.Destino)));
        return c;
    }

    private static DiagramaClases Copia(DiagramaClases d, string titulo)
    {
        var c = new DiagramaClases(titulo);
        c.Clases.AddRange(d.Clases);
        c.Relaciones.AddRange(d.Relaciones);
        return c;
    }

    // ------------------------------------------------------------------ Secuencias
    private static DiagramaSecuencia SecuenciaCu01Publicar() =>
        new DiagramaSecuencia("CU-01.1 · Publicar actividad (Docente)", Actor("Docente"), V<ModuloActividades>(), V<FrmActividad>(),
                              C<ControladorActividades>(), M<SesionDemostracion>(), C<AmbitoAcademico>(), M<ActividadAcademica>(), P<IRepositorioActividades>())
            .Evento(0, 1, "clic «+ Nueva actividad»")
            .Llama(1, 1, "AbrirEditorAsync(null)")
            .Llama(1, 3, "ObtenerGruposAsync()").Retorna(3, 1, "grupos asignados")
            .Llama(1, 2, "«create» FrmActividad(grupos, null, hoy, guardar)")
            .Evento(0, 2, "captura datos y clic «Publicar actividad»")
            .Evento(2, 1, "guardar(DatosActividad)")
            .Llama(1, 3, "PublicarAsync(idGrupo, titulo, descripcion, tipo, fechaEntrega)")
            .Llama(3, 4, "ExigirRol(Docente)")
            .Llama(3, 5, "ExigirGrupoAsync(idGrupo)")
            .Alt(("[grupo asignado y datos válidos]", s => s
                    .Retorna(5, 3, "grupo")
                    .Llama(3, 6, "«create» ActividadAcademica(idGrupo, idDocente, titulo, ..., ahora)")
                    .Llama(3, 7, "RegistrarAsync(actividad, idsEstudiantes)").Retorna(7, 3, "idActividad")
                    .Retorna(3, 1, "idActividad")
                    .Evento(1, 0, "«La actividad se publicó…»")),
                 ("[grupo fuera de su ámbito]", s => s
                    .Retorna(5, 3, "UnauthorizedAccessException").Retorna(3, 1, "UnauthorizedAccessException")
                    .Evento(1, 0, "«Acceso denegado…»")),
                 ("[título vacío o fecha anterior]", s => s
                    .Llama(3, 6, "«create» ActividadAcademica(...)").Retorna(6, 3, "ArgumentException")
                    .Retorna(3, 1, "ArgumentException").Evento(1, 0, "advertencia con el campo a corregir")));

    private static DiagramaSecuencia SecuenciaCu01Avance() =>
        new DiagramaSecuencia("CU-01.2 · Consultar actividades y actualizar el avance propio (Estudiante)", Actor("Estudiante"), V<ModuloActividades>(),
                              C<ControladorActividades>(), M<SesionDemostracion>(), C<AmbitoAcademico>(), P<IRepositorioActividades>(), M<SeguimientoActividad>())
            .Llama(1, 2, "ObtenerActividadesAsync(idGrupo)")
            .Llama(2, 4, "ObtenerGruposAsync()").Retorna(4, 2, "grupos matriculados")
            .Llama(2, 5, "ObtenerPorGruposAsync(idsGrupos)").Retorna(5, 2, "actividades")
            .Llama(2, 5, "ObtenerSeguimientosEstudianteAsync(idEstudiante)").Retorna(5, 2, "seguimientos propios")
            .Retorna(2, 1, "FilaActividad[*]")
            .Evento(0, 1, "elige actividad y estado; clic «Actualizar mi avance»")
            .Llama(1, 1, "ActualizarAvanceAsync()")
            .Llama(1, 2, "CambiarMiEstadoAsync(idActividad, nuevoEstado)")
            .Llama(2, 3, "IdEstudianteActual").Retorna(3, 2, "idEstudiante")
            .Llama(2, 5, "ObtenerAsync(idActividad)").Retorna(5, 2, "actividad")
            .Llama(2, 4, "ExigirGrupoAsync(idGrupo)").Retorna(4, 2, "grupo")
            .Llama(2, 5, "ObtenerSeguimientosEstudianteAsync(idEstudiante)").Retorna(5, 2, "seguimiento propio")
            .Alt(("[estado distinto del actual]", s => s
                    .Llama(2, 6, "CambiarEstado(nuevoEstado, ahora)")
                    .Llama(2, 5, "ActualizarSeguimientoAsync(seguimiento)")
                    .Retorna(2, 1, "ok").Evento(1, 0, "«Su avance se actualizó…»")),
                 ("[mismo estado]", s => s
                    .Llama(2, 6, "CambiarEstado(nuevoEstado, ahora)").Retorna(6, 2, "InvalidOperationException")
                    .Retorna(2, 1, "InvalidOperationException").Evento(1, 0, "advertencia")));

    private static DiagramaSecuencia SecuenciaCu02Enviar() =>
        new DiagramaSecuencia("CU-02.1 · Enviar un aviso académico (Docente)", Actor("Docente"), V<ModuloNotificaciones>(), V<FrmNuevoAviso>(),
                              C<ControladorNotificaciones>(), M<SesionDemostracion>(), M<Notificacion>(), P<IRepositorioNotificaciones>())
            .Evento(0, 1, "clic «+ Nuevo aviso»")
            .Llama(1, 1, "AbrirNuevoAvisoAsync()")
            .Llama(1, 3, "ObtenerDestinatariosAsync()").Retorna(3, 1, "estudiantes de su ámbito")
            .Llama(1, 2, "«create» FrmNuevoAviso(destinatarios, ambito, enviar)")
            .Evento(0, 2, "título, tipo, mensaje, destinatarios; «Enviar aviso»")
            .Evento(2, 1, "enviar(titulo, mensaje, tipo, ids)")
            .Llama(1, 3, "EnviarAsync(titulo, mensaje, tipo, idsEstudiantes)")
            .Llama(3, 4, "ExigirRol(Docente)")
            .Llama(3, 3, "ObtenerDestinatariosAsync()")
            .Alt(("[destinatarios de sus grupos y datos válidos]", s => s
                    .Llama(3, 5, "«create» Notificacion(idEmisor, titulo, mensaje, tipo, ahora)")
                    .Llama(3, 6, "RegistrarEnvioAsync(notificacion, idsEstudiantes, ahora)").Retorna(6, 3, "idNotificacion")
                    .Retorna(3, 1, "idNotificacion").Llama(1, 1, "CargarAsync()").Evento(1, 0, "«Aviso #id enviado a n estudiante(s)»")),
                 ("[sin destinatarios, título o mensaje inválido]", s => s
                    .Retorna(3, 1, "ArgumentException").Evento(1, 0, "advertencia")),
                 ("[destinatario fuera de sus grupos]", s => s
                    .Retorna(3, 1, "UnauthorizedAccessException").Evento(1, 0, "«Acceso denegado…»")));

    private static DiagramaSecuencia SecuenciaCu02Bandeja() =>
        new DiagramaSecuencia("CU-02.2/02.3 · Consultar la bandeja y marcar un aviso como leído (Estudiante)", Actor("Estudiante"), V<ModuloNotificaciones>(),
                              C<ControladorNotificaciones>(), M<SesionDemostracion>(), P<IRepositorioNotificaciones>(), M<NotificacionDestinatario>())
            .Llama(1, 1, "CargarAsync()")
            .Llama(1, 2, "ObtenerBandejaAsync()")
            .Llama(2, 3, "IdEstudianteActual").Retorna(3, 2, "idEstudiante")
            .Llama(2, 4, "ObtenerBandejaAsync(idEstudiante)").Retorna(4, 2, "asignaciones")
            .Retorna(2, 1, "FilaAviso[*]")
            .Evento(0, 1, "selecciona aviso; clic «Marcar como leída»")
            .Llama(1, 1, "MarcarLeidaAsync()")
            .Llama(1, 2, "MarcarComoLeidaAsync(idAsignacion)")
            .Llama(2, 4, "ObtenerAsignacionAsync(idAsignacion)").Retorna(4, 2, "asignacion")
            .Alt(("[aviso propio y disponible]", s => s
                    .Llama(2, 5, "MarcarComoLeida(ahora)")
                    .Llama(2, 4, "RegistrarLecturaAsync(asignacion)")
                    .Retorna(2, 1, "ok").Evento(1, 0, "aviso con estado «Leída»")),
                 ("[ya leído]", s => s
                    .Llama(2, 5, "MarcarComoLeida(ahora)").Retorna(5, 2, "InvalidOperationException")
                    .Retorna(2, 1, "InvalidOperationException").Evento(1, 0, "advertencia")),
                 ("[aviso de otro estudiante]", s => s
                    .Retorna(2, 1, "UnauthorizedAccessException").Evento(1, 0, "«Acceso denegado…»")));

    private static DiagramaSecuencia SecuenciaCu03() =>
        new DiagramaSecuencia("CU-03.1 · Validar una respuesta de evaluación (Docente)", Actor("Docente"), V<ModuloValidacion>(), C<ControladorEvaluaciones>(),
                              M<SesionDemostracion>(), P<IRepositorioEvaluaciones>(), M<Calificacion>(), M<Respuesta>())
            .Llama(1, 2, "ObtenerEvaluacionesAsync()")
            .Llama(2, 4, "ObtenerPorDocenteAsync(idDocente)").Retorna(4, 2, "evaluaciones")
            .Retorna(2, 1, "evaluaciones")
            .Llama(1, 2, "ObtenerRespuestasAsync(idEvaluacion)").Retorna(2, 1, "respuestas")
            .Evento(0, 1, "revisa respuesta y criterio; estado, nota, observación")
            .Llama(1, 1, "GuardarAsync(modificar)")
            .Llama(1, 2, "ValidarAsync(idRespuesta, estadoFinal, nota, observacion, modificar)")
            .Llama(2, 3, "ExigirRol(Docente)")
            .Llama(2, 4, "ObtenerRespuestaAsync(idRespuesta)").Retorna(4, 2, "respuesta")
            .Llama(2, 4, "ObtenerAsync(idEvaluacion)").Retorna(4, 2, "evaluacion")
            .Alt(("[evaluación propia y nota entre 0 y 100]", s => s
                    .Llama(2, 5, "«create» Calificacion(nota, observacion, ahora)")
                    .Llama(2, 6, "RegistrarValidacion(estadoFinal, calificacion, modificar)")
                    .Llama(2, 4, "GuardarValidacionAsync(respuesta)")
                    .Retorna(2, 1, "ok").Evento(1, 0, "«La validación se registró…»")),
                 ("[nota fuera de rango]", s => s
                    .Llama(2, 5, "«create» Calificacion(nota, observacion, ahora)").Retorna(5, 2, "ArgumentException")
                    .Retorna(2, 1, "ArgumentException").Evento(1, 0, "advertencia")),
                 ("[ya calificada y no se eligió «Modificar»]", s => s
                    .Llama(2, 6, "RegistrarValidacion(estadoFinal, calificacion, false)").Retorna(6, 2, "InvalidOperationException")
                    .Retorna(2, 1, "InvalidOperationException").Evento(1, 0, "«Utilice Modificar validación»")));

    private static DiagramaSecuencia SecuenciaCu04() =>
        new DiagramaSecuencia("CU-04.1 · Registrar una sesión de estudio (Estudiante)", Actor("Estudiante"), V<ModuloHabitos>(), C<ControladorHabitos>(),
                              M<SesionDemostracion>(), P<IRepositorioCatalogo>(), M<HabitoEstudio>(), P<IRepositorioHabitos>())
            .Evento(0, 1, "cambia hora inicial o final")
            .Llama(1, 2, "CalcularDuracion(inicio, fin)").Retorna(2, 1, "minutos")
            .Evento(0, 1, "completa materia, tema, modalidad; «Registrar sesión»")
            .Llama(1, 1, "RegistrarAsync()")
            .Llama(1, 2, "RegistrarAsync(idMateria, idActividad, fecha, inicio, fin, tema, modalidad)")
            .Llama(2, 3, "IdEstudianteActual").Retorna(3, 2, "idEstudiante")
            .Llama(2, 2, "ObtenerMateriasAsync()")
            .Llama(2, 4, "ObtenerActividadesEstudioAsync(idMateria)").Retorna(4, 2, "actividades de la materia")
            .Alt(("[datos válidos, sin duplicado ni solapamiento]", s => s
                    .Llama(2, 5, "«create» HabitoEstudio(..., hoy)")
                    .Llama(2, 6, "ObtenerPorEstudianteAsync(idEstudiante)").Retorna(6, 2, "sesiones existentes")
                    .Llama(2, 5, "EsMismaSesion(otro)").Llama(2, 5, "SeSolapaCon(otro)")
                    .Llama(2, 6, "RegistrarAsync(habito)").Retorna(6, 2, "idHabito")
                    .Retorna(2, 1, "idHabito").Evento(1, 0, "«Sesión #id registrada: 1 h 30 min»")),
                 ("[horario inválido, fecha futura o tema vacío]", s => s
                    .Llama(2, 5, "«create» HabitoEstudio(...)").Retorna(5, 2, "ArgumentException")
                    .Retorna(2, 1, "ArgumentException").Evento(1, 0, "advertencia")),
                 ("[sesión duplicada o solapada]", s => s
                    .Retorna(2, 1, "InvalidOperationException").Evento(1, 0, "advertencia")));

    private static DiagramaSecuencia SecuenciaCu05() =>
        new DiagramaSecuencia("CU-05.1 · Consultar el historial de actividades (Estudiante)", Actor("Estudiante"), V<ModuloHistorial>(), C<ControladorHistorial>(),
                              C<AmbitoAcademico>(), P<IRepositorioActividades>(), P<IRepositorioHabitos>(), P<IRepositorioEvaluaciones>())
            .Evento(0, 1, "período, materia y estado; «Consultar»")
            .Llama(1, 1, "CargarAsync()")
            .Llama(1, 2, "ConsultarAsync(desde, hasta, idMateria, estado)")
            .Llama(2, 2, "ValidarPeriodo(desde, hasta)")
            .Alt(("[período válido]", s => s
                    .Llama(2, 3, "ObtenerGruposAsync()").Retorna(3, 2, "grupos matriculados")
                    .Llama(2, 4, "ObtenerSeguimientosEstudianteAsync(idEstudiante)").Retorna(4, 2, "seguimientos")
                    .Llama(2, 4, "ObtenerPorGruposAsync(idsGrupos)").Retorna(4, 2, "actividades")
                    .Opt("[sin filtro de estado]", o => o
                        .Llama(2, 5, "ObtenerPorEstudianteAsync(idEstudiante)").Retorna(5, 2, "sesiones")
                        .Llama(2, 6, "ObtenerRespuestasEstudianteAsync(idEstudiante)").Retorna(6, 2, "calificadas"))
                    .Retorna(2, 1, "RegistroHistorial[*]").Evento(1, 0, "tabla o estado vacío")),
                 ("[inicio posterior al fin o más de un año]", s => s
                    .Retorna(2, 1, "ArgumentException").Evento(1, 0, "advertencia")));

    private static DiagramaSecuencia SecuenciaCu06() =>
        new DiagramaSecuencia("CU-06 · Consultar materias académicas (Estudiante o Docente)", Actor("Usuario"), V<ModuloMaterias>(),
                              C<ControladorMaterias>(), P<IRepositorioCatalogo>(), C<AmbitoAcademico>())
            .Evento(0, 1, "abre «Materias»")
            .Llama(1, 1, "CargarAsync()")
            .Llama(1, 2, "ObtenerMateriasAsync()")
            .Llama(2, 3, "ObtenerUsuariosAsync()").Retorna(3, 2, "docentes")
            .Llama(2, 4, "ObtenerGruposAsync()")
            .Llama(4, 3, "ObtenerGruposAsync()").Retorna(3, 4, "grupos")
            .Retorna(4, 2, "grupos del ámbito del rol")
            .Retorna(2, 1, "FilaMateria[*]")
            .Evento(1, 0, "tabla de materias y grupos");

    private static DiagramaSecuencia SecuenciaCu07() =>
        new DiagramaSecuencia("CU-07 · Consultar calendario académico (Estudiante o Docente)", Actor("Usuario"), V<ModuloCalendario>(),
                              C<ControladorCalendario>(), M<SesionDemostracion>(), C<AmbitoAcademico>(), P<IRepositorioActividades>())
            .Evento(0, 1, "abre «Calendario» o cambia de mes")
            .Llama(1, 1, "CargarMesAsync(mes)")
            .Llama(1, 2, "ObtenerEventosAsync(anio, mes)")
            .Llama(2, 3, "ExigirRol(Estudiante, Docente)")
            .Llama(2, 4, "ObtenerGruposAsync()").Retorna(4, 2, "grupos")
            .Llama(2, 5, "ObtenerPorGruposAsync(idsGrupos)").Retorna(5, 2, "actividades (CU-01)")
            .Retorna(2, 1, "EventoCalendario[*]")
            .Evento(0, 1, "selecciona un día")
            .Llama(1, 1, "MostrarDia(dia)")
            .Evento(1, 0, "entregas del día");

    private static DiagramaSecuencia SecuenciaCu08() =>
        new DiagramaSecuencia("CU-08 · Consultar estadísticas de estudio (Estudiante)", Actor("Estudiante"), V<ModuloEstadisticas>(),
                              C<ControladorEstadisticas>(), M<SesionDemostracion>(), C<ControladorHistorial>(), P<IRepositorioCatalogo>(), P<IRepositorioHabitos>())
            .Evento(0, 1, "elige período; «Actualizar»")
            .Llama(1, 1, "CargarAsync()")
            .Llama(1, 2, "ObtenerResumenAsync(desde, hasta)")
            .Llama(2, 3, "IdEstudianteActual").Retorna(3, 2, "idEstudiante")
            .Llama(2, 4, "ValidarPeriodo(desde, hasta)")
            .Llama(2, 5, "ObtenerMateriasAsync()").Retorna(5, 2, "materias")
            .Llama(2, 6, "ObtenerPorEstudianteAsync(idEstudiante)").Retorna(6, 2, "sesiones (CU-04)")
            .Alt(("[hay sesiones en el período]", s => s.Retorna(2, 1, "ResumenEstadisticas").Evento(1, 0, "indicadores y gráfico por materia")),
                 ("[sin sesiones]", s => s.Retorna(2, 1, "resumen vacío").Evento(1, 0, "«No hay sesiones registradas…»")));

    // ------------------------------------------------------------------ Vista lógica
    private static DiagramaClases ModeloDominio() =>
        new DiagramaClases("Vista lógica · Modelo del dominio (CDC.Modelo)")
            .Clase(typeof(Usuario), 0, 0).Clase(typeof(Estudiante), 1, 0).Clase(typeof(Grupo), 2, 0).Clase(typeof(Materia), 3, 0)
            .Clase(typeof(Notificacion), 0, 1).Clase(typeof(NotificacionDestinatario), 1, 1).Clase(typeof(ActividadAcademica), 2, 1).Clase(typeof(HabitoEstudio), 3, 1)
            .Clase(typeof(Evaluacion), 0, 2).Clase(typeof(Respuesta), 1, 2).Clase(typeof(Calificacion), 2, 2).Clase(typeof(SeguimientoActividad), 3, 2)
            .Rel(A<Estudiante, Usuario>("es perfil de", "0..1", "1"))
            .Rel(A<Grupo, Materia>("imparte", "*", "1"))
            .Rel(A<NotificacionDestinatario, Notificacion>("asigna", "1..*", "1"))
            .Rel(A<NotificacionDestinatario, Estudiante>("recibe", "*", "1"))
            .Rel(A<ActividadAcademica, Grupo>("se publica en", "*", "1"))
            .Rel(A<SeguimientoActividad, ActividadAcademica>("registra avance de", "*", "1"))
            .Rel(A<Respuesta, Evaluacion>("responde a", "*", "1"))
            .Rel(A<Respuesta, Calificacion>("se califica con", "1", "0..1"))
            .Rel(A<HabitoEstudio, Materia>("estudia", "*", "1"));

    private static DiagramaClases Persistencia() =>
        new DiagramaClases("Vista lógica · Contratos de persistencia y sus implementaciones (CDC.Datos)")
            .Clase(typeof(IRepositorioNotificaciones), 1, 0)
            .Contexto(typeof(RepositorioNotificacionesSql), 0, 1).Contexto(typeof(RepositorioNotificacionesDemo), 2, 1)
            .Clase(typeof(ConexionSql), 0, 2).Contexto(typeof(AlmacenDemostracion), 2, 2)
            .Contexto(typeof(ControladorNotificaciones), 1, 2)
            .Rel(Re<RepositorioNotificacionesSql, IRepositorioNotificaciones>())
            .Rel(Re<RepositorioNotificacionesDemo, IRepositorioNotificaciones>())
            .Rel(A<RepositorioNotificacionesSql, ConexionSql>("se conecta con"))
            .Rel(A<RepositorioNotificacionesDemo, AlmacenDemostracion>("lee y escribe en"))
            .Rel(A<ControladorNotificaciones, IRepositorioNotificaciones>("persiste mediante"));

    private static DiagramaLibre Paquetes() =>
        new DiagramaLibre("Vista lógica · Diagrama de paquetes (proyecto CDC)", 1180, 640)
            .E("vista", Forma.Paquete, 40, 110, 300, 140, "Vista", "", "FrmPrincipal, FrmSeleccionUsuario, ModuloBase (+ .Designer.cs)", "Modulos: ModuloInicio, ModuloActividades, FrmActividad,", "ModuloNotificaciones, FrmNuevoAviso, ModuloValidacion,", "ModuloHabitos, ModuloHistorial, ModuloMaterias,", "ModuloCalendario, ModuloEstadisticas")
            .E("estilos", Forma.Paquete, 40, 350, 300, 100, "Estilos", "", "Tema, Diseno, Mensajes", "Controles: Tarjeta, TarjetaIndicador, Insignia,", "EstadoVacio, BotonMenu, EncabezadoInstitucional,", "GraficoBarras")
            .E("raiz", Forma.Paquete, 440, 110, 300, 90, "CDC (raíz)", "", "Program, ContenedorAplicacion")
            .E("controlador", Forma.Paquete, 440, 300, 300, 110, "Controlador", "", "ControladorSesion, ControladorInicio, ControladorActividades,", "ControladorNotificaciones, ControladorEvaluaciones,", "ControladorHabitos, ControladorHistorial, AmbitoAcademico,", "ControladorMaterias, ControladorCalendario, ControladorEstadisticas")
            .E("modelo", Forma.Paquete, 440, 500, 300, 100, "Modelo", "", "Usuario, Estudiante, Materia, Grupo, ActividadAcademica,", "SeguimientoActividad, Notificacion, NotificacionDestinatario,", "Evaluacion, Respuesta, Calificacion, HabitoEstudio,", "ActividadEstudio, SesionDemostracion, enumeraciones")
            .E("contratos", Forma.Paquete, 840, 300, 300, 70, "Datos.Contratos", "", "IRepositorioCatalogo, IRepositorioActividades,", "IRepositorioNotificaciones, IRepositorioEvaluaciones, IRepositorioHabitos")
            .E("sql", Forma.Paquete, 840, 450, 140, 110, "Datos.Sql", "", "ConexionSql", "Repositorio*Sql", "InicializadorBaseLocal", "VerificadorEsquema")
            .E("demo", Forma.Paquete, 1000, 450, 140, 110, "Datos.Demo", "", "AlmacenDemostracion", "DatosDemostracion", "Repositorio*Demo")
            .E("datos", Forma.Paquete, 840, 110, 300, 80, "Datos", "", "ConfiguracionPersistencia, FabricaPersistencia,", "FuentesDatos, ModoPersistencia")
            .C("vista", "controlador", Trazo.Dependencia, "use")
            .C("vista", "estilos", Trazo.Dependencia, "use")
            .C("vista", "raiz", Trazo.Dependencia, "use")
            .C("raiz", "controlador", Trazo.Dependencia, "use")
            .C("raiz", "datos", Trazo.Dependencia, "use")
            .C("controlador", "modelo", Trazo.Dependencia, "use")
            .C("controlador", "contratos", Trazo.Dependencia, "use")
            .C("datos", "contratos", Trazo.Dependencia, "use")
            .C("sql", "contratos", Trazo.Dependencia, "implementa")
            .C("demo", "contratos", Trazo.Dependencia, "implementa")
            .C("contratos", "modelo", Trazo.Dependencia, "use");

    private static DiagramaLibre ComunicacionCu02() =>
        new DiagramaLibre("Vista de procesos · Diagrama de comunicación · CU-02.1 Enviar un aviso académico", 1180, 560)
            .E("doc", Forma.Actor, 40, 210, 100, 80, "Docente")
            .E("frm", Forma.Objeto, 200, 110, 210, 54, ":FrmNuevoAviso", "Vista")
            .E("mod", Forma.Objeto, 200, 330, 210, 54, ":ModuloNotificaciones", "Vista")
            .E("ctl", Forma.Objeto, 520, 220, 240, 54, ":ControladorNotificaciones", "Controlador")
            .E("ses", Forma.Objeto, 880, 70, 220, 54, ":SesionDemostracion", "Modelo")
            .E("not", Forma.Objeto, 880, 220, 220, 54, ":Notificacion", "Modelo")
            .E("rep", Forma.Objeto, 880, 400, 240, 54, ":IRepositorioNotificaciones", "Persistencia")
            .C("doc", "frm", Trazo.Mensaje, "1: completa y «Enviar aviso»")
            .C("frm", "mod", Trazo.Mensaje, "2: enviar(titulo, mensaje, tipo, ids)")
            .C("mod", "ctl", Trazo.Mensaje, "3: EnviarAsync(titulo, mensaje, tipo, ids)")
            .C("ctl", "ses", Trazo.Mensaje, "3.1: ExigirRol(Docente)")
            .C("ctl", "not", Trazo.Mensaje, "3.2: «create» Notificacion(...)")
            .C("ctl", "rep", Trazo.Mensaje, "3.3: RegistrarEnvioAsync(notificacion, ids, ahora)");

    private static DiagramaLibre Componentes() =>
        new DiagramaLibre("Vista de desarrollo · Diagrama de componentes", 1180, 700)
            .E("app", Forma.Componente, 40, 90, 330, 130, "CDC.exe · Vista", "component", "Formularios WinForms (Vista, Estilos)", "Program y ContenedorAplicacion")
            .E("ctl", Forma.Componente, 430, 90, 330, 130, "Controlador", "component", "Controladores por caso de uso", "AmbitoAcademico")
            .E("mod", Forma.Componente, 430, 330, 330, 110, "Modelo", "component", "Entidades del dominio y reglas")
            .E("sql", Forma.Componente, 820, 90, 320, 130, "Datos.Sql", "component", "Repositorio*Sql (Microsoft.Data.SqlClient 7.1.2)", "InicializadorBaseLocal, VerificadorEsquema")
            .E("demo", Forma.Componente, 820, 330, 320, 110, "Datos.Demo", "component", "Repositorio*Demo, AlmacenDemostracion")
            .E("bd", Forma.Componente, 820, 540, 320, 110, "SQL Server", "database", "LocalDB (demostración) o", "Azure SQL CDC_DB (objetivo)")
            .E("pru", Forma.Componente, 40, 330, 330, 110, "CDC.Pruebas", "component", "58 pruebas automatizadas")
            .Ens("ctl", "app", "Controladores (operaciones de CU)")
            .Ens("sql", "ctl", "IRepositorio* (5 contratos)")
            .Ens("demo", "ctl", "IRepositorio* (5 contratos)")
            .Ens("bd", "sql", "TDS / T-SQL")
            .C("ctl", "mod", Trazo.Dependencia, "use")
            .C("pru", "app", Trazo.Dependencia, "use");

    private static DiagramaLibre DespliegueDemo() =>
        new DiagramaLibre("Vista física · Despliegue actual de demostración (un solo equipo)", 1100, 520)
            .E("pc", Forma.Nodo, 40, 90, 1000, 380, "PC del estudiante o del aula", "device", "Windows 10/11 · .NET 10 Desktop Runtime")
            .E("exe", Forma.Artefacto, 80, 200, 300, 120, "CDC.exe", "", "WinForms + Controladores + Modelo", "cdc.config.json (modo LocalDb)")
            .E("ldb", Forma.Nodo, 600, 200, 380, 200, "SQL Server Express LocalDB", "execution environment", "(localdb)\\MSSQLLocalDB")
            .E("db", Forma.Artefacto, 640, 290, 300, 90, "CDC_Demo_Local", "", "14 tablas · datos ficticios")
            .C("exe", "ldb", Trazo.Asociacion, "SqlClient · autenticación de Windows");

    private static DiagramaLibre DespliegueObjetivo() =>
        new DiagramaLibre("Vista física · Despliegue objetivo con Azure SQL (pendiente de migración y autorización)", 1100, 520)
            .E("pc", Forma.Nodo, 40, 120, 420, 300, "PC del usuario", "device", "Windows · .NET 10 Desktop Runtime")
            .E("exe", Forma.Artefacto, 80, 230, 340, 120, "CDC.exe", "", "cdc.config.json (modo AzureSql)", "CDC_SQL_CONEXION (variable de entorno)")
            .E("az", Forma.Nodo, 600, 120, 440, 300, "Azure SQL Database (servidor del equipo)", "cloud service", "")
            .E("db", Forma.Artefacto, 640, 230, 360, 120, "CDC_DB", "", "Usuario, Estudiante, Notificacion,", "NotificacionDestinatario, IncidenciaNotificacion", "+ tablas de 10_DDL_Aditivo.sql (pendiente)")
            .C("exe", "db", Trazo.Asociacion, "TDS 1433 · TLS obligatorio");

    // ------------------------------------------------------------------ Vista de escenarios
    private static DiagramaLibre CasosDeUso()
    {
        var d = new DiagramaLibre("Vista de escenarios · Diagrama general de casos de uso de CDC", 1180, 760)
            .E("lim", Forma.Limite, 250, 70, 680, 660, "Campus Digital Companion")
            .E("est", Forma.Actor, 60, 170, 120, 80, "Estudiante")
            .E("doc", Forma.Actor, 1010, 170, 120, 80, "Docente")
            .E("cu01", Forma.CasoUso, 450, 110, 280, 56, "CU-01 Gestionar actividades académicas")
            .E("cu02", Forma.CasoUso, 450, 185, 280, 56, "CU-02 Gestionar notificaciones académicas")
            .E("cu03", Forma.CasoUso, 450, 260, 280, 56, "CU-03 Revisar y validar respuestas")
            .E("cu04", Forma.CasoUso, 450, 335, 280, 56, "CU-04 Registrar hábitos de estudio")
            .E("cu05", Forma.CasoUso, 450, 410, 280, 56, "CU-05 Consultar historial de actividades")
            .E("cu06", Forma.CasoUso, 450, 495, 280, 62, "CU-06 Consultar materias", "ampliación")
            .E("cu07", Forma.CasoUso, 450, 575, 280, 62, "CU-07 Consultar calendario", "ampliación")
            .E("cu08", Forma.CasoUso, 450, 655, 280, 62, "CU-08 Consultar estadísticas", "ampliación");
        foreach (string c in new[] { "cu01", "cu02", "cu04", "cu05", "cu06", "cu07", "cu08" }) d.C("est", c, Trazo.Asociacion);
        foreach (string c in new[] { "cu01", "cu02", "cu03", "cu06", "cu07" }) d.C("doc", c, Trazo.Asociacion);
        return d;
    }
}
