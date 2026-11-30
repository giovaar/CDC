namespace CDC.Datos.Contratos;

internal sealed record CredencialAcceso(int IdUsuario, string Alias, string Correo,
    byte[]? Salt, byte[]? Hash, int Iteraciones, byte[]? Invitacion,
    int Fallos, DateTimeOffset? BloqueoHasta, long Version);

internal interface IRepositorioAcceso
{
    Task<CredencialAcceso?> ObtenerAsync(string identificador);
    Task<bool> CrearAsync(CredencialAcceso entrada);
    Task<bool> ActualizarIntentosAsync(CredencialAcceso anterior, int fallos, DateTimeOffset? bloqueoHasta);
    Task<bool> ActivarAsync(CredencialAcceso anterior, byte[] salt, byte[] hash, int iteraciones);
}
