using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Reflection;
using System.Text;

namespace CDC.Documentacion;

// ============================================================================================
//  Modelo y dibujo de diagramas UML. Las clases se leen por reflexión del ensamblado CDC, de
//  modo que nombres, atributos, tipos, visibilidad y operaciones coinciden con el código.
// ============================================================================================

public enum TipoRelacion { Asociacion, Dependencia, Realizacion, Generalizacion, Composicion }
public enum Detalle { Participantes, Diseno }

public sealed record Relacion(Type Origen, Type Destino, TipoRelacion Tipo, string Nombre = "",
                              string MultOrigen = "", string MultDestino = "");

public sealed class DiagramaClases(string titulo)
{
    public string Titulo { get; } = titulo;
    public List<(Type Tipo, int Col, int Fila, bool Compacta)> Clases { get; } = [];
    public List<Relacion> Relaciones { get; } = [];
    /// <summary>Clase con atributos y operaciones (en el diagrama de diseño).</summary>
    public DiagramaClases Clase(Type t, int col, int fila) { Clases.Add((t, col, fila, false)); return this; }
    /// <summary>Clase solo con nombre (contexto: ya detallada en otro diagrama).</summary>
    public DiagramaClases Contexto(Type t, int col, int fila) { Clases.Add((t, col, fila, true)); return this; }
    public DiagramaClases Rel(Relacion r) { Relaciones.Add(r); return this; }
}

public static class Reflexion
{
    private const BindingFlags Todo = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance |
                                      BindingFlags.Static | BindingFlags.DeclaredOnly;

    public static string Nombre(Type t)
    {
        if (t == typeof(int)) return "int";
        if (t == typeof(string)) return "string";
        if (t == typeof(bool)) return "bool";
        if (t == typeof(decimal)) return "decimal";
        if (t == typeof(void)) return "void";
        if (t == typeof(object)) return "object";
        var nulo = Nullable.GetUnderlyingType(t);
        if (nulo is not null) return Nombre(nulo) + "?";
        if (t.IsArray) return Nombre(t.GetElementType()!) + "[]";
        if (!t.IsGenericType) return t.Name;
        string baseNombre = t.Name[..t.Name.IndexOf('`')];
        return $"{baseNombre}<{string.Join(", ", t.GetGenericArguments().Select(Nombre))}>";
    }

    public static string Estereotipo(Type t)
    {
        if (t.IsInterface) return "«interface»";
        if (t.IsEnum) return "«enumeration»";
        if (t.Namespace == "CDC.Vista" || t.Namespace == "CDC.Vista.Modulos") return "«boundary»";
        if (t.Namespace == "CDC.Controlador" && t.Name.StartsWith("Controlador")) return "«control»";
        if (t.Namespace == "CDC.Modelo" && t.GetMethod("<Clone>$") is null) return "«entity»";
        if (t.GetMethod("<Clone>$") is not null) return "«record»";
        return "";
    }

    public static IEnumerable<string> Atributos(Type t)
    {
        if (t.IsEnum) return Enum.GetNames(t);
        if (t.GetMethod("<Clone>$") is not null)   // record: propiedades posicionales públicas
            return t.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                    .Where(p => p.Name != "EqualityContract").Select(p => $"+ {p.Name} : {Nombre(p.PropertyType)}");
        var campos = t.GetFields(Todo)
            .Where(f => !f.Name.Contains('<') && !f.IsLiteral && !(f.IsStatic && f.IsInitOnly && f.FieldType.Name.Contains("Action"))).ToList();
        // En las vistas, los controles WinForms (etiquetas, cuadros de texto, tablas…) se resumen en una línea.
        int controles = campos.Count(f => typeof(System.Windows.Forms.Control).IsAssignableFrom(f.FieldType));
        var lineas = campos.Where(f => !typeof(System.Windows.Forms.Control).IsAssignableFrom(f.FieldType))
            .Select(f => $"{Visibilidad(f)} {(f.IsStatic ? "<u>" : "")}{f.Name} : {Nombre(f.FieldType)}").ToList();
        if (controles > 0) lineas.Add($"- ({controles} controles de interfaz omitidos)");
        return lineas;
    }

