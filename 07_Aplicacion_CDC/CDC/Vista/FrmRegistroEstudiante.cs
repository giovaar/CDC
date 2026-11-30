using CDC.Controlador;
using CDC.Estilos;

namespace CDC.Vista;

public partial class FrmRegistroEstudiante : Form
{
    private readonly ControladorSesion? controlador;

    public FrmRegistroEstudiante() => InitializeComponent();

    public FrmRegistroEstudiante(ControladorSesion controlador) : this() => this.controlador = controlador;

    internal string Correo => txtIdentidad.Text.Trim();

    private async void Registrar_Click(object? sender, EventArgs e)
    {
        if (controlador is null || !btnAceptar.Enabled) return;
        string clave = txtClave.Text;
        string invitacion = txtInvitacion.Text;
        if (string.IsNullOrWhiteSpace(Correo) || string.IsNullOrWhiteSpace(invitacion))
        {
            lblEstado.Text = "Escriba el correo autorizado y el código individual.";
            return;
        }
        if (!controlador.EsClaveValida(clave) || clave != txtConfirmar.Text)
        {
            lblEstado.Text = $"Las contraseñas deben coincidir, tener de {controlador.LongitudMinimaClave} a {controlador.LongitudMaximaClave} caracteres y contener algún carácter distinto de espacio.";
            return;
        }

        btnAceptar.Enabled = false;
        btnAlternativa.Enabled = false;
        ControlBox = false;
        lblEstado.Text = "Verificando la invitación…";
        txtClave.Clear();
        txtConfirmar.Clear();
        txtInvitacion.Clear();
        try
        {
            if (await controlador.RegistrarEstudianteAsync(Correo, invitacion, clave))
                DialogResult = DialogResult.OK;
            else
                lblEstado.Text = "No se pudo activar la cuenta. Verifique los datos de su invitación.";
        }
        catch (Exception ex)
        {
            Mensajes.Registrar(ex);
            lblEstado.Text = "No se pudo activar la cuenta. Vuelva a intentarlo más tarde.";
        }
        finally
        {
            ControlBox = true;
            btnAceptar.Enabled = true;
            btnAlternativa.Enabled = true;
        }
    }

    private void Mostrar_CheckedChanged(object? sender, EventArgs e)
    {
        txtClave.UseSystemPasswordChar = !chkMostrar.Checked;
        txtConfirmar.UseSystemPasswordChar = !chkMostrar.Checked;
    }
}
