namespace CDC.Vista
{
    partial class ModuloBase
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
            this.Contenido = new System.Windows.Forms.Panel();
            this.flpCabecera = new System.Windows.Forms.FlowLayoutPanel();
            this.flpTitulo = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.insAmpliacion = new CDC.Estilos.Insignia();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.Contenido.SuspendLayout();
            this.flpCabecera.SuspendLayout();
            this.flpTitulo.SuspendLayout();
            this.SuspendLayout();
            // 
            // Contenido
            // 
            this.Contenido.BackColor = System.Drawing.Color.Transparent;
            this.Contenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Contenido.Name = "Contenido";
            // 
            // flpCabecera
            // 
            this.flpCabecera.Controls.Add(this.flpTitulo);
            this.flpCabecera.Controls.Add(this.lblDescripcion);
            this.flpCabecera.BackColor = System.Drawing.Color.Transparent;
            this.flpCabecera.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpCabecera.WrapContents = false;
            this.flpCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpCabecera.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.flpCabecera.Size = new System.Drawing.Size(1000, 72);
            this.flpCabecera.Name = "flpCabecera";
            // 
            // flpTitulo
            // 
            this.flpTitulo.Controls.Add(this.lblTitulo);
            this.flpTitulo.Controls.Add(this.insAmpliacion);
            this.flpTitulo.BackColor = System.Drawing.Color.Transparent;
            this.flpTitulo.AutoSize = true;
            this.flpTitulo.Margin = new System.Windows.Forms.Padding(0);
            this.flpTitulo.WrapContents = false;
            this.flpTitulo.Name = "flpTitulo";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTitulo.Text = "Título del módulo";
            this.lblTitulo.Name = "lblTitulo";
            // 
            // insAmpliacion
            // 
            this.insAmpliacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(224)))));
            this.insAmpliacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(91)))), ((int)(((byte)(0)))));
            this.insAmpliacion.Text = "AMPLIACIÓN PROPUESTA · PENDIENTE DE CONFIRMACIÓN";
            this.insAmpliacion.Visible = false;
            this.insAmpliacion.Name = "insAmpliacion";
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.BackColor = System.Drawing.Color.Transparent;
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblDescripcion.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblDescripcion.Text = "Descripción del módulo";
            this.lblDescripcion.Name = "lblDescripcion";
            // 
            // ModuloBase
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(243)))));
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Size = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.Contenido);
            this.Controls.Add(this.flpCabecera);
            this.Name = "ModuloBase";
            this.flpTitulo.ResumeLayout(false);
            this.flpTitulo.PerformLayout();
            this.flpCabecera.ResumeLayout(false);
            this.flpCabecera.PerformLayout();
            this.Contenido.ResumeLayout(false);
            this.Contenido.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        protected System.Windows.Forms.Panel Contenido;
        private System.Windows.Forms.FlowLayoutPanel flpCabecera;
        private System.Windows.Forms.FlowLayoutPanel flpTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private CDC.Estilos.Insignia insAmpliacion;
        private System.Windows.Forms.Label lblDescripcion;
    }
}