    public static IEnumerable<string> Operaciones(Type t)
    {
        if (t.IsEnum || t.GetMethod("<Clone>$") is not null) return [];
        var ctor = t.IsInterface ? [] : t.GetConstructors(BindingFlags.Public | BindingFlags.Instance)
            .Select(c => $"+ «create» {t.Name}({Parametros(c)})");
        var metodos = t.GetMethods(Todo)
            .Where(m => !m.IsSpecialName && !m.Name.Contains('<') && (m.IsPublic || t.IsInterface) &&
                        m.Name is not ("ToString" or "Equals" or "GetHashCode" or "Deconstruct" or "PrintMembers"))
            .Select(m => $"+ {m.Name}({Parametros(m)}) : {Nombre(m.ReturnType)}");
        return ctor.Concat(metodos);
    }

    private static string Parametros(MethodBase m) =>
        string.Join(", ", m.GetParameters().Select(p => $"{p.Name} : {Nombre(p.ParameterType)}"));

    private static string Visibilidad(FieldInfo f) => f.IsPublic ? "+" : f.IsPrivate ? "-" : f.IsFamily ? "#" : "~";

    /// <summary>Comprueba que la relación declarada existe en el código.</summary>
    public static void Validar(Relacion r)
    {
        bool ok = r.Tipo switch
        {
            TipoRelacion.Realizacion => r.Destino.IsAssignableFrom(r.Origen) && r.Destino.IsInterface,
            TipoRelacion.Generalizacion => r.Origen.IsSubclassOf(r.Destino),
            TipoRelacion.Asociacion or TipoRelacion.Composicion =>
                AsociacionPorIdentificador(r.Origen, r.Destino) ||
                r.Origen.GetFields(Todo).Any(f => Contiene(f.FieldType, r.Destino)) ||
                r.Origen.GetProperties(BindingFlags.Public | BindingFlags.Instance).Any(p => Contiene(p.PropertyType, r.Destino)),
            _ => UsaTipo(r.Origen, r.Destino)
        };
        if (!ok) throw new InvalidOperationException($"Relación inexistente en el código: {r.Origen.Name} → {r.Destino.Name} ({r.Tipo})");
    }

    /// <summary>
    /// Asociación expresada por clave (como la FK de la base): el origen guarda el identificador
    /// propio del destino, p. ej. Respuesta.IdEvaluacion ↔ Evaluacion.IdEvaluacion.
    /// </summary>
    private static bool AsociacionPorIdentificador(Type origen, Type destino)
    {
        var idDestino = destino.GetProperties(BindingFlags.Public | BindingFlags.Instance).FirstOrDefault(p => p.Name.StartsWith("Id"));
        return idDestino is not null && origen.GetProperty(idDestino.Name, BindingFlags.Public | BindingFlags.Instance) is not null;
    }

    private static bool Contiene(Type campo, Type buscado) =>
        buscado.IsAssignableFrom(campo) || (campo.IsGenericType && campo.GetGenericArguments().Any(a => Contiene(a, buscado)));

    private static bool UsaTipo(Type origen, Type destino) =>
        origen.GetMethods(Todo).Any(m => Contiene(m.ReturnType, destino) || m.GetParameters().Any(p => Contiene(p.ParameterType, destino)))
        || origen.GetConstructors(Todo).Any(c => c.GetParameters().Any(p => Contiene(p.ParameterType, destino)))
        || origen.GetFields(Todo).Any(f => Contiene(f.FieldType, destino))
        || origen.GetNestedTypes(Todo).Any(n => UsaTipo(n, destino))
        || origen.GetMethods(Todo).Any(m => CuerpoReferencia(m, destino));

