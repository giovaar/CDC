using System.Reflection;
using System.Text.RegularExpressions;
using CDC.Vista;
using CDC.Vista.Modulos;

namespace CDC.Pruebas;

/// <summary>
/// Compatibilidad con el Diseñador de Windows Forms (comprobación estática y por reflexión; no abre
/// Visual Studio). Verifica las condiciones que el diseñador necesita para cargar cada pantalla.
/// </summary>
internal static class PruebasDisenador
{
    private static readonly (Type Tipo, string Archivo)[] Pantallas =
    [
        (typeof(FrmPrincipal), @"Vista\FrmPrincipal"),
        (typeof(FrmSeleccionUsuario), @"Vista\FrmSeleccionUsuario"),
        (typeof(FrmInicioSesion), @"Vista\FrmInicioSesion"),
        (typeof(FrmRegistroEstudiante), @"Vista\FrmRegistroEstudiante"),
        (typeof(ModuloBase), @"Vista\ModuloBase"),
        (typeof(ModuloInicio), @"Vista\Modulos\ModuloInicio"),
        (typeof(ModuloActividades), @"Vista\Modulos\ModuloActividades"),
        (typeof(FrmActividad), @"Vista\Modulos\FrmActividad"),
        (typeof(ModuloNotificaciones), @"Vista\Modulos\ModuloNotificaciones"),
        (typeof(FrmNuevoAviso), @"Vista\Modulos\FrmNuevoAviso"),
        (typeof(ModuloValidacion), @"Vista\Modulos\ModuloValidacion"),
        (typeof(ModuloHabitos), @"Vista\Modulos\ModuloHabitos"),
        (typeof(ModuloHistorial), @"Vista\Modulos\ModuloHistorial"),
        (typeof(ModuloMaterias), @"Vista\Modulos\ModuloMaterias"),
        (typeof(ModuloCalendario), @"Vista\Modulos\ModuloCalendario"),
        (typeof(ModuloEstadisticas), @"Vista\Modulos\ModuloEstadisticas"),
    ];

    // Formas de instrucción que el serializador CodeDOM del diseñador sabe leer y volver a escribir.
    private static readonly Regex[] Permitidas =
    [
        new(@"^//"),
        new(@"^this\.\w+ = new [\w\.]+\(\);$"),
        new(@"^System\.Windows\.Forms\.DataGridViewCellStyle \w+ = new System\.Windows\.Forms\.DataGridViewCellStyle\(\);$"),
        new(@"^(this\.)?[\w\.]+ = .+;$"),
        new(@"^this(\.\w+)?\.Controls\.Add\(this\.\w+(, \d+, \d+)?\);$"),
        new(@"^this(\.\w+)?\.(SuspendLayout|PerformLayout)\(\);$"),
        new(@"^this(\.\w+)?\.ResumeLayout\(false\);$"),
        new(@"^\(\(System\.ComponentModel\.ISupportInitialize\)\(this\.\w+\)\)\.(BeginInit|EndInit)\(\);$"),
        new(@"^this(\.\w+)?\.\w+ \+= new [\w\.]+\(this\.\w+\);$"),
        new(@"^this\.\w+\.(ColumnStyles|RowStyles)\.Add\(new System\.Windows\.Forms\.(ColumnStyle|RowStyle)\(.*\)\);$"),
        new(@"^this\.\w+\.(Columns|Items)\.AddRange\(new [\w\.]+\[\] \{$"),
        new(@"^(this\.\w+|""[^""]*""),?$"),
        new(@"^(this\.\w+|""[^""]*"")\}\);$"),
    ];

