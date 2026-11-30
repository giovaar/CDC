namespace CDC.Pruebas;

/// <summary>Marco mínimo de pruebas (sin paquetes externos).</summary>
internal static class Afirmar
{
    public static void Verdadero(bool condicion, string mensaje)
    {
        if (!condicion) throw new FalloPrueba(mensaje);
    }

    public static void Igual<T>(T esperado, T obtenido, string contexto)
    {
        if (!EqualityComparer<T>.Default.Equals(esperado, obtenido))
            throw new FalloPrueba($"{contexto}: se esperaba «{esperado}» y se obtuvo «{obtenido}».");
    }

    public static async Task<TEx> LanzaAsync<TEx>(Func<Task> accion, string contexto) where TEx : Exception
    {
        try { await accion(); }
        catch (TEx ex) { return ex; }
        catch (Exception ex) { throw new FalloPrueba($"{contexto}: se esperaba {typeof(TEx).Name} y se obtuvo {ex.GetType().Name} ({ex.Message})."); }
        throw new FalloPrueba($"{contexto}: se esperaba {typeof(TEx).Name} y no se lanzó ninguna excepción.");
    }

    public static TEx Lanza<TEx>(Action accion, string contexto) where TEx : Exception =>
        LanzaAsync<TEx>(() => { accion(); return Task.CompletedTask; }, contexto).GetAwaiter().GetResult();
}

internal sealed class FalloPrueba(string mensaje) : Exception(mensaje);

/// <summary>Reloj fijo para resultados deterministas.</summary>
internal sealed class RelojFijo(DateTime local) : TimeProvider
{
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    public override DateTimeOffset GetUtcNow() => new(DateTime.SpecifyKind(local, DateTimeKind.Utc));
}

internal sealed class Ejecutor
{
    private readonly List<(string Grupo, string Nombre, Func<Task> Prueba)> pruebas = [];

    public void Agregar(string grupo, string nombre, Func<Task> prueba) => pruebas.Add((grupo, nombre, prueba));

    public async Task<(int Ok, int Fallos)> EjecutarAsync()
    {
        int ok = 0, fallos = 0;
        string? grupoActual = null;
        foreach (var (grupo, nombre, prueba) in pruebas)
        {
            if (grupo != grupoActual) { Console.WriteLine($"\n[{grupo}]"); grupoActual = grupo; }
            try
            {
                await prueba();
                ok++;
                Console.WriteLine($"  OK    {nombre}");
            }
            catch (Exception ex)
            {
                fallos++;
                Console.WriteLine($"  FALLO {nombre}\n        {ex.GetType().Name}: {ex.Message}");
            }
        }
        return (ok, fallos);
    }
}