    // Las dependencias de uso (crear o llamar a un tipo dentro de un método) se comprueban buscando
    // el tipo entre los tokens del IL del método.
    private static bool CuerpoReferencia(MethodInfo m, Type destino)
    {
        try
        {
            var il = m.GetMethodBody()?.GetILAsByteArray();
            if (il is null) return false;
            for (int i = 0; i + 4 < il.Length; i++)
            {
                int token = BitConverter.ToInt32(il, i + 1);
                try
                {
                    var miembro = m.Module.ResolveMember(token, m.DeclaringType?.GetGenericArguments(), null);
                    if (miembro is MethodBase mb && mb.DeclaringType == destino) return true;
                    if (miembro is Type ty && ty == destino) return true;
                }
                catch { /* token no válido en esta posición */ }
            }
        }
        catch { }
        return false;
    }

    public static bool TieneOperacion(Type t, string nombre) =>
        t.GetProperty(nombre, BindingFlags.Public | BindingFlags.Instance) is not null ||
        nombre == t.Name ? t.GetConstructors(Todo).Length > 0 || t.GetProperty(nombre) is not null
                         : t.GetMethods(Todo | BindingFlags.FlattenHierarchy).Any(m => m.Name == nombre) ||
                           t.GetInterfaces().Any(i => i.GetMethods().Any(m => m.Name == nombre)) ||
                           (t.BaseType is not null && t.BaseType != typeof(object) && TieneOperacion(t.BaseType, nombre));
}

/// <summary>Primitivas de dibujo comunes (lienzo de alta resolución apto para impresión).</summary>
public sealed class Lienzo : IDisposable
{
    public const float Escala = 2f;
    public readonly Bitmap Imagen;
    public readonly Graphics G;
    public static readonly Font Normal = new("Segoe UI", 10f * Escala);
    public static readonly Font Negrita = new("Segoe UI", 10f * Escala, FontStyle.Bold);
    public static readonly Font Pequena = new("Segoe UI", 8.5f * Escala);
    public static readonly Font Cursiva = new("Segoe UI", 9f * Escala, FontStyle.Italic);
    public static readonly Font Titulo = new("Segoe UI", 13f * Escala, FontStyle.Bold);
    public static readonly Color Verde = ColorTranslator.FromHtml("#123D2B");
    public static readonly Color Relleno = ColorTranslator.FromHtml("#F2F6F3");
    public static readonly Color Cabecera = ColorTranslator.FromHtml("#E3F1E8");

    public Lienzo(int ancho, int alto)
    {
        Imagen = new Bitmap((int)(ancho * Escala), (int)(alto * Escala));
        G = Graphics.FromImage(Imagen);   // 96 ppp al dibujar: coincide con Medir()
        G.SmoothingMode = SmoothingMode.AntiAlias;
        G.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        G.Clear(Color.White);
    }

    public static SizeF Medir(string texto, Font f)
    {
        using var bmp = new Bitmap(1, 1);
        using var g = Graphics.FromImage(bmp);
        return g.MeasureString(texto, f);
    }

    public void Texto(string t, Font f, float x, float y, Color? c = null) =>
        G.DrawString(t, f, new SolidBrush(c ?? Color.Black), x * Escala, y * Escala);

    public void TextoCentrado(string t, Font f, RectangleF r, Color? c = null)
    {
        var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        G.DrawString(t, f, new SolidBrush(c ?? Color.Black), new RectangleF(r.X * Escala, r.Y * Escala, r.Width * Escala, r.Height * Escala), fmt);
    }

    public void Rect(RectangleF r, Color? relleno = null, bool discontinuo = false, float grosor = 1.2f)
    {
        var rr = new RectangleF(r.X * Escala, r.Y * Escala, r.Width * Escala, r.Height * Escala);
        if (relleno is Color c) G.FillRectangle(new SolidBrush(c), rr);
        using var p = new Pen(Verde, grosor * Escala) { DashStyle = discontinuo ? DashStyle.Dash : DashStyle.Solid };
        G.DrawRectangle(p, rr.X, rr.Y, rr.Width, rr.Height);
    }

