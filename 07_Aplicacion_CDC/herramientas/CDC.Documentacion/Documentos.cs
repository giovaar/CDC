namespace CDC.Documentacion;

/// <summary>Genera los dos documentos Word: casos de uso (maestro) y arquitectura 4+1.</summary>
public static class Documentos
{
    private static Dictionary<string, Generado> diag = [];
    private static string capturas = "";

    public static void Generar(string raiz, string carpetaCapturas, List<Generado> diagramas)
    {
        diag = diagramas.ToDictionary(d => d.Clave);
        capturas = carpetaCapturas;
        string destino = Path.Combine(raiz, "04_Documentacion_Final");
        CasosDeUso(Path.Combine(destino, "CDC_Documentacion_Casos_de_Uso.docx"));
        Arquitectura(Path.Combine(destino, "CDC_Documentacion_Arquitectura_4mas1.docx"));
        Console.WriteLine($"Documentos Word generados en {destino}");
    }

    // ---------------------------------------------------------------- utilidades
    /// <summary>Inserta un diagrama; el título (si se indica) queda en la misma página que la imagen.</summary>
    private static void Diagrama(Docx d, string clave, string pie, string titulo = "", int nivel = 3)
    {
        var g = diag[clave];
        bool horizontal = g.Ancho > 640 || g.Ancho > g.Alto * 1.15;
        d.Orientacion(horizontal);
        if (titulo.Length > 0) { if (nivel == 2) d.H2(titulo); else d.H3(titulo); }
        d.Imagen(g.Png, pie + " Imagen ampliable en 05_Diagramas_UML/png/" + clave + ".png.", horizontal ? 6.4 : 8.3);
    }

    private static void Captura(Docx d, string nombre, string pie)
    {
        d.Orientacion(false);
        d.Imagen(Path.Combine(capturas, nombre + ".png"), pie, 4.6);
    }

    private static void Portada(Docx d, string titulo, string subtitulo)
    {
        d.Parrafo("Universidad Tecnológica de Panamá", "Subtitle");
        d.Parrafo("Facultad de Ingeniería de Sistemas Computacionales", "Subtitle");
        d.Parrafo("Ingeniería de Software II · Grupo 2", "Subtitle");
        d.P("");
        d.Parrafo("Campus Digital Companion (CDC)", "Title");
        d.Parrafo(titulo, "Subtitle");
        d.Parrafo(subtitulo, "", "center");
        d.P("");
        d.Parrafo("**Profesora:** Gloria Bennett", "", "center");
        d.P("");
        d.Parrafo("**Integrantes**", "", "center");
        d.Tabla(["Nombre", "Cédula", "Módulo a cargo"],
        [
            ["[Completar]", "[Completar]", "CU-01 · Actividades académicas"],
            ["[Completar]", "[Completar]", "CU-02 · Notificaciones académicas"],
            ["[Completar]", "[Completar]", "CU-03 · Validación de respuestas"],
            ["David Delgado (según la carpeta de entrega de CU-04; confirmar)", "[Completar]", "CU-04 · Hábitos de estudio"],
            ["[Completar]", "[Completar]", "CU-05 · Historial de actividades"],
        ], [45, 20, 35]);
        d.Nota("La documentación del proyecto no contiene la lista oficial de integrantes. Complétela antes de entregar. No se incluyeron logos institucionales porque no se encontró un archivo oficial en el material del proyecto.");
        d.Parrafo($"Panamá, {DateTime.Now:d 'de' MMMM 'de' yyyy}", "", "center");
        d.SaltoPagina();
        d.Indice();
    }

