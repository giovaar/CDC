using System.Text.RegularExpressions;

namespace CDC.Pruebas;

/// <summary>Revisión estática del código fuente: MVC, ausencia de IA y de credenciales.</summary>
internal static class PruebasCalidad
{
    private static string RaizProyecto()
    {
        string raiz = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(raiz, "CDC.sln"))) raiz = Path.GetDirectoryName(raiz) ?? throw new FalloPrueba("No se encontró CDC.sln");
        return Path.Combine(raiz, "CDC");
    }

    private static IEnumerable<(string Archivo, string Codigo)> Fuentes(string carpeta) =>
        Directory.GetFiles(Path.Combine(RaizProyecto(), carpeta), "*.cs", SearchOption.AllDirectories)
            .Select(f => (Path.GetFileName(f), QuitarComentarios(File.ReadAllText(f))));

    private static string QuitarComentarios(string codigo) =>
        Regex.Replace(codigo, @"//.*?$|/\*.*?\*/", "", RegexOptions.Multiline | RegexOptions.Singleline);

    private static void SinTerminos(string carpeta, string[] prohibidos, string regla)
    {
        foreach (var (archivo, codigo) in Fuentes(carpeta))
            foreach (string t in prohibidos)
                Afirmar.Verdadero(!Regex.IsMatch(codigo, $@"\b{Regex.Escape(t)}\b"), $"{carpeta}/{archivo} usa «{t}» ({regla})");
    }

    public static void Registrar(Ejecutor e)
    {
        e.Agregar("Separación MVC", "Modelo independiente de Vista, Controlador, Datos y WinForms", () =>
        {
            SinTerminos("Modelo", ["CDC.Vista", "CDC.Controlador", "CDC.Datos", "MessageBox", "Form", "Control", "DataGridView", "SqlConnection"], "el modelo es puro");
            return Task.CompletedTask;
        });
        e.Agregar("Separación MVC", "Controladores sin vistas, sin SQL y sin persistencia concreta", () =>
        {
            SinTerminos("Controlador", ["CDC.Vista", "CDC.Datos.Demo", "CDC.Datos.Sql", "MessageBox", "Form", "DataGridView", "SqlConnection", "SqlCommand"],
                        "los controladores dependen solo de contratos");
            return Task.CompletedTask;
        });
        e.Agregar("Separación MVC", "Las vistas no acceden a repositorios ni a SQL", () =>
        {
            SinTerminos("Vista", ["CDC.Datos", "SqlConnection", "SqlCommand", "IRepositorioCatalogo", "IRepositorioActividades",
                                  "IRepositorioNotificaciones", "IRepositorioEvaluaciones", "IRepositorioHabitos"], "la vista usa controladores");
            return Task.CompletedTask;
        });
        e.Agregar("Calidad", "Sin componentes de inteligencia artificial", () =>
        {
            foreach (string carpeta in new[] { "Modelo", "Controlador", "Datos", "Vista" })
                SinTerminos(carpeta, ["ServicioIA", "SugerenciaIA", "sugerenciaIA", "ResultadoAnalisis", "Similitud", "similitud", "OpenAI", "Anthropic"],
                            "IA excluida (D-04)");
            foreach (string sql in Directory.GetFiles(Path.Combine(RaizProyecto(), "Datos", "Scripts"), "*.sql"))
                Afirmar.Verdadero(!File.ReadAllText(sql).Contains("sugerenciaIA", StringComparison.OrdinalIgnoreCase), $"{Path.GetFileName(sql)} sin columnas de IA");
            return Task.CompletedTask;
        });
        e.Agregar("Calidad", "Sin credenciales en código, scripts ni configuración", () =>
        {
            var archivos = Directory.GetFiles(RaizProyecto(), "*.*", SearchOption.AllDirectories)
                .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}") &&
                            !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") &&
                            (f.EndsWith(".cs") || f.EndsWith(".sql") || f.EndsWith(".json") || f.EndsWith(".config")));
            foreach (string f in archivos)
            {
                string t = File.ReadAllText(f);
                Afirmar.Verdadero(!Regex.IsMatch(t, @"(Password|Pwd)\s*=\s*[^;""\s{]", RegexOptions.IgnoreCase), $"{Path.GetFileName(f)} contiene una contraseña");
                Afirmar.Verdadero(!Regex.IsMatch(t, @"User\s*ID\s*=", RegexOptions.IgnoreCase), $"{Path.GetFileName(f)} contiene un usuario SQL");
            }
            return Task.CompletedTask;
        });
    }
}
