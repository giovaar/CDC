using System.Text;

namespace CDC.Documentacion;

/// <summary>Participante de un diagrama de secuencia: actor (Tipo nulo) u objeto de una clase real.</summary>
public sealed record Participante(string Nombre, Type? Tipo, string Capa);

public abstract record Paso;
/// <summary>Mensaje. Evento = acción del actor o callback de interfaz (no se valida como operación).</summary>
public sealed record Mensaje(int De, int A, string Texto, bool Retorno = false, bool Evento = false) : Paso;
public sealed record Fragmento(string Operador, List<(string Guarda, List<Paso> Pasos)> Operandos) : Paso;

public sealed class DiagramaSecuencia(string titulo, params Participante[] participantes)
{
    public string Titulo { get; } = titulo;
    public Participante[] Participantes { get; } = participantes;
    public List<Paso> Pasos { get; } = [];

    public DiagramaSecuencia Llama(int de, int a, string texto) { Pasos.Add(new Mensaje(de, a, texto)); return this; }
    public DiagramaSecuencia Evento(int de, int a, string texto) { Pasos.Add(new Mensaje(de, a, texto, Evento: true)); return this; }
    public DiagramaSecuencia Retorna(int de, int a, string texto) { Pasos.Add(new Mensaje(de, a, texto, Retorno: true)); return this; }
    public DiagramaSecuencia Alt(params (string Guarda, Action<DiagramaSecuencia> Pasos)[] operandos) => Fragmento("alt", operandos);
    public DiagramaSecuencia Opt(string guarda, Action<DiagramaSecuencia> pasos) => Fragmento("opt", (guarda, pasos));
    public DiagramaSecuencia Loop(string guarda, Action<DiagramaSecuencia> pasos) => Fragmento("loop", (guarda, pasos));

    private DiagramaSecuencia Fragmento(string op, params (string Guarda, Action<DiagramaSecuencia> Pasos)[] operandos)
    {
        var lista = new List<(string, List<Paso>)>();
        foreach (var (guarda, construir) in operandos)
        {
            var sub = new DiagramaSecuencia("", Participantes);
            construir(sub);
            lista.Add((guarda, sub.Pasos));
        }
        Pasos.Add(new Fragmento(op, lista));
        return this;
    }

    /// <summary>Cada llamada debe corresponder a una operación real de la clase receptora.</summary>
    public void Validar()
    {
        foreach (var m in Planos(Pasos))
        {
            var receptor = Participantes[m.A];
            if (m.Retorno || m.Evento || receptor.Tipo is null) continue;
            string nombre = m.Texto.Replace("«create» ", "").Split('(')[0].Trim();
            if (!Reflexion.TieneOperacion(receptor.Tipo, nombre))
                throw new InvalidOperationException($"[{Titulo}] {receptor.Tipo.Name} no tiene la operación «{nombre}».");
        }
    }

    internal static IEnumerable<Mensaje> Planos(IEnumerable<Paso> pasos) =>
        pasos.SelectMany(p => p is Mensaje m ? [m] : ((Fragmento)p).Operandos.SelectMany(o => Planos(o.Pasos)));
}

public static class DibujoSecuencia
{
    private const float Arriba = 54, AltoCaja = 44, Paso = 29;