    // ---------------------------------------------------------------- documento maestro
    private static void CasosDeUso(string ruta)
    {
        var d = new Docx("CDC · Documentación de casos de uso");
        Portada(d, "Documentación de casos de uso", "Documento maestro de revisión con la profesora");

        d.H1("1. Descripción del proyecto");
        d.P("Campus Digital Companion (CDC) es una aplicación de escritorio en C# y Windows Forms que complementa la actividad académica de la Facultad. Reúne en una sola solución los módulos que el Grupo 2 desarrolló por separado: actividades académicas, notificaciones, validación de respuestas, hábitos de estudio e historial. Mantiene la separación Modelo–Vista–Controlador y la persistencia en SQL Server. LocalDB se usa para la demostración y Azure SQL es el objetivo.");
        d.H2("1.1 Estado de la implementación");
        d.Tabla(["Aspecto", "Estado verificable"],
        [
            ["Solución", "CDC.sln con dos proyectos: CDC (aplicación) y CDC.Pruebas. Compila sin errores ni advertencias."],
            ["Pruebas", "53 pruebas automatizadas en verde: reglas, permisos, validaciones, persistencia LocalDB, MVC, ausencia de IA y credenciales, interfaz y compatibilidad con el Diseñador de Windows Forms."],
            ["Persistencia", "Modo predeterminado LocalDB (base local «CDC_Demo_Local» con datos ficticios que se conservan al cerrar). Hay respaldo en memoria si LocalDB no está disponible. Azure SQL está preparado pero no conectado (pendiente de migración y autorización)."],
            ["Identidad", "Selección de usuario ficticio solo para la demostración. No es un inicio de sesión ni un control de seguridad; el inicio de sesión está fuera del alcance actual."],
            ["IA", "Excluida. No existe ningún componente de inteligencia artificial ni integración real con Microsoft Forms."],
        ], [22, 78]);
        d.H2("1.2 Objetivos");
        d.Lista([
            "Centralizar la gestión de actividades académicas de cada grupo y el seguimiento individual del estudiante.",
            "Distribuir avisos académicos a destinatarios autorizados y registrar su lectura.",
            "Apoyar la revisión manual de respuestas de evaluaciones.",
            "Registrar hábitos de estudio y ofrecer al estudiante su historial y estadísticas.",
            "Aplicar MVC, programación orientada a objetos y una base de datos SQL Server centralizada."]);
        d.H2("1.3 Alcance");
        d.P("**Incluido:** los cinco casos de uso originales (CU-01 a CU-05) y tres ampliaciones propuestas (CU-06 a CU-08), pendientes de aprobación. **Excluido:** inicio y cierre de sesión, gestión de cuentas, inteligencia artificial, integración con Moodle o Microsoft Forms y sustitución de plataformas institucionales.");

        d.H1("2. Actores, usuarios y permisos");
        d.Tabla(["Actor", "Descripción", "Usuario ficticio de demostración"],
        [
            ["Estudiante", "Consulta sus actividades y avisos, registra hábitos y consulta su historial y estadísticas.", "Ana Rivera (demo), Luis Castillo (demo), María Herrera (demo), Carlos Pérez (demo)"],
            ["Docente", "Gestiona actividades de sus grupos, emite avisos a sus estudiantes y valida respuestas de sus evaluaciones.", "Prof. Elena Morales (demo), Prof. Ricardo Gómez (demo)"],
            ["Administrativo", "Emite avisos institucionales y consulta el catálogo de materias. No accede a calificaciones, respuestas ni hábitos.", "Patricia Núñez (demo)"],
        ], [16, 50, 34]);
        d.H2("2.1 Matriz de permisos (implementada y verificada por pruebas)");
        d.Tabla(["Operación", "Estudiante", "Docente", "Administrativo"],
        [
            ["CU-01 Publicar o editar actividad", "—", "Grupos asignados; solo actividades propias", "—"],
            ["CU-01 Consultar actividades", "Grupos matriculados", "Grupos asignados", "—"],
            ["CU-01 Actualizar avance", "Solo el propio", "—", "—"],
            ["CU-02 Enviar aviso", "—", "Estudiantes de sus grupos", "Estudiantes activos (ámbito por definir)"],
            ["CU-02 Bandeja y lectura", "Solo avisos propios", "—", "—"],
            ["CU-03 Validar respuestas", "—", "Evaluaciones propias", "—"],
            ["CU-04 Registrar y consultar hábitos", "Solo los propios", "—", "—"],
            ["CU-05 Consultar historial", "Solo el propio", "—", "—"],
            ["CU-06 Consultar materias*", "Matriculadas", "Asignadas", "Catálogo completo"],
            ["CU-07 Consultar calendario*", "Sus grupos", "Sus grupos", "—"],
            ["CU-08 Consultar estadísticas*", "Solo las propias", "—", "—"],
        ], [34, 20, 26, 20]);
        d.P("* Ampliación propuesta. «—» indica que el rol no tiene acceso: el menú no muestra el módulo y el controlador rechaza la operación aunque se invoque directamente.");
        Diagrama(d, "CU_General", "Figura 1. Diagrama general de casos de uso. Las ampliaciones propuestas se distinguen con borde discontinuo y el estereotipo «ampliación».", "2.2 Diagrama general de casos de uso", 2);
        d.Orientacion(false);

        d.H2("2.3 Pantallas comunes");
        Captura(d, "Dialogo_SeleccionUsuario", "Figura 2. Selección de usuario ficticio para la demostración. No es un inicio de sesión.");
        Captura(d, "Estudiante_inicio", "Figura 3. Ventana principal: menú lateral por rol, encabezado institucional, panel académico e indicadores del estudiante.");
        Captura(d, "Docente_inicio", "Figura 4. Panel académico del docente.");
        Captura(d, "Administrativo_inicio", "Figura 5. Panel del administrativo con menú reducido según sus permisos.");

        int figura = 6;
        foreach (var cu in ContenidoCasosUso.Todos)
        {
            d.Orientacion(false);
            d.H1($"{cu.Codigo} · {cu.Nombre}{(cu.Original ? "" : " (ampliación propuesta)")}");
            if (!cu.Original) d.Nota("AMPLIACIÓN PROPUESTA · PENDIENTE DE APROBACIÓN DOCENTE. Está implementada y probada, pero puede retirarse sin afectar a los casos originales.");
            d.Tabla(["Campo", "Contenido"],
            [
                ["Código", cu.Codigo], ["Nombre", cu.Nombre], ["Tipo", cu.Original ? "Caso de uso original" : "Ampliación propuesta"],
                ["Origen", cu.Origen], ["Descripción", cu.Descripcion], ["Objetivo", cu.Objetivo],
                ["Actores principales", cu.ActoresPrincipales], ["Actores secundarios", cu.ActoresSecundarios], ["Usuarios", cu.Usuarios],
            ], [24, 76]);
            d.H3("Responsabilidades"); d.Lista(cu.Responsabilidades);
            d.H3("Precondiciones"); d.Lista(cu.Pre);
            d.H3("Postcondiciones"); d.Lista(cu.Post);
            d.H3("Flujo normal"); d.Lista(cu.Flujo, numerada: true);
            d.H3("Flujos alternativos"); d.Lista(cu.Alternos);
            d.H3("Reglas de negocio"); d.Lista(cu.Reglas);
            d.H3("Pantallas correspondientes");
            foreach (var p in cu.Pantallas)
            {
                Captura(d, p.Captura, $"Figura {figura++}. {cu.Codigo} · {p.Explicacion}");
            }
            string n = cu.Codigo.Replace("-", "");
            Diagrama(d, $"{n}_Participantes", $"Figura {figura++}. {cu.Codigo} · Clases participantes con estereotipos de análisis («boundary», «control», «entity»).", "Diagrama de clases participantes");
            bool primera = true;
            foreach (string s in cu.Secuencias)
            {
                Diagrama(d, s, $"Figura {figura++}. {diag[s].Titulo}. Cada mensaje corresponde a una operación real del receptor; esto se verificó por reflexión al generar el diagrama.", primera ? "Diagramas de secuencia" : "");
                primera = false;
            }
            string notaDiseno = "Atributos, tipos, visibilidad y operaciones tomados del código. Las clases solo con nombre son contexto detallado en otro diagrama.";
            if (diag.ContainsKey($"{n}_Diseno_A"))
            {
                Diagrama(d, $"{n}_Diseno_A", $"Figura {figura++}. {cu.Codigo} · Diseño (a): Vista y Controlador. {notaDiseno}", "Diagrama de clases de diseño");
                Diagrama(d, $"{n}_Diseno_B", $"Figura {figura++}. {cu.Codigo} · Diseño (b): Controlador, Modelo y Persistencia. {notaDiseno}");
            }
            else
                Diagrama(d, $"{n}_Diseno", $"Figura {figura++}. {cu.Codigo} · Clases de diseño. {notaDiseno}", "Diagrama de clases de diseño");
            d.Orientacion(false);
            d.H3("Relaciones y multiplicidades");
            d.P(cu.Relaciones);
            d.P("Convenciones: la línea continua con flecha abierta indica asociación navegable con su nombre y multiplicidad; la línea discontinua indica dependencia («create», «call», «read», «use»), sin multiplicidad; la línea discontinua con triángulo indica realización de interfaz.");
            d.H3("MVC aplicado al caso");
            d.P(cu.Mvc);
            d.H3("Preguntas pendientes para la profesora");
            d.Lista(cu.Preguntas);
        }

        d.Orientacion(false);
        d.H1("Anexo A. Matriz de trazabilidad");
        d.Tabla(["CU", "Requisitos", "Pantallas", "Controlador", "Modelo", "Tablas", "Pruebas"],
        [
            ["CU-01", "RF-01, RF-02, RF-11", "ModuloActividades, FrmActividad", "ControladorActividades", "ActividadAcademica, SeguimientoActividad, Grupo", "ActividadAcademica, SeguimientoActividad, Grupo, Matricula", "8 de controlador + 2 de persistencia"],
            ["CU-02", "RF-03, RF-04, RF-11", "ModuloNotificaciones, FrmNuevoAviso", "ControladorNotificaciones", "Notificacion, NotificacionDestinatario", "Notificacion, NotificacionDestinatario", "4 de controlador + persistencia + interfaz"],
            ["CU-03", "RF-05, RF-11, RNF-04", "ModuloValidacion", "ControladorEvaluaciones", "Evaluacion, Respuesta, Calificacion", "Evaluacion, Respuesta, Calificacion", "3 de controlador + persistencia"],
            ["CU-04", "RF-06, RF-07, RF-12", "ModuloHabitos", "ControladorHabitos", "HabitoEstudio, ActividadEstudio, Materia", "HabitoEstudio, ActividadEstudio, Materia", "5 de controlador + integridad SQL + interfaz"],
            ["CU-05", "RF-08, RF-11", "ModuloHistorial", "ControladorHistorial", "RegistroHistorial", "(lectura de CU-01, CU-03 y CU-04)", "3 de controlador + interfaz"],
            ["CU-06*", "RF-12", "ModuloMaterias", "ControladorMaterias", "Materia, Grupo, FilaMateria", "Materia, Grupo, Matricula", "2"],
            ["CU-07*", "—", "ModuloCalendario", "ControladorCalendario", "EventoCalendario", "(lectura de ActividadAcademica)", "2"],
            ["CU-08*", "—", "ModuloEstadisticas", "ControladorEstadisticas", "ResumenEstadisticas, EstadisticaMateria", "(lectura de HabitoEstudio)", "2"],
        ], [8, 13, 17, 16, 17, 17, 12]);
        d.P("Los identificadores RF corresponden a 03_REQUISITOS.md. * Ampliación propuesta. La matriz completa en texto está en 04_Documentacion_Final/06_MATRIZ_TRAZABILIDAD.md.");

        d.H1("Anexo B. Pendientes y preguntas generales");
        d.Lista([
            "Confirmar la consigna y la rúbrica oficial: la carpeta 01_Material_Profesora está vacía y este documento usa los requisitos académicos confirmados en el proyecto.",
            "Exportar el resultado completo de la inspección de Azure SQL (00_Inspeccion_Esquema.sql) y aplicar la migración aditiva primero en una copia (PLAN_MIGRACION, etapas M0 a M6).",
            "Definir el uso de la tabla IncidenciaNotificacion.",
            "Confirmar los proyectos originales de CU-01 y CU-05 para ajustar las implementaciones nuevas.",
            "Completar la lista de integrantes y los datos de la portada.",
            "Inicio de sesión, cuentas y permisos por principal SQL quedan para una fase posterior (fuera del alcance actual)."]);
        d.Guardar(ruta);
    }

