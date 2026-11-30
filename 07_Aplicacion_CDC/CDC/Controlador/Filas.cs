using CDC.Modelo;

namespace CDC.Controlador;

// Proyecciones de lectura que los controladores entregan a las vistas. No contienen reglas.

public sealed record FilaActividad(int IdActividad, int IdGrupo, string Materia, string Grupo, string Titulo,
                                   string Descripcion, TipoActividad Tipo, DateTime FechaEntrega,
                                   string Estado, bool Vencida, bool EsPropia);

public sealed record FilaSeguimiento(string Estudiante, string Codigo, string Estado, DateTime Actualizado);

public sealed record FilaAviso(int IdAsignacion, string Titulo, string Mensaje, TipoAviso Tipo,
                               DateTime Fecha, string Estado, bool Leida);

public sealed record FilaHabito(int IdHabito, DateTime Fecha, string Materia, string Actividad, string Horario,
                                int Minutos, string Tema, string Modalidad);

public sealed record FilaMateria(string Codigo, string Materia, int Creditos, string Grupo, string Periodo,
                                 string Docente, string Horario, int Estudiantes);

public sealed record EventoCalendario(DateTime Fecha, string Materia, string Titulo, TipoActividad Tipo);

public sealed record EstadisticaMateria(string Materia, int Sesiones, int Minutos);

public sealed record ResumenEstadisticas(int Sesiones, int MinutosTotales, decimal PromedioMinutos,
                                         string MateriaPrincipal, string ModalidadFrecuente,
                                         IReadOnlyList<EstadisticaMateria> PorMateria);

public sealed record ResumenInicio(int ActividadesPendientes, int AvisosSinLeer, int MinutosSemana,
                                   int RespuestasPorValidar, int AvisosEnviados,
                                   IReadOnlyList<FilaActividad> Proximas);
