namespace CDC.Vista.Modulos
{
    partial class ModuloNotificaciones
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
            System.Windows.Forms.DataGridViewCellStyle estiloCelda5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloCelda6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloCelda7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloCelda8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlEnviados = new System.Windows.Forms.Panel();
            this.tarjetaEnviados = new CDC.Estilos.Tarjeta();
            this.tarjetaEnviadosContenido = new System.Windows.Forms.Panel();
            this.tarjetaEnviadosCabecera = new System.Windows.Forms.Panel();
            this.tarjetaEnviadosTitulo = new System.Windows.Forms.Label();
            this.lblResumenEnviados = new System.Windows.Forms.Label();
            this.vacioEnviados = new CDC.Estilos.EstadoVacio();
            this.tablaEnviadosColFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaEnviadosColTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaEnviadosColTitulo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaEnviadosColDestinatarios = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaEnviadosColLeidas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaEnviados = new System.Windows.Forms.DataGridView();
            this.flpBarraEnviados = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNuevoAviso = new System.Windows.Forms.Button();
            this.tlpBandeja = new System.Windows.Forms.TableLayoutPanel();
            this.tarjetaBandeja = new CDC.Estilos.Tarjeta();
            this.tarjetaBandejaContenido = new System.Windows.Forms.Panel();
            this.tarjetaBandejaCabecera = new System.Windows.Forms.Panel();
            this.tarjetaBandejaTitulo = new System.Windows.Forms.Label();
            this.cmbFiltro = new System.Windows.Forms.ComboBox();
            this.vacioBandeja = new CDC.Estilos.EstadoVacio();
            this.tablaBandejaColEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaBandejaColTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaBandejaColTitulo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaBandejaColFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaBandeja = new System.Windows.Forms.DataGridView();
            this.tarjetaAviso = new CDC.Estilos.Tarjeta();
            this.tarjetaAvisoContenido = new System.Windows.Forms.Panel();
            this.tarjetaAvisoCabecera = new System.Windows.Forms.Panel();
            this.tarjetaAvisoTitulo = new System.Windows.Forms.Label();
            this.tlpAviso = new System.Windows.Forms.TableLayoutPanel();
            this.lblAvisoTitulo = new System.Windows.Forms.Label();
            this.lblAvisoMeta = new System.Windows.Forms.Label();
            this.txtMensaje = new System.Windows.Forms.TextBox();
            this.flpLeida = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLeida = new System.Windows.Forms.Button();
            this.pnlEnviados.SuspendLayout();
            this.tarjetaEnviados.SuspendLayout();
            this.tarjetaEnviadosContenido.SuspendLayout();
            this.tarjetaEnviadosCabecera.SuspendLayout();
            this.flpBarraEnviados.SuspendLayout();
            this.tlpBandeja.SuspendLayout();
            this.tarjetaBandeja.SuspendLayout();
            this.tarjetaBandejaContenido.SuspendLayout();
            this.tarjetaBandejaCabecera.SuspendLayout();
            this.tarjetaAviso.SuspendLayout();
            this.tarjetaAvisoContenido.SuspendLayout();
            this.tarjetaAvisoCabecera.SuspendLayout();
            this.tlpAviso.SuspendLayout();
            this.flpLeida.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablaBandeja)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablaEnviados)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlEnviados
            // 
            this.pnlEnviados.Controls.Add(this.tarjetaEnviados);
            this.pnlEnviados.Controls.Add(this.flpBarraEnviados);
            this.pnlEnviados.BackColor = System.Drawing.Color.Transparent;
            this.pnlEnviados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEnviados.Name = "pnlEnviados";
            // 
            // tarjetaEnviados
            // 
            this.tarjetaEnviados.Controls.Add(this.tarjetaEnviadosContenido);
            this.tarjetaEnviados.Controls.Add(this.tarjetaEnviadosCabecera);
            this.tarjetaEnviados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaEnviados.Name = "tarjetaEnviados";
            // 
            // tarjetaEnviadosContenido
            // 
            this.tarjetaEnviadosContenido.Controls.Add(this.vacioEnviados);
            this.tarjetaEnviadosContenido.Controls.Add(this.tablaEnviados);
            this.tarjetaEnviadosContenido.BackColor = System.Drawing.Color.White;
            this.tarjetaEnviadosContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaEnviadosContenido.Name = "tarjetaEnviadosContenido";
            // 
            // tarjetaEnviadosCabecera
            // 
            this.tarjetaEnviadosCabecera.Controls.Add(this.tarjetaEnviadosTitulo);
            this.tarjetaEnviadosCabecera.Controls.Add(this.lblResumenEnviados);
            this.tarjetaEnviadosCabecera.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaEnviadosCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaEnviadosCabecera.Size = new System.Drawing.Size(400, 36);
            this.tarjetaEnviadosCabecera.Name = "tarjetaEnviadosCabecera";
            // 
            // tarjetaEnviadosTitulo
            // 
            this.tarjetaEnviadosTitulo.AutoSize = true;
            this.tarjetaEnviadosTitulo.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaEnviadosTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarjetaEnviadosTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.tarjetaEnviadosTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tarjetaEnviadosTitulo.Text = "Avisos enviados";
            this.tarjetaEnviadosTitulo.Location = new System.Drawing.Point(0, 2);
            this.tarjetaEnviadosTitulo.Name = "tarjetaEnviadosTitulo";
            // 
            // lblResumenEnviados
            // 
            this.lblResumenEnviados.AutoSize = true;
            this.lblResumenEnviados.BackColor = System.Drawing.Color.Transparent;
            this.lblResumenEnviados.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResumenEnviados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblResumenEnviados.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblResumenEnviados.Text = "";
            this.lblResumenEnviados.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblResumenEnviados.Name = "lblResumenEnviados";
            // 
            // vacioEnviados
            // 
            this.vacioEnviados.Text = "Aún no ha enviado avisos.";
            this.vacioEnviados.Name = "vacioEnviados";
            // 
            // tablaEnviadosColFecha
            // 
            this.tablaEnviadosColFecha.DataPropertyName = "Fecha";
            this.tablaEnviadosColFecha.FillWeight = 60F;
            this.tablaEnviadosColFecha.HeaderText = "Enviado";
            this.tablaEnviadosColFecha.ReadOnly = true;
            this.tablaEnviadosColFecha.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaEnviadosColFecha.Name = "tablaEnviadosColFecha";
            estiloCelda4.Format = "dd/MM/yyyy HH:mm";
            this.tablaEnviadosColFecha.DefaultCellStyle = estiloCelda4;
            // 
            // tablaEnviadosColTipo
            // 
            this.tablaEnviadosColTipo.DataPropertyName = "Tipo";
            this.tablaEnviadosColTipo.FillWeight = 45F;
            this.tablaEnviadosColTipo.HeaderText = "Tipo";
            this.tablaEnviadosColTipo.ReadOnly = true;
            this.tablaEnviadosColTipo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaEnviadosColTipo.Name = "tablaEnviadosColTipo";
            // 
            // tablaEnviadosColTitulo
            // 
            this.tablaEnviadosColTitulo.DataPropertyName = "Titulo";
            this.tablaEnviadosColTitulo.FillWeight = 160F;
            this.tablaEnviadosColTitulo.HeaderText = "Título";
            this.tablaEnviadosColTitulo.ReadOnly = true;
            this.tablaEnviadosColTitulo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaEnviadosColTitulo.Name = "tablaEnviadosColTitulo";
            // 
            // tablaEnviadosColDestinatarios
            // 
            this.tablaEnviadosColDestinatarios.DataPropertyName = "Destinatarios";
            this.tablaEnviadosColDestinatarios.FillWeight = 45F;
            this.tablaEnviadosColDestinatarios.HeaderText = "Destinatarios";
            this.tablaEnviadosColDestinatarios.ReadOnly = true;
            this.tablaEnviadosColDestinatarios.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaEnviadosColDestinatarios.Name = "tablaEnviadosColDestinatarios";
            // 
            // tablaEnviadosColLeidas
            // 
            this.tablaEnviadosColLeidas.DataPropertyName = "Leidas";
            this.tablaEnviadosColLeidas.FillWeight = 40F;
            this.tablaEnviadosColLeidas.HeaderText = "Leídas";
            this.tablaEnviadosColLeidas.ReadOnly = true;
            this.tablaEnviadosColLeidas.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaEnviadosColLeidas.Name = "tablaEnviadosColLeidas";
            // 
            // tablaEnviados
            // 
            this.tablaEnviados.AllowUserToAddRows = false;
            this.tablaEnviados.AllowUserToDeleteRows = false;
            this.tablaEnviados.AllowUserToResizeRows = false;
            this.tablaEnviados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablaEnviados.BackgroundColor = System.Drawing.Color.White;
            this.tablaEnviados.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tablaEnviados.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.tablaEnviados.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.tablaEnviados.ColumnHeadersHeight = 38;
            this.tablaEnviados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tablaEnviados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablaEnviados.EnableHeadersVisualStyles = false;
            this.tablaEnviados.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(227)))), ((int)(((byte)(220)))));
            this.tablaEnviados.MultiSelect = false;
            this.tablaEnviados.ReadOnly = true;
            this.tablaEnviados.RowHeadersVisible = false;
            this.tablaEnviados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablaEnviados.Name = "tablaEnviados";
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
            this.tablaEnviados.AlternatingRowsDefaultCellStyle = estiloCelda3;
            this.tablaEnviados.ColumnHeadersDefaultCellStyle = estiloCelda1;
            this.tablaEnviados.DefaultCellStyle = estiloCelda2;
            this.tablaEnviados.RowTemplate.Height = 34;
            this.tablaEnviados.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tablaEnviadosColFecha,
            this.tablaEnviadosColTipo,
            this.tablaEnviadosColTitulo,
            this.tablaEnviadosColDestinatarios,
            this.tablaEnviadosColLeidas});
            // 
            // flpBarraEnviados
            // 
            this.flpBarraEnviados.Controls.Add(this.btnNuevoAviso);
            this.flpBarraEnviados.BackColor = System.Drawing.Color.Transparent;
            this.flpBarraEnviados.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpBarraEnviados.Size = new System.Drawing.Size(1000, 52);
            this.flpBarraEnviados.WrapContents = false;
            this.flpBarraEnviados.Name = "flpBarraEnviados";
            // 
            // btnNuevoAviso
            // 
            this.btnNuevoAviso.AutoSize = true;
            this.btnNuevoAviso.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnNuevoAviso.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevoAviso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevoAviso.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnNuevoAviso.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnNuevoAviso.Text = "+ Nuevo aviso";
            this.btnNuevoAviso.UseVisualStyleBackColor = false;
            this.btnNuevoAviso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnNuevoAviso.ForeColor = System.Drawing.Color.White;
            this.btnNuevoAviso.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNuevoAviso.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnNuevoAviso.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(98)))), ((int)(((byte)(57)))));
            this.btnNuevoAviso.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.btnNuevoAviso.Name = "btnNuevoAviso";
            this.btnNuevoAviso.Click += new System.EventHandler(this.btnNuevoAviso_Click);
            // 
            // tlpBandeja
            // 
            this.tlpBandeja.Controls.Add(this.tarjetaBandeja, 0, 0);
            this.tlpBandeja.Controls.Add(this.tarjetaAviso, 1, 0);
            this.tlpBandeja.BackColor = System.Drawing.Color.Transparent;
            this.tlpBandeja.ColumnCount = 2;
            this.tlpBandeja.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBandeja.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBandeja.RowCount = 1;
            this.tlpBandeja.Name = "tlpBandeja";
            this.tlpBandeja.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpBandeja.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpBandeja.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // tarjetaBandeja
            // 
            this.tarjetaBandeja.Controls.Add(this.tarjetaBandejaContenido);
            this.tarjetaBandeja.Controls.Add(this.tarjetaBandejaCabecera);
            this.tarjetaBandeja.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaBandeja.Name = "tarjetaBandeja";
            // 
            // tarjetaBandejaContenido
            // 
            this.tarjetaBandejaContenido.Controls.Add(this.vacioBandeja);
            this.tarjetaBandejaContenido.Controls.Add(this.tablaBandeja);
            this.tarjetaBandejaContenido.BackColor = System.Drawing.Color.White;
            this.tarjetaBandejaContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaBandejaContenido.Name = "tarjetaBandejaContenido";
            // 
            // tarjetaBandejaCabecera
            // 
            this.tarjetaBandejaCabecera.Controls.Add(this.tarjetaBandejaTitulo);
            this.tarjetaBandejaCabecera.Controls.Add(this.cmbFiltro);
            this.tarjetaBandejaCabecera.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaBandejaCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaBandejaCabecera.Size = new System.Drawing.Size(400, 36);
            this.tarjetaBandejaCabecera.Name = "tarjetaBandejaCabecera";
            // 
            // tarjetaBandejaTitulo
            // 
            this.tarjetaBandejaTitulo.AutoSize = true;
            this.tarjetaBandejaTitulo.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaBandejaTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarjetaBandejaTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.tarjetaBandejaTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tarjetaBandejaTitulo.Text = "Bandeja";
            this.tarjetaBandejaTitulo.Location = new System.Drawing.Point(0, 2);
            this.tarjetaBandejaTitulo.Name = "tarjetaBandejaTitulo";
            // 
            // cmbFiltro
            // 
            this.cmbFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltro.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cmbFiltro.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFiltro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.cmbFiltro.FormattingEnabled = true;
            this.cmbFiltro.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cmbFiltro.Dock = System.Windows.Forms.DockStyle.Right;
            this.cmbFiltro.Size = new System.Drawing.Size(160, 25);
            this.cmbFiltro.Name = "cmbFiltro";
            this.cmbFiltro.Items.AddRange(new object[] {
            "Todos",
            "No leídos",
            "Leídos"});
            this.cmbFiltro.SelectedIndexChanged += new System.EventHandler(this.cmbFiltro_SelectedIndexChanged);
            // 
            // vacioBandeja
            // 
            this.vacioBandeja.Text = "No hay avisos en su bandeja.";
            this.vacioBandeja.Name = "vacioBandeja";
            // 
            // tablaBandejaColEstado
            // 
            this.tablaBandejaColEstado.DataPropertyName = "Estado";
            this.tablaBandejaColEstado.FillWeight = 55F;
            this.tablaBandejaColEstado.HeaderText = "Estado";
            this.tablaBandejaColEstado.ReadOnly = true;
            this.tablaBandejaColEstado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaBandejaColEstado.Name = "tablaBandejaColEstado";
            // 
            // tablaBandejaColTipo
            // 
            this.tablaBandejaColTipo.DataPropertyName = "Tipo";
            this.tablaBandejaColTipo.FillWeight = 62F;
            this.tablaBandejaColTipo.HeaderText = "Tipo";
            this.tablaBandejaColTipo.ReadOnly = true;
            this.tablaBandejaColTipo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaBandejaColTipo.Name = "tablaBandejaColTipo";
            // 
            // tablaBandejaColTitulo
            // 
            this.tablaBandejaColTitulo.DataPropertyName = "Titulo";
            this.tablaBandejaColTitulo.FillWeight = 140F;
            this.tablaBandejaColTitulo.HeaderText = "Título";
            this.tablaBandejaColTitulo.ReadOnly = true;
            this.tablaBandejaColTitulo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaBandejaColTitulo.Name = "tablaBandejaColTitulo";
            // 
            // tablaBandejaColFecha
            // 
            this.tablaBandejaColFecha.DataPropertyName = "Fecha";
            this.tablaBandejaColFecha.FillWeight = 85F;
            this.tablaBandejaColFecha.HeaderText = "Recibido";
            this.tablaBandejaColFecha.ReadOnly = true;
            this.tablaBandejaColFecha.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaBandejaColFecha.Name = "tablaBandejaColFecha";
            estiloCelda8.Format = "dd/MM/yyyy HH:mm";
            this.tablaBandejaColFecha.DefaultCellStyle = estiloCelda8;
            // 
            // tablaBandeja
            // 
            this.tablaBandeja.AllowUserToAddRows = false;
            this.tablaBandeja.AllowUserToDeleteRows = false;
            this.tablaBandeja.AllowUserToResizeRows = false;
            this.tablaBandeja.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablaBandeja.BackgroundColor = System.Drawing.Color.White;
            this.tablaBandeja.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tablaBandeja.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.tablaBandeja.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.tablaBandeja.ColumnHeadersHeight = 38;
            this.tablaBandeja.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tablaBandeja.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablaBandeja.EnableHeadersVisualStyles = false;
            this.tablaBandeja.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(227)))), ((int)(((byte)(220)))));
            this.tablaBandeja.MultiSelect = false;
            this.tablaBandeja.ReadOnly = true;
            this.tablaBandeja.RowHeadersVisible = false;
            this.tablaBandeja.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablaBandeja.Name = "tablaBandeja";
            estiloCelda5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            estiloCelda5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            estiloCelda5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            estiloCelda5.ForeColor = System.Drawing.Color.White;
            estiloCelda5.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            estiloCelda5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            estiloCelda5.SelectionForeColor = System.Drawing.Color.White;
            estiloCelda5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            estiloCelda6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            estiloCelda6.BackColor = System.Drawing.Color.White;
            estiloCelda6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            estiloCelda6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            estiloCelda6.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            estiloCelda6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            estiloCelda6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            estiloCelda6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            estiloCelda7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.tablaBandeja.AlternatingRowsDefaultCellStyle = estiloCelda7;
            this.tablaBandeja.ColumnHeadersDefaultCellStyle = estiloCelda5;
            this.tablaBandeja.DefaultCellStyle = estiloCelda6;
            this.tablaBandeja.RowTemplate.Height = 34;
            this.tablaBandeja.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tablaBandejaColEstado,
            this.tablaBandejaColTipo,
            this.tablaBandejaColTitulo,
            this.tablaBandejaColFecha});
            this.tablaBandeja.SelectionChanged += new System.EventHandler(this.tablaBandeja_SelectionChanged);
            this.tablaBandeja.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.tablaBandeja_CellFormatting);
            // 
            // tarjetaAviso
            // 
            this.tarjetaAviso.Controls.Add(this.tarjetaAvisoContenido);
            this.tarjetaAviso.Controls.Add(this.tarjetaAvisoCabecera);
            this.tarjetaAviso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaAviso.Name = "tarjetaAviso";
            // 
            // tarjetaAvisoContenido
            // 
            this.tarjetaAvisoContenido.Controls.Add(this.tlpAviso);
            this.tarjetaAvisoContenido.BackColor = System.Drawing.Color.White;
            this.tarjetaAvisoContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaAvisoContenido.Name = "tarjetaAvisoContenido";
            // 
            // tarjetaAvisoCabecera
            // 
            this.tarjetaAvisoCabecera.Controls.Add(this.tarjetaAvisoTitulo);
            this.tarjetaAvisoCabecera.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaAvisoCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaAvisoCabecera.Size = new System.Drawing.Size(400, 36);
            this.tarjetaAvisoCabecera.Name = "tarjetaAvisoCabecera";
            // 
            // tarjetaAvisoTitulo
            // 
            this.tarjetaAvisoTitulo.AutoSize = true;
            this.tarjetaAvisoTitulo.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaAvisoTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarjetaAvisoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.tarjetaAvisoTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tarjetaAvisoTitulo.Text = "Aviso";
            this.tarjetaAvisoTitulo.Location = new System.Drawing.Point(0, 2);
            this.tarjetaAvisoTitulo.Name = "tarjetaAvisoTitulo";
            // 
            // tlpAviso
            // 
            this.tlpAviso.Controls.Add(this.lblAvisoTitulo, 0, 0);
            this.tlpAviso.Controls.Add(this.lblAvisoMeta, 0, 1);
            this.tlpAviso.Controls.Add(this.txtMensaje, 0, 2);
            this.tlpAviso.Controls.Add(this.flpLeida, 0, 3);
            this.tlpAviso.BackColor = System.Drawing.Color.White;
            this.tlpAviso.ColumnCount = 1;
            this.tlpAviso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAviso.RowCount = 4;
            this.tlpAviso.Name = "tlpAviso";
            this.tlpAviso.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAviso.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpAviso.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpAviso.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAviso.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpAviso.Resize += new System.EventHandler(this.tlpAviso_Resize);
            // 
            // lblAvisoTitulo
            // 
            this.lblAvisoTitulo.AutoSize = true;
            this.lblAvisoTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblAvisoTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvisoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.lblAvisoTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblAvisoTitulo.Text = "Seleccione un aviso";
            this.lblAvisoTitulo.Name = "lblAvisoTitulo";
            // 
            // lblAvisoMeta
            // 
            this.lblAvisoMeta.AutoSize = true;
            this.lblAvisoMeta.BackColor = System.Drawing.Color.Transparent;
            this.lblAvisoMeta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvisoMeta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblAvisoMeta.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblAvisoMeta.Text = "";
            this.lblAvisoMeta.Name = "lblAvisoMeta";
            // 
            // txtMensaje
            // 
            this.txtMensaje.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(243)))));
            this.txtMensaje.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMensaje.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMensaje.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMensaje.Multiline = true;
            this.txtMensaje.ReadOnly = true;
            this.txtMensaje.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMensaje.Name = "txtMensaje";
            // 
            // flpLeida
            // 
            this.flpLeida.Controls.Add(this.btnLeida);
            this.flpLeida.AutoSize = true;
            this.flpLeida.BackColor = System.Drawing.Color.Transparent;
            this.flpLeida.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flpLeida.Name = "flpLeida";
            // 
            // btnLeida
            // 
            this.btnLeida.AutoSize = true;
            this.btnLeida.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLeida.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLeida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLeida.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnLeida.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnLeida.Text = "Marcar como leída";
            this.btnLeida.UseVisualStyleBackColor = false;
            this.btnLeida.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnLeida.ForeColor = System.Drawing.Color.White;
            this.btnLeida.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLeida.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnLeida.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(98)))), ((int)(((byte)(57)))));
            this.btnLeida.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.btnLeida.Enabled = false;
            this.btnLeida.Name = "btnLeida";
            this.btnLeida.Click += new System.EventHandler(this.btnLeida_Click);
            // 
            // Contenido
            // 
            this.Contenido.Controls.Add(this.pnlEnviados);
            this.Contenido.Controls.Add(this.tlpBandeja);
            // 
            // ModuloNotificaciones
            // 
            this.Titulo = "Notificaciones académicas";
            this.Descripcion = "Consulte los avisos dirigidos a usted y márquelos como leídos.";
            this.Size = new System.Drawing.Size(1000, 640);
            this.Name = "ModuloNotificaciones";
            ((System.ComponentModel.ISupportInitialize)(this.tablaBandeja)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablaEnviados)).EndInit();
            this.flpLeida.ResumeLayout(false);
            this.flpLeida.PerformLayout();
            this.tlpAviso.ResumeLayout(false);
            this.tlpAviso.PerformLayout();
            this.tarjetaAvisoCabecera.ResumeLayout(false);
            this.tarjetaAvisoCabecera.PerformLayout();
            this.tarjetaAvisoContenido.ResumeLayout(false);
            this.tarjetaAvisoContenido.PerformLayout();
            this.tarjetaAviso.ResumeLayout(false);
            this.tarjetaAviso.PerformLayout();
            this.tarjetaBandejaCabecera.ResumeLayout(false);
            this.tarjetaBandejaCabecera.PerformLayout();
            this.tarjetaBandejaContenido.ResumeLayout(false);
            this.tarjetaBandejaContenido.PerformLayout();
            this.tarjetaBandeja.ResumeLayout(false);
            this.tarjetaBandeja.PerformLayout();
            this.tlpBandeja.ResumeLayout(false);
            this.tlpBandeja.PerformLayout();
            this.flpBarraEnviados.ResumeLayout(false);
            this.flpBarraEnviados.PerformLayout();
            this.tarjetaEnviadosCabecera.ResumeLayout(false);
            this.tarjetaEnviadosCabecera.PerformLayout();
            this.tarjetaEnviadosContenido.ResumeLayout(false);
            this.tarjetaEnviadosContenido.PerformLayout();
            this.tarjetaEnviados.ResumeLayout(false);
            this.tarjetaEnviados.PerformLayout();
            this.pnlEnviados.ResumeLayout(false);
            this.pnlEnviados.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlEnviados;
        private CDC.Estilos.Tarjeta tarjetaEnviados;
        private System.Windows.Forms.Panel tarjetaEnviadosContenido;
        private System.Windows.Forms.Panel tarjetaEnviadosCabecera;
        private System.Windows.Forms.Label tarjetaEnviadosTitulo;
        private System.Windows.Forms.Label lblResumenEnviados;
        private CDC.Estilos.EstadoVacio vacioEnviados;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaEnviadosColFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaEnviadosColTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaEnviadosColTitulo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaEnviadosColDestinatarios;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaEnviadosColLeidas;
        private System.Windows.Forms.DataGridView tablaEnviados;
        private System.Windows.Forms.FlowLayoutPanel flpBarraEnviados;
        private System.Windows.Forms.Button btnNuevoAviso;
        private System.Windows.Forms.TableLayoutPanel tlpBandeja;
        private CDC.Estilos.Tarjeta tarjetaBandeja;
        private System.Windows.Forms.Panel tarjetaBandejaContenido;
        private System.Windows.Forms.Panel tarjetaBandejaCabecera;
        private System.Windows.Forms.Label tarjetaBandejaTitulo;
        private System.Windows.Forms.ComboBox cmbFiltro;
        private CDC.Estilos.EstadoVacio vacioBandeja;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaBandejaColEstado;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaBandejaColTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaBandejaColTitulo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaBandejaColFecha;
        private System.Windows.Forms.DataGridView tablaBandeja;
        private CDC.Estilos.Tarjeta tarjetaAviso;
        private System.Windows.Forms.Panel tarjetaAvisoContenido;
        private System.Windows.Forms.Panel tarjetaAvisoCabecera;
        private System.Windows.Forms.Label tarjetaAvisoTitulo;
        private System.Windows.Forms.TableLayoutPanel tlpAviso;
        private System.Windows.Forms.Label lblAvisoTitulo;
        private System.Windows.Forms.Label lblAvisoMeta;
        private System.Windows.Forms.TextBox txtMensaje;
        private System.Windows.Forms.FlowLayoutPanel flpLeida;
        private System.Windows.Forms.Button btnLeida;
    }
}
