namespace CDC.Vista
{
    partial class FrmPrincipal
    {
        /// <summary>Variable del diseñador necesaria.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Limpia los recursos que se estén usando.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. Se puede modificar con el Diseñador de Visual Studio.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.encabezado = new CDC.Estilos.EncabezadoInstitucional();
            this.flpInstitucion = new System.Windows.Forms.FlowLayoutPanel();
            this.lblUniversidad = new System.Windows.Forms.Label();
            this.lblFacultad = new System.Windows.Forms.Label();
            this.flpUsuario = new System.Windows.Forms.FlowLayoutPanel();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.flpInsignias = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEstado = new System.Windows.Forms.Label();
            this.pnlLateral = new System.Windows.Forms.Panel();
            this.flpMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCambiarUsuario = new CDC.Estilos.BotonMenu();
            this.pnlMarca = new System.Windows.Forms.Panel();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblNombreApp = new System.Windows.Forms.Label();
            this.pnlContenido.SuspendLayout();
            this.encabezado.SuspendLayout();
            this.flpInstitucion.SuspendLayout();
            this.flpUsuario.SuspendLayout();
            this.flpInsignias.SuspendLayout();
            this.pnlLateral.SuspendLayout();
            this.flpMenu.SuspendLayout();
            this.pnlMarca.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContenido
            // 
            this.pnlContenido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(243)))));
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(28, 20, 28, 12);
            this.pnlContenido.Name = "pnlContenido";
            // 
            // encabezado
            // 
            this.encabezado.Controls.Add(this.flpInstitucion);
            this.encabezado.Controls.Add(this.flpUsuario);
            this.encabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.encabezado.Size = new System.Drawing.Size(1360, 74);
            this.encabezado.Name = "encabezado";
            this.encabezado.Resize += new System.EventHandler(this.encabezado_Resize);
            // 
            // flpInstitucion
            // 
            this.flpInstitucion.Controls.Add(this.lblUniversidad);
            this.flpInstitucion.Controls.Add(this.lblFacultad);
            this.flpInstitucion.BackColor = System.Drawing.Color.Transparent;
            this.flpInstitucion.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpInstitucion.WrapContents = false;
            this.flpInstitucion.AutoSize = true;
            this.flpInstitucion.Location = new System.Drawing.Point(28, 12);
            this.flpInstitucion.Name = "flpInstitucion";
            // 
            // lblUniversidad
            // 
            this.lblUniversidad.AutoSize = true;
            this.lblUniversidad.BackColor = System.Drawing.Color.Transparent;
            this.lblUniversidad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUniversidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblUniversidad.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblUniversidad.Text = "Universidad Tecnológica de Panamá";
            this.lblUniversidad.Name = "lblUniversidad";
            // 
            // lblFacultad
            // 
            this.lblFacultad.AutoSize = true;
            this.lblFacultad.BackColor = System.Drawing.Color.Transparent;
            this.lblFacultad.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacultad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.lblFacultad.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblFacultad.Text = "Facultad de Ingeniería de Sistemas Computacionales";
            this.lblFacultad.Name = "lblFacultad";
            // 
            // flpUsuario
            // 
            this.flpUsuario.Controls.Add(this.lblUsuario);
            this.flpUsuario.Controls.Add(this.flpInsignias);
            this.flpUsuario.BackColor = System.Drawing.Color.Transparent;
            this.flpUsuario.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpUsuario.WrapContents = false;
            this.flpUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flpUsuario.AutoSize = true;
            this.flpUsuario.Location = new System.Drawing.Point(1100, 10);
            this.flpUsuario.Name = "flpUsuario";
            this.flpUsuario.SizeChanged += new System.EventHandler(this.encabezado_Resize);
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.BackColor = System.Drawing.Color.Transparent;
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.lblUsuario.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblUsuario.Text = "Usuario de demostración";
            this.lblUsuario.Name = "lblUsuario";
            // 
            // flpInsignias
            // 
            this.flpInsignias.BackColor = System.Drawing.Color.Transparent;
            this.flpInsignias.AutoSize = true;
            this.flpInsignias.Margin = new System.Windows.Forms.Padding(0);
            this.flpInsignias.WrapContents = false;
            this.flpInsignias.Name = "flpInsignias";
            // 
            // lblEstado
            // 
            this.lblEstado.BackColor = System.Drawing.Color.White;
            this.lblEstado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblEstado.Size = new System.Drawing.Size(1360, 28);
            this.lblEstado.Text = "  Persistencia";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEstado.Name = "lblEstado";
            // 
            // pnlLateral
            // 
            this.pnlLateral.Controls.Add(this.flpMenu);
            this.pnlLateral.Controls.Add(this.btnCambiarUsuario);
            this.pnlLateral.Controls.Add(this.pnlMarca);
            this.pnlLateral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.pnlLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLateral.Size = new System.Drawing.Size(248, 820);
            this.pnlLateral.Name = "pnlLateral";
            // 
            // flpMenu
            // 
            this.flpMenu.BackColor = System.Drawing.Color.Transparent;
            this.flpMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMenu.WrapContents = false;
            this.flpMenu.AutoScroll = true;
            this.flpMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.flpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMenu.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flpMenu.Name = "flpMenu";
            // 
            // btnCambiarUsuario
            // 
            this.btnCambiarUsuario.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnCambiarUsuario.Icono = "\uE748";
            this.btnCambiarUsuario.Text = "Cerrar sesión";
            this.btnCambiarUsuario.Name = "btnCambiarUsuario";
            this.btnCambiarUsuario.Click += new System.EventHandler(this.btnCambiarUsuario_Click);
            // 
            // pnlMarca
            // 
            this.pnlMarca.Controls.Add(this.lblMarca);
            this.pnlMarca.Controls.Add(this.lblNombreApp);
            this.pnlMarca.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.pnlMarca.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMarca.Size = new System.Drawing.Size(248, 96);
            this.pnlMarca.Name = "pnlMarca";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.BackColor = System.Drawing.Color.Transparent;
            this.lblMarca.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMarca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblMarca.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblMarca.Text = "CDC";
            this.lblMarca.Location = new System.Drawing.Point(22, 14);
            this.lblMarca.Name = "lblMarca";
            // 
            // lblNombreApp
            // 
            this.lblNombreApp.AutoSize = true;
            this.lblNombreApp.BackColor = System.Drawing.Color.Transparent;
            this.lblNombreApp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreApp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(227)))), ((int)(((byte)(214)))));
            this.lblNombreApp.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNombreApp.Text = "Campus Digital Companion";
            this.lblNombreApp.Location = new System.Drawing.Point(25, 60);
            this.lblNombreApp.Name = "lblNombreApp";
            // 
            // FrmPrincipal
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(243)))));
            this.ClientSize = new System.Drawing.Size(1360, 820);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1120, 720);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CDC · Campus Digital Companion";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.encabezado);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.pnlLateral);
            this.Name = "FrmPrincipal";
            this.Shown += new System.EventHandler(this.FrmPrincipal_Shown);
            this.pnlMarca.ResumeLayout(false);
            this.pnlMarca.PerformLayout();
            this.flpMenu.ResumeLayout(false);
            this.flpMenu.PerformLayout();
            this.pnlLateral.ResumeLayout(false);
            this.pnlLateral.PerformLayout();
            this.flpInsignias.ResumeLayout(false);
            this.flpInsignias.PerformLayout();
            this.flpUsuario.ResumeLayout(false);
            this.flpUsuario.PerformLayout();
            this.flpInstitucion.ResumeLayout(false);
            this.flpInstitucion.PerformLayout();
            this.encabezado.ResumeLayout(false);
            this.encabezado.PerformLayout();
            this.pnlContenido.ResumeLayout(false);
            this.pnlContenido.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlContenido;
        private CDC.Estilos.EncabezadoInstitucional encabezado;
        private System.Windows.Forms.FlowLayoutPanel flpInstitucion;
        private System.Windows.Forms.Label lblUniversidad;
        private System.Windows.Forms.Label lblFacultad;
        private System.Windows.Forms.FlowLayoutPanel flpUsuario;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.FlowLayoutPanel flpInsignias;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Panel pnlLateral;
        private System.Windows.Forms.FlowLayoutPanel flpMenu;
        private CDC.Estilos.BotonMenu btnCambiarUsuario;
        private System.Windows.Forms.Panel pnlMarca;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblNombreApp;
    }
}
