namespace CDC.Vista.Modulos
{
    partial class ModuloHistorial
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
            this.tarjetaRegistros = new CDC.Estilos.Tarjeta();
            this.tarjetaRegistrosContenido = new System.Windows.Forms.Panel();
            this.tarjetaRegistrosCabecera = new System.Windows.Forms.Panel();
            this.tarjetaRegistrosTitulo = new System.Windows.Forms.Label();
            this.lblResumen = new System.Windows.Forms.Label();
            this.vacioRegistros = new CDC.Estilos.EstadoVacio();
            this.tablaRegistrosColFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaRegistrosColTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaRegistrosColMateria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaRegistrosColDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaRegistrosColEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaRegistros = new System.Windows.Forms.DataGridView();
            this.flpFiltros = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMateria = new System.Windows.Forms.Label();
            this.cmbMateria = new System.Windows.Forms.ComboBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.flpPeriodo = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDesde = new System.Windows.Forms.Label();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new System.Windows.Forms.Label();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.btn7Dias = new System.Windows.Forms.Button();
            this.btn30Dias = new System.Windows.Forms.Button();
            this.btnSemestre = new System.Windows.Forms.Button();
            this.tarjetaRegistros.SuspendLayout();
            this.tarjetaRegistrosContenido.SuspendLayout();
            this.tarjetaRegistrosCabecera.SuspendLayout();
            this.flpFiltros.SuspendLayout();
            this.flpPeriodo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablaRegistros)).BeginInit();
            this.SuspendLayout();
            // 
            // tarjetaRegistros
            // 
            this.tarjetaRegistros.Controls.Add(this.tarjetaRegistrosContenido);
            this.tarjetaRegistros.Controls.Add(this.tarjetaRegistrosCabecera);
            this.tarjetaRegistros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaRegistros.Name = "tarjetaRegistros";
            // 
            // tarjetaRegistrosContenido
            // 
            this.tarjetaRegistrosContenido.Controls.Add(this.vacioRegistros);
            this.tarjetaRegistrosContenido.Controls.Add(this.tablaRegistros);
            this.tarjetaRegistrosContenido.BackColor = System.Drawing.Color.White;
            this.tarjetaRegistrosContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaRegistrosContenido.Name = "tarjetaRegistrosContenido";
            // 
            // tarjetaRegistrosCabecera
            // 
            this.tarjetaRegistrosCabecera.Controls.Add(this.tarjetaRegistrosTitulo);
            this.tarjetaRegistrosCabecera.Controls.Add(this.lblResumen);
            this.tarjetaRegistrosCabecera.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaRegistrosCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaRegistrosCabecera.Size = new System.Drawing.Size(400, 36);
            this.tarjetaRegistrosCabecera.Name = "tarjetaRegistrosCabecera";
            // 
            // tarjetaRegistrosTitulo
            // 
            this.tarjetaRegistrosTitulo.AutoSize = true;
            this.tarjetaRegistrosTitulo.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaRegistrosTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarjetaRegistrosTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.tarjetaRegistrosTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tarjetaRegistrosTitulo.Text = "Registros del período";
            this.tarjetaRegistrosTitulo.Location = new System.Drawing.Point(0, 2);
            this.tarjetaRegistrosTitulo.Name = "tarjetaRegistrosTitulo";
            // 
            // lblResumen
            // 
            this.lblResumen.AutoSize = true;
            this.lblResumen.BackColor = System.Drawing.Color.Transparent;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResumen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblResumen.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblResumen.Text = "";
            this.lblResumen.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblResumen.Name = "lblResumen";
            // 
            // vacioRegistros
            // 
            this.vacioRegistros.Text = "No hay registros en el período seleccionado.";
            this.vacioRegistros.Name = "vacioRegistros";
            // 
            // tablaRegistrosColFecha
            // 
            this.tablaRegistrosColFecha.DataPropertyName = "Fecha";
            this.tablaRegistrosColFecha.FillWeight = 55F;
            this.tablaRegistrosColFecha.HeaderText = "Fecha";
            this.tablaRegistrosColFecha.ReadOnly = true;
            this.tablaRegistrosColFecha.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaRegistrosColFecha.Name = "tablaRegistrosColFecha";
            estiloCelda4.Format = "dd/MM/yyyy HH:mm";
            this.tablaRegistrosColFecha.DefaultCellStyle = estiloCelda4;
            // 
            // tablaRegistrosColTipo
            // 
            this.tablaRegistrosColTipo.DataPropertyName = "Tipo";
            this.tablaRegistrosColTipo.FillWeight = 55F;
            this.tablaRegistrosColTipo.HeaderText = "Tipo";
            this.tablaRegistrosColTipo.ReadOnly = true;
            this.tablaRegistrosColTipo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaRegistrosColTipo.Name = "tablaRegistrosColTipo";
            // 
            // tablaRegistrosColMateria
            // 
            this.tablaRegistrosColMateria.DataPropertyName = "Materia";
            this.tablaRegistrosColMateria.FillWeight = 80F;
            this.tablaRegistrosColMateria.HeaderText = "Materia";
            this.tablaRegistrosColMateria.ReadOnly = true;
            this.tablaRegistrosColMateria.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaRegistrosColMateria.Name = "tablaRegistrosColMateria";
            // 
            // tablaRegistrosColDescripcion
            // 
            this.tablaRegistrosColDescripcion.DataPropertyName = "Descripcion";
            this.tablaRegistrosColDescripcion.FillWeight = 170F;
            this.tablaRegistrosColDescripcion.HeaderText = "Descripción";
            this.tablaRegistrosColDescripcion.ReadOnly = true;
            this.tablaRegistrosColDescripcion.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaRegistrosColDescripcion.Name = "tablaRegistrosColDescripcion";
            // 
            // tablaRegistrosColEstado
            // 
            this.tablaRegistrosColEstado.DataPropertyName = "Estado";
            this.tablaRegistrosColEstado.FillWeight = 70F;
            this.tablaRegistrosColEstado.HeaderText = "Estado";
            this.tablaRegistrosColEstado.ReadOnly = true;
            this.tablaRegistrosColEstado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaRegistrosColEstado.Name = "tablaRegistrosColEstado";
            // 
            // tablaRegistros
            // 
            this.tablaRegistros.AllowUserToAddRows = false;
            this.tablaRegistros.AllowUserToDeleteRows = false;
            this.tablaRegistros.AllowUserToResizeRows = false;
            this.tablaRegistros.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablaRegistros.BackgroundColor = System.Drawing.Color.White;
            this.tablaRegistros.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tablaRegistros.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.tablaRegistros.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.tablaRegistros.ColumnHeadersHeight = 38;
            this.tablaRegistros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tablaRegistros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablaRegistros.EnableHeadersVisualStyles = false;
            this.tablaRegistros.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(227)))), ((int)(((byte)(220)))));
            this.tablaRegistros.MultiSelect = false;
            this.tablaRegistros.ReadOnly = true;
            this.tablaRegistros.RowHeadersVisible = false;
            this.tablaRegistros.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablaRegistros.Name = "tablaRegistros";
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
            this.tablaRegistros.AlternatingRowsDefaultCellStyle = estiloCelda3;
            this.tablaRegistros.ColumnHeadersDefaultCellStyle = estiloCelda1;
            this.tablaRegistros.DefaultCellStyle = estiloCelda2;
            this.tablaRegistros.RowTemplate.Height = 34;
            this.tablaRegistros.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tablaRegistrosColFecha,
            this.tablaRegistrosColTipo,
            this.tablaRegistrosColMateria,
            this.tablaRegistrosColDescripcion,
            this.tablaRegistrosColEstado});
            // 
            // flpFiltros
            // 
            this.flpFiltros.Controls.Add(this.lblMateria);
            this.flpFiltros.Controls.Add(this.cmbMateria);
            this.flpFiltros.Controls.Add(this.lblEstado);
            this.flpFiltros.Controls.Add(this.cmbEstado);
            this.flpFiltros.BackColor = System.Drawing.Color.Transparent;
            this.flpFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpFiltros.Size = new System.Drawing.Size(1000, 46);
            this.flpFiltros.WrapContents = false;
            this.flpFiltros.Name = "flpFiltros";
            // 
            // lblMateria
            // 
            this.lblMateria.AutoSize = true;
            this.lblMateria.BackColor = System.Drawing.Color.Transparent;
            this.lblMateria.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMateria.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblMateria.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblMateria.Text = "Materia";
            this.lblMateria.Margin = new System.Windows.Forms.Padding(0, 9, 8, 0);
            this.lblMateria.Name = "lblMateria";
            // 
            // cmbMateria
            // 
            this.cmbMateria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMateria.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cmbMateria.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMateria.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.cmbMateria.FormattingEnabled = true;
            this.cmbMateria.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cmbMateria.Margin = new System.Windows.Forms.Padding(0, 4, 16, 0);
            this.cmbMateria.Size = new System.Drawing.Size(230, 25);
            this.cmbMateria.Name = "cmbMateria";
            this.cmbMateria.SelectedIndexChanged += new System.EventHandler(this.Filtro_SelectedIndexChanged);
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.BackColor = System.Drawing.Color.Transparent;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblEstado.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblEstado.Text = "Estado";
            this.lblEstado.Margin = new System.Windows.Forms.Padding(0, 9, 8, 0);
            this.lblEstado.Name = "lblEstado";
            // 
            // cmbEstado
            // 
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cmbEstado.Margin = new System.Windows.Forms.Padding(0, 4, 16, 0);
            this.cmbEstado.Size = new System.Drawing.Size(170, 25);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.SelectedIndexChanged += new System.EventHandler(this.Filtro_SelectedIndexChanged);
            // 
            // flpPeriodo
            // 
            this.flpPeriodo.Controls.Add(this.lblDesde);
            this.flpPeriodo.Controls.Add(this.dtpDesde);
            this.flpPeriodo.Controls.Add(this.lblHasta);
            this.flpPeriodo.Controls.Add(this.dtpHasta);
            this.flpPeriodo.Controls.Add(this.btnConsultar);
            this.flpPeriodo.Controls.Add(this.btn7Dias);
            this.flpPeriodo.Controls.Add(this.btn30Dias);
            this.flpPeriodo.Controls.Add(this.btnSemestre);
            this.flpPeriodo.BackColor = System.Drawing.Color.Transparent;
            this.flpPeriodo.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpPeriodo.Size = new System.Drawing.Size(1000, 50);
            this.flpPeriodo.WrapContents = false;
            this.flpPeriodo.Name = "flpPeriodo";
            // 
            // lblDesde
            // 
            this.lblDesde.AutoSize = true;
            this.lblDesde.BackColor = System.Drawing.Color.Transparent;
            this.lblDesde.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDesde.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblDesde.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblDesde.Text = "Desde";
            this.lblDesde.Margin = new System.Windows.Forms.Padding(0, 9, 8, 0);
            this.lblDesde.Name = "lblDesde";
            // 
            // dtpDesde
            // 
            this.dtpDesde.CustomFormat = "dd/MM/yyyy";
            this.dtpDesde.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDesde.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.dtpDesde.Margin = new System.Windows.Forms.Padding(0, 4, 16, 0);
            this.dtpDesde.Size = new System.Drawing.Size(130, 25);
            this.dtpDesde.Name = "dtpDesde";
            // 
            // lblHasta
            // 
            this.lblHasta.AutoSize = true;
            this.lblHasta.BackColor = System.Drawing.Color.Transparent;
            this.lblHasta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHasta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblHasta.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblHasta.Text = "Hasta";
            this.lblHasta.Margin = new System.Windows.Forms.Padding(0, 9, 8, 0);
            this.lblHasta.Name = "lblHasta";
            // 
            // dtpHasta
            // 
            this.dtpHasta.CustomFormat = "dd/MM/yyyy";
            this.dtpHasta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpHasta.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.dtpHasta.Margin = new System.Windows.Forms.Padding(0, 4, 16, 0);
            this.dtpHasta.Size = new System.Drawing.Size(130, 25);
            this.dtpHasta.Name = "dtpHasta";
            // 
            // btnConsultar
            // 
            this.btnConsultar.AutoSize = true;
            this.btnConsultar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnConsultar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnConsultar.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.UseVisualStyleBackColor = false;
            this.btnConsultar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnConsultar.ForeColor = System.Drawing.Color.White;
            this.btnConsultar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsultar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnConsultar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(98)))), ((int)(((byte)(57)))));
            this.btnConsultar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.btnConsultar.Margin = new System.Windows.Forms.Padding(0, 2, 16, 0);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            // 
            // btn7Dias
            // 
            this.btn7Dias.AutoSize = true;
            this.btn7Dias.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn7Dias.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn7Dias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn7Dias.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btn7Dias.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btn7Dias.Text = "7 días";
            this.btn7Dias.UseVisualStyleBackColor = false;
            this.btn7Dias.BackColor = System.Drawing.Color.Transparent;
            this.btn7Dias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btn7Dias.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn7Dias.FlatAppearance.BorderSize = 0;
            this.btn7Dias.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            this.btn7Dias.Margin = new System.Windows.Forms.Padding(0, 2, 4, 0);
            this.btn7Dias.Name = "btn7Dias";
            this.btn7Dias.Click += new System.EventHandler(this.btnRango_Click);
            this.btn7Dias.Tag = "7";
            // 
            // btn30Dias
            // 
            this.btn30Dias.AutoSize = true;
            this.btn30Dias.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn30Dias.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn30Dias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn30Dias.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btn30Dias.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btn30Dias.Text = "30 días";
            this.btn30Dias.UseVisualStyleBackColor = false;
            this.btn30Dias.BackColor = System.Drawing.Color.Transparent;
            this.btn30Dias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btn30Dias.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn30Dias.FlatAppearance.BorderSize = 0;
            this.btn30Dias.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            this.btn30Dias.Margin = new System.Windows.Forms.Padding(0, 2, 4, 0);
            this.btn30Dias.Name = "btn30Dias";
            this.btn30Dias.Click += new System.EventHandler(this.btnRango_Click);
            this.btn30Dias.Tag = "30";
            // 
            // btnSemestre
            // 
            this.btnSemestre.AutoSize = true;
            this.btnSemestre.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSemestre.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSemestre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSemestre.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSemestre.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnSemestre.Text = "Semestre";
            this.btnSemestre.UseVisualStyleBackColor = false;
            this.btnSemestre.BackColor = System.Drawing.Color.Transparent;
            this.btnSemestre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnSemestre.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSemestre.FlatAppearance.BorderSize = 0;
            this.btnSemestre.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            this.btnSemestre.Margin = new System.Windows.Forms.Padding(0, 2, 4, 0);
            this.btnSemestre.Name = "btnSemestre";
            this.btnSemestre.Click += new System.EventHandler(this.btnRango_Click);
            this.btnSemestre.Tag = "120";
            // 
            // Contenido
            // 
            this.Contenido.Controls.Add(this.tarjetaRegistros);
            this.Contenido.Controls.Add(this.flpFiltros);
            this.Contenido.Controls.Add(this.flpPeriodo);
            // 
            // ModuloHistorial
            // 
            this.Titulo = "Historial de actividades";
            this.Descripcion = "Consulte su recorrido académico: actividades, sesiones de estudio y evaluaciones.";
            this.Size = new System.Drawing.Size(1000, 640);
            this.Name = "ModuloHistorial";
            ((System.ComponentModel.ISupportInitialize)(this.tablaRegistros)).EndInit();
            this.flpPeriodo.ResumeLayout(false);
            this.flpPeriodo.PerformLayout();
            this.flpFiltros.ResumeLayout(false);
            this.flpFiltros.PerformLayout();
            this.tarjetaRegistrosCabecera.ResumeLayout(false);
            this.tarjetaRegistrosCabecera.PerformLayout();
            this.tarjetaRegistrosContenido.ResumeLayout(false);
            this.tarjetaRegistrosContenido.PerformLayout();
            this.tarjetaRegistros.ResumeLayout(false);
            this.tarjetaRegistros.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private CDC.Estilos.Tarjeta tarjetaRegistros;
        private System.Windows.Forms.Panel tarjetaRegistrosContenido;
        private System.Windows.Forms.Panel tarjetaRegistrosCabecera;
        private System.Windows.Forms.Label tarjetaRegistrosTitulo;
        private System.Windows.Forms.Label lblResumen;
        private CDC.Estilos.EstadoVacio vacioRegistros;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaRegistrosColFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaRegistrosColTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaRegistrosColMateria;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaRegistrosColDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaRegistrosColEstado;
        private System.Windows.Forms.DataGridView tablaRegistros;
        private System.Windows.Forms.FlowLayoutPanel flpFiltros;
        private System.Windows.Forms.Label lblMateria;
        private System.Windows.Forms.ComboBox cmbMateria;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.FlowLayoutPanel flpPeriodo;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Button btn7Dias;
        private System.Windows.Forms.Button btn30Dias;
        private System.Windows.Forms.Button btnSemestre;
    }
}