    public void Linea(PointF a, PointF b, bool discontinua = false, float grosor = 1.2f, Color? color = null)
    {
        using var p = new Pen(color ?? Color.FromArgb(40, 40, 40), grosor * Escala) { DashStyle = discontinua ? DashStyle.Dash : DashStyle.Solid };
        G.DrawLine(p, a.X * Escala, a.Y * Escala, b.X * Escala, b.Y * Escala);
    }

    /// <summary>Punta de flecha: abierta (asociación/dependencia/mensaje), triángulo hueco (realización) o rombo.</summary>
    public void Punta(PointF desde, PointF hasta, string tipo)
    {
        float dx = hasta.X - desde.X, dy = hasta.Y - desde.Y, len = MathF.Sqrt(dx * dx + dy * dy);
        if (len < 0.01f) return;
        float ux = dx / len, uy = dy / len, s = 11f;
        PointF P(float a, float b) => new((hasta.X + a) * Escala, (hasta.Y + b) * Escala);
        var izq = P(-ux * s - uy * s * 0.55f, -uy * s + ux * s * 0.55f);
        var der = P(-ux * s + uy * s * 0.55f, -uy * s - ux * s * 0.55f);
        var punta = P(0, 0);
        using var pen = new Pen(Color.FromArgb(40, 40, 40), 1.2f * Escala);
        switch (tipo)
        {
            case "triangulo":
                G.FillPolygon(Brushes.White, new[] { punta, izq, der });
                G.DrawPolygon(pen, new[] { punta, izq, der });
                break;
            case "llena":
                G.FillPolygon(new SolidBrush(Color.FromArgb(40, 40, 40)), new[] { punta, izq, der });
                break;
            case "rombo":
                var atras = P(-ux * s * 2, -uy * s * 2);
                G.FillPolygon(new SolidBrush(Color.FromArgb(40, 40, 40)), new[] { punta, izq, atras, der });
                break;
            default:
                G.DrawLines(pen, new[] { izq, punta, der });
                break;
        }
    }

    public void Guardar(string ruta)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
        Imagen.SetResolution(96 * Escala, 96 * Escala);   // metadato: tamaño lógico al insertar
        Imagen.Save(ruta, ImageFormat.Png);
    }

    public void Dispose()
    {
        G.Dispose();
        Imagen.Dispose();
    }
}

/// <summary>Dibuja diagramas de clases (participantes o de diseño) y su fuente PlantUML.</summary>
public static class DibujoClases
{
    private const float Margen = 40, SepX = 120, SepY = 70;

    private sealed record Caja(Type Tipo, RectangleF R, string Estereo, List<string> Atributos, List<string> Operaciones, bool Completa);

    /// <summary>Divide firmas largas en varias líneas (tras una coma) para que se lean impresas.</summary>
    private static IEnumerable<string> Ajustar(string linea)
    {
        const int maximo = 52;
        if (linea.Length <= maximo) { yield return linea; yield break; }
        string resto = linea;
        bool primera = true;
        while (resto.Length > maximo)
        {
            int corte = resto.LastIndexOf(", ", maximo, StringComparison.Ordinal);
            int largo = 2;
            if (corte <= 10)
            {
                corte = resto.LastIndexOf(") : ", StringComparison.Ordinal);   // separa el tipo de retorno
                largo = 1;
                if (corte > 0) corte += 1;
            }
            if (corte <= 10) { corte = resto.IndexOf(", ", maximo, StringComparison.Ordinal); largo = 2; }
            if (corte <= 10 || corte >= resto.Length - 1) break;
            yield return (primera ? "" : "      ") + resto[..(corte + (largo == 2 ? 1 : 0))].TrimEnd();
            resto = resto[(corte + largo)..].TrimStart();
            primera = false;
        }
        yield return (primera ? "" : "      ") + resto;
    }

