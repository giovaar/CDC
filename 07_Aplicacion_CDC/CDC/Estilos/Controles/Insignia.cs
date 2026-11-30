namespace CDC.Estilos;

/// <summary>Insignia de texto (rol, estado o «Ampliación propuesta»). Texto y colores se editan en Properties.</summary>
public class Insignia : Label
{
    public Insignia()
    {
        AutoSize = true;
        Font = new Font(Tema.Familia, 8.5f, FontStyle.Bold);
        BackColor = Tema.VerdeSuave;
        ForeColor = Tema.VerdeOscuro;
        Padding = new Padding(8, 3, 8, 3);
        Margin = new Padding(8, 6, 0, 0);
    }

    /// <summary>Crea una insignia en tiempo de ejecución (encabezado de la ventana principal).</summary>
    public Insignia(string texto, Color fondo, Color frente) : this()
    {
        Text = texto;
        BackColor = fondo;
        ForeColor = frente;
    }
}
