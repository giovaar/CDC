using System.Drawing.Drawing2D;
using System.Text;

namespace CDC.Documentacion;

public enum Forma { Actor, CasoUso, Limite, Paquete, Componente, Nodo, Objeto, Artefacto, Nota }
public enum Trazo { Asociacion, Flecha, Dependencia, Inclusion, Mensaje }

public sealed record Elemento(string Id, Forma Forma, RectangleF R, string Titulo, string[] Lineas, string Estereotipo = "");
public sealed record Conector(string De, string A, Trazo Trazo, string Texto = "", string MultDe = "", string MultA = "");
/// <summary>Conector de ensamble UML: el proveedor ofrece la interfaz (bola) y el consumidor la requiere (zócalo).</summary>
public sealed record Ensamble(string Proveedor, string Consumidor, string Interfaz);

/// <summary>Diagramas de posición libre: casos de uso, paquetes, componentes, despliegue y comunicación.</summary>
public sealed class DiagramaLibre(string titulo, int ancho, int alto)
{
    public string Titulo { get; } = titulo;
    public int Ancho { get; } = ancho;
    public int Alto { get; } = alto;
    public List<Elemento> Elementos { get; } = [];
    public List<Conector> Conectores { get; } = [];
    public List<Ensamble> Ensambles { get; } = [];

    public DiagramaLibre E(string id, Forma f, float x, float y, float w, float h, string titulo, string est = "", params string[] lineas)
    { Elementos.Add(new Elemento(id, f, new RectangleF(x, y, w, h), titulo, lineas, est)); return this; }
    public DiagramaLibre C(string de, string a, Trazo t, string texto = "", string md = "", string ma = "")
    { Conectores.Add(new Conector(de, a, t, texto, md, ma)); return this; }
    public DiagramaLibre Ens(string proveedor, string consumidor, string interfaz)
    { Ensambles.Add(new Ensamble(proveedor, consumidor, interfaz)); return this; }

    public void Dibujar(string rutaPng, string rutaPuml)
    {
        using var l = new Lienzo(Ancho, Alto);
        l.Texto(Titulo, Lienzo.Titulo, 30, 14, Lienzo.Verde);
        var porId = Elementos.ToDictionary(e => e.Id);
        foreach (var e in Elementos.Where(e => e.Forma is Forma.Limite or Forma.Nodo or Forma.Paquete && e.Lineas.Length == 0)) DibujarElemento(l, e);
        foreach (var c in Conectores) DibujarConector(l, c, porId[c.De], porId[c.A]);
        foreach (var en in Ensambles) DibujarEnsamble(l, en, porId[en.Proveedor], porId[en.Consumidor]);
        foreach (var e in Elementos.Where(e => !(e.Forma is Forma.Limite or Forma.Nodo or Forma.Paquete && e.Lineas.Length == 0))) DibujarElemento(l, e);
        l.Guardar(rutaPng);
        File.WriteAllText(rutaPuml, Puml(), new UTF8Encoding(true));
    }

    private static PointF Centro(RectangleF r) => new(r.X + r.Width / 2, r.Y + r.Height / 2);

    private static PointF Borde(Elemento e, PointF hacia)
    {
        var r = e.Forma == Forma.Actor ? new RectangleF(e.R.X + e.R.Width / 2 - 16, e.R.Y, 32, 70) : e.R;
        var c = Centro(r);
        float dx = hacia.X - c.X, dy = hacia.Y - c.Y;
        if (e.Forma == Forma.CasoUso)
        {
            float a = r.Width / 2, b = r.Height / 2, t = 1f / MathF.Sqrt(dx * dx / (a * a) + dy * dy / (b * b));
            return new PointF(c.X + dx * t, c.Y + dy * t);
        }
        float tx = dx == 0 ? float.MaxValue : r.Width / 2 / Math.Abs(dx), ty = dy == 0 ? float.MaxValue : r.Height / 2 / Math.Abs(dy);
        float k = Math.Min(tx, ty);
        return new PointF(c.X + dx * k, c.Y + dy * k);
    }

