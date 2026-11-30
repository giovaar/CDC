namespace CDC.Vista.Modulos
{
    partial class ModuloHabitos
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
            this.tarjetaRegistro = new CDC.Estilos.Tarjeta();
            this.tarjetaRegistroContenido = new System.Windows.Forms.Panel();
            this.tarjetaRegistroCabecera = new System.Windows.Forms.Panel();
            this.tarjetaRegistroTitulo = new System.Windows.Forms.Label();
            this.flpFormulario = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMateria = new System.Windows.Forms.Label();
            this.cmbMateria = new System.Windows.Forms.ComboBox();
            this.lblActividad = new System.Windows.Forms.Label();
            this.cmbActividad = new System.Windows.Forms.ComboBox();
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblHorario = new System.Windows.Forms.Label();
            this.flpHorario = new System.Windows.Forms.FlowLayoutPanel();
            this.dtpInicio = new System.Windows.Forms.DateTimePicker();
            this.lblGuion = new System.Windows.Forms.Label();
            this.dtpFin = new System.Windows.Forms.DateTimePicker();
            this.lblDuracion = new System.Windows.Forms.Label();
            this.lblTema = new System.Windows.Forms.Label();
            this.txtTema = new System.Windows.Forms.TextBox();
            this.lblModalidad = new System.Windows.Forms.Label();
            this.cmbModalidad = new System.Windows.Forms.ComboBox();
            this.flpBotones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.tarjetaSesiones = new CDC.Estilos.Tarjeta();
            this.tarjetaSesionesContenido = new System.Windows.Forms.Panel();
            this.tarjetaSesionesCabecera = new System.Windows.Forms.Panel();
            this.tarjetaSesionesTitulo = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.vacioSesiones = new CDC.Estilos.EstadoVacio();
            this.tablaSesionesColFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaSesionesColHorario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaSesionesColMinutos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaSesionesColMateria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaSesionesColActividad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaSesionesColTema = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaSesionesColModalidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaSesiones = new System.Windows.Forms.DataGridView();
            this.tlpColumnas.SuspendLayout();
            this.tarjetaRegistro.SuspendLayout();
            this.tarjetaRegistroContenido.SuspendLayout();
            this.tarjetaRegistroCabecera.SuspendLayout();
            this.flpFormulario.SuspendLayout();
            this.flpHorario.SuspendLayout();
            this.flpBotones.SuspendLayout();
            this.tarjetaSesiones.SuspendLayout();
            this.tarjetaSesionesContenido.SuspendLayout();
            this.tarjetaSesionesCabecera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablaSesiones)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpColumnas
            // 
            this.tlpColumnas.Controls.Add(this.tarjetaRegistro, 0, 0);
            this.tlpColumnas.Controls.Add(this.tarjetaSesiones, 1, 0);
            this.tlpColumnas.BackColor = System.Drawing.Color.Transparent;
            this.tlpColumnas.ColumnCount = 2;
            this.tlpColumnas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpColumnas.Margin = new System.Windows.Forms.Padding(0);
            this.tlpColumnas.RowCount = 1;
            this.tlpColumnas.Name = "tlpColumnas";
            this.tlpColumnas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 360F));
            this.tlpColumnas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpColumnas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // tarjetaRegistro
            // 
            this.tarjetaRegistro.Controls.Add(this.tarjetaRegistroContenido);
            this.tarjetaRegistro.Controls.Add(this.tarjetaRegistroCabecera);
            this.tarjetaRegistro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaRegistro.Name = "tarjetaRegistro";
            // 
            // tarjetaRegistroContenido
            // 
            this.tarjetaRegistroContenido.Controls.Add(this.flpFormulario);
            this.tarjetaRegistroContenido.BackColor = System.Drawing.Color.White;
            this.tarjetaRegistroContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaRegistroContenido.Name = "tarjetaRegistroContenido";
            // 
            // tarjetaRegistroCabecera
            // 
            this.tarjetaRegistroCabecera.Controls.Add(this.tarjetaRegistroTitulo);
            this.tarjetaRegistroCabecera.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaRegistroCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaRegistroCabecera.Size = new System.Drawing.Size(400, 36);
            this.tarjetaRegistroCabecera.Name = "tarjetaRegistroCabecera";
            // 
            // tarjetaRegistroTitulo
            // 
            this.tarjetaRegistroTitulo.AutoSize = true;
            this.tarjetaRegistroTitulo.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaRegistroTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarjetaRegistroTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.tarjetaRegistroTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tarjetaRegistroTitulo.Text = "Registrar sesión";
            this.tarjetaRegistroTitulo.Location = new System.Drawing.Point(0, 2);
            this.tarjetaRegistroTitulo.Name = "tarjetaRegistroTitulo";
            // 
            // flpFormulario
            // 
            this.flpFormulario.Controls.Add(this.lblMateria);
            this.flpFormulario.Controls.Add(this.cmbMateria);
            this.flpFormulario.Controls.Add(this.lblActividad);
            this.flpFormulario.Controls.Add(this.cmbActividad);
            this.flpFormulario.Controls.Add(this.lblFecha);
            this.flpFormulario.Controls.Add(this.dtpFecha);
            this.flpFormulario.Controls.Add(this.lblHorario);
            this.flpFormulario.Controls.Add(this.flpHorario);
            this.flpFormulario.Controls.Add(this.lblDuracion);
            this.flpFormulario.Controls.Add(this.lblTema);
            this.flpFormulario.Controls.Add(this.txtTema);
            this.flpFormulario.Controls.Add(this.lblModalidad);
            this.flpFormulario.Controls.Add(this.cmbModalidad);
            this.flpFormulario.Controls.Add(this.flpBotones);
            this.flpFormulario.BackColor = System.Drawing.Color.Transparent;
            this.flpFormulario.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpFormulario.WrapContents = false;
            this.flpFormulario.AutoScroll = true;
            this.flpFormulario.BackColor = System.Drawing.Color.White;
            this.flpFormulario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFormulario.Padding = new System.Windows.Forms.Padding(0);
            this.flpFormulario.Size = new System.Drawing.Size(300, 400);
            this.flpFormulario.Name = "flpFormulario";
            // 
            // lblMateria
            // 
            this.lblMateria.AutoSize = true;
            this.lblMateria.BackColor = System.Drawing.Color.Transparent;
            this.lblMateria.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMateria.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblMateria.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblMateria.Text = "Materia *";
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
            this.cmbMateria.Size = new System.Drawing.Size(300, 25);
            this.cmbMateria.Name = "cmbMateria";
            this.cmbMateria.SelectedIndexChanged += new System.EventHandler(this.cmbMateria_SelectedIndexChanged);
            // 
            // lblActividad
            // 
            this.lblActividad.AutoSize = true;
            this.lblActividad.BackColor = System.Drawing.Color.Transparent;
            this.lblActividad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActividad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblActividad.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblActividad.Text = "Actividad de estudio (opcional)";
            this.lblActividad.Name = "lblActividad";
            // 
            // cmbActividad
            // 
            this.cmbActividad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbActividad.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cmbActividad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbActividad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.cmbActividad.FormattingEnabled = true;
            this.cmbActividad.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cmbActividad.Size = new System.Drawing.Size(300, 25);
            this.cmbActividad.Name = "cmbActividad";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.BackColor = System.Drawing.Color.Transparent;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblFecha.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblFecha.Text = "Fecha *";
            this.lblFecha.Name = "lblFecha";
            // 
            // dtpFecha
            // 
            this.dtpFecha.CustomFormat = "dd/MM/yyyy";
            this.dtpFecha.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFecha.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.dtpFecha.Size = new System.Drawing.Size(300, 25);
            this.dtpFecha.Name = "dtpFecha";
            // 
            // lblHorario
            // 
            this.lblHorario.AutoSize = true;
            this.lblHorario.BackColor = System.Drawing.Color.Transparent;
            this.lblHorario.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHorario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblHorario.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblHorario.Text = "Horario * (hora inicial – hora final)";
            this.lblHorario.Name = "lblHorario";
            // 
            // flpHorario
            // 
            this.flpHorario.Controls.Add(this.dtpInicio);
            this.flpHorario.Controls.Add(this.lblGuion);
            this.flpHorario.Controls.Add(this.dtpFin);
            this.flpHorario.BackColor = System.Drawing.Color.Transparent;
            this.flpHorario.AutoSize = true;
            this.flpHorario.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.flpHorario.Tag = "fila-doble";
            this.flpHorario.WrapContents = false;
            this.flpHorario.Name = "flpHorario";
            // 
            // dtpInicio
            // 
            this.dtpInicio.CustomFormat = "HH:mm";
            this.dtpInicio.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpInicio.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpInicio.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.dtpInicio.ShowUpDown = true;
            this.dtpInicio.Size = new System.Drawing.Size(130, 25);
            this.dtpInicio.Name = "dtpInicio";
            this.dtpInicio.ValueChanged += new System.EventHandler(this.Horario_ValueChanged);
            // 
            // lblGuion
            // 
            this.lblGuion.AutoSize = true;
            this.lblGuion.BackColor = System.Drawing.Color.Transparent;
            this.lblGuion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGuion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblGuion.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblGuion.Text = "–";
            this.lblGuion.Margin = new System.Windows.Forms.Padding(8, 6, 8, 0);
            this.lblGuion.Name = "lblGuion";
            // 
            // dtpFin
            // 
            this.dtpFin.CustomFormat = "HH:mm";
            this.dtpFin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFin.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.dtpFin.ShowUpDown = true;
            this.dtpFin.Size = new System.Drawing.Size(130, 25);
            this.dtpFin.Name = "dtpFin";
            this.dtpFin.ValueChanged += new System.EventHandler(this.Horario_ValueChanged);
            // 
            // lblDuracion
            // 
            this.lblDuracion.AutoSize = true;
            this.lblDuracion.BackColor = System.Drawing.Color.Transparent;
            this.lblDuracion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDuracion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.lblDuracion.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblDuracion.Text = "Duración calculada:";
            this.lblDuracion.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.lblDuracion.Name = "lblDuracion";
            // 
            // lblTema
            // 
            this.lblTema.AutoSize = true;
            this.lblTema.BackColor = System.Drawing.Color.Transparent;
            this.lblTema.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTema.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblTema.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTema.Text = "Tema estudiado *";
            this.lblTema.Name = "lblTema";
            // 
            // txtTema
            // 
            this.txtTema.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTema.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTema.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.txtTema.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtTema.MaxLength = 500;
            this.txtTema.Multiline = true;
            this.txtTema.Size = new System.Drawing.Size(300, 60);
            this.txtTema.Name = "txtTema";
            // 
            // lblModalidad
            // 
            this.lblModalidad.AutoSize = true;
            this.lblModalidad.BackColor = System.Drawing.Color.Transparent;
            this.lblModalidad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModalidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblModalidad.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblModalidad.Text = "Modalidad *";
            this.lblModalidad.Name = "lblModalidad";
            // 
            // cmbModalidad
            // 
            this.cmbModalidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModalidad.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cmbModalidad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbModalidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.cmbModalidad.FormattingEnabled = true;
            this.cmbModalidad.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cmbModalidad.Size = new System.Drawing.Size(300, 25);
            this.cmbModalidad.Name = "cmbModalidad";
            // 
            // flpBotones
            // 
            this.flpBotones.Controls.Add(this.btnRegistrar);
            this.flpBotones.Controls.Add(this.btnLimpiar);
            this.flpBotones.BackColor = System.Drawing.Color.Transparent;
            this.flpBotones.AutoSize = true;
            this.flpBotones.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpBotones.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flpBotones.Name = "flpBotones";
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.AutoSize = true;
            this.btnRegistrar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRegistrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRegistrar.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnRegistrar.Text = "Registrar sesión";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnRegistrar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(98)))), ((int)(((byte)(57)))));
            this.btnRegistrar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.AutoSize = true;
            this.btnLimpiar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnLimpiar.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.BackColor = System.Drawing.Color.White;
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnLimpiar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            this.btnLimpiar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // tarjetaSesiones
            // 
            this.tarjetaSesiones.Controls.Add(this.tarjetaSesionesContenido);
            this.tarjetaSesiones.Controls.Add(this.tarjetaSesionesCabecera);
            this.tarjetaSesiones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaSesiones.Name = "tarjetaSesiones";
            // 
            // tarjetaSesionesContenido
            // 
            this.tarjetaSesionesContenido.Controls.Add(this.vacioSesiones);
            this.tarjetaSesionesContenido.Controls.Add(this.tablaSesiones);
            this.tarjetaSesionesContenido.BackColor = System.Drawing.Color.White;
            this.tarjetaSesionesContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaSesionesContenido.Name = "tarjetaSesionesContenido";
            // 
            // tarjetaSesionesCabecera
            // 
            this.tarjetaSesionesCabecera.Controls.Add(this.tarjetaSesionesTitulo);
            this.tarjetaSesionesCabecera.Controls.Add(this.lblTotal);
            this.tarjetaSesionesCabecera.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaSesionesCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaSesionesCabecera.Size = new System.Drawing.Size(400, 36);
            this.tarjetaSesionesCabecera.Name = "tarjetaSesionesCabecera";
            // 
            // tarjetaSesionesTitulo
            // 
            this.tarjetaSesionesTitulo.AutoSize = true;
            this.tarjetaSesionesTitulo.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaSesionesTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarjetaSesionesTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.tarjetaSesionesTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tarjetaSesionesTitulo.Text = "Mis sesiones registradas";
            this.tarjetaSesionesTitulo.Location = new System.Drawing.Point(0, 2);
            this.tarjetaSesionesTitulo.Name = "tarjetaSesionesTitulo";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblTotal.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTotal.Text = "";
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblTotal.Name = "lblTotal";
            // 
            // vacioSesiones
            // 
            this.vacioSesiones.Text = "Aún no registra sesiones de estudio.";
            this.vacioSesiones.Name = "vacioSesiones";
            // 
            // tablaSesionesColFecha
            // 
            this.tablaSesionesColFecha.DataPropertyName = "Fecha";
            this.tablaSesionesColFecha.FillWeight = 72F;
            this.tablaSesionesColFecha.HeaderText = "Fecha";
            this.tablaSesionesColFecha.ReadOnly = true;
            this.tablaSesionesColFecha.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaSesionesColFecha.Name = "tablaSesionesColFecha";
            estiloCelda4.Format = "dd/MM/yy";
            this.tablaSesionesColFecha.DefaultCellStyle = estiloCelda4;
            // 
            // tablaSesionesColHorario
            // 
            this.tablaSesionesColHorario.DataPropertyName = "Horario";
            this.tablaSesionesColHorario.FillWeight = 92F;
            this.tablaSesionesColHorario.HeaderText = "Horario";
            this.tablaSesionesColHorario.ReadOnly = true;
            this.tablaSesionesColHorario.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaSesionesColHorario.Name = "tablaSesionesColHorario";
            // 
            // tablaSesionesColMinutos
            // 
            this.tablaSesionesColMinutos.DataPropertyName = "Minutos";
            this.tablaSesionesColMinutos.FillWeight = 48F;
            this.tablaSesionesColMinutos.HeaderText = "Min";
            this.tablaSesionesColMinutos.ReadOnly = true;
            this.tablaSesionesColMinutos.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaSesionesColMinutos.Name = "tablaSesionesColMinutos";
            // 
            // tablaSesionesColMateria
            // 
            this.tablaSesionesColMateria.DataPropertyName = "Materia";
            this.tablaSesionesColMateria.FillWeight = 105F;
            this.tablaSesionesColMateria.HeaderText = "Materia";
            this.tablaSesionesColMateria.ReadOnly = true;
            this.tablaSesionesColMateria.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaSesionesColMateria.Name = "tablaSesionesColMateria";
            // 
            // tablaSesionesColActividad
            // 
            this.tablaSesionesColActividad.DataPropertyName = "Actividad";
            this.tablaSesionesColActividad.FillWeight = 85F;
            this.tablaSesionesColActividad.HeaderText = "Actividad";
            this.tablaSesionesColActividad.ReadOnly = true;
            this.tablaSesionesColActividad.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaSesionesColActividad.Name = "tablaSesionesColActividad";
            // 
            // tablaSesionesColTema
            // 
            this.tablaSesionesColTema.DataPropertyName = "Tema";
            this.tablaSesionesColTema.FillWeight = 110F;
            this.tablaSesionesColTema.HeaderText = "Tema";
            this.tablaSesionesColTema.ReadOnly = true;
            this.tablaSesionesColTema.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaSesionesColTema.Name = "tablaSesionesColTema";
            // 
            // tablaSesionesColModalidad
            // 
            this.tablaSesionesColModalidad.DataPropertyName = "Modalidad";
            this.tablaSesionesColModalidad.FillWeight = 82F;
            this.tablaSesionesColModalidad.HeaderText = "Modalidad";
            this.tablaSesionesColModalidad.ReadOnly = true;
            this.tablaSesionesColModalidad.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaSesionesColModalidad.Name = "tablaSesionesColModalidad";
            // 
            // tablaSesiones
            // 
            this.tablaSesiones.AllowUserToAddRows = false;
            this.tablaSesiones.AllowUserToDeleteRows = false;
            this.tablaSesiones.AllowUserToResizeRows = false;
            this.tablaSesiones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablaSesiones.BackgroundColor = System.Drawing.Color.White;
            this.tablaSesiones.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tablaSesiones.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.tablaSesiones.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.tablaSesiones.ColumnHeadersHeight = 38;
            this.tablaSesiones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tablaSesiones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablaSesiones.EnableHeadersVisualStyles = false;
            this.tablaSesiones.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(227)))), ((int)(((byte)(220)))));
            this.tablaSesiones.MultiSelect = false;
            this.tablaSesiones.ReadOnly = true;
            this.tablaSesiones.RowHeadersVisible = false;
            this.tablaSesiones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablaSesiones.Name = "tablaSesiones";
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
            this.tablaSesiones.AlternatingRowsDefaultCellStyle = estiloCelda3;
            this.tablaSesiones.ColumnHeadersDefaultCellStyle = estiloCelda1;
            this.tablaSesiones.DefaultCellStyle = estiloCelda2;
            this.tablaSesiones.RowTemplate.Height = 34;
            this.tablaSesiones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tablaSesionesColFecha,
            this.tablaSesionesColHorario,
            this.tablaSesionesColMinutos,
            this.tablaSesionesColMateria,
            this.tablaSesionesColActividad,
            this.tablaSesionesColTema,
            this.tablaSesionesColModalidad});
            // 
            // Contenido
            // 
            this.Contenido.Controls.Add(this.tlpColumnas);
            // 
            // ModuloHabitos
            // 
            this.Titulo = "Hábitos de estudio";
            this.Descripcion = "Registre sus sesiones de estudio; la duración se calcula a partir del horario.";
            this.Size = new System.Drawing.Size(1000, 640);
            this.Name = "ModuloHabitos";
            ((System.ComponentModel.ISupportInitialize)(this.tablaSesiones)).EndInit();
            this.tarjetaSesionesCabecera.ResumeLayout(false);
            this.tarjetaSesionesCabecera.PerformLayout();
            this.tarjetaSesionesContenido.ResumeLayout(false);
            this.tarjetaSesionesContenido.PerformLayout();
            this.tarjetaSesiones.ResumeLayout(false);
            this.tarjetaSesiones.PerformLayout();
            this.flpBotones.ResumeLayout(false);
            this.flpBotones.PerformLayout();
            this.flpHorario.ResumeLayout(false);
            this.flpHorario.PerformLayout();
            this.flpFormulario.ResumeLayout(false);
            this.flpFormulario.PerformLayout();
            this.tarjetaRegistroCabecera.ResumeLayout(false);
            this.tarjetaRegistroCabecera.PerformLayout();
            this.tarjetaRegistroContenido.ResumeLayout(false);
            this.tarjetaRegistroContenido.PerformLayout();
            this.tarjetaRegistro.ResumeLayout(false);
            this.tarjetaRegistro.PerformLayout();
            this.tlpColumnas.ResumeLayout(false);
            this.tlpColumnas.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpColumnas;
        private CDC.Estilos.Tarjeta tarjetaRegistro;
        private System.Windows.Forms.Panel tarjetaRegistroContenido;
        private System.Windows.Forms.Panel tarjetaRegistroCabecera;
        private System.Windows.Forms.Label tarjetaRegistroTitulo;
        private System.Windows.Forms.FlowLayoutPanel flpFormulario;
        private System.Windows.Forms.Label lblMateria;
        private System.Windows.Forms.ComboBox cmbMateria;
        private System.Windows.Forms.Label lblActividad;
        private System.Windows.Forms.ComboBox cmbActividad;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblHorario;
        private System.Windows.Forms.FlowLayoutPanel flpHorario;
        private System.Windows.Forms.DateTimePicker dtpInicio;
        private System.Windows.Forms.Label lblGuion;
        private System.Windows.Forms.DateTimePicker dtpFin;
        private System.Windows.Forms.Label lblDuracion;
        private System.Windows.Forms.Label lblTema;
        private System.Windows.Forms.TextBox txtTema;
        private System.Windows.Forms.Label lblModalidad;
        private System.Windows.Forms.ComboBox cmbModalidad;
        private System.Windows.Forms.FlowLayoutPanel flpBotones;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnLimpiar;
        private CDC.Estilos.Tarjeta tarjetaSesiones;
        private System.Windows.Forms.Panel tarjetaSesionesContenido;
        private System.Windows.Forms.Panel tarjetaSesionesCabecera;
        private System.Windows.Forms.Label tarjetaSesionesTitulo;
        private System.Windows.Forms.Label lblTotal;
        private CDC.Estilos.EstadoVacio vacioSesiones;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaSesionesColFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaSesionesColHorario;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaSesionesColMinutos;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaSesionesColMateria;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaSesionesColActividad;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaSesionesColTema;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaSesionesColModalidad;
        private System.Windows.Forms.DataGridView tablaSesiones;
    }
}
