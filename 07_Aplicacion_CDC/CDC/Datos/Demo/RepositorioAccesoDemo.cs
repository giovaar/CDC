using CDC.Datos.Contratos;

namespace CDC.Datos.Demo;

internal sealed class RepositorioAccesoDemo : IRepositorioAcceso
{
    private readonly Dictionary<int, CredencialAcceso> cuentas = [];
    private readonly object sincronizacion = new();

    public Task<CredencialAcceso?> ObtenerAsync(string identificador)
    {
        lock (sincronizacion)
            return Task.FromResult(cuentas.Values.SingleOrDefault(c => c.Alias == identificador || c.Correo == identificador));
    }

    public Task<bool> CrearAsync(CredencialAcceso entrada)
    {
        lock (sincronizacion)
        {
            if (cuentas.Values.Any(c => c.Alias == entrada.Alias || c.Correo == entrada.Correo))
                return Task.FromResult(false);
            return Task.FromResult(cuentas.TryAdd(entrada.IdUsuario, entrada));
        }
    }

    public Task<bool> ActualizarIntentosAsync(CredencialAcceso anterior, int fallos, DateTimeOffset? bloqueoHasta) =>
        Reemplazar(anterior, anterior with { Fallos = fallos, BloqueoHasta = bloqueoHasta, Version = anterior.Version + 1 });

    public Task<bool> ActivarAsync(CredencialAcceso anterior, byte[] salt, byte[] hash, int iteraciones) =>
        Reemplazar(anterior, anterior with
        {
            Salt = salt, Hash = hash, Iteraciones = iteraciones, Invitacion = null,
            Fallos = 0, BloqueoHasta = null, Version = anterior.Version + 1
        });

    private Task<bool> Reemplazar(CredencialAcceso anterior, CredencialAcceso nuevo)
    {
        lock (sincronizacion)
        {
            if (!cuentas.TryGetValue(anterior.IdUsuario, out var actual) || actual.Version != anterior.Version)
                return Task.FromResult(false);
            cuentas[anterior.IdUsuario] = nuevo;
            return Task.FromResult(true);
        }
    }
}
