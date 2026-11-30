using System.Drawing.Drawing2D;

namespace CDC.Estilos;

public enum EstiloBoton { Primario, Secundario, Peligro, Enlace }

/// <summary>
/// Identidad visual centralizada de CDC (paleta provisional verde FISC, D-20).
/// Cambiar un color o una fuente aquí lo aplica a todas las pantallas.
/// </summary>
public static class Tema
{
    // Paleta institucional provisional
    public static readonly Color VerdeOscuro = ColorTranslator.FromHtml("#123D2B");
    public static readonly Color VerdePrincipal = ColorTranslator.FromHtml("#247A48");
    public static readonly Color VerdeSecundario = ColorTranslator.FromHtml("#4CAF70");
    public static readonly Color FondoClaro = ColorTranslator.FromHtml("#F2F6F3");
    public static readonly Color PanelBlanco = ColorTranslator.FromHtml("#FFFFFF");

    // Colores de apoyo derivados
    public static readonly Color VerdeHover = ColorTranslator.FromHtml("#1C6239");
    public static readonly Color VerdeMenuHover = ColorTranslator.FromHtml("#1B5239");
    public static readonly Color VerdeSuave = ColorTranslator.FromHtml("#E3F1E8");
    public static readonly Color TextoPrincipal = ColorTranslator.FromHtml("#1E2B24");
    public static readonly Color TextoSecundario = ColorTranslator.FromHtml("#5E6B64");
    public static readonly Color TextoMenu = ColorTranslator.FromHtml("#CFE3D6");
    public static readonly Color Borde = ColorTranslator.FromHtml("#D8E3DC");
    public static readonly Color FilaAlterna = ColorTranslator.FromHtml("#F7FAF8");
    public static readonly Color Error = ColorTranslator.FromHtml("#B3261E");
    public static readonly Color Advertencia = ColorTranslator.FromHtml("#9A5B00");
    public static readonly Color AdvertenciaSuave = ColorTranslator.FromHtml("#FFF4E0");

    // Tipografía
    public const string Familia = "Segoe UI";
    public const string FamiliaIconos = "Segoe MDL2 Assets";
    public static readonly Font Base = new(Familia, 10f);
    public static readonly Font Negrita = new(Familia, 10f, FontStyle.Bold);
    public static readonly Font Pequena = new(Familia, 9f);
    public static readonly Font Titulo = new(Familia, 17f, FontStyle.Bold);
    public static readonly Font Subtitulo = new(Familia, 10.5f);
    public static readonly Font Seccion = new(Familia, 11.5f, FontStyle.Bold);
    public static readonly Font Indicador = new(Familia, 22f, FontStyle.Bold);
    public static readonly Font Menu = new(Familia, 10.5f);
    public static readonly Font Icono = new(FamiliaIconos, 12f);

    public const int Espacio = 16;

    public static Button Boton(string texto, EstiloBoton estilo = EstiloBoton.Primario)
    {
        var b = new Button
        {
            Text = texto,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlatStyle = FlatStyle.Flat,
            Font = estilo == EstiloBoton.Enlace ? Base : Negrita,
            Padding = new Padding(14, 6, 14, 6),
            Margin = new Padding(0, 0, 8, 0),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        b.FlatAppearance.BorderSize = 1;
        switch (estilo)
        {
            case EstiloBoton.Primario:
                b.BackColor = VerdePrincipal; b.ForeColor = Color.White;
                b.FlatAppearance.BorderColor = VerdePrincipal;
                b.FlatAppearance.MouseOverBackColor = VerdeHover;
                b.FlatAppearance.MouseDownBackColor = VerdeOscuro;
                break;
            case EstiloBoton.Secundario:
                b.BackColor = PanelBlanco; b.ForeColor = VerdePrincipal;
                b.FlatAppearance.BorderColor = VerdePrincipal;
                b.FlatAppearance.MouseOverBackColor = VerdeSuave;
                b.FlatAppearance.MouseDownBackColor = VerdeSuave;
                break;
            case EstiloBoton.Peligro:
                b.BackColor = PanelBlanco; b.ForeColor = Error;
                b.FlatAppearance.BorderColor = Error;
                b.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#FBEAEA");
                break;
            default:
                b.BackColor = Color.Transparent; b.ForeColor = VerdePrincipal;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = VerdeSuave;
                break;
        }
        b.EnabledChanged += (_, _) =>
        {
            if (estilo == EstiloBoton.Primario)
                b.BackColor = b.Enabled ? VerdePrincipal : ColorTranslator.FromHtml("#A9C7B4");
        };
        return b;
    }

    public static Label Etiqueta(string texto, Font? fuente = null, Color? color = null) => new()
    {
        Text = texto,
        AutoSize = true,
        Font = fuente ?? Base,
        ForeColor = color ?? TextoPrincipal,
        Margin = new Padding(0, 0, 0, 4),
        BackColor = Color.Transparent
    };

    /// <summary>Etiqueta de campo de formulario (encima del control).</summary>
    public static Label EtiquetaCampo(string texto) => Etiqueta(texto, Pequena, TextoSecundario);

    public static T Campo<T>(T control) where T : Control
    {
        control.Font = Base;
        control.ForeColor = TextoPrincipal;
        control.Margin = new Padding(0, 0, 0, 10);
        if (control is DateTimePicker d && d.Format == DateTimePickerFormat.Short)
        {
            d.Format = DateTimePickerFormat.Custom;
            d.CustomFormat = "dd/MM/yyyy";
        }
        switch (control)
        {
            case TextBox t: t.BorderStyle = BorderStyle.FixedSingle; break;
            case ComboBox c: c.DropDownStyle = ComboBoxStyle.DropDownList; c.FlatStyle = FlatStyle.System; break;
        }
        return control;
    }

    public static void EstilizarTabla(DataGridView g)
    {
        g.BackgroundColor = PanelBlanco;
        g.BorderStyle = BorderStyle.None;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Borde;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = VerdeOscuro, ForeColor = Color.White, Font = Negrita,
            SelectionBackColor = VerdeOscuro, SelectionForeColor = Color.White,
            Padding = new Padding(8, 0, 8, 0), Alignment = DataGridViewContentAlignment.MiddleLeft
        };
        g.ColumnHeadersHeight = 38;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = PanelBlanco, ForeColor = TextoPrincipal, Font = Base,
            SelectionBackColor = VerdeSuave, SelectionForeColor = TextoPrincipal,
            Padding = new Padding(8, 0, 8, 0), WrapMode = DataGridViewTriState.False
        };
        g.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = FilaAlterna };
        g.RowTemplate.Height = 34;
        g.RowHeadersVisible = false;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.ReadOnly = true;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.AutoGenerateColumns = false;
        g.Dock = DockStyle.Fill;
    }

    public static DataGridViewTextBoxColumn Columna(string propiedad, string encabezado, int peso = 100,
                                                    string? formato = null) => new()
    {
        DataPropertyName = propiedad,
        HeaderText = encabezado,
        FillWeight = peso,
        DefaultCellStyle = formato is null ? new DataGridViewCellStyle() : new DataGridViewCellStyle { Format = formato },
        SortMode = DataGridViewColumnSortMode.NotSortable
    };

    /// <summary>Rectángulo redondeado para tarjetas e insignias.</summary>
    public static GraphicsPath Redondeado(Rectangle r, int radio)
    {
        int d = radio * 2;
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}
