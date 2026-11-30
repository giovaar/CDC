using System.ComponentModel;

namespace CDC.Estilos;

/// <summary>Indicador numérico del panel académico. Título e icono se editan en el diseñador.</summary>
public class TarjetaIndicador : Tarjeta
{
    private readonly Label lblIcono;
    private readonly Label lblTitulo;
    private readonly Label lblValor;
    private readonly Label lblDetalle;

    public TarjetaIndicador()
    {
        Height = 112;
        lblIcono = new Label { Font = new Font(Tema.FamiliaIconos, 18f), ForeColor = Tema.VerdePrincipal, AutoSize = true,
                               Location = new Point(Tema.Espacio, Tema.Espacio + 4), BackColor = Color.Transparent };
        lblTitulo = Tema.Etiqueta("Indicador", Tema.Pequena, Tema.TextoSecundario);
        lblTitulo.Location = new Point(Tema.Espacio + 40, Tema.Espacio);
        lblValor = Tema.Etiqueta("—", Tema.Indicador, Tema.VerdeOscuro);
        lblValor.Location = new Point(Tema.Espacio + 36, Tema.Espacio + 18);
        lblDetalle = Tema.Etiqueta("", Tema.Pequena, Tema.TextoSecundario);
        lblDetalle.Location = new Point(Tema.Espacio + 40, Tema.Espacio + 62);
        Controls.AddRange([lblIcono, lblTitulo, lblValor, lblDetalle]);
    }

    [Category("CDC"), Description("Título del indicador."), DefaultValue("Indicador")]
    public string Titulo
    {
        get => lblTitulo.Text;
        set => lblTitulo.Text = value;
    }

    [Category("CDC"), Description("Glifo de la fuente Segoe MDL2 Assets."), DefaultValue("")]
    public string Icono
    {
        get => lblIcono.Text;
        set => lblIcono.Text = value;
    }

    public void Mostrar(string valor, string detalle)
    {
        lblValor.Text = valor;
        lblDetalle.Text = detalle;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var acento = new SolidBrush(Tema.VerdeSecundario);
        e.Graphics.FillRectangle(acento, 0, 0, 4, Height);
    }
}
