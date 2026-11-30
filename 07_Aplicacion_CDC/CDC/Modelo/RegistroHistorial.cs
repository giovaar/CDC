namespace CDC.Modelo;

/// <summary>Entrada de solo lectura del historial de actividades (CU-05, implementación nueva).</summary>
public sealed record RegistroHistorial(DateTime Fecha, string Tipo, string Materia, string Descripcion, string Estado);