    public static void Dibujar(DiagramaSecuencia d, string rutaPng, string rutaPuml)
    {
        d.Validar();
        var anchos = d.Participantes.Select(p => Math.Max(110, Lienzo.Medir(Etiqueta(p), Lienzo.Negrita).Width / Lienzo.Escala + 20)).ToArray();
        // Espacio horizontal suficiente para el texto de los mensajes entre participantes vecinos.
        var sep = new float[d.Participantes.Length];
        foreach (var m in DiagramaSecuencia.Planos(d.Pasos))
        {
            int a = Math.Min(m.De, m.A), b = Math.Max(m.De, m.A);
            float t = Lienzo.Medir(m.Texto, Lienzo.Normal).Width / Lienzo.Escala + 16;
            if (a == b) { sep[a] = Math.Max(sep[a], t / 2 + 40); continue; }
            float porTramo = t / (b - a);
            for (int i = a; i < b; i++) sep[i] = Math.Max(sep[i], porTramo);
        }
        var x = new float[d.Participantes.Length];
        x[0] = 40 + anchos[0] / 2;
        for (int i = 1; i < x.Length; i++)
            x[i] = x[i - 1] + Math.Max((anchos[i - 1] + anchos[i]) / 2 + 16, sep[i - 1]);
        float W = x[^1] + anchos[^1] / 2 + 60;
        float altoPasos = Altura(d.Pasos);
        float H = Arriba + AltoCaja + 30 + altoPasos + 40;
        W = Math.Max(W, Lienzo.Medir(d.Titulo, Lienzo.Titulo).Width / Lienzo.Escala + 80);

        using var l = new Lienzo((int)W, (int)H);
        l.Texto(d.Titulo, Lienzo.Titulo, 30, 14, Lienzo.Verde);
        float finVida = H - 30;
        for (int i = 0; i < x.Length; i++)
        {
            var p = d.Participantes[i];
            l.Linea(new PointF(x[i], Arriba + AltoCaja), new PointF(x[i], finVida), true, 1f, Color.Gray);
            if (p.Tipo is null) DibujarActor(l, x[i], Arriba, p.Nombre);
            else
            {
                var r = new RectangleF(x[i] - anchos[i] / 2, Arriba, anchos[i], AltoCaja);
                l.Rect(r, Lienzo.Cabecera);
                l.TextoCentrado(Etiqueta(p), Lienzo.Negrita, new RectangleF(r.X, r.Y + 2, r.Width, 24));
                l.TextoCentrado(p.Capa, Lienzo.Pequena, new RectangleF(r.X, r.Y + 22, r.Width, 22), Color.DimGray);
            }
        }

        // Activaciones: una llamada abre una activación en el receptor que cierra su retorno.
        var planos = DiagramaSecuencia.Planos(d.Pasos).ToList();
        var yMensaje = new Dictionary<Mensaje, float>();
        float y = Arriba + AltoCaja + 30;
        DibujarPasos(l, d.Pasos, x, ref y, yMensaje, 0);
        var abiertas = new List<(int Part, float Inicio, int Nivel)>();
        var barras = new List<(int Part, float Inicio, float Fin, int Nivel)>();
        foreach (var m in planos)
        {
            float ym = yMensaje[m];
            if (m.Retorno)
            {
                int idx = abiertas.FindLastIndex(a => a.Part == m.De);
                if (idx >= 0) { barras.Add((m.De, abiertas[idx].Inicio, ym, abiertas[idx].Nivel)); abiertas.RemoveAt(idx); }
            }
            else
            {
                int nivel = abiertas.Count(a => a.Part == m.A);
                abiertas.Add((m.A, ym, nivel));
                bool tieneRetorno = planos.Skip(planos.IndexOf(m) + 1).Any(r => r.Retorno && r.De == m.A && r.A == m.De);
                if (!tieneRetorno) { barras.Add((m.A, ym, ym + 18, nivel)); abiertas.RemoveAt(abiertas.Count - 1); }
            }
        }
        foreach (var (part, ini, fin, nivel) in barras)
            l.Rect(new RectangleF(x[part] - 6 + nivel * 6, ini - 4, 12, fin - ini + 8), Color.White, false, 1f);
        // Volver a dibujar los mensajes encima de las barras.
        y = Arriba + AltoCaja + 30;
        DibujarPasos(l, d.Pasos, x, ref y, yMensaje, 0, soloMensajes: true);

        l.Guardar(rutaPng);
        File.WriteAllText(rutaPuml, Puml(d), new UTF8Encoding(true));
    }

    private static string Etiqueta(Participante p) =>
        p.Tipo is null ? p.Nombre : p.Nombre.Length == 0 ? $":{p.Tipo.Name}" : $"{p.Nombre}:{p.Tipo.Name}";

    private static float Altura(List<Paso> pasos) =>
        pasos.Sum(p => p is Mensaje m ? (m.De == m.A ? Paso + 12 : Paso) : ((Fragmento)p).Operandos.Sum(o => 24 + Altura(o.Pasos)) + 10);

    private static void DibujarPasos(Lienzo l, List<Paso> pasos, float[] x, ref float y, Dictionary<Mensaje, float> ys, int profundidad, bool soloMensajes = false)
    {
        foreach (var paso in pasos)
        {
            if (paso is Mensaje m)
            {
                ys[m] = y + 14;
                if (soloMensajes) DibujarMensaje(l, m, x, y + 14);
                y += m.De == m.A ? Paso + 12 : Paso;
                continue;
            }
            var f = (Fragmento)paso;
            var todos = f.Operandos.SelectMany(o => DiagramaSecuencia.Planos(o.Pasos)).ToList();
            int min = todos.Min(t => Math.Min(t.De, t.A)), max = todos.Max(t => Math.Max(t.De, t.A));
            float izq = x[min] - 70 + profundidad * 8, der = x[max] + 90 - profundidad * 8;
            float inicio = y;
            for (int i = 0; i < f.Operandos.Count; i++)
            {
                var (guarda, sub) = f.Operandos[i];
                if (i > 0 && !soloMensajes) l.Linea(new PointF(izq, y), new PointF(der, y), true, 1f, Lienzo.Verde);
                if (!soloMensajes) l.Texto(guarda, Lienzo.Cursiva, izq + (i == 0 ? 52 : 8), y + 4, Color.FromArgb(30, 30, 30));
                y += 24;
                DibujarPasos(l, sub, x, ref y, ys, profundidad + 1, soloMensajes);
            }
            y += 10;
            if (!soloMensajes)
            {
                l.Rect(new RectangleF(izq, inicio, der - izq, y - inicio - 6), null, false, 1f);
                var et = new RectangleF(izq, inicio, 44, 22);
                l.Rect(et, Lienzo.Cabecera, false, 1f);
                l.TextoCentrado(f.Operador, Lienzo.Negrita, et, Lienzo.Verde);
            }
        }
    }