    private static string Raiz()
    {
        string raiz = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(raiz, "CDC.sln"))) raiz = Path.GetDirectoryName(raiz) ?? throw new FalloPrueba("No se encontró CDC.sln");
        return Path.Combine(raiz, "CDC");
    }

    public static void Registrar(Ejecutor e)
    {
        e.Agregar("Diseñador visual", "Cada pantalla tiene su .Designer.cs y .resx, y es la primera clase de su archivo", () =>
        {
            foreach (var (tipo, archivo) in Pantallas)
            {
                string baseRuta = Path.Combine(Raiz(), archivo);
                Afirmar.Verdadero(File.Exists(baseRuta + ".Designer.cs"), $"{tipo.Name}: falta .Designer.cs");
                Afirmar.Verdadero(File.Exists(baseRuta + ".resx"), $"{tipo.Name}: falta .resx");
                string codigo = File.ReadAllText(baseRuta + ".cs");
                var primera = Regex.Match(codigo, @"\b(class|record)\s+(\w+)");
                Afirmar.Igual(tipo.Name, primera.Groups[2].Value, $"Primera clase de {archivo}.cs");
                Afirmar.Verdadero(tipo.GetMethod("InitializeComponent", BindingFlags.NonPublic | BindingFlags.Instance) is not null,
                                  $"{tipo.Name}: sin InitializeComponent");
            }
            return Task.CompletedTask;
        });

        e.Agregar("Diseñador visual", "La clase base de cada pantalla es instanciable sin parámetros", () =>
        {
            foreach (var (tipo, _) in Pantallas)
            {
                var b = tipo.BaseType!;
                Afirmar.Verdadero(!b.IsAbstract && b.GetConstructor(Type.EmptyTypes) is not null, $"{tipo.Name}: base {b.Name} no instanciable");
                if (typeof(Form).IsAssignableFrom(tipo))
                    Afirmar.Verdadero(tipo.GetConstructor(Type.EmptyTypes) is not null, $"{tipo.Name}: falta el constructor sin parámetros");
            }
            return Task.CompletedTask;
        });

        e.Agregar("Diseñador visual", "InitializeComponent solo usa instrucciones serializables y valores literales", () =>
        {
            foreach (var (tipo, archivo) in Pantallas)
            {
                string texto = File.ReadAllText(Path.Combine(Raiz(), archivo + ".Designer.cs"));
                var cuerpo = Regex.Match(texto, @"private void InitializeComponent\(\)\s*\{(.*?)\n        \}", RegexOptions.Singleline).Groups[1].Value;
                Afirmar.Verdadero(cuerpo.Length > 200, $"{tipo.Name}: InitializeComponent vacío");
                foreach (string linea in cuerpo.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0))
                {
                    Afirmar.Verdadero(Permitidas.Any(r => r.IsMatch(linea)), $"{tipo.Name}: instrucción no serializable «{linea}»");
                    Afirmar.Verdadero(!Regex.IsMatch(linea, @"\b(Tema|Diseno|app|Mensajes|Controlador\w*)\."), $"{tipo.Name}: depende de ejecución «{linea}»");
                }
            }
            return Task.CompletedTask;
        });

        e.Agregar("Diseñador visual", "Los controles propios usados en el diseñador son públicos y sin parámetros", () =>
        {
            var usados = Pantallas.SelectMany(p => Regex.Matches(File.ReadAllText(Path.Combine(Raiz(), p.Archivo + ".Designer.cs")),
                                                                  @"new (CDC\.[\w\.]+)\(\)").Select(m => m.Groups[1].Value)).Distinct().ToList();
            Afirmar.Verdadero(usados.Count >= 6, "Controles propios detectados");
            foreach (string nombre in usados)
            {
                var t = typeof(ModuloBase).Assembly.GetType(nombre) ?? throw new FalloPrueba($"Tipo inexistente {nombre}");
                Afirmar.Verdadero(t.IsPublic && t.GetConstructor(Type.EmptyTypes) is not null, $"{nombre} no utilizable en el diseñador");
            }
            return Task.CompletedTask;
        });

        e.Agregar("Diseñador visual", "Cada pantalla construida en el diseñador muestra controles reales", () =>
        {
            foreach (var (tipo, _) in Pantallas.Where(p => typeof(ModuloBase).IsAssignableFrom(p.Tipo) && p.Tipo != typeof(ModuloBase)))
            {
                var instancia = (ModuloBase)Activator.CreateInstance(typeof(ModuloBase))!;
                instancia.Dispose();
            }
            foreach (var tipo in new[] { typeof(FrmPrincipal), typeof(FrmSeleccionUsuario), typeof(FrmInicioSesion), typeof(FrmRegistroEstudiante), typeof(FrmActividad), typeof(FrmNuevoAviso) })
            {
                using var f = (Form)Activator.CreateInstance(tipo)!;   // constructor que usa el diseñador
                int total = Contar(f);
                Afirmar.Verdadero(total >= 8, $"{tipo.Name}: solo {total} controles en InitializeComponent");
            }
            return Task.CompletedTask;
        });
    }

    internal static int Contar(Control c) => c.Controls.Count + c.Controls.Cast<Control>().Sum(Contar);

    /// <summary>Usada por las pruebas de interfaz: el contenido del módulo debe tener controles visibles.</summary>
    internal static void ExigirContenido(ModuloBase modulo, string clave)
    {
        var contenido = modulo.Controls.Cast<Control>().First(c => c.Name == "Contenido");
        int visibles = contenido.Controls.Cast<Control>().Count(c => c.Visible);
        Afirmar.Verdadero(visibles > 0 && Contar(contenido) >= 4, $"{clave}: el contenido del módulo está vacío");
    }
}
