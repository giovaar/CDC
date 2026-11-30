namespace CDC.Estilos;

/// <summary>Panel blanco con borde suave: contenedor estándar de secciones (editable en el diseñador).</summary>
public class Tarjeta : Panel
{
    public Tarjeta()
    {
        BackColor = Tema.PanelBlanco;
        Padding = new Padding(Tema.Espacio);
        Margin = new Padding(0, 0, Tema.Espacio, Tema.Espacio);
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Tema.Borde);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}
