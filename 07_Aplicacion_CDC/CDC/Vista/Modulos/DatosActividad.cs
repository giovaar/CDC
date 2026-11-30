using CDC.Modelo;

namespace CDC.Vista.Modulos;

/// <summary>Datos capturados por FrmActividad y entregados al módulo de actividades.</summary>
public sealed record DatosActividad(int IdGrupo, string Titulo, string Descripcion, TipoActividad Tipo, DateTime Entrega);