    private static void DibujarElemento(Lienzo l, Elemento e)
    {
        float s = Lienzo.Escala;
        var r = e.R;
        using var pen = new Pen(Lienzo.Verde, 1.4f * s);
        switch (e.Forma)
        {
            case Forma.Actor:
            {
                float cx = r.X + r.Width / 2, y = r.Y;
                l.G.DrawEllipse(pen, (cx - 9) * s, y * s, 18 * s, 18 * s);
                l.G.DrawLine(pen, cx * s, (y + 18) * s, cx * s, (y + 42) * s);
                l.G.DrawLine(pen, (cx - 16) * s, (y + 26) * s, (cx + 16) * s, (y + 26) * s);
                l.G.DrawLine(pen, cx * s, (y + 42) * s, (cx - 13) * s, (y + 58) * s);
                l.G.DrawLine(pen, cx * s, (y + 42) * s, (cx + 13) * s, (y + 58) * s);
                l.TextoCentrado(e.Titulo, Lienzo.Negrita, new RectangleF(cx - 90, y + 60, 180, 20));
                break;
            }
            case Forma.CasoUso:
            {
                var rr = new RectangleF(r.X * s, r.Y * s, r.Width * s, r.Height * s);
                l.G.FillEllipse(new SolidBrush(e.Estereotipo.Length > 0 ? ColorTranslator.FromHtml("#FFF4E0") : Lienzo.Cabecera), rr);
                using var p = new Pen(Lienzo.Verde, 1.4f * s) { DashStyle = e.Estereotipo.Length > 0 ? DashStyle.Dash : DashStyle.Solid };
                l.G.DrawEllipse(p, rr);
                string texto = e.Titulo + (e.Estereotipo.Length > 0 ? $"\n«{e.Estereotipo}»" : "");
                l.TextoCentrado(texto, Lienzo.Normal, new RectangleF(r.X + 8, r.Y, r.Width - 16, r.Height));
                break;
            }
            case Forma.Limite:
                l.Rect(r, null, false, 1.4f);
                l.Texto(e.Titulo, Lienzo.Negrita, r.X + 10, r.Y + 6, Lienzo.Verde);
                break;
            case Forma.Paquete:
            {
                var pestaña = new RectangleF(r.X, r.Y - 22, Math.Min(r.Width * 0.6f, Lienzo.Medir(e.Titulo, Lienzo.Negrita).Width / s + 20), 22);
                l.Rect(pestaña, Lienzo.Cabecera);
                l.Texto(e.Titulo, Lienzo.Negrita, pestaña.X + 8, pestaña.Y + 2, Lienzo.Verde);
                l.Rect(r, e.Lineas.Length == 0 ? null : Color.White);
                Lineas(l, e, r.Y + 8);
                break;
            }
            case Forma.Componente:
            {
                l.Rect(r, Color.White);
                float ix = r.Right - 26, iy = r.Y + 8;
                l.Rect(new RectangleF(ix, iy, 16, 20), Color.White, false, 1f);
                l.Rect(new RectangleF(ix - 5, iy + 4, 10, 4), Color.White, false, 1f);
                l.Rect(new RectangleF(ix - 5, iy + 12, 10, 4), Color.White, false, 1f);
                l.TextoCentrado($"«{(e.Estereotipo.Length > 0 ? e.Estereotipo : "component")}»", Lienzo.Pequena, new RectangleF(r.X, r.Y + 6, r.Width, 18), Color.DimGray);
                l.TextoCentrado(e.Titulo, Lienzo.Negrita, new RectangleF(r.X, r.Y + 22, r.Width, 22));
                Lineas(l, e, r.Y + 46);
                break;
            }
            case Forma.Nodo:
            {
                const float d = 14;
                var techo = new[] { new PointF(r.X * s, r.Y * s), new PointF((r.X + d) * s, (r.Y - d) * s), new PointF((r.Right + d) * s, (r.Y - d) * s), new PointF(r.Right * s, r.Y * s) };
                var lado = new[] { new PointF(r.Right * s, r.Y * s), new PointF((r.Right + d) * s, (r.Y - d) * s), new PointF((r.Right + d) * s, (r.Bottom - d) * s), new PointF(r.Right * s, r.Bottom * s) };
                l.G.FillPolygon(new SolidBrush(Lienzo.Cabecera), techo); l.G.DrawPolygon(pen, techo);
                l.G.FillPolygon(new SolidBrush(Lienzo.Cabecera), lado); l.G.DrawPolygon(pen, lado);
                l.Rect(r, e.Lineas.Length == 0 ? null : Lienzo.Relleno);
                if (e.Estereotipo.Length > 0) l.Texto($"«{e.Estereotipo}»", Lienzo.Pequena, r.X + 10, r.Y + 6, Color.DimGray);
                l.Texto(e.Titulo, Lienzo.Negrita, r.X + 10, r.Y + (e.Estereotipo.Length > 0 ? 22 : 8), Lienzo.Verde);
                Lineas(l, e, r.Y + (e.Estereotipo.Length > 0 ? 46 : 32));
                break;
            }
            case Forma.Objeto:
                l.Rect(r, Lienzo.Cabecera);
                l.TextoCentrado(e.Titulo, new Font("Segoe UI", 10f * s, FontStyle.Bold | FontStyle.Underline), new RectangleF(r.X, r.Y + 2, r.Width, r.Height / 2 + 6));
                if (e.Estereotipo.Length > 0) l.TextoCentrado($"«{e.Estereotipo}»", Lienzo.Pequena, new RectangleF(r.X, r.Y + r.Height / 2, r.Width, r.Height / 2), Color.DimGray);
                break;
            case Forma.Artefacto:
                l.Rect(r, Color.White);
                l.TextoCentrado("«artifact»", Lienzo.Pequena, new RectangleF(r.X, r.Y + 4, r.Width, 18), Color.DimGray);
                l.TextoCentrado(e.Titulo, Lienzo.Negrita, new RectangleF(r.X, r.Y + 20, r.Width, 22));
                Lineas(l, e, r.Y + 44);
                break;
            case Forma.Nota:
                l.Rect(r, ColorTranslator.FromHtml("#FFF9E6"), false, 1f);
                l.Texto(e.Titulo, Lienzo.Pequena, r.X + 8, r.Y + 6, Color.FromArgb(60, 60, 60));
                break;
        }
    }

