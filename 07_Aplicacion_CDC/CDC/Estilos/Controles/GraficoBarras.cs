using System.ComponentModel;
using System.Drawing.Drawing2D;
using CDC.Controlador;

namespace CDC.Estilos;

/// <summary>Gráfico de barras horizontal dibujado con GDI+ (sin dependencias externas).</summary>
public class GraficoBarras : Panel
{
    private IReadOnlyList<EstadisticaMateria> datos = [];

    public GraficoBarras()
    {
        BackColor = Tema.PanelBlanco;
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<EstadisticaMateria> Datos
    {
        get => datos;
        set { datos = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (datos.Count == 0)
        {
            TextRenderer.DrawText(g, "No hay sesiones registradas en el período.", Tema.Subtitulo, ClientRectangle,
                                  Tema.TextoSecundario, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }
        const int etiqueta = 260, alto = 30, separacion = 18;
        int maximo = datos.Max(d => d.Minutos);
        int anchoUtil = Math.Max(50, Width - etiqueta - 140);
        for (int i = 0; i < datos.Count; i++)
        {
            var d = datos[i];
            int y = 12 + i * (alto + separacion);
            TextRenderer.DrawText(g, d.Materia, Tema.Base, new Rectangle(0, y, etiqueta - 12, alto), Tema.TextoPrincipal,
                                  TextFormatFlags.VerticalCenter | TextFormatFlags.Right | TextFormatFlags.EndEllipsis);
            int ancho = Math.Max(4, (int)(anchoUtil * (d.Minutos / (double)maximo)));
            using (var fondo = new SolidBrush(Tema.VerdeSuave)) g.FillRectangle(fondo, etiqueta, y, anchoUtil, alto);
            using (var barra = new SolidBrush(i == 0 ? Tema.VerdePrincipal : Tema.VerdeSecundario))
            using (var ruta = Tema.Redondeado(new Rectangle(etiqueta, y, ancho, alto), 4))
                g.FillPath(barra, ruta);
            TextRenderer.DrawText(g, $"{d.Minutos} min · {d.Sesiones} ses.", Tema.Pequena,
                                  new Point(etiqueta + anchoUtil + 10, y + 7), Tema.TextoSecundario);
        }
    }
}
