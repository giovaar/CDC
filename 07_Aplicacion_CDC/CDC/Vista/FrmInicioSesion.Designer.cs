namespace CDC.Vista
{
    partial class FrmInicioSesion
    {
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.lblTitulo = new Label();
            this.lblTitulo.Location = new Point(32, 24);
            this.lblTitulo.Size = new Size(426, 44);
            this.lblTitulo.Text = "Campus Digital Companion";
            this.lblTitulo.ForeColor = Color.FromArgb(18, 61, 43);
            this.lblTitulo.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.Controls.Add(this.lblTitulo);
            this.lblAyuda = new Label();
            this.lblAyuda.Location = new Point(32, 70);
            this.lblAyuda.Size = new Size(426, 23);
            this.lblAyuda.Text = "Inicie sesión para acceder a CDC.";
            this.lblAyuda.ForeColor = Color.FromArgb(18, 61, 43);
            this.Controls.Add(this.lblAyuda);
            this.lblIdentidad = new Label();
            this.lblIdentidad.Location = new Point(32, 105);
            this.lblIdentidad.Size = new Size(426, 23);
            this.lblIdentidad.Text = "Usuario o correo";
            this.lblIdentidad.ForeColor = Color.FromArgb(18, 61, 43);
            this.Controls.Add(this.lblIdentidad);
            this.txtIdentidad = new TextBox();
            this.txtIdentidad.Location = new Point(32, 130);
            this.txtIdentidad.Size = new Size(426, 29);
            this.txtIdentidad.MaxLength = 150;
            this.txtIdentidad.Name = "txtIdentidad";
            this.Controls.Add(this.txtIdentidad);
            this.lblClave = new Label();
            this.lblClave.Location = new Point(32, 169);
            this.lblClave.Size = new Size(426, 23);
            this.lblClave.Text = "Contraseña";
            this.lblClave.ForeColor = Color.FromArgb(18, 61, 43);
            this.Controls.Add(this.lblClave);
            this.txtClave = new TextBox();
            this.txtClave.Location = new Point(32, 194);
            this.txtClave.Size = new Size(426, 29);
            this.txtClave.MaxLength = 128;
            this.txtClave.Name = "txtClave";
            this.txtClave.UseSystemPasswordChar = true;
            this.Controls.Add(this.txtClave);
            this.chkMostrar = new CheckBox();
            this.chkMostrar.Location = new Point(32, 234);
            this.chkMostrar.Size = new Size(426, 27);
            this.chkMostrar.Text = "Mostrar contraseña";
            this.Controls.Add(this.chkMostrar);
            this.lblEstado = new Label();
            this.lblEstado.Location = new Point(32, 268);
            this.lblEstado.Size = new Size(426, 48);
            this.lblEstado.Text = "";
            this.lblEstado.ForeColor = Color.FromArgb(59, 74, 65);
            this.Controls.Add(this.lblEstado);
            this.btnAceptar = new Button();
            this.btnAceptar.Location = new Point(32, 325);
            this.btnAceptar.Size = new Size(200, 37);
            this.btnAceptar.Text = "Iniciar sesión";
            this.btnAceptar.BackColor = Color.FromArgb(21, 96, 62);
            this.btnAceptar.ForeColor = Color.White;
            this.btnAceptar.FlatStyle = FlatStyle.Flat;
            this.btnAceptar.UseVisualStyleBackColor = false;
            this.Controls.Add(this.btnAceptar);
            this.btnAlternativa = new Button();
            this.btnAlternativa.Location = new Point(247, 325);
            this.btnAlternativa.Size = new Size(211, 37);
            this.btnAlternativa.Text = "Registro de estudiante";
            this.Controls.Add(this.btnAlternativa);
            this.lblModo = new Label();
            this.lblModo.Location = new Point(32, 378);
            this.lblModo.Size = new Size(426, 49);
            this.lblModo.Text = "";
            this.lblModo.ForeColor = Color.FromArgb(59, 74, 65);
            this.Controls.Add(this.lblModo);
            this.chkMostrar.CheckedChanged += new EventHandler(this.Mostrar_CheckedChanged);
            this.btnAceptar.Click += new EventHandler(this.Iniciar_Click);
            this.btnAlternativa.Click += new EventHandler(this.Registrar_Click);
            this.AcceptButton = this.btnAceptar;
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 249, 246);
            this.ClientSize = new Size(490, 445);
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "CDC · Inicio de sesión";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblTitulo = null!;
        private Label lblAyuda = null!;
        private Label lblIdentidad = null!;
        private TextBox txtIdentidad = null!;
        private Label lblClave = null!;
        private TextBox txtClave = null!;
        private CheckBox chkMostrar = null!;
        private Label lblEstado = null!;
        private Button btnAceptar = null!;
        private Button btnAlternativa = null!;
        private Label lblModo = null!;
    }
}