    private static void Lineas(Lienzo l, Elemento e, float y)
    {
        float alto = Lienzo.Medir("Ag", Lienzo.Pequena).Height / Lienzo.Escala;
        foreach (string t in e.Lineas) { l.Texto(t, Lienzo.Pequena, e.R.X + 10, y); y += alto; }
    }

    private static void DibujarConector(Lienzo l, Conector c, Elemento a, Elemento b)
    {
        var p1 = Borde(a, Centro(b.R));
        var p2 = Borde(b, Centro(a.R));
        bool disc = c.Trazo is Trazo.Dependencia or Trazo.Inclusion;
        if (c.Trazo == Trazo.Mensaje)
        {
            l.Linea(p1, p2, false, 1.2f);
            var m = new PointF((p1.X + p2.X) / 2, (p1.Y + p2.Y) / 2);
            float dx = p2.X - p1.X, dy = p2.Y - p1.Y, len = MathF.Max(1, MathF.Sqrt(dx * dx + dy * dy));
            var a1 = new PointF(m.X - dx / len * 22 + -dy / len * 12, m.Y - dy / len * 22 + dx / len * 12);
            var a2 = new PointF(m.X + dx / len * 22 + -dy / len * 12, m.Y + dy / len * 22 + dx / len * 12);
            l.Linea(a1, a2, false, 1.2f);
            l.Punta(a1, a2, "llena");
            l.Texto(c.Texto, Lienzo.Pequena, a2.X + 4 - (dy == 0 ? 60 : 0), a2.Y + (dy == 0 ? 6 : -4));
            return;
        }
        l.Linea(p1, p2, disc);
        if (c.Trazo is Trazo.Flecha or Trazo.Dependencia or Trazo.Inclusion) l.Punta(p1, p2, "abierta");
        string texto = c.Trazo == Trazo.Inclusion ? "«include»" : c.Texto;
        if (texto.Length > 0)
        {
            var m = new PointF((p1.X + p2.X) / 2, (p1.Y + p2.Y) / 2);
            var tam = Lienzo.Medir(texto, Lienzo.Cursiva);
            var rect = new RectangleF(m.X - tam.Width / Lienzo.Escala / 2, m.Y - tam.Height / Lienzo.Escala / 2, tam.Width / Lienzo.Escala, tam.Height / Lienzo.Escala);
            l.G.FillRectangle(Brushes.White, rect.X * Lienzo.Escala, rect.Y * Lienzo.Escala, rect.Width * Lienzo.Escala, rect.Height * Lienzo.Escala);
            l.TextoCentrado(texto, Lienzo.Cursiva, rect);
        }
        if (c.MultDe.Length > 0) l.Texto(c.MultDe, Lienzo.Pequena, p1.X + 6, p1.Y - 20);
        if (c.MultA.Length > 0) l.Texto(c.MultA, Lienzo.Pequena, p2.X + 6, p2.Y - 20);
    }

