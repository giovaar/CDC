using System.Security.Cryptography;

namespace CDC.Modelo;

internal static class ProteccionClaves
{
    internal const int Iteraciones = 600_000;
    internal const int LongitudMinima = 12;
    private const int LongitudMinimaDemostracion = 6;
    internal const int LongitudMaxima = 128;
    private static readonly byte[] SaltSimulado = RandomNumberGenerator.GetBytes(16);
    private static readonly byte[] HashSimulado = RandomNumberGenerator.GetBytes(32);

    internal static int Minimo(bool demostracionLocal) => demostracionLocal ? LongitudMinimaDemostracion : LongitudMinima;

    internal static bool FormatoValido(string clave, bool demostracionLocal = false) =>
        clave.Length >= Minimo(demostracionLocal) && clave.Length <= LongitudMaxima &&
        !string.IsNullOrWhiteSpace(clave);

    internal static (byte[] Salt, byte[] Hash) Crear(string clave)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        return (salt, Derivar(clave, salt, Iteraciones));
    }

    internal static bool Verificar(string clave, byte[]? salt, byte[]? hash, int iteraciones)
    {
        bool disponible = salt is { Length: 16 } && hash is { Length: 32 } && iteraciones is >= Iteraciones and <= 2_000_000;
        var calculado = Derivar(clave, disponible ? salt! : SaltSimulado, disponible ? iteraciones : Iteraciones);
        try
        {
            bool coincide = CryptographicOperations.FixedTimeEquals(calculado, disponible ? hash! : HashSimulado);
            return disponible && coincide;
        }
        finally { CryptographicOperations.ZeroMemory(calculado); }
    }

    internal static byte[]? HuellaInvitacion(string codigo)
    {
        codigo = codigo.Trim();
        if (codigo.Length != 32 || !codigo.All(Uri.IsHexDigit)) return null;
        byte[] token = Convert.FromHexString(codigo);
        try { return SHA256.HashData(token); }
        finally { CryptographicOperations.ZeroMemory(token); }
    }

    private static byte[] Derivar(string clave, byte[] salt, int iteraciones) =>
        Rfc2898DeriveBytes.Pbkdf2(clave, salt, iteraciones, HashAlgorithmName.SHA256, 32);
}
