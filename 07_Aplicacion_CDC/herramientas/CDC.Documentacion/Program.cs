using CDC.Documentacion;

var cultura = new System.Globalization.CultureInfo("es-PA");
System.Globalization.CultureInfo.DefaultThreadCurrentCulture = cultura;
Thread.CurrentThread.CurrentCulture = cultura;

// Uso: dotnet run --project herramientas/CDC.Documentacion -- <carpeta raíz del proyecto CDC> <carpeta de capturas>
string raiz = args.Length > 0 ? args[0] : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", ".."));
string capturas = args.Length > 1 ? args[1] : Path.Combine(raiz, "08_Sustentacion", "capturas");
string carpetaUml = Path.Combine(raiz, "05_Diagramas_UML");
var diagramas = Diagramas.GenerarTodos(carpetaUml);
Console.WriteLine($"Diagramas generados: {diagramas.Count} en {carpetaUml}");
foreach (var d in diagramas) Console.WriteLine($"  {d.Clave,-36} {d.Ancho}x{d.Alto}");
if (args.Contains("--solo-diagramas")) return;
Documentos.Generar(raiz, capturas, diagramas);