    // ---------------------------------------------------------------- arquitectura 4+1
    private static void Arquitectura(string ruta)
    {
        var d = new Docx("CDC · Arquitectura 4+1");
        Portada(d, "Documentación de arquitectura · Modelo de vistas 4+1", "Caso de uso seleccionado: CU-02.1 Enviar un aviso académico");

        d.H1("1. Nombre del sistema, organización y actividad");
        d.Tabla(["Elemento", "Descripción"],
        [
            ["Sistema", "Campus Digital Companion (CDC)."],
            ["Organización", "Universidad Tecnológica de Panamá · Facultad de Ingeniería de Sistemas Computacionales (contexto académico del curso Ingeniería de Software II)."],
            ["Actividad", "Apoyo a la actividad académica: actividades de grupo, avisos, revisión de evaluaciones, hábitos de estudio e historial del estudiante."],
            ["Tecnología", "C#, .NET 10, Windows Forms, Microsoft.Data.SqlClient 7.1.2, SQL Server LocalDB (demostración) y Azure SQL Database (objetivo)."],
        ], [22, 78]);
        d.Nota("Fuente: no se encontró la consigna oficial completa de la profesora (la carpeta 01_Material_Profesora está vacía). Las secciones siguen la estructura solicitada en las instrucciones del curso: escenarios, procesos, lógica, desarrollo, física, prototipo, conclusiones, aprendizajes, dificultades y bibliografía.");

        d.H1("2. Vista de escenarios (+1)");
        d.P("Los escenarios unen las cuatro vistas. El escenario detallado es **CU-02.1 Enviar un aviso académico**: es el caso que la profesora ya revisó en el proyecto original y recorre todas las capas (vista de envío, controlador con reglas de ámbito, modelo con validaciones y persistencia transaccional).");
        Diagrama(d, "CU_General", "Figura 1. Diagrama general de casos de uso.");
        d.Orientacion(false);
        d.H2("Escenario CU-02.1");
        d.Lista(ContenidoCasosUso.Todos[1].Flujo.Take(5), numerada: true);

        d.H1("3. Vista de procesos");
        d.P("CDC se ejecuta como un único proceso de escritorio. Las operaciones de datos son asíncronas (async/await), de modo que la interfaz no se bloquea mientras se consulta la base. El envío de un aviso es una transacción: el aviso y todos sus destinatarios se guardan juntos o no se guarda nada.");
        Diagrama(d, "CU02_Secuencia_Enviar", "Figura 2. Secuencia del envío de un aviso con sus flujos alternativos (fragmento alt).", "3.1 Diagrama de secuencia · CU-02.1", 2);
        Diagrama(d, "Procesos_Comunicacion_CU02", "Figura 3. Comunicación entre objetos para el mismo escenario, con mensajes numerados.", "3.2 Diagrama de comunicación · CU-02.1", 2);
        d.Orientacion(false);

        d.H1("4. Vista lógica");
        d.P("La aplicación se organiza en paquetes que corresponden a MVC: Vista (formularios), Controlador (casos de uso y reglas de ámbito), Modelo (entidades con atributos privados y operaciones públicas) y Datos (contratos de repositorio con implementaciones SQL y de demostración). Los controladores solo dependen de interfaces; la raíz de composición (ContenedorAplicacion) elige la implementación según cdc.config.json.");
        Diagrama(d, "Logica_Paquetes", "Figura 4. Paquetes del proyecto CDC y sus dependencias.", "4.1 Diagrama de paquetes", 2);
        Diagrama(d, "Logica_Modelo", "Figura 5. Modelo del dominio con atributos, operaciones, asociaciones nombradas y multiplicidades.", "4.2 Diagrama de clases", 2);
        Diagrama(d, "CU02_Diseno_A", "Figura 6a. Clases de diseño del escenario seleccionado (CU-02): Vista y Controlador.");
        Diagrama(d, "CU02_Diseno_B", "Figura 6b. Clases de diseño del escenario seleccionado (CU-02): Modelo y Persistencia.");
        Diagrama(d, "Logica_Persistencia", "Figura 7. Realización de los contratos de persistencia: SQL (LocalDB o Azure) y demostración en memoria.");
        d.Orientacion(false);

        d.H1("5. Vista de desarrollo");
        d.P("La solución CDC.sln contiene el proyecto **CDC** (WinExe, carpetas Modelo, Vista, Controlador, Datos, Estilos y Recursos) y **CDC.Pruebas**. Los diagramas y estos documentos se generan con la herramienta herramientas/CDC.Documentacion, que no forma parte de la aplicación entregable. La única dependencia externa es Microsoft.Data.SqlClient 7.1.2, la misma versión que usaban CU-02 y CU-03.");
        Diagrama(d, "Desarrollo_Componentes", "Figura 8. Componentes. La bola indica la interfaz provista y el zócalo la requerida: los repositorios proveen IRepositorio* y el Controlador los requiere.");
        d.Orientacion(false);

        d.H1("6. Vista física");
        d.P("Se diferencian el despliegue **actual**, que se usará en la demostración y se probó en un solo equipo con LocalDB, y el despliegue **objetivo** con Azure SQL. El objetivo está preparado en el código, pero no se ha ejecutado: requiere aplicar la migración aditiva y la autorización del equipo. No se crearon recursos en Azure.");
        Diagrama(d, "Fisica_Despliegue_Demostracion", "Figura 9. Despliegue actual de demostración.");
        Diagrama(d, "Fisica_Despliegue_Objetivo", "Figura 10. Despliegue objetivo con Azure SQL (pendiente).");
        d.Orientacion(false);

        d.H1("7. Prototipo del caso de uso seleccionado");
        Captura(d, "Docente_notificaciones", "Figura 11. CU-02 · Avisos enviados del docente.");
        Captura(d, "Dialogo_NuevoAviso", "Figura 12. CU-02.1 · Formulario de envío.");
        Captura(d, "Estudiante_notificaciones", "Figura 13. CU-02.2 · Bandeja del estudiante.");

        d.H1("8. Conclusiones");
        d.Lista([
            "La separación MVC con contratos de repositorio permitió integrar cinco módulos desarrollados por separado sin cambiar las vistas al pasar de datos en memoria a SQL Server.",
            "Las reglas de rol y ámbito deben vivir en los controladores y no solo en el menú: así se impiden accesos indebidos aunque una operación se invoque directamente, como lo comprueban las pruebas.",
            "Generar los diagramas a partir del código mantiene la coherencia entre documentación e implementación y evita clases u operaciones inexistentes."], true);
        d.H1("9. Aprendizajes");
        d.Lista([
            "Diseñar entidades con atributos privados y operaciones que protegen sus invariantes (por ejemplo, estados y fechas de un aviso).",
            "Planificar migraciones aditivas con respaldo y reversión antes de modificar una base compartida en la nube.",
            "Automatizar pruebas que cubren reglas, persistencia e interfaz para refactorizar con seguridad."], true);
        d.H1("10. Dificultades y soluciones");
        d.Tabla(["Dificultad", "Solución aplicada"],
        [
            ["Tres esquemas distintos de Estudiante entre módulos.", "Forma canónica Usuario + Estudiante de CU-02 y correspondencias documentadas (D-17)."],
            ["CU-03 incluía análisis de similitud y sugerencias.", "Se excluyeron la IA y sus columnas; se conservó la revisión manual (D-04, D-18)."],
            ["Esquema de Azure no exportado por completo.", "Base local LocalDB con los mismos contratos, migración aditiva probada y reversión; Azure queda preparado sin modificarse."],
            ["CU-01 y CU-05 sin proyectos originales.", "Implementación nueva basada en las especificaciones, señalada como tal."],
            ["Credencial de respaldo expuesta en la entrega original de CU-02.", "Sin credenciales en el código: LocalDB usa autenticación de Windows y Azure toma la cadena de una variable de entorno."],
        ], [40, 60]);
        d.H1("11. Bibliografía");
        d.Lista([
            "Kruchten, P. (1995). Architectural Blueprints — The “4+1” View Model of Software Architecture. IEEE Software, 12(6), 42–50.",
            "Object Management Group. (2017). OMG Unified Modeling Language (UML), versión 2.5.1.",
            "Larman, C. (2004). Applying UML and Patterns (3.ª ed.). Prentice Hall.",
            "Microsoft. Documentación de Windows Forms para .NET. https://learn.microsoft.com/dotnet/desktop/winforms/",
            "Microsoft. Microsoft.Data.SqlClient y SQL Server Express LocalDB. https://learn.microsoft.com/sql/"]);
        d.Guardar(ruta);
    }
}