    public static (int Ancho, int Alto) Dibujar(DiagramaClases d, Detalle detalle, string rutaPng, string rutaPuml)
    {
        foreach (var r in d.Relaciones) Reflexion.Validar(r);
        float lineaAlto = Lienzo.Medir("Ag", Lienzo.Normal).Height / Lienzo.Escala + 1;

        // Medidas por clase
        var medidas = d.Clases.Select(c =>
        {
            bool completo = detalle == Detalle.Diseno && !c.Compacta;
            var atr = completo ? Reflexion.Atributos(c.Tipo).Select(a => a.Replace("<u>", "")).SelectMany(Ajustar).ToList() : [];
            var ops = completo ? Reflexion.Operaciones(c.Tipo).SelectMany(Ajustar).ToList() : [];
            string est = Reflexion.Estereotipo(c.Tipo);
            float ancho = new[] { c.Tipo.Name }.Concat(atr).Concat(ops).Append(est)
                .Max(t => Lienzo.Medir(t, Lienzo.Normal).Width / Lienzo.Escala) + 24;
            ancho = Math.Max(ancho, detalle == Detalle.Diseno ? 170 : 150);
            float alto = lineaAlto * (est.Length > 0 ? 2 : 1) + 14 +
                         (completo ? (Math.Max(1, atr.Count) + Math.Max(1, ops.Count)) * lineaAlto + 20 : 0);
            return (c, ancho, alto, est, atr, ops, completo);
        }).ToList();

        int cols = d.Clases.Max(c => c.Col) + 1, filas = d.Clases.Max(c => c.Fila) + 1;
        var anchoCol = Enumerable.Range(0, cols).Select(i => medidas.Where(m => m.c.Col == i).Select(m => m.ancho).DefaultIfEmpty(150).Max()).ToArray();
        var altoFila = Enumerable.Range(0, filas).Select(i => medidas.Where(m => m.c.Fila == i).Select(m => m.alto).DefaultIfEmpty(60).Max()).ToArray();
        float SumaX(int c) => Margen + anchoCol.Take(c).Sum() + SepX * c;
        float SumaY(int f) => Margen + 50 + altoFila.Take(f).Sum() + SepY * f;

        var cajas = medidas.ToDictionary(m => m.c.Tipo, m =>
            new Caja(m.c.Tipo, new RectangleF(SumaX(m.c.Col) + (anchoCol[m.c.Col] - m.ancho) / 2, SumaY(m.c.Fila), m.ancho, m.alto), m.est, m.atr, m.ops, m.completo));
        int W = (int)(SumaX(cols) - SepX + Margen), H = (int)(SumaY(filas) - SepY + Margen);
        W = Math.Max(W, (int)(Lienzo.Medir(d.Titulo, Lienzo.Titulo).Width / Lienzo.Escala) + 80);

        using var l = new Lienzo(W, H);
        l.Texto(d.Titulo, Lienzo.Titulo, Margen, 14, Lienzo.Verde);

        foreach (var r in d.Relaciones) DibujarRelacion(l, r, cajas[r.Origen].R, cajas[r.Destino].R);

        foreach (var c in cajas.Values)
        {
            l.Rect(c.R, Color.White);
            float y = c.R.Y + 6;
            var cab = new RectangleF(c.R.X, c.R.Y, c.R.Width, lineaAlto * (c.Estereo.Length > 0 ? 2 : 1) + 12);
            l.Rect(cab, Lienzo.Cabecera);
            if (c.Estereo.Length > 0) { l.TextoCentrado(c.Estereo, Lienzo.Pequena, new RectangleF(c.R.X, y, c.R.Width, lineaAlto)); y += lineaAlto; }
            l.TextoCentrado(c.Tipo.Name, c.Tipo.IsInterface || c.Tipo.IsAbstract ? new Font("Segoe UI", 10f * Lienzo.Escala, FontStyle.Bold | FontStyle.Italic) : Lienzo.Negrita,
                            new RectangleF(c.R.X, y, c.R.Width, lineaAlto));
            if (!c.Completa) continue;
            y = cab.Bottom + 4;
            foreach (string a in c.Atributos) { l.Texto(a, Lienzo.Normal, c.R.X + 8, y); y += lineaAlto; }
            if (c.Atributos.Count == 0) y += lineaAlto;
            y += 6;
            l.Linea(new PointF(c.R.X, y), new PointF(c.R.Right, y), color: Lienzo.Verde);
            y += 4;
            foreach (string o in c.Operaciones) { l.Texto(o, Lienzo.Normal, c.R.X + 8, y); y += lineaAlto; }
        }
        l.Guardar(rutaPng);
        File.WriteAllText(rutaPuml, Puml(d, detalle), new UTF8Encoding(true));
        return (W, H);
    }

