namespace CDC.Estilos;

/// <summary>
/// Mensajes uniformes al usuario y tratamiento de errores de las vistas. Las excepciones técnicas
/// no se muestran: se registran (tipo, sin datos personales) y se informa con un texto claro.
/// </summary>
public static class Mensajes
{
    public static void Exito(string texto)
    {
        if (Interceptor is not null) { Interceptor("exito", texto); return; }
        MessageBox.Show(texto, "CDC", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static void Advertencia(string texto)
    {
        if (Interceptor is not null) { Interceptor("advertencia", texto); return; }
        MessageBox.Show(texto, "Revise la información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static void Error(string texto)
    {
        if (Interceptor is not null) { Interceptor("error", texto); return; }
        MessageBox.Show(texto, "No se pudo completar la operación", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static bool Confirmar(string texto)
    {
        if (Interceptor is not null) { Interceptor("confirmar", texto); return true; }
        return MessageBox.Show(texto, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }

    /// <summary>Permite a las pruebas automatizadas sustituir los cuadros de diálogo.</summary>
    public static Action<string, string>? Interceptor { get; set; }

    /// <summary>Ejecuta una acción de la vista traduciendo las excepciones a mensajes de usuario.</summary>
    public static async Task<bool> EjecutarAsync(Func<Task> accion)
    {
        try
        {
            await accion();
            return true;
        }
        catch (ArgumentException ex) { Mostrar("advertencia", ex.Message); }
        catch (UnauthorizedAccessException ex) { Mostrar("error", "Acceso denegado. " + ex.Message); }
        catch (InvalidOperationException ex) { Mostrar("advertencia", ex.Message); }
        catch (Exception ex)
        {
            Registrar(ex);
            Mostrar("error", "Ocurrió un error inesperado. Intente nuevamente; si persiste, consulte el registro de CDC.");
        }
        return false;
    }

    private static void Mostrar(string tipo, string texto)
    {
        if (tipo == "error") Error(texto); else Advertencia(texto);
    }

    public static void Registrar(Exception ex)
    {
        try
        {
            string carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CDC");
            Directory.CreateDirectory(carpeta);
            File.AppendAllText(Path.Combine(carpeta, "registro.log"),
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {ex.GetType().Name}{Environment.NewLine}");
        }
        catch (IOException) { /* el registro nunca debe interrumpir la aplicación */ }
        catch (UnauthorizedAccessException) { }
    }
}
