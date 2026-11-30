namespace CDC.Vista.Modulos
{
    partial class ModuloActividades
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
            this.tlpColumnas = new System.Windows.Forms.TableLayoutPanel();
            this.tarjetaActividades = new CDC.Estilos.Tarjeta();
            this.tarjetaActividadesContenido = new System.Windows.Forms.Panel();
            this.tarjetaActividadesCabecera = new System.Windows.Forms.Panel();
            this.tarjetaActividadesTitulo = new System.Windows.Forms.Label();
            this.vacioActividades = new CDC.Estilos.EstadoVacio();
            this.tablaActividadesColFechaEntrega = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaActividadesColMateria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaActividadesColTitulo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaActividadesColTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaActividadesColEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaActividades = new System.Windows.Forms.DataGridView();
            this.tarjetaDetalle = new CDC.Estilos.Tarjeta();
            this.tarjetaDetalleContenido = new System.Windows.Forms.Panel();
            this.tarjetaDetalleCabecera = new System.Windows.Forms.Panel();
            this.tarjetaDetalleTitulo = new System.Windows.Forms.Label();
            this.flpDetalle = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDetalleTitulo = new System.Windows.Forms.Label();
            this.lblDetalleMeta = new System.Windows.Forms.Label();
            this.lblDetalleDescripcion = new System.Windows.Forms.Label();
            this.flpBotonesDocente = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEditar = new System.Windows.Forms.Button();
            this.lblSeguimiento = new System.Windows.Forms.Label();
            this.tablaSeguimientoColEstudiante = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaSeguimientoColEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaSeguimientoColActualizado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaSeguimiento = new System.Windows.Forms.DataGridView();
            this.lblMiAvance = new System.Windows.Forms.Label();
            this.cmbMiEstado = new System.Windows.Forms.ComboBox();
            this.flpBotonesEstudiante = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAvance = new System.Windows.Forms.Button();
            this.flpBarra = new System.Windows.Forms.FlowLayoutPanel();
            this.lblGrupo = new System.Windows.Forms.Label();
            this.cmbGrupo = new System.Windows.Forms.ComboBox();
            this.btnNueva = new System.Windows.Forms.Button();
            this.tlpColumnas.SuspendLayout();
            this.tarjetaActividades.SuspendLayout();
            this.tarjetaActividadesContenido.SuspendLayout();
            this.tarjetaActividadesCabecera.SuspendLayout();
            this.tarjetaDetalle.SuspendLayout();
            this.tarjetaDetalleContenido.SuspendLayout();
            this.tarjetaDetalleCabecera.SuspendLayout();
            this.flpDetalle.SuspendLayout();
            this.flpBotonesDocente.SuspendLayout();
            this.flpBotonesEstudiante.SuspendLayout();
            this.flpBarra.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablaSeguimiento)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablaActividades)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpColumnas
            // 
            this.tlpColumnas.Controls.Add(this.tarjetaActividades, 0, 0);
            this.tlpColumnas.Controls.Add(this.tarjetaDetalle, 1, 0);
            this.tlpColumnas.BackColor = System.Drawing.Color.Transparent;
            this.tlpColumnas.ColumnCount = 2;
            this.tlpColumnas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpColumnas.Margin = new System.Windows.Forms.Padding(0);
            this.tlpColumnas.RowCount = 1;
            this.tlpColumnas.Name = "tlpColumnas";
            this.tlpColumnas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpColumnas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpColumnas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // tarjetaActividades
            // 
            this.tarjetaActividades.Controls.Add(this.tarjetaActividadesContenido);
            this.tarjetaActividades.Controls.Add(this.tarjetaActividadesCabecera);
            this.tarjetaActividades.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaActividades.Name = "tarjetaActividades";
            // 
            // tarjetaActividadesContenido
            // 
            this.tarjetaActividadesContenido.Controls.Add(this.vacioActividades);
            this.tarjetaActividadesContenido.Controls.Add(this.tablaActividades);
            this.tarjetaActividadesContenido.BackColor = System.Drawing.Color.White;
            this.tarjetaActividadesContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaActividadesContenido.Name = "tarjetaActividadesContenido";
            // 
            // tarjetaActividadesCabecera
            // 
            this.tarjetaActividadesCabecera.Controls.Add(this.tarjetaActividadesTitulo);
            this.tarjetaActividadesCabecera.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaActividadesCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaActividadesCabecera.Size = new System.Drawing.Size(400, 36);
            this.tarjetaActividadesCabecera.Name = "tarjetaActividadesCabecera";
            // 
            // tarjetaActividadesTitulo
            // 
            this.tarjetaActividadesTitulo.AutoSize = true;
            this.tarjetaActividadesTitulo.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaActividadesTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarjetaActividadesTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.tarjetaActividadesTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tarjetaActividadesTitulo.Text = "Actividades";
            this.tarjetaActividadesTitulo.Location = new System.Drawing.Point(0, 2);
            this.tarjetaActividadesTitulo.Name = "tarjetaActividadesTitulo";
            // 
            // vacioActividades
            // 
            this.vacioActividades.Text = "No hay actividades publicadas en este grupo.";
            this.vacioActividades.Name = "vacioActividades";
            // 
            // tablaActividadesColFechaEntrega
            // 
            this.tablaActividadesColFechaEntrega.DataPropertyName = "FechaEntrega";
            this.tablaActividadesColFechaEntrega.FillWeight = 80F;
            this.tablaActividadesColFechaEntrega.HeaderText = "Entrega";
            this.tablaActividadesColFechaEntrega.ReadOnly = true;
            this.tablaActividadesColFechaEntrega.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaActividadesColFechaEntrega.Name = "tablaActividadesColFechaEntrega";
            estiloCelda4.Format = "dd/MM HH:mm";
            this.tablaActividadesColFechaEntrega.DefaultCellStyle = estiloCelda4;
            // 
            // tablaActividadesColMateria
            // 
            this.tablaActividadesColMateria.DataPropertyName = "Materia";
            this.tablaActividadesColMateria.FillWeight = 95F;
            this.tablaActividadesColMateria.HeaderText = "Materia";
            this.tablaActividadesColMateria.ReadOnly = true;
            this.tablaActividadesColMateria.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaActividadesColMateria.Name = "tablaActividadesColMateria";
            // 
            // tablaActividadesColTitulo
            // 
            this.tablaActividadesColTitulo.DataPropertyName = "Titulo";
            this.tablaActividadesColTitulo.FillWeight = 135F;
            this.tablaActividadesColTitulo.HeaderText = "Actividad";
            this.tablaActividadesColTitulo.ReadOnly = true;
            this.tablaActividadesColTitulo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaActividadesColTitulo.Name = "tablaActividadesColTitulo";
            // 
            // tablaActividadesColTipo
            // 
            this.tablaActividadesColTipo.DataPropertyName = "Tipo";
            this.tablaActividadesColTipo.FillWeight = 62F;
            this.tablaActividadesColTipo.HeaderText = "Tipo";
            this.tablaActividadesColTipo.ReadOnly = true;
            this.tablaActividadesColTipo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaActividadesColTipo.Name = "tablaActividadesColTipo";
            // 
            // tablaActividadesColEstado
            // 
            this.tablaActividadesColEstado.DataPropertyName = "Estado";
            this.tablaActividadesColEstado.FillWeight = 92F;
            this.tablaActividadesColEstado.HeaderText = "Mi estado";
            this.tablaActividadesColEstado.ReadOnly = true;
            this.tablaActividadesColEstado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaActividadesColEstado.Name = "tablaActividadesColEstado";
            // 
            // tablaActividades
            // 
            this.tablaActividades.AllowUserToAddRows = false;
            this.tablaActividades.AllowUserToDeleteRows = false;
            this.tablaActividades.AllowUserToResizeRows = false;
            this.tablaActividades.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablaActividades.BackgroundColor = System.Drawing.Color.White;
            this.tablaActividades.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tablaActividades.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.tablaActividades.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.tablaActividades.ColumnHeadersHeight = 38;
            this.tablaActividades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tablaActividades.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablaActividades.EnableHeadersVisualStyles = false;
            this.tablaActividades.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(227)))), ((int)(((byte)(220)))));
            this.tablaActividades.MultiSelect = false;
            this.tablaActividades.ReadOnly = true;
            this.tablaActividades.RowHeadersVisible = false;
            this.tablaActividades.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablaActividades.Name = "tablaActividades";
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
            this.tablaActividades.AlternatingRowsDefaultCellStyle = estiloCelda3;
            this.tablaActividades.ColumnHeadersDefaultCellStyle = estiloCelda1;
            this.tablaActividades.DefaultCellStyle = estiloCelda2;
            this.tablaActividades.RowTemplate.Height = 34;
            this.tablaActividades.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tablaActividadesColFechaEntrega,
            this.tablaActividadesColMateria,
            this.tablaActividadesColTitulo,
            this.tablaActividadesColTipo,
            this.tablaActividadesColEstado});
            this.tablaActividades.SelectionChanged += new System.EventHandler(this.tablaActividades_SelectionChanged);
            this.tablaActividades.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.tablaActividades_CellFormatting);
            // 
            // tarjetaDetalle
            // 
            this.tarjetaDetalle.Controls.Add(this.tarjetaDetalleContenido);
            this.tarjetaDetalle.Controls.Add(this.tarjetaDetalleCabecera);
            this.tarjetaDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaDetalle.Name = "tarjetaDetalle";
            // 
            // tarjetaDetalleContenido
            // 
            this.tarjetaDetalleContenido.Controls.Add(this.flpDetalle);
            this.tarjetaDetalleContenido.BackColor = System.Drawing.Color.White;
            this.tarjetaDetalleContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaDetalleContenido.Name = "tarjetaDetalleContenido";
            // 
            // tarjetaDetalleCabecera
            // 
            this.tarjetaDetalleCabecera.Controls.Add(this.tarjetaDetalleTitulo);
            this.tarjetaDetalleCabecera.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaDetalleCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaDetalleCabecera.Size = new System.Drawing.Size(400, 36);
            this.tarjetaDetalleCabecera.Name = "tarjetaDetalleCabecera";
            // 
            // tarjetaDetalleTitulo
            // 
            this.tarjetaDetalleTitulo.AutoSize = true;
            this.tarjetaDetalleTitulo.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaDetalleTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarjetaDetalleTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.tarjetaDetalleTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tarjetaDetalleTitulo.Text = "Detalle";
            this.tarjetaDetalleTitulo.Location = new System.Drawing.Point(0, 2);
            this.tarjetaDetalleTitulo.Name = "tarjetaDetalleTitulo";
            // 
            // flpDetalle
            // 
            this.flpDetalle.Controls.Add(this.lblDetalleTitulo);
            this.flpDetalle.Controls.Add(this.lblDetalleMeta);
            this.flpDetalle.Controls.Add(this.lblDetalleDescripcion);
            this.flpDetalle.Controls.Add(this.flpBotonesDocente);
            this.flpDetalle.Controls.Add(this.lblSeguimiento);
            this.flpDetalle.Controls.Add(this.tablaSeguimiento);
            this.flpDetalle.Controls.Add(this.lblMiAvance);
            this.flpDetalle.Controls.Add(this.cmbMiEstado);
            this.flpDetalle.Controls.Add(this.flpBotonesEstudiante);
            this.flpDetalle.BackColor = System.Drawing.Color.Transparent;
            this.flpDetalle.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpDetalle.WrapContents = false;
            this.flpDetalle.BackColor = System.Drawing.Color.White;
            this.flpDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpDetalle.Name = "flpDetalle";
            this.flpDetalle.Resize += new System.EventHandler(this.flpDetalle_Resize);
            // 
            // lblDetalleTitulo
            // 
            this.lblDetalleTitulo.AutoSize = true;
            this.lblDetalleTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblDetalleTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetalleTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.lblDetalleTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblDetalleTitulo.Text = "Seleccione una actividad";
            this.lblDetalleTitulo.MaximumSize = new System.Drawing.Size(430, 0);
            this.lblDetalleTitulo.Name = "lblDetalleTitulo";
            // 
            // lblDetalleMeta
            // 
            this.lblDetalleMeta.AutoSize = true;
            this.lblDetalleMeta.BackColor = System.Drawing.Color.Transparent;
            this.lblDetalleMeta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetalleMeta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblDetalleMeta.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblDetalleMeta.Text = "";
            this.lblDetalleMeta.MaximumSize = new System.Drawing.Size(430, 0);
            this.lblDetalleMeta.Name = "lblDetalleMeta";
            // 
            // lblDetalleDescripcion
            // 
            this.lblDetalleDescripcion.AutoSize = true;
            this.lblDetalleDescripcion.BackColor = System.Drawing.Color.Transparent;
            this.lblDetalleDescripcion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetalleDescripcion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.lblDetalleDescripcion.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblDetalleDescripcion.Text = "";
            this.lblDetalleDescripcion.Margin = new System.Windows.Forms.Padding(0, 8, 0, 16);
            this.lblDetalleDescripcion.MaximumSize = new System.Drawing.Size(430, 0);
            this.lblDetalleDescripcion.Name = "lblDetalleDescripcion";
            // 
            // flpBotonesDocente
            // 
            this.flpBotonesDocente.Controls.Add(this.btnEditar);
            this.flpBotonesDocente.BackColor = System.Drawing.Color.Transparent;
            this.flpBotonesDocente.AutoSize = true;
            this.flpBotonesDocente.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpBotonesDocente.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flpBotonesDocente.Name = "flpBotonesDocente";
            // 
            // btnEditar
            // 
            this.btnEditar.AutoSize = true;
            this.btnEditar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEditar.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnEditar.Text = "Editar actividad";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.BackColor = System.Drawing.Color.White;
            this.btnEditar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnEditar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnEditar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            this.btnEditar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            this.btnEditar.Enabled = false;
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // lblSeguimiento
            // 
            this.lblSeguimiento.AutoSize = true;
            this.lblSeguimiento.BackColor = System.Drawing.Color.Transparent;
            this.lblSeguimiento.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeguimiento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.lblSeguimiento.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblSeguimiento.Text = "Seguimiento individual";
            this.lblSeguimiento.Name = "lblSeguimiento";
            // 
            // tablaSeguimientoColEstudiante
            // 
            this.tablaSeguimientoColEstudiante.DataPropertyName = "Estudiante";
            this.tablaSeguimientoColEstudiante.FillWeight = 110F;
            this.tablaSeguimientoColEstudiante.HeaderText = "Estudiante";
            this.tablaSeguimientoColEstudiante.ReadOnly = true;
            this.tablaSeguimientoColEstudiante.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaSeguimientoColEstudiante.Name = "tablaSeguimientoColEstudiante";
            // 
            // tablaSeguimientoColEstado
            // 
            this.tablaSeguimientoColEstado.DataPropertyName = "Estado";
            this.tablaSeguimientoColEstado.FillWeight = 75F;
            this.tablaSeguimientoColEstado.HeaderText = "Estado";
            this.tablaSeguimientoColEstado.ReadOnly = true;
            this.tablaSeguimientoColEstado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaSeguimientoColEstado.Name = "tablaSeguimientoColEstado";
            // 
            // tablaSeguimientoColActualizado
            // 
            this.tablaSeguimientoColActualizado.DataPropertyName = "Actualizado";
            this.tablaSeguimientoColActualizado.FillWeight = 90F;
            this.tablaSeguimientoColActualizado.HeaderText = "Actualizado";
            this.tablaSeguimientoColActualizado.ReadOnly = true;
            this.tablaSeguimientoColActualizado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaSeguimientoColActualizado.Name = "tablaSeguimientoColActualizado";
            estiloCelda8.Format = "dd/MM HH:mm";
            this.tablaSeguimientoColActualizado.DefaultCellStyle = estiloCelda8;
            // 
            // tablaSeguimiento
            // 
            this.tablaSeguimiento.AllowUserToAddRows = false;
            this.tablaSeguimiento.AllowUserToDeleteRows = false;
            this.tablaSeguimiento.AllowUserToResizeRows = false;
            this.tablaSeguimiento.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablaSeguimiento.BackgroundColor = System.Drawing.Color.White;
            this.tablaSeguimiento.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tablaSeguimiento.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.tablaSeguimiento.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.tablaSeguimiento.ColumnHeadersHeight = 38;
            this.tablaSeguimiento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tablaSeguimiento.Dock = System.Windows.Forms.DockStyle.None;
            this.tablaSeguimiento.EnableHeadersVisualStyles = false;
            this.tablaSeguimiento.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(227)))), ((int)(((byte)(220)))));
            this.tablaSeguimiento.MultiSelect = false;
            this.tablaSeguimiento.ReadOnly = true;
            this.tablaSeguimiento.RowHeadersVisible = false;
            this.tablaSeguimiento.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablaSeguimiento.Size = new System.Drawing.Size(430, 220);
            this.tablaSeguimiento.Name = "tablaSeguimiento";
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
            this.tablaSeguimiento.AlternatingRowsDefaultCellStyle = estiloCelda7;
            this.tablaSeguimiento.ColumnHeadersDefaultCellStyle = estiloCelda5;
            this.tablaSeguimiento.DefaultCellStyle = estiloCelda6;
            this.tablaSeguimiento.RowTemplate.Height = 34;
            this.tablaSeguimiento.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tablaSeguimientoColEstudiante,
            this.tablaSeguimientoColEstado,
            this.tablaSeguimientoColActualizado});
            // 
            // lblMiAvance
            // 
            this.lblMiAvance.AutoSize = true;
            this.lblMiAvance.BackColor = System.Drawing.Color.Transparent;
            this.lblMiAvance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMiAvance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblMiAvance.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblMiAvance.Text = "Mi avance";
            this.lblMiAvance.Name = "lblMiAvance";
            // 
            // cmbMiEstado
            // 
            this.cmbMiEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMiEstado.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cmbMiEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMiEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.cmbMiEstado.FormattingEnabled = true;
            this.cmbMiEstado.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cmbMiEstado.Size = new System.Drawing.Size(260, 25);
            this.cmbMiEstado.Name = "cmbMiEstado";
            // 
            // flpBotonesEstudiante
            // 
            this.flpBotonesEstudiante.Controls.Add(this.btnAvance);
            this.flpBotonesEstudiante.BackColor = System.Drawing.Color.Transparent;
            this.flpBotonesEstudiante.AutoSize = true;
            this.flpBotonesEstudiante.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpBotonesEstudiante.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flpBotonesEstudiante.Name = "flpBotonesEstudiante";
            // 
            // btnAvance
            // 
            this.btnAvance.AutoSize = true;
            this.btnAvance.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAvance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAvance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAvance.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnAvance.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnAvance.Text = "Actualizar mi avance";
            this.btnAvance.UseVisualStyleBackColor = false;
            this.btnAvance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnAvance.ForeColor = System.Drawing.Color.White;
            this.btnAvance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAvance.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnAvance.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(98)))), ((int)(((byte)(57)))));
            this.btnAvance.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.btnAvance.Enabled = false;
            this.btnAvance.Name = "btnAvance";
            this.btnAvance.Click += new System.EventHandler(this.btnAvance_Click);
            // 
            // flpBarra
            // 
            this.flpBarra.Controls.Add(this.lblGrupo);
            this.flpBarra.Controls.Add(this.cmbGrupo);
            this.flpBarra.Controls.Add(this.btnNueva);
            this.flpBarra.BackColor = System.Drawing.Color.Transparent;
            this.flpBarra.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpBarra.Size = new System.Drawing.Size(1000, 48);
            this.flpBarra.WrapContents = false;
            this.flpBarra.Name = "flpBarra";
            // 
            // lblGrupo
            // 
            this.lblGrupo.AutoSize = true;
            this.lblGrupo.BackColor = System.Drawing.Color.Transparent;
            this.lblGrupo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrupo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblGrupo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblGrupo.Text = "Grupo:";
            this.lblGrupo.Margin = new System.Windows.Forms.Padding(0, 9, 8, 0);
            this.lblGrupo.Name = "lblGrupo";
            // 
            // cmbGrupo
            // 
            this.cmbGrupo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGrupo.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cmbGrupo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbGrupo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.cmbGrupo.FormattingEnabled = true;
            this.cmbGrupo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cmbGrupo.Margin = new System.Windows.Forms.Padding(0, 4, 16, 0);
            this.cmbGrupo.Size = new System.Drawing.Size(340, 25);
            this.cmbGrupo.Name = "cmbGrupo";
            this.cmbGrupo.SelectedIndexChanged += new System.EventHandler(this.cmbGrupo_SelectedIndexChanged);
            // 
            // btnNueva
            // 
            this.btnNueva.AutoSize = true;
            this.btnNueva.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnNueva.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNueva.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNueva.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnNueva.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnNueva.Text = "+ Nueva actividad";
            this.btnNueva.UseVisualStyleBackColor = false;
            this.btnNueva.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnNueva.ForeColor = System.Drawing.Color.White;
            this.btnNueva.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNueva.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnNueva.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(98)))), ((int)(((byte)(57)))));
            this.btnNueva.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.btnNueva.Name = "btnNueva";
            this.btnNueva.Click += new System.EventHandler(this.btnNueva_Click);
            // 
            // Contenido
            // 
            this.Contenido.Controls.Add(this.tlpColumnas);
            this.Contenido.Controls.Add(this.flpBarra);
            // 
            // ModuloActividades
            // 
            this.Titulo = "Actividades académicas";
            this.Descripcion = "Consulte las actividades de sus grupos y lleve el seguimiento de su propio avance.";
            this.Size = new System.Drawing.Size(1000, 640);
            this.Name = "ModuloActividades";
            ((System.ComponentModel.ISupportInitialize)(this.tablaSeguimiento)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablaActividades)).EndInit();
            this.flpBarra.ResumeLayout(false);
            this.flpBarra.PerformLayout();
            this.flpBotonesEstudiante.ResumeLayout(false);
            this.flpBotonesEstudiante.PerformLayout();
            this.flpBotonesDocente.ResumeLayout(false);
            this.flpBotonesDocente.PerformLayout();
            this.flpDetalle.ResumeLayout(false);
            this.flpDetalle.PerformLayout();
            this.tarjetaDetalleCabecera.ResumeLayout(false);
            this.tarjetaDetalleCabecera.PerformLayout();
            this.tarjetaDetalleContenido.ResumeLayout(false);
            this.tarjetaDetalleContenido.PerformLayout();
            this.tarjetaDetalle.ResumeLayout(false);
            this.tarjetaDetalle.PerformLayout();
            this.tarjetaActividadesCabecera.ResumeLayout(false);
            this.tarjetaActividadesCabecera.PerformLayout();
            this.tarjetaActividadesContenido.ResumeLayout(false);
            this.tarjetaActividadesContenido.PerformLayout();
            this.tarjetaActividades.ResumeLayout(false);
            this.tarjetaActividades.PerformLayout();
            this.tlpColumnas.ResumeLayout(false);
            this.tlpColumnas.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpColumnas;
        private CDC.Estilos.Tarjeta tarjetaActividades;
        private System.Windows.Forms.Panel tarjetaActividadesContenido;
        private System.Windows.Forms.Panel tarjetaActividadesCabecera;
        private System.Windows.Forms.Label tarjetaActividadesTitulo;
        private CDC.Estilos.EstadoVacio vacioActividades;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaActividadesColFechaEntrega;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaActividadesColMateria;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaActividadesColTitulo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaActividadesColTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaActividadesColEstado;
        private System.Windows.Forms.DataGridView tablaActividades;
        private CDC.Estilos.Tarjeta tarjetaDetalle;
        private System.Windows.Forms.Panel tarjetaDetalleContenido;
        private System.Windows.Forms.Panel tarjetaDetalleCabecera;
        private System.Windows.Forms.Label tarjetaDetalleTitulo;
        private System.Windows.Forms.FlowLayoutPanel flpDetalle;
        private System.Windows.Forms.Label lblDetalleTitulo;
        private System.Windows.Forms.Label lblDetalleMeta;
        private System.Windows.Forms.Label lblDetalleDescripcion;
        private System.Windows.Forms.FlowLayoutPanel flpBotonesDocente;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Label lblSeguimiento;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaSeguimientoColEstudiante;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaSeguimientoColEstado;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaSeguimientoColActualizado;
        private System.Windows.Forms.DataGridView tablaSeguimiento;
        private System.Windows.Forms.Label lblMiAvance;
        private System.Windows.Forms.ComboBox cmbMiEstado;
        private System.Windows.Forms.FlowLayoutPanel flpBotonesEstudiante;
        private System.Windows.Forms.Button btnAvance;
        private System.Windows.Forms.FlowLayoutPanel flpBarra;
        private System.Windows.Forms.Label lblGrupo;
        private System.Windows.Forms.ComboBox cmbGrupo;
        private System.Windows.Forms.Button btnNueva;
    }
}