    private static PointF Borde(RectangleF r, PointF hacia)
    {
        var c = new PointF(r.X + r.Width / 2, r.Y + r.Height / 2);
        float dx = hacia.X - c.X, dy = hacia.Y - c.Y;
        if (Math.Abs(dx) < 0.01 && Math.Abs(dy) < 0.01) return c;
        float tx = dx == 0 ? float.MaxValue : (r.Width / 2) / Math.Abs(dx);
        float ty = dy == 0 ? float.MaxValue : (r.Height / 2) / Math.Abs(dy);
        float t = Math.Min(tx, ty);
        return new PointF(c.X + dx * t, c.Y + dy * t);
    }

    private static void DibujarRelacion(Lienzo l, Relacion r, RectangleF a, RectangleF b)
    {
        var ca = new PointF(a.X + a.Width / 2, a.Y + a.Height / 2);
        var cb = new PointF(b.X + b.Width / 2, b.Y + b.Height / 2);
        // Si las cajas se solapan en horizontal o vertical, usar una línea recta alineada.
        if (Math.Max(a.Left, b.Left) < Math.Min(a.Right, b.Right) - 20)
        {
            float x = (Math.Max(a.Left, b.Left) + Math.Min(a.Right, b.Right)) / 2;
            ca = new PointF(x, ca.Y); cb = new PointF(x, cb.Y);
        }
        else if (Math.Max(a.Top, b.Top) < Math.Min(a.Bottom, b.Bottom) - 20)
        {
            float y = (Math.Max(a.Top, b.Top) + Math.Min(a.Bottom, b.Bottom)) / 2;
            ca = new PointF(ca.X, y); cb = new PointF(cb.X, y);
        }
        var p1 = Borde(a, cb);
        var p2 = Borde(b, ca);
        if (Math.Abs(ca.X - cb.X) < 0.5f) { p1 = new PointF(ca.X, ca.Y < cb.Y ? a.Bottom : a.Top); p2 = new PointF(cb.X, ca.Y < cb.Y ? b.Top : b.Bottom); }
        if (Math.Abs(ca.Y - cb.Y) < 0.5f) { p1 = new PointF(ca.X < cb.X ? a.Right : a.Left, ca.Y); p2 = new PointF(ca.X < cb.X ? b.Left : b.Right, cb.Y); }

        bool disc = r.Tipo is TipoRelacion.Dependencia or TipoRelacion.Realizacion;
        l.Linea(p1, p2, disc);
        switch (r.Tipo)
        {
            case TipoRelacion.Realizacion:
            case TipoRelacion.Generalizacion: l.Punta(p1, p2, "triangulo"); break;
            case TipoRelacion.Composicion: l.Punta(p2, p1, "rombo"); l.Punta(p1, p2, "abierta"); break;
            default: l.Punta(p1, p2, "abierta"); break;
        }
        string etiqueta = r.Tipo == TipoRelacion.Dependencia ? (r.Nombre.Length > 0 ? $"«{r.Nombre}»" : "«use»") : r.Nombre;
        if (etiqueta.Length > 0)
        {
            var m = new PointF((p1.X + p2.X) / 2, (p1.Y + p2.Y) / 2);
            var tam = Lienzo.Medir(etiqueta, Lienzo.Cursiva);
            var rect = new RectangleF(m.X - tam.Width / Lienzo.Escala / 2 - 2, m.Y - tam.Height / Lienzo.Escala / 2, tam.Width / Lienzo.Escala + 4, tam.Height / Lienzo.Escala);
            l.G.FillRectangle(Brushes.White, rect.X * Lienzo.Escala, rect.Y * Lienzo.Escala, rect.Width * Lienzo.Escala, rect.Height * Lienzo.Escala);
            l.TextoCentrado(etiqueta, Lienzo.Cursiva, rect, Color.FromArgb(30, 30, 30));
        }
        // Multiplicidades solo en asociaciones (nunca en dependencias ni realizaciones).
        if (r.Tipo is TipoRelacion.Asociacion or TipoRelacion.Composicion)
        {
            Multiplicidad(l, r.MultOrigen, p1, p2);
            Multiplicidad(l, r.MultDestino, p2, p1);
        }
    }

