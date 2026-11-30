namespace CDC.Estilos;

/// <summary>Encabezado blanco con línea institucional verde inferior.</summary>
public class EncabezadoInstitucional : Panel
{
    public EncabezadoInstitucional()
    {
        BackColor = Tema.PanelBlanco;
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var linea = new SolidBrush(Tema.VerdePrincipal);
        e.Graphics.FillRectangle(linea, 0, Height - 3, Width, 3);
    }
}