    private static void DibujarEnsamble(Lienzo l, Ensamble en, Elemento proveedor, Elemento consumidor)
    {
        float s = Lienzo.Escala;
        var p1 = Borde(proveedor, Centro(consumidor.R));
        var p2 = Borde(consumidor, Centro(proveedor.R));
        var bola = new PointF((p1.X + p2.X) / 2, (p1.Y + p2.Y) / 2);
        float dx = p2.X - p1.X, dy = p2.Y - p1.Y, len = MathF.Max(1, MathF.Sqrt(dx * dx + dy * dy));
        float ux = dx / len, uy = dy / len;
        const float radio = 9;
        l.Linea(p1, new PointF(bola.X - ux * radio, bola.Y - uy * radio));
        l.Linea(new PointF(bola.X + ux * (radio + 6), bola.Y + uy * (radio + 6)), p2);
        using var pen = new Pen(Color.FromArgb(40, 40, 40), 1.3f * s);
        l.G.FillEllipse(Brushes.White, (bola.X - radio) * s, (bola.Y - radio) * s, radio * 2 * s, radio * 2 * s);
        l.G.DrawEllipse(pen, (bola.X - radio) * s, (bola.Y - radio) * s, radio * 2 * s, radio * 2 * s);
        // Zócalo: semicírculo abierto hacia el proveedor.
        float angulo = MathF.Atan2(-uy, -ux) * 180 / MathF.PI;
        float rz = radio + 6;
        l.G.DrawArc(pen, (bola.X - rz) * s, (bola.Y - rz) * s, rz * 2 * s, rz * 2 * s, angulo + 90, 180);
        var tam = Lienzo.Medir(en.Interfaz, Lienzo.Pequena);
        float tx = Math.Abs(uy) > 0.7f ? bola.X + 22 : bola.X - tam.Width / s / 2;
        float ty = Math.Abs(uy) > 0.7f ? bola.Y - tam.Height / s / 2 : bola.Y - 24 - tam.Height / s;
        l.Texto(en.Interfaz, Lienzo.Pequena, tx, ty, Color.FromArgb(20, 20, 20));
    }

    private string Puml()
    {
        var sb = new StringBuilder($"@startuml\ntitle {Titulo}\n' Fuente editable equivalente (la imagen PNG la genera CDC.Documentacion).\n");
        string Id(string id) => id.Replace("-", "_").Replace(" ", "_");
        foreach (var e in Elementos)
        {
            string nombre = e.Titulo.Replace("\n", "\\n");
            sb.Append(e.Forma switch
            {
                Forma.Actor => $"actor \"{nombre}\" as {Id(e.Id)}\n",
                Forma.CasoUso => $"usecase \"{nombre}\" as {Id(e.Id)}{(e.Estereotipo.Length > 0 ? $" <<{e.Estereotipo}>>" : "")}\n",
                Forma.Limite => $"rectangle \"{nombre}\" as {Id(e.Id)}\n",
                Forma.Paquete => $"package \"{nombre}\" as {Id(e.Id)}\n",
                Forma.Componente => $"component \"{nombre}\" as {Id(e.Id)}\n",
                Forma.Nodo => $"node \"{nombre}\" as {Id(e.Id)}\n",
                Forma.Objeto => $"object \"{nombre}\" as {Id(e.Id)}\n",
                Forma.Artefacto => $"artifact \"{nombre}\" as {Id(e.Id)}\n",
                _ => $"note \"{nombre}\" as {Id(e.Id)}\n"
            });
        }
        foreach (var c in Conectores)
        {
            string flecha = c.Trazo switch { Trazo.Dependencia or Trazo.Inclusion => "..>", Trazo.Flecha or Trazo.Mensaje => "-->", _ => "--" };
            string texto = c.Trazo == Trazo.Inclusion ? "<<include>>" : c.Texto;
            sb.Append($"{Id(c.De)} {flecha} {Id(c.A)}{(texto.Length > 0 ? " : " + texto : "")}\n");
        }
        foreach (var en in Ensambles)
        {
            string i = "I_" + Id(en.Interfaz);
            sb.Append($"interface \"{en.Interfaz}\" as {i}\n{Id(en.Proveedor)} - {i}\n{Id(en.Consumidor)} ..> {i} : requiere\n");
        }
        return sb.Append("@enduml\n").ToString();
    }
}