    private static void Multiplicidad(Lienzo l, string texto, PointF extremo, PointF otro)
    {
        if (texto.Length == 0) return;
        float dx = otro.X - extremo.X, dy = otro.Y - extremo.Y, len = MathF.Max(1, MathF.Sqrt(dx * dx + dy * dy));
        float x = extremo.X + dx / len * 18 + (-dy / len) * 12, y = extremo.Y + dy / len * 18 + (dx / len) * 12;
        l.Texto(texto, Lienzo.Pequena, x - 6, y - 9, Color.FromArgb(20, 20, 20));
    }

    private static string Puml(DiagramaClases d, Detalle detalle)
    {
        var sb = new StringBuilder($"@startuml\ntitle {d.Titulo}\nskinparam classAttributeIconSize 0\n");
        foreach (var (t, _, _, compacta) in d.Clases)
        {
            string clase = t.IsInterface ? "interface" : t.IsEnum ? "enum" : "class";
            string est = Reflexion.Estereotipo(t);
            sb.Append($"{clase} {t.Name}{(est.Length > 0 && !t.IsInterface && !t.IsEnum ? $" <<{est.Trim('«', '»')}>>" : "")} {{\n");
            if (detalle == Detalle.Diseno && !compacta)
            {
                foreach (string a in Reflexion.Atributos(t)) sb.Append($"  {a.Replace("<u>", "{static} ")}\n");
                foreach (string o in Reflexion.Operaciones(t)) sb.Append($"  {o.Replace("«create» ", "<<create>> ")}\n");
            }
            sb.Append("}\n");
        }
        foreach (var r in d.Relaciones)
        {
            string flecha = r.Tipo switch
            {
                TipoRelacion.Realizacion => "..|>", TipoRelacion.Generalizacion => "--|>",
                TipoRelacion.Dependencia => "..>", TipoRelacion.Composicion => "*-->", _ => "-->"
            };
            string mo = r.MultOrigen.Length > 0 ? $" \"{r.MultOrigen}\"" : "", md = r.MultDestino.Length > 0 ? $"\"{r.MultDestino}\" " : "";
            string nombre = r.Tipo == TipoRelacion.Dependencia ? $"<<{(r.Nombre.Length > 0 ? r.Nombre : "use")}>>" : r.Nombre;
            sb.Append($"{r.Origen.Name}{mo} {flecha} {md}{r.Destino.Name}{(nombre.Length > 0 ? " : " + nombre : "")}\n");
        }
        return sb.Append("@enduml\n").ToString();
    }
}
