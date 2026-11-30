using CDC.Controlador;
using CDC.Estilos;

namespace CDC.Vista;

public partial class FrmInicioSesion : Form
{
    private readonly ControladorSesion? controlador;

    public FrmInicioSesion() => InitializeComponent();

    public FrmInicioSesion(ControladorSesion controlador, string persistencia) : this()
    {
        this.controlador = controlador;
        lblModo.Text = persistencia;
    }

    internal static string? CapturarClaveDemostracion(ControladorSesion controlador, string persistencia)
    {
        using var captura = new FrmInicioSesion(controlador, persistencia);
        captura.Text = "Preparar acceso de demostración";
        captura.lblAyuda.Text = "Escriba la contraseña común para los siete perfiles.";
        captura.txtIdentidad.Visible = false;
        captura.lblIdentidad.Visible = false;
        captura.btnAlternativa.Visible = false;
        captura.chkMostrar.Visible = false;
        captura.lblClave.Location = captura.lblIdentidad.Location;
        captura.txtClave.Location = captura.txtIdentidad.Location;
        captura.btnAceptar.Text = "Preparar accesos";
        captura.ActiveControl = captura.txtClave;
        captura.btnAceptar.Click -= captura.Iniciar_Click;
        captura.btnAceptar.Click += (_, _) =>
        {
            if (controlador.EsClaveValida(captura.txtClave.Text))
                captura.DialogResult = DialogResult.OK;
            else
                captura.lblEstado.Text = $"Escriba de {controlador.LongitudMinimaClave} a {controlador.LongitudMaximaClave} caracteres.";
        };
        string? clave = captura.ShowDialog() == DialogResult.OK ? captura.txtClave.Text : null;
        captura.txtClave.Clear();
        return clave;
    }

    private async void Iniciar_Click(object? sender, EventArgs e)
    {
        if (controlador is null || !btnAceptar.Enabled) return;
        if (string.IsNullOrWhiteSpace(txtIdentidad.Text) || txtClave.TextLength == 0)
        {
            lblEstado.Text = "Escriba su usuario o correo y su contraseña.";
            return;
        }

        btnAceptar.Enabled = false;
        btnAlternativa.Enabled = false;
        ControlBox = false;
        lblEstado.Text = "Verificando…";
        string clave = txtClave.Text;
        txtClave.Clear();
        try
        {
            if (await controlador.IniciarAsync(txtIdentidad.Text, clave))
                DialogResult = DialogResult.OK;
            else
                lblEstado.Text = "No se pudo iniciar sesión. Verifique sus datos o inténtelo más tarde.";
        }
        catch (Exception ex)
        {
            Mensajes.Registrar(ex);
            lblEstado.Text = "No se pudo iniciar sesión. Vuelva a intentarlo más tarde.";
        }
        finally
        {
            ControlBox = true;
            btnAceptar.Enabled = true;
            btnAlternativa.Enabled = true;
        }
    }

    private void Registrar_Click(object? sender, EventArgs e)
    {
        if (controlador is null) return;
        using var registro = new FrmRegistroEstudiante(controlador);
        if (registro.ShowDialog(this) != DialogResult.OK) return;
        txtIdentidad.Text = registro.Correo;
        lblEstado.Text = "Cuenta activada. Ya puede iniciar sesión.";
        txtClave.Focus();
    }

    private void Mostrar_CheckedChanged(object? sender, EventArgs e) =>
        txtClave.UseSystemPasswordChar = !chkMostrar.Checked;
}
