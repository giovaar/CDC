using System.ComponentModel;

namespace CDC.Estilos;

/// <summary>Botón del menú lateral con icono, estado activo y marca de ampliación propuesta.</summary>
public class BotonMenu : Button
{
    private string icono = "";
    private bool ampliacion;
    private bool activo;
    private bool sobre;

    public BotonMenu()
    {
        Size = new Size(248, 46);
        Margin = new Padding(0, 0, 0, 2);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        BackColor = Tema.VerdeOscuro;
        ForeColor = Tema.TextoMenu;
        Font = Tema.Menu;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        MouseEnter += (_, _) => { sobre = true; Invalidate(); };
        MouseLeave += (_, _) => { sobre = false; Invalidate(); };
    }

    public BotonMenu(string texto, string icono, bool ampliacion = false) : this()
    {
        Text = texto;
        this.icono = icono;
        this.ampliacion = ampliacion;
    }

    [Category("CDC"), Description("Glifo de Segoe MDL2 Assets."), DefaultValue("")]
    public string Icono { get => icono; set { icono = value; Invalidate(); } }

    [Category("CDC"), Description("Muestra el punto de ampliación propuesta."), DefaultValue(false)]
    public bool Ampliacion { get => ampliacion; set { ampliacion = value; Invalidate(); } }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Activo { get => activo; set { activo = value; Invalidate(); } }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var fondo = activo ? Tema.VerdePrincipal : sobre ? Tema.VerdeMenuHover : Tema.VerdeOscuro;
        using (var b = new SolidBrush(fondo)) g.FillRectangle(b, ClientRectangle);
        if (activo) using (var acento = new SolidBrush(Tema.VerdeSecundario)) g.FillRectangle(acento, 0, 0, 5, Height);
        var color = activo ? Color.White : Tema.TextoMenu;
        TextRenderer.DrawText(g, icono, Tema.Icono, new Rectangle(22, 0, 28, Height), color,
                              TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        using var fuente = activo ? new Font(Tema.Familia, 10.5f, FontStyle.Bold) : (Font)Font.Clone();
        TextRenderer.DrawText(g, Text, fuente, new Rectangle(60, 0, Width - 60, Height), color,
                              TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        if (ampliacion)
        {
            using var p = new SolidBrush(ColorTranslator.FromHtml("#F2B544"));
            g.FillEllipse(p, new Rectangle(Width - 26, Height / 2 - 4, 8, 8));
        }
    }
}
