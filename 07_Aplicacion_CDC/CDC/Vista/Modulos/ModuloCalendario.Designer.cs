namespace CDC.Vista.Modulos
{
    partial class ModuloCalendario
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
            System.Windows.Forms.DataGridViewCellStyle estiloCelda1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloCelda2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloCelda3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloCelda4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpColumnas = new System.Windows.Forms.TableLayoutPanel();
            this.tarjetaMes = new CDC.Estilos.Tarjeta();
            this.tarjetaMesContenido = new System.Windows.Forms.Panel();
            this.tarjetaMesCabecera = new System.Windows.Forms.Panel();
            this.tarjetaMesTitulo = new System.Windows.Forms.Label();
            this.calendario = new System.Windows.Forms.MonthCalendar();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.tarjetaEntregas = new CDC.Estilos.Tarjeta();
            this.tarjetaEntregasContenido = new System.Windows.Forms.Panel();
            this.tarjetaEntregasCabecera = new System.Windows.Forms.Panel();
            this.tarjetaEntregasTitulo = new System.Windows.Forms.Label();
            this.btnVerMes = new System.Windows.Forms.Button();
            this.vacioEntregas = new CDC.Estilos.EstadoVacio();
            this.tablaEntregasColFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaEntregasColMateria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaEntregasColTitulo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaEntregasColTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaEntregas = new System.Windows.Forms.DataGridView();
            this.lblMes = new System.Windows.Forms.Label();
            this.tlpColumnas.SuspendLayout();
            this.tarjetaMes.SuspendLayout();
            this.tarjetaMesContenido.SuspendLayout();
            this.tarjetaMesCabecera.SuspendLayout();
            this.tarjetaEntregas.SuspendLayout();
            this.tarjetaEntregasContenido.SuspendLayout();
            this.tarjetaEntregasCabecera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablaEntregas)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpColumnas
            // 
            this.tlpColumnas.Controls.Add(this.tarjetaMes, 0, 0);
            this.tlpColumnas.Controls.Add(this.tarjetaEntregas, 1, 0);
            this.tlpColumnas.BackColor = System.Drawing.Color.Transparent;
            this.tlpColumnas.ColumnCount = 2;
            this.tlpColumnas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpColumnas.Margin = new System.Windows.Forms.Padding(0);
            this.tlpColumnas.RowCount = 1;
            this.tlpColumnas.Name = "tlpColumnas";
            this.tlpColumnas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpColumnas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.tlpColumnas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // tarjetaMes
            // 
            this.tarjetaMes.Controls.Add(this.tarjetaMesContenido);
            this.tarjetaMes.Controls.Add(this.tarjetaMesCabecera);
            this.tarjetaMes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaMes.Name = "tarjetaMes";
            // 
            // tarjetaMesContenido
            // 
            this.tarjetaMesContenido.Controls.Add(this.calendario);
            this.tarjetaMesContenido.Controls.Add(this.lblAyuda);
            this.tarjetaMesContenido.BackColor = System.Drawing.Color.White;
            this.tarjetaMesContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaMesContenido.Name = "tarjetaMesContenido";
            // 
            // tarjetaMesCabecera
            // 
            this.tarjetaMesCabecera.Controls.Add(this.tarjetaMesTitulo);
            this.tarjetaMesCabecera.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaMesCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaMesCabecera.Size = new System.Drawing.Size(400, 36);
            this.tarjetaMesCabecera.Name = "tarjetaMesCabecera";
            // 
            // tarjetaMesTitulo
            // 
            this.tarjetaMesTitulo.AutoSize = true;
            this.tarjetaMesTitulo.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaMesTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarjetaMesTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.tarjetaMesTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tarjetaMesTitulo.Text = "Mes";
            this.tarjetaMesTitulo.Location = new System.Drawing.Point(0, 2);
            this.tarjetaMesTitulo.Name = "tarjetaMesTitulo";
            // 
            // calendario
            // 
            this.calendario.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calendario.Location = new System.Drawing.Point(0, 0);
            this.calendario.MaxSelectionCount = 1;
            this.calendario.TitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.calendario.TitleForeColor = System.Drawing.Color.White;
            this.calendario.TrailingForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.calendario.Name = "calendario";
            this.calendario.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.calendario_DateChanged);
            // 
            // lblAyuda
            // 
            this.lblAyuda.AutoSize = true;
            this.lblAyuda.BackColor = System.Drawing.Color.Transparent;
            this.lblAyuda.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblAyuda.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblAyuda.Text = "Los días en negrita tienen entregas.\r\nSeleccione un día para filtrar.";
            this.lblAyuda.Location = new System.Drawing.Point(0, 200);
            this.lblAyuda.Name = "lblAyuda";
            // 
            // tarjetaEntregas
            // 
            this.tarjetaEntregas.Controls.Add(this.tarjetaEntregasContenido);
            this.tarjetaEntregas.Controls.Add(this.tarjetaEntregasCabecera);
            this.tarjetaEntregas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaEntregas.Name = "tarjetaEntregas";
            // 
            // tarjetaEntregasContenido
            // 
            this.tarjetaEntregasContenido.Controls.Add(this.vacioEntregas);
            this.tarjetaEntregasContenido.Controls.Add(this.tablaEntregas);
            this.tarjetaEntregasContenido.Controls.Add(this.lblMes);
            this.tarjetaEntregasContenido.BackColor = System.Drawing.Color.White;
            this.tarjetaEntregasContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaEntregasContenido.Name = "tarjetaEntregasContenido";
            // 
            // tarjetaEntregasCabecera
            // 
            this.tarjetaEntregasCabecera.Controls.Add(this.tarjetaEntregasTitulo);
            this.tarjetaEntregasCabecera.Controls.Add(this.btnVerMes);
            this.tarjetaEntregasCabecera.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaEntregasCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaEntregasCabecera.Size = new System.Drawing.Size(400, 36);
            this.tarjetaEntregasCabecera.Name = "tarjetaEntregasCabecera";
            // 
            // tarjetaEntregasTitulo
            // 
            this.tarjetaEntregasTitulo.AutoSize = true;
            this.tarjetaEntregasTitulo.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaEntregasTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarjetaEntregasTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.tarjetaEntregasTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tarjetaEntregasTitulo.Text = "Entregas";
            this.tarjetaEntregasTitulo.Location = new System.Drawing.Point(0, 2);
            this.tarjetaEntregasTitulo.Name = "tarjetaEntregasTitulo";
            // 
            // btnVerMes
            // 
            this.btnVerMes.AutoSize = true;
            this.btnVerMes.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnVerMes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerMes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerMes.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnVerMes.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnVerMes.Text = "Ver todo el mes";
            this.btnVerMes.UseVisualStyleBackColor = false;
            this.btnVerMes.BackColor = System.Drawing.Color.Transparent;
            this.btnVerMes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnVerMes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerMes.FlatAppearance.BorderSize = 0;
            this.btnVerMes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            this.btnVerMes.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnVerMes.Name = "btnVerMes";
            this.btnVerMes.Click += new System.EventHandler(this.btnVerMes_Click);
            // 
            // vacioEntregas
            // 
            this.vacioEntregas.Text = "No hay entregas en el mes seleccionado.";
            this.vacioEntregas.Name = "vacioEntregas";
            // 
            // tablaEntregasColFecha
            // 
            this.tablaEntregasColFecha.DataPropertyName = "Fecha";
            this.tablaEntregasColFecha.FillWeight = 60F;
            this.tablaEntregasColFecha.HeaderText = "Entrega";
            this.tablaEntregasColFecha.ReadOnly = true;
            this.tablaEntregasColFecha.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaEntregasColFecha.Name = "tablaEntregasColFecha";
            estiloCelda4.Format = "ddd dd/MM · HH:mm";
            this.tablaEntregasColFecha.DefaultCellStyle = estiloCelda4;
            // 
            // tablaEntregasColMateria
            // 
            this.tablaEntregasColMateria.DataPropertyName = "Materia";
            this.tablaEntregasColMateria.FillWeight = 90F;
            this.tablaEntregasColMateria.HeaderText = "Materia";
            this.tablaEntregasColMateria.ReadOnly = true;
            this.tablaEntregasColMateria.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaEntregasColMateria.Name = "tablaEntregasColMateria";
            // 
            // tablaEntregasColTitulo
            // 
            this.tablaEntregasColTitulo.DataPropertyName = "Titulo";
            this.tablaEntregasColTitulo.FillWeight = 140F;
            this.tablaEntregasColTitulo.HeaderText = "Actividad";
            this.tablaEntregasColTitulo.ReadOnly = true;
            this.tablaEntregasColTitulo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaEntregasColTitulo.Name = "tablaEntregasColTitulo";
            // 
            // tablaEntregasColTipo
            // 
            this.tablaEntregasColTipo.DataPropertyName = "Tipo";
            this.tablaEntregasColTipo.FillWeight = 50F;
            this.tablaEntregasColTipo.HeaderText = "Tipo";
            this.tablaEntregasColTipo.ReadOnly = true;
            this.tablaEntregasColTipo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaEntregasColTipo.Name = "tablaEntregasColTipo";
            // 
            // tablaEntregas
            // 
            this.tablaEntregas.AllowUserToAddRows = false;
            this.tablaEntregas.AllowUserToDeleteRows = false;
            this.tablaEntregas.AllowUserToResizeRows = false;
            this.tablaEntregas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablaEntregas.BackgroundColor = System.Drawing.Color.White;
            this.tablaEntregas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tablaEntregas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.tablaEntregas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.tablaEntregas.ColumnHeadersHeight = 38;
            this.tablaEntregas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tablaEntregas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablaEntregas.EnableHeadersVisualStyles = false;
            this.tablaEntregas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(227)))), ((int)(((byte)(220)))));
            this.tablaEntregas.MultiSelect = false;
            this.tablaEntregas.ReadOnly = true;
            this.tablaEntregas.RowHeadersVisible = false;
            this.tablaEntregas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablaEntregas.Name = "tablaEntregas";
            estiloCelda1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            estiloCelda1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            estiloCelda1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            estiloCelda1.ForeColor = System.Drawing.Color.White;
            estiloCelda1.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            estiloCelda1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            estiloCelda1.SelectionForeColor = System.Drawing.Color.White;
            estiloCelda1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            estiloCelda2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            estiloCelda2.BackColor = System.Drawing.Color.White;
            estiloCelda2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            estiloCelda2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            estiloCelda2.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            estiloCelda2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            estiloCelda2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            estiloCelda2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            estiloCelda3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.tablaEntregas.AlternatingRowsDefaultCellStyle = estiloCelda3;
            this.tablaEntregas.ColumnHeadersDefaultCellStyle = estiloCelda1;
            this.tablaEntregas.DefaultCellStyle = estiloCelda2;
            this.tablaEntregas.RowTemplate.Height = 34;
            this.tablaEntregas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tablaEntregasColFecha,
            this.tablaEntregasColMateria,
            this.tablaEntregasColTitulo,
            this.tablaEntregasColTipo});
            // 
            // lblMes
            // 
            this.lblMes.AutoSize = true;
            this.lblMes.BackColor = System.Drawing.Color.Transparent;
            this.lblMes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblMes.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblMes.Text = "";
            this.lblMes.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMes.Name = "lblMes";
            // 
            // Contenido
            // 
            this.Contenido.Controls.Add(this.tlpColumnas);
            // 
            // ModuloCalendario
            // 
            this.EsAmpliacion = true;
            this.Titulo = "Calendario académico";
            this.Descripcion = "Fechas de entrega de las actividades de sus grupos.";
            this.Size = new System.Drawing.Size(1000, 640);
            this.Name = "ModuloCalendario";
            ((System.ComponentModel.ISupportInitialize)(this.tablaEntregas)).EndInit();
            this.tarjetaEntregasCabecera.ResumeLayout(false);
            this.tarjetaEntregasCabecera.PerformLayout();
            this.tarjetaEntregasContenido.ResumeLayout(false);
            this.tarjetaEntregasContenido.PerformLayout();
            this.tarjetaEntregas.ResumeLayout(false);
            this.tarjetaEntregas.PerformLayout();
            this.tarjetaMesCabecera.ResumeLayout(false);
            this.tarjetaMesCabecera.PerformLayout();
            this.tarjetaMesContenido.ResumeLayout(false);
            this.tarjetaMesContenido.PerformLayout();
            this.tarjetaMes.ResumeLayout(false);
            this.tarjetaMes.PerformLayout();
            this.tlpColumnas.ResumeLayout(false);
            this.tlpColumnas.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpColumnas;
        private CDC.Estilos.Tarjeta tarjetaMes;
        private System.Windows.Forms.Panel tarjetaMesContenido;
        private System.Windows.Forms.Panel tarjetaMesCabecera;
        private System.Windows.Forms.Label tarjetaMesTitulo;
        private System.Windows.Forms.MonthCalendar calendario;
        private System.Windows.Forms.Label lblAyuda;
        private CDC.Estilos.Tarjeta tarjetaEntregas;
        private System.Windows.Forms.Panel tarjetaEntregasContenido;
        private System.Windows.Forms.Panel tarjetaEntregasCabecera;
        private System.Windows.Forms.Label tarjetaEntregasTitulo;
        private System.Windows.Forms.Button btnVerMes;
        private CDC.Estilos.EstadoVacio vacioEntregas;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaEntregasColFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaEntregasColMateria;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaEntregasColTitulo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaEntregasColTipo;
        private System.Windows.Forms.DataGridView tablaEntregas;
        private System.Windows.Forms.Label lblMes;
    }
}
