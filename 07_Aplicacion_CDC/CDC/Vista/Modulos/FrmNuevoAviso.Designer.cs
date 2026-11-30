namespace CDC.Vista.Modulos
{
    partial class FrmNuevoAviso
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
            this.flpFormulario = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.txtMensaje = new System.Windows.Forms.TextBox();
            this.lblContador = new System.Windows.Forms.Label();
            this.lblDestinatarios = new System.Windows.Forms.Label();
            this.chkTodos = new System.Windows.Forms.CheckBox();
            this.lstDestinatarios = new System.Windows.Forms.CheckedListBox();
            this.flpBotones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.flpFormulario.SuspendLayout();
            this.flpBotones.SuspendLayout();
            this.SuspendLayout();
            // 
            // flpFormulario
            // 
            this.flpFormulario.Controls.Add(this.lblTitulo);
            this.flpFormulario.Controls.Add(this.txtTitulo);
            this.flpFormulario.Controls.Add(this.lblTipo);
            this.flpFormulario.Controls.Add(this.cmbTipo);
            this.flpFormulario.Controls.Add(this.lblMensaje);
            this.flpFormulario.Controls.Add(this.txtMensaje);
            this.flpFormulario.Controls.Add(this.lblContador);
            this.flpFormulario.Controls.Add(this.lblDestinatarios);
            this.flpFormulario.Controls.Add(this.chkTodos);
            this.flpFormulario.Controls.Add(this.lstDestinatarios);
            this.flpFormulario.BackColor = System.Drawing.Color.Transparent;
            this.flpFormulario.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpFormulario.WrapContents = false;
            this.flpFormulario.AutoScroll = true;
            this.flpFormulario.BackColor = System.Drawing.Color.White;
            this.flpFormulario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFormulario.Padding = new System.Windows.Forms.Padding(0);
            this.flpFormulario.Size = new System.Drawing.Size(448, 400);
            this.flpFormulario.Name = "flpFormulario";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTitulo.Text = "Título *";
            this.lblTitulo.Name = "lblTitulo";
            // 
            // txtTitulo
            // 
            this.txtTitulo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.txtTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtTitulo.MaxLength = 150;
            this.txtTitulo.Size = new System.Drawing.Size(448, 25);
            this.txtTitulo.Name = "txtTitulo";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.BackColor = System.Drawing.Color.Transparent;
            this.lblTipo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblTipo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTipo.Text = "Tipo de aviso";
            this.lblTipo.Name = "lblTipo";
            // 
            // cmbTipo
            // 
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cmbTipo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTipo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cmbTipo.Size = new System.Drawing.Size(448, 25);
            this.cmbTipo.Name = "cmbTipo";
            // 
            // lblMensaje
            // 
            this.lblMensaje.AutoSize = true;
            this.lblMensaje.BackColor = System.Drawing.Color.Transparent;
            this.lblMensaje.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMensaje.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblMensaje.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblMensaje.Text = "Mensaje *";
            this.lblMensaje.Name = "lblMensaje";
            // 
            // txtMensaje
            // 
            this.txtMensaje.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMensaje.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMensaje.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.txtMensaje.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtMensaje.Margin = new System.Windows.Forms.Padding(0);
            this.txtMensaje.MaxLength = 1000;
            this.txtMensaje.Multiline = true;
            this.txtMensaje.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMensaje.Size = new System.Drawing.Size(448, 110);
            this.txtMensaje.Name = "txtMensaje";
            this.txtMensaje.TextChanged += new System.EventHandler(this.txtMensaje_TextChanged);
            // 
            // lblContador
            // 
            this.lblContador.AutoSize = true;
            this.lblContador.BackColor = System.Drawing.Color.Transparent;
            this.lblContador.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContador.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblContador.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblContador.Text = "0 / 1000";
            this.lblContador.Margin = new System.Windows.Forms.Padding(0, 2, 0, 10);
            this.lblContador.Name = "lblContador";
            // 
            // lblDestinatarios
            // 
            this.lblDestinatarios.AutoSize = true;
            this.lblDestinatarios.BackColor = System.Drawing.Color.Transparent;
            this.lblDestinatarios.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestinatarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblDestinatarios.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblDestinatarios.Text = "Destinatarios *";
            this.lblDestinatarios.Name = "lblDestinatarios";
            // 
            // chkTodos
            // 
            this.chkTodos.AutoSize = true;
            this.chkTodos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTodos.Text = "Seleccionar todos";
            this.chkTodos.Name = "chkTodos";
            this.chkTodos.CheckedChanged += new System.EventHandler(this.chkTodos_CheckedChanged);
            // 
            // lstDestinatarios
            // 
            this.lstDestinatarios.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstDestinatarios.CheckOnClick = true;
            this.lstDestinatarios.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstDestinatarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.lstDestinatarios.FormattingEnabled = true;
            this.lstDestinatarios.IntegralHeight = false;
            this.lstDestinatarios.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lstDestinatarios.Size = new System.Drawing.Size(448, 170);
            this.lstDestinatarios.Name = "lstDestinatarios";
            // 
            // flpBotones
            // 
            this.flpBotones.Controls.Add(this.btnEnviar);
            this.flpBotones.Controls.Add(this.btnCancelar);
            this.flpBotones.BackColor = System.Drawing.Color.Transparent;
            this.flpBotones.AutoSize = true;
            this.flpBotones.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpBotones.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flpBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpBotones.Name = "flpBotones";
            // 
            // btnEnviar
            // 
            this.btnEnviar.AutoSize = true;
            this.btnEnviar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEnviar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnviar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnviar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEnviar.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnEnviar.Text = "Enviar aviso";
            this.btnEnviar.UseVisualStyleBackColor = false;
            this.btnEnviar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnEnviar.ForeColor = System.Drawing.Color.White;
            this.btnEnviar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnviar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnEnviar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(98)))), ((int)(((byte)(57)))));
            this.btnEnviar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.AutoSize = true;
            this.btnCancelar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCancelar.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.BackColor = System.Drawing.Color.White;
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnCancelar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            this.btnCancelar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // FrmNuevoAviso
            // 
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(500, 660);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Padding = new System.Windows.Forms.Padding(24);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nuevo aviso académico";
            this.Controls.Add(this.flpFormulario);
            this.Controls.Add(this.flpBotones);
            this.Name = "FrmNuevoAviso";
            this.flpBotones.ResumeLayout(false);
            this.flpBotones.PerformLayout();
            this.flpFormulario.ResumeLayout(false);
            this.flpFormulario.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpFormulario;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.TextBox txtMensaje;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.Label lblDestinatarios;
        private System.Windows.Forms.CheckBox chkTodos;
        private System.Windows.Forms.CheckedListBox lstDestinatarios;
        private System.Windows.Forms.FlowLayoutPanel flpBotones;
        private System.Windows.Forms.Button btnEnviar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
