namespace CDC.Vista
{
    partial class FrmSeleccionUsuario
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
            this.pnlCuerpo = new System.Windows.Forms.Panel();
            this.lstUsuarios = new System.Windows.Forms.ListBox();
            this.lblTituloLista = new System.Windows.Forms.Label();
            this.lblAviso = new System.Windows.Forms.Label();
            this.flpBotones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEntrar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.lblPersistencia = new System.Windows.Forms.Label();
            this.pnlBanda = new System.Windows.Forms.Panel();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblNombreApp = new System.Windows.Forms.Label();
            this.pnlCuerpo.SuspendLayout();
            this.flpBotones.SuspendLayout();
            this.pnlBanda.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCuerpo
            // 
            this.pnlCuerpo.Controls.Add(this.lstUsuarios);
            this.pnlCuerpo.Controls.Add(this.lblTituloLista);
            this.pnlCuerpo.Controls.Add(this.lblAviso);
            this.pnlCuerpo.Controls.Add(this.flpBotones);
            this.pnlCuerpo.Controls.Add(this.lblPersistencia);
            this.pnlCuerpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCuerpo.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.pnlCuerpo.Name = "pnlCuerpo";
            // 
            // lstUsuarios
            // 
            this.lstUsuarios.BackColor = System.Drawing.Color.White;
            this.lstUsuarios.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstUsuarios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstUsuarios.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstUsuarios.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstUsuarios.FormattingEnabled = true;
            this.lstUsuarios.IntegralHeight = false;
            this.lstUsuarios.ItemHeight = 52;
            this.lstUsuarios.Name = "lstUsuarios";
            this.lstUsuarios.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstUsuarios_DrawItem);
            this.lstUsuarios.DoubleClick += new System.EventHandler(this.lstUsuarios_DoubleClick);
            this.lstUsuarios.SelectedIndexChanged += new System.EventHandler(this.lstUsuarios_SelectedIndexChanged);
            // 
            // lblTituloLista
            // 
            this.lblTituloLista.AutoSize = true;
            this.lblTituloLista.BackColor = System.Drawing.Color.Transparent;
            this.lblTituloLista.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloLista.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.lblTituloLista.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTituloLista.Text = "Seleccione con quién desea recorrer CDC";
            this.lblTituloLista.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloLista.Padding = new System.Windows.Forms.Padding(0, 12, 0, 8);
            this.lblTituloLista.Name = "lblTituloLista";
            // 
            // lblAviso
            // 
            this.lblAviso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(224)))));
            this.lblAviso.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAviso.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAviso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(91)))), ((int)(((byte)(0)))));
            this.lblAviso.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.lblAviso.Size = new System.Drawing.Size(512, 64);
            this.lblAviso.Text = "Modo demostración. Esta selección NO es un inicio de sesión ni un mecanismo de seguridad: solo permite recorrer la interfaz de cada rol con usuarios y datos ficticios.";
            this.lblAviso.Name = "lblAviso";
            // 
            // flpBotones
            // 
            this.flpBotones.Controls.Add(this.btnEntrar);
            this.flpBotones.Controls.Add(this.btnSalir);
            this.flpBotones.BackColor = System.Drawing.Color.Transparent;
            this.flpBotones.AutoSize = true;
            this.flpBotones.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpBotones.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flpBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpBotones.Name = "flpBotones";
            this.flpBotones.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            // 
            // btnEntrar
            // 
            this.btnEntrar.AutoSize = true;
            this.btnEntrar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEntrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEntrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEntrar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEntrar.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnEntrar.Text = "Entrar a la demostración";
            this.btnEntrar.UseVisualStyleBackColor = false;
            this.btnEntrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnEntrar.ForeColor = System.Drawing.Color.White;
            this.btnEntrar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnEntrar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(98)))), ((int)(((byte)(57)))));
            this.btnEntrar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.btnEntrar.Enabled = false;
            this.btnEntrar.Name = "btnEntrar";
            this.btnEntrar.Click += new System.EventHandler(this.btnEntrar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.AutoSize = true;
            this.btnSalir.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSalir.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.BackColor = System.Drawing.Color.White;
            this.btnSalir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnSalir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            this.btnSalir.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // lblPersistencia
            // 
            this.lblPersistencia.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblPersistencia.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPersistencia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblPersistencia.Size = new System.Drawing.Size(512, 34);
            this.lblPersistencia.Text = "Persistencia";
            this.lblPersistencia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPersistencia.Name = "lblPersistencia";
            // 
            // pnlBanda
            // 
            this.pnlBanda.Controls.Add(this.lblMarca);
            this.pnlBanda.Controls.Add(this.lblNombreApp);
            this.pnlBanda.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.pnlBanda.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBanda.Size = new System.Drawing.Size(560, 96);
            this.pnlBanda.Name = "pnlBanda";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.BackColor = System.Drawing.Color.Transparent;
            this.lblMarca.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMarca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblMarca.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblMarca.Text = "CDC";
            this.lblMarca.Location = new System.Drawing.Point(24, 16);
            this.lblMarca.Name = "lblMarca";
            // 
            // lblNombreApp
            // 
            this.lblNombreApp.AutoSize = true;
            this.lblNombreApp.BackColor = System.Drawing.Color.Transparent;
            this.lblNombreApp.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreApp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(227)))), ((int)(((byte)(214)))));
            this.lblNombreApp.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNombreApp.Text = "Campus Digital Companion";
            this.lblNombreApp.Location = new System.Drawing.Point(26, 58);
            this.lblNombreApp.Name = "lblNombreApp";
            // 
            // FrmSeleccionUsuario
            // 
            this.AcceptButton = this.btnEntrar;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(243)))));
            this.CancelButton = this.btnSalir;
            this.ClientSize = new System.Drawing.Size(560, 560);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CDC · Selección de usuario de demostración";
            this.Controls.Add(this.pnlCuerpo);
            this.Controls.Add(this.pnlBanda);
            this.Name = "FrmSeleccionUsuario";
            this.Load += new System.EventHandler(this.FrmSeleccionUsuario_Load);
            this.pnlBanda.ResumeLayout(false);
            this.pnlBanda.PerformLayout();
            this.flpBotones.ResumeLayout(false);
            this.flpBotones.PerformLayout();
            this.pnlCuerpo.ResumeLayout(false);
            this.pnlCuerpo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlCuerpo;
        private System.Windows.Forms.ListBox lstUsuarios;
        private System.Windows.Forms.Label lblTituloLista;
        private System.Windows.Forms.Label lblAviso;
        private System.Windows.Forms.FlowLayoutPanel flpBotones;
        private System.Windows.Forms.Button btnEntrar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblPersistencia;
        private System.Windows.Forms.Panel pnlBanda;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblNombreApp;
    }
}
