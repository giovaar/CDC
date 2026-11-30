namespace CDC.Estilos;

/// <summary>Mensaje de estado vacío que se superpone a una tabla sin registros.</summary>
public class EstadoVacio : Label
{
    public EstadoVacio()
    {
        Dock = DockStyle.Fill;
        TextAlign = ContentAlignment.MiddleCenter;
        Font = Tema.Subtitulo;
        ForeColor = Tema.TextoSecundario;
        BackColor = Tema.PanelBlanco;
        Visible = false;
    }
}
