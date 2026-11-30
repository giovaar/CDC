using CDC.Modelo;

namespace CDC.Vista.Modulos;

/// <summary>Fila de presentación de una respuesta en la tabla de ModuloValidacion (sin reglas).</summary>
public sealed record FilaRespuesta(Respuesta Origen, string Estudiante, string Estado, string Nota, DateTime Enviada);
