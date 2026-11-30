namespace CDC.Estilos;

/// <summary>Comportamiento de distribución que se aplica en ejecución a controles creados en el diseñador.</summary>
public static class Diseno
{
    /// <summary>Hace que una columna de campos ocupe el ancho disponible y solo se desplace en vertical.</summary>
    public static void AdaptarFormulario(FlowLayoutPanel f)
    {
        SoloDesplazamientoVertical(f);
        f.Resize += (_, _) => AjustarAnchos(f);
        f.ControlAdded += (_, _) => AjustarAnchos(f);
        AjustarAnchos(f);
    }

    /// <summary>Desactiva la barra horizontal de un contenedor con desplazamiento automático.</summary>
    public static void SoloDesplazamientoVertical(ScrollableControl c)
    {
        c.AutoScroll = false;
        c.HorizontalScroll.Maximum = 0;
        c.HorizontalScroll.Enabled = false;
        c.HorizontalScroll.Visible = false;
        c.AutoScroll = true;
    }

    /// <summary>Los campos ocupan el ancho disponible para evitar el desplazamiento horizontal.</summary>
    public static void AjustarAnchos(FlowLayoutPanel f)
    {
        int ancho = f.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 12;
        if (ancho < 120) return;
        foreach (Control c in f.Controls)
        {
            if (c is Label etiqueta) { etiqueta.MaximumSize = new Size(ancho, 0); continue; }
            if (c is CheckBox || c is Button) continue;
            if (c is FlowLayoutPanel fila)
            {
                if (fila.Tag as string != "fila-doble")
                {
                    fila.MaximumSize = new Size(ancho, 0); // las barras de botones pasan a la línea siguiente
                    continue;
                }
                var campos = fila.Controls.OfType<DateTimePicker>().ToList();
                int separadores = fila.Controls.Cast<Control>().Except(campos).Sum(x => x.Width + x.Margin.Horizontal);
                foreach (var dtp in campos) dtp.Width = Math.Max(90, (ancho - separadores) / campos.Count - 4);
                continue;
            }
            c.Width = ancho;
        }
        // Recalcula el área desplazable con los anchos nuevos (evita una barra horizontal residual).
        f.AutoScrollMinSize = Size.Empty;
        f.PerformLayout();
        if (f.HorizontalScroll.Visible) SoloDesplazamientoVertical(f);
    }

    /// <summary>Atenúa los botones primarios deshabilitados, como en la versión anterior.</summary>
    public static void AtenuarBotonesPrimarios(Control raiz)
    {
        foreach (Control c in raiz.Controls)
        {
            if (c is Button b && b is not BotonMenu && b.BackColor.ToArgb() == Tema.VerdePrincipal.ToArgb())
            {
                void Aplicar() => b.BackColor = b.Enabled ? Tema.VerdePrincipal : ColorTranslator.FromHtml("#A9C7B4");
                b.EnabledChanged += (_, _) => Aplicar();
                Aplicar();
            }
            AtenuarBotonesPrimarios(c);
        }
    }

    /// <summary>Ajustes de ejecución para una vista creada en el diseñador: tablas sin columnas automáticas
    /// y botones primarios atenuados al deshabilitarse.</summary>
    public static void PrepararVista(Control raiz)
    {
        foreach (var tabla in Descendientes(raiz).OfType<DataGridView>()) PrepararTabla(tabla);
        AtenuarBotonesPrimarios(raiz);
    }

    private static IEnumerable<Control> Descendientes(Control raiz) =>
        raiz.Controls.Cast<Control>().SelectMany(c => new[] { c }.Concat(Descendientes(c)));

    /// <summary>Prepara una tabla creada en el diseñador: sin columnas automáticas.</summary>
    public static void PrepararTabla(DataGridView tabla) => tabla.AutoGenerateColumns = false;
}