    private static void DibujarMensaje(Lienzo l, Mensaje m, float[] x, float y)
    {
        if (m.De == m.A)
        {
            float x0 = x[m.De] + 6;
            l.Linea(new PointF(x0, y), new PointF(x0 + 40, y));
            l.Linea(new PointF(x0 + 40, y), new PointF(x0 + 40, y + 16));
            l.Linea(new PointF(x0 + 40, y + 16), new PointF(x0, y + 16));
            l.Punta(new PointF(x0 + 40, y + 16), new PointF(x0, y + 16), "llena");
            l.Texto(m.Texto, Lienzo.Normal, x0 + 46, y - 4);
            return;
        }
        float desde = x[m.De] + (m.A > m.De ? 6 : -6), hasta = x[m.A] + (m.A > m.De ? -6 : 6);
        l.Linea(new PointF(desde, y), new PointF(hasta, y), m.Retorno);
        l.Punta(new PointF(desde, y), new PointF(hasta, y), m.Retorno ? "abierta" : "llena");
        var tam = Lienzo.Medir(m.Texto, m.Evento ? Lienzo.Cursiva : Lienzo.Normal);
        float cx = (desde + hasta) / 2 - tam.Width / Lienzo.Escala / 2;
        l.Texto(m.Texto, m.Evento ? Lienzo.Cursiva : Lienzo.Normal, cx, y - tam.Height / Lienzo.Escala - 1,
                m.Retorno ? Color.FromArgb(60, 60, 60) : Color.Black);
    }

    private static void DibujarActor(Lienzo l, float cx, float y, string nombre)
    {
        float s = Lienzo.Escala;
        using var pen = new Pen(Lienzo.Verde, 1.6f * s);
        l.G.DrawEllipse(pen, (cx - 7) * s, y * s, 14 * s, 14 * s);
        l.G.DrawLine(pen, cx * s, (y + 14) * s, cx * s, (y + 30) * s);
        l.G.DrawLine(pen, (cx - 12) * s, (y + 19) * s, (cx + 12) * s, (y + 19) * s);
        l.G.DrawLine(pen, cx * s, (y + 30) * s, (cx - 10) * s, (y + 40) * s);
        l.G.DrawLine(pen, cx * s, (y + 30) * s, (cx + 10) * s, (y + 40) * s);
        l.TextoCentrado(nombre, Lienzo.Negrita, new RectangleF(cx - 80, y + 40, 160, 18));
    }

    private static string Puml(DiagramaSecuencia d)
    {
        var sb = new StringBuilder($"@startuml\ntitle {d.Titulo}\nautoactivate on\n");
        string Id(int i) => "P" + i;
        for (int i = 0; i < d.Participantes.Length; i++)
        {
            var p = d.Participantes[i];
            sb.Append(p.Tipo is null ? $"actor \"{p.Nombre}\" as {Id(i)}\n"
                                     : $"participant \"{p.Nombre}:{p.Tipo.Name}\\n<<{p.Capa}>>\" as {Id(i)}\n");
        }
        void Escribir(IEnumerable<Paso> pasos)
        {
            foreach (var paso in pasos)
            {
                if (paso is Mensaje m)
                    sb.Append($"{Id(m.De)} {(m.Retorno ? "-->" : "->")} {Id(m.A)} : {m.Texto}\n");
                else
                {
                    var f = (Fragmento)paso;
                    for (int i = 0; i < f.Operandos.Count; i++)
                    {
                        sb.Append(i == 0 ? $"{f.Operador} {f.Operandos[i].Guarda}\n" : $"else {f.Operandos[i].Guarda}\n");
                        Escribir(f.Operandos[i].Pasos);
                    }
                    sb.Append("end\n");
                }
            }
        }
        sb.Append("autoactivate off\n");
        Escribir(d.Pasos);
        return sb.Append("@enduml\n").ToString();
    }
}
