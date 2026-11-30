using CDC.Modelo;

namespace CDC.Vista;

/// <summary>Definición de un módulo navegable del menú lateral y de los roles que lo ven.</summary>
public sealed record DefinicionModulo(string Clave, string Texto, string Icono, Rol[] Roles, bool Ampliacion,
                                      Func<ModuloBase> Crear);
