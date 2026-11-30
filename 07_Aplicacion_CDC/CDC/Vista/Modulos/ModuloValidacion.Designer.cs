namespace CDC.Vista.Modulos
{
    partial class ModuloValidacion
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
            this.tarjetaRespuestas = new CDC.Estilos.Tarjeta();
            this.tarjetaRespuestasContenido = new System.Windows.Forms.Panel();
            this.tarjetaRespuestasCabecera = new System.Windows.Forms.Panel();
            this.tarjetaRespuestasTitulo = new System.Windows.Forms.Label();
            this.pnlTabla = new System.Windows.Forms.Panel();
            this.vacioRespuestas = new CDC.Estilos.EstadoVacio();
            this.tablaRespuestasColEstudiante = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaRespuestasColEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaRespuestasColNota = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaRespuestasColEnviada = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaRespuestas = new System.Windows.Forms.DataGridView();
            this.flpEnunciado = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPregunta = new System.Windows.Forms.Label();
            this.lblCriterio = new System.Windows.Forms.Label();
            this.tarjetaValidacion = new CDC.Estilos.Tarjeta();
            this.tarjetaValidacionContenido = new System.Windows.Forms.Panel();
            this.tarjetaValidacionCabecera = new System.Windows.Forms.Panel();
            this.tarjetaValidacionTitulo = new System.Windows.Forms.Label();
            this.flpFormulario = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEstudiante = new System.Windows.Forms.Label();
            this.lblRespuesta = new System.Windows.Forms.Label();
            this.txtContenido = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.lblNota = new System.Windows.Forms.Label();
            this.numNota = new System.Windows.Forms.NumericUpDown();
            this.lblObservacion = new System.Windows.Forms.Label();
            this.txtObservacion = new System.Windows.Forms.TextBox();
            this.flpBotones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnConfirmar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.flpBarra = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEvaluacion = new System.Windows.Forms.Label();
            this.cmbEvaluacion = new System.Windows.Forms.ComboBox();
            this.tlpColumnas.SuspendLayout();
            this.tarjetaRespuestas.SuspendLayout();
            this.tarjetaRespuestasContenido.SuspendLayout();
            this.tarjetaRespuestasCabecera.SuspendLayout();
            this.pnlTabla.SuspendLayout();
            this.flpEnunciado.SuspendLayout();
            this.tarjetaValidacion.SuspendLayout();
            this.tarjetaValidacionContenido.SuspendLayout();
            this.tarjetaValidacionCabecera.SuspendLayout();
            this.flpFormulario.SuspendLayout();
            this.flpBotones.SuspendLayout();
            this.flpBarra.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNota)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablaRespuestas)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpColumnas
            // 
            this.tlpColumnas.Controls.Add(this.tarjetaRespuestas, 0, 0);
            this.tlpColumnas.Controls.Add(this.tarjetaValidacion, 1, 0);
            this.tlpColumnas.BackColor = System.Drawing.Color.Transparent;
            this.tlpColumnas.ColumnCount = 2;
            this.tlpColumnas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpColumnas.Margin = new System.Windows.Forms.Padding(0);
            this.tlpColumnas.RowCount = 1;
            this.tlpColumnas.Name = "tlpColumnas";
            this.tlpColumnas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tlpColumnas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tlpColumnas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // tarjetaRespuestas
            // 
            this.tarjetaRespuestas.Controls.Add(this.tarjetaRespuestasContenido);
            this.tarjetaRespuestas.Controls.Add(this.tarjetaRespuestasCabecera);
            this.tarjetaRespuestas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaRespuestas.Name = "tarjetaRespuestas";
            // 
            // tarjetaRespuestasContenido
            // 
            this.tarjetaRespuestasContenido.Controls.Add(this.pnlTabla);
            this.tarjetaRespuestasContenido.Controls.Add(this.flpEnunciado);
            this.tarjetaRespuestasContenido.BackColor = System.Drawing.Color.White;
            this.tarjetaRespuestasContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaRespuestasContenido.Name = "tarjetaRespuestasContenido";
            // 
            // tarjetaRespuestasCabecera
            // 
            this.tarjetaRespuestasCabecera.Controls.Add(this.tarjetaRespuestasTitulo);
            this.tarjetaRespuestasCabecera.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaRespuestasCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaRespuestasCabecera.Size = new System.Drawing.Size(400, 36);
            this.tarjetaRespuestasCabecera.Name = "tarjetaRespuestasCabecera";
            // 
            // tarjetaRespuestasTitulo
            // 
            this.tarjetaRespuestasTitulo.AutoSize = true;
            this.tarjetaRespuestasTitulo.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaRespuestasTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarjetaRespuestasTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.tarjetaRespuestasTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tarjetaRespuestasTitulo.Text = "Respuestas";
            this.tarjetaRespuestasTitulo.Location = new System.Drawing.Point(0, 2);
            this.tarjetaRespuestasTitulo.Name = "tarjetaRespuestasTitulo";
            // 
            // pnlTabla
            // 
            this.pnlTabla.Controls.Add(this.vacioRespuestas);
            this.pnlTabla.Controls.Add(this.tablaRespuestas);
            this.pnlTabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTabla.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.pnlTabla.Name = "pnlTabla";
            // 
            // vacioRespuestas
            // 
            this.vacioRespuestas.Text = "La evaluación no tiene respuestas.";
            this.vacioRespuestas.Name = "vacioRespuestas";
            // 
            // tablaRespuestasColEstudiante
            // 
            this.tablaRespuestasColEstudiante.DataPropertyName = "Estudiante";
            this.tablaRespuestasColEstudiante.FillWeight = 110F;
            this.tablaRespuestasColEstudiante.HeaderText = "Estudiante";
            this.tablaRespuestasColEstudiante.ReadOnly = true;
            this.tablaRespuestasColEstudiante.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaRespuestasColEstudiante.Name = "tablaRespuestasColEstudiante";
            // 
            // tablaRespuestasColEstado
            // 
            this.tablaRespuestasColEstado.DataPropertyName = "Estado";
            this.tablaRespuestasColEstado.FillWeight = 90F;
            this.tablaRespuestasColEstado.HeaderText = "Estado";
            this.tablaRespuestasColEstado.ReadOnly = true;
            this.tablaRespuestasColEstado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaRespuestasColEstado.Name = "tablaRespuestasColEstado";
            // 
            // tablaRespuestasColNota
            // 
            this.tablaRespuestasColNota.DataPropertyName = "Nota";
            this.tablaRespuestasColNota.FillWeight = 40F;
            this.tablaRespuestasColNota.HeaderText = "Nota";
            this.tablaRespuestasColNota.ReadOnly = true;
            this.tablaRespuestasColNota.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaRespuestasColNota.Name = "tablaRespuestasColNota";
            // 
            // tablaRespuestasColEnviada
            // 
            this.tablaRespuestasColEnviada.DataPropertyName = "Enviada";
            this.tablaRespuestasColEnviada.FillWeight = 60F;
            this.tablaRespuestasColEnviada.HeaderText = "Enviada";
            this.tablaRespuestasColEnviada.ReadOnly = true;
            this.tablaRespuestasColEnviada.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaRespuestasColEnviada.Name = "tablaRespuestasColEnviada";
            estiloCelda4.Format = "dd/MM HH:mm";
            this.tablaRespuestasColEnviada.DefaultCellStyle = estiloCelda4;
            // 
            // tablaRespuestas
            // 
            this.tablaRespuestas.AllowUserToAddRows = false;
            this.tablaRespuestas.AllowUserToDeleteRows = false;
            this.tablaRespuestas.AllowUserToResizeRows = false;
            this.tablaRespuestas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablaRespuestas.BackgroundColor = System.Drawing.Color.White;
            this.tablaRespuestas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tablaRespuestas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.tablaRespuestas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.tablaRespuestas.ColumnHeadersHeight = 38;
            this.tablaRespuestas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tablaRespuestas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablaRespuestas.EnableHeadersVisualStyles = false;
            this.tablaRespuestas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(227)))), ((int)(((byte)(220)))));
            this.tablaRespuestas.MultiSelect = false;
            this.tablaRespuestas.ReadOnly = true;
            this.tablaRespuestas.RowHeadersVisible = false;
            this.tablaRespuestas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablaRespuestas.Name = "tablaRespuestas";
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
            this.tablaRespuestas.AlternatingRowsDefaultCellStyle = estiloCelda3;
            this.tablaRespuestas.ColumnHeadersDefaultCellStyle = estiloCelda1;
            this.tablaRespuestas.DefaultCellStyle = estiloCelda2;
            this.tablaRespuestas.RowTemplate.Height = 34;
            this.tablaRespuestas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tablaRespuestasColEstudiante,
            this.tablaRespuestasColEstado,
            this.tablaRespuestasColNota,
            this.tablaRespuestasColEnviada});
            this.tablaRespuestas.SelectionChanged += new System.EventHandler(this.tablaRespuestas_SelectionChanged);
            // 
            // flpEnunciado
            // 
            this.flpEnunciado.Controls.Add(this.lblPregunta);
            this.flpEnunciado.Controls.Add(this.lblCriterio);
            this.flpEnunciado.BackColor = System.Drawing.Color.Transparent;
            this.flpEnunciado.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpEnunciado.WrapContents = false;
            this.flpEnunciado.AutoSize = true;
            this.flpEnunciado.BackColor = System.Drawing.Color.White;
            this.flpEnunciado.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpEnunciado.Name = "flpEnunciado";
            // 
            // lblPregunta
            // 
            this.lblPregunta.AutoSize = true;
            this.lblPregunta.BackColor = System.Drawing.Color.Transparent;
            this.lblPregunta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPregunta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.lblPregunta.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblPregunta.Text = "Pregunta:";
            this.lblPregunta.MaximumSize = new System.Drawing.Size(620, 0);
            this.lblPregunta.Name = "lblPregunta";
            // 
            // lblCriterio
            // 
            this.lblCriterio.AutoSize = true;
            this.lblCriterio.BackColor = System.Drawing.Color.Transparent;
            this.lblCriterio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCriterio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblCriterio.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblCriterio.Text = "Criterio de referencia:";
            this.lblCriterio.MaximumSize = new System.Drawing.Size(620, 0);
            this.lblCriterio.Name = "lblCriterio";
            // 
            // tarjetaValidacion
            // 
            this.tarjetaValidacion.Controls.Add(this.tarjetaValidacionContenido);
            this.tarjetaValidacion.Controls.Add(this.tarjetaValidacionCabecera);
            this.tarjetaValidacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaValidacion.Name = "tarjetaValidacion";
            // 
            // tarjetaValidacionContenido
            // 
            this.tarjetaValidacionContenido.Controls.Add(this.flpFormulario);
            this.tarjetaValidacionContenido.BackColor = System.Drawing.Color.White;
            this.tarjetaValidacionContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaValidacionContenido.Name = "tarjetaValidacionContenido";
            // 
            // tarjetaValidacionCabecera
            // 
            this.tarjetaValidacionCabecera.Controls.Add(this.tarjetaValidacionTitulo);
            this.tarjetaValidacionCabecera.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaValidacionCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaValidacionCabecera.Size = new System.Drawing.Size(400, 36);
            this.tarjetaValidacionCabecera.Name = "tarjetaValidacionCabecera";
            // 
            // tarjetaValidacionTitulo
            // 
            this.tarjetaValidacionTitulo.AutoSize = true;
            this.tarjetaValidacionTitulo.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaValidacionTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarjetaValidacionTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.tarjetaValidacionTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tarjetaValidacionTitulo.Text = "Validación manual";
            this.tarjetaValidacionTitulo.Location = new System.Drawing.Point(0, 2);
            this.tarjetaValidacionTitulo.Name = "tarjetaValidacionTitulo";
            // 
            // flpFormulario
            // 
            this.flpFormulario.Controls.Add(this.lblEstudiante);
            this.flpFormulario.Controls.Add(this.lblRespuesta);
            this.flpFormulario.Controls.Add(this.txtContenido);
            this.flpFormulario.Controls.Add(this.lblEstado);
            this.flpFormulario.Controls.Add(this.cmbEstado);
            this.flpFormulario.Controls.Add(this.lblNota);
            this.flpFormulario.Controls.Add(this.numNota);
            this.flpFormulario.Controls.Add(this.lblObservacion);
            this.flpFormulario.Controls.Add(this.txtObservacion);
            this.flpFormulario.Controls.Add(this.flpBotones);
            this.flpFormulario.BackColor = System.Drawing.Color.Transparent;
            this.flpFormulario.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpFormulario.WrapContents = false;
            this.flpFormulario.AutoScroll = true;
            this.flpFormulario.BackColor = System.Drawing.Color.White;
            this.flpFormulario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFormulario.Padding = new System.Windows.Forms.Padding(0);
            this.flpFormulario.Size = new System.Drawing.Size(400, 400);
            this.flpFormulario.Name = "flpFormulario";
            // 
            // lblEstudiante
            // 
            this.lblEstudiante.AutoSize = true;
            this.lblEstudiante.BackColor = System.Drawing.Color.Transparent;
            this.lblEstudiante.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstudiante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.lblEstudiante.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblEstudiante.Text = "Seleccione una respuesta";
            this.lblEstudiante.MaximumSize = new System.Drawing.Size(400, 0);
            this.lblEstudiante.Name = "lblEstudiante";
            // 
            // lblRespuesta
            // 
            this.lblRespuesta.AutoSize = true;
            this.lblRespuesta.BackColor = System.Drawing.Color.Transparent;
            this.lblRespuesta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRespuesta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblRespuesta.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblRespuesta.Text = "Respuesta del estudiante";
            this.lblRespuesta.Name = "lblRespuesta";
            // 
            // txtContenido
            // 
            this.txtContenido.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContenido.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContenido.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.txtContenido.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtContenido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(243)))));
            this.txtContenido.Multiline = true;
            this.txtContenido.ReadOnly = true;
            this.txtContenido.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtContenido.Size = new System.Drawing.Size(400, 110);
            this.txtContenido.Name = "txtContenido";
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.BackColor = System.Drawing.Color.Transparent;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblEstado.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblEstado.Text = "Estado final *";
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
            this.cmbEstado.Size = new System.Drawing.Size(400, 25);
            this.cmbEstado.Name = "cmbEstado";
            // 
            // lblNota
            // 
            this.lblNota.AutoSize = true;
            this.lblNota.BackColor = System.Drawing.Color.Transparent;
            this.lblNota.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNota.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblNota.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNota.Text = "Nota (0 – 100) *";
            this.lblNota.Name = "lblNota";
            // 
            // numNota
            // 
            this.numNota.DecimalPlaces = 2;
            this.numNota.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numNota.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.numNota.Size = new System.Drawing.Size(400, 25);
            this.numNota.Name = "numNota";
            // 
            // lblObservacion
            // 
            this.lblObservacion.AutoSize = true;
            this.lblObservacion.BackColor = System.Drawing.Color.Transparent;
            this.lblObservacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblObservacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblObservacion.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblObservacion.Text = "Observación";
            this.lblObservacion.Name = "lblObservacion";
            // 
            // txtObservacion
            // 
            this.txtObservacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtObservacion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtObservacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.txtObservacion.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtObservacion.MaxLength = 500;
            this.txtObservacion.Multiline = true;
            this.txtObservacion.Size = new System.Drawing.Size(400, 64);
            this.txtObservacion.Name = "txtObservacion";
            // 
            // flpBotones
            // 
            this.flpBotones.Controls.Add(this.btnConfirmar);
            this.flpBotones.Controls.Add(this.btnModificar);
            this.flpBotones.BackColor = System.Drawing.Color.Transparent;
            this.flpBotones.AutoSize = true;
            this.flpBotones.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpBotones.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flpBotones.Name = "flpBotones";
            // 
            // btnConfirmar
            // 
            this.btnConfirmar.AutoSize = true;
            this.btnConfirmar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnConfirmar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirmar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnConfirmar.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnConfirmar.Text = "Confirmar validación";
            this.btnConfirmar.UseVisualStyleBackColor = false;
            this.btnConfirmar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnConfirmar.ForeColor = System.Drawing.Color.White;
            this.btnConfirmar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirmar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnConfirmar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(98)))), ((int)(((byte)(57)))));
            this.btnConfirmar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.btnConfirmar.Enabled = false;
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Click += new System.EventHandler(this.btnConfirmar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.AutoSize = true;
            this.btnModificar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnModificar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModificar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModificar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnModificar.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnModificar.Text = "Modificar validación";
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.BackColor = System.Drawing.Color.White;
            this.btnModificar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnModificar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModificar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnModificar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            this.btnModificar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(241)))), ((int)(((byte)(232)))));
            this.btnModificar.Enabled = false;
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // flpBarra
            // 
            this.flpBarra.Controls.Add(this.lblEvaluacion);
            this.flpBarra.Controls.Add(this.cmbEvaluacion);
            this.flpBarra.BackColor = System.Drawing.Color.Transparent;
            this.flpBarra.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpBarra.Size = new System.Drawing.Size(1000, 48);
            this.flpBarra.WrapContents = false;
            this.flpBarra.Name = "flpBarra";
            // 
            // lblEvaluacion
            // 
            this.lblEvaluacion.AutoSize = true;
            this.lblEvaluacion.BackColor = System.Drawing.Color.Transparent;
            this.lblEvaluacion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEvaluacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(107)))), ((int)(((byte)(100)))));
            this.lblEvaluacion.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblEvaluacion.Text = "Evaluación:";
            this.lblEvaluacion.Margin = new System.Windows.Forms.Padding(0, 9, 8, 0);
            this.lblEvaluacion.Name = "lblEvaluacion";
            // 
            // cmbEvaluacion
            // 
            this.cmbEvaluacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEvaluacion.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cmbEvaluacion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEvaluacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(43)))), ((int)(((byte)(36)))));
            this.cmbEvaluacion.FormattingEnabled = true;
            this.cmbEvaluacion.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cmbEvaluacion.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.cmbEvaluacion.Size = new System.Drawing.Size(380, 25);
            this.cmbEvaluacion.Name = "cmbEvaluacion";
            this.cmbEvaluacion.SelectedIndexChanged += new System.EventHandler(this.cmbEvaluacion_SelectedIndexChanged);
            // 
            // Contenido
            // 
            this.Contenido.Controls.Add(this.tlpColumnas);
            this.Contenido.Controls.Add(this.flpBarra);
            // 
            // ModuloValidacion
            // 
            this.Titulo = "Validación de respuestas";
            this.Descripcion = "Revise manualmente cada respuesta, asigne su estado final y la nota de 0 a 100.";
            this.Size = new System.Drawing.Size(1000, 640);
            this.Name = "ModuloValidacion";
            ((System.ComponentModel.ISupportInitialize)(this.numNota)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablaRespuestas)).EndInit();
            this.flpBarra.ResumeLayout(false);
            this.flpBarra.PerformLayout();
            this.flpBotones.ResumeLayout(false);
            this.flpBotones.PerformLayout();
            this.flpFormulario.ResumeLayout(false);
            this.flpFormulario.PerformLayout();
            this.tarjetaValidacionCabecera.ResumeLayout(false);
            this.tarjetaValidacionCabecera.PerformLayout();
            this.tarjetaValidacionContenido.ResumeLayout(false);
            this.tarjetaValidacionContenido.PerformLayout();
            this.tarjetaValidacion.ResumeLayout(false);
            this.tarjetaValidacion.PerformLayout();
            this.flpEnunciado.ResumeLayout(false);
            this.flpEnunciado.PerformLayout();
            this.pnlTabla.ResumeLayout(false);
            this.pnlTabla.PerformLayout();
            this.tarjetaRespuestasCabecera.ResumeLayout(false);
            this.tarjetaRespuestasCabecera.PerformLayout();
            this.tarjetaRespuestasContenido.ResumeLayout(false);
            this.tarjetaRespuestasContenido.PerformLayout();
            this.tarjetaRespuestas.ResumeLayout(false);
            this.tarjetaRespuestas.PerformLayout();
            this.tlpColumnas.ResumeLayout(false);
            this.tlpColumnas.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpColumnas;
        private CDC.Estilos.Tarjeta tarjetaRespuestas;
        private System.Windows.Forms.Panel tarjetaRespuestasContenido;
        private System.Windows.Forms.Panel tarjetaRespuestasCabecera;
        private System.Windows.Forms.Label tarjetaRespuestasTitulo;
        private System.Windows.Forms.Panel pnlTabla;
        private CDC.Estilos.EstadoVacio vacioRespuestas;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaRespuestasColEstudiante;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaRespuestasColEstado;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaRespuestasColNota;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaRespuestasColEnviada;
        private System.Windows.Forms.DataGridView tablaRespuestas;
        private System.Windows.Forms.FlowLayoutPanel flpEnunciado;
        private System.Windows.Forms.Label lblPregunta;
        private System.Windows.Forms.Label lblCriterio;
        private CDC.Estilos.Tarjeta tarjetaValidacion;
        private System.Windows.Forms.Panel tarjetaValidacionContenido;
        private System.Windows.Forms.Panel tarjetaValidacionCabecera;
        private System.Windows.Forms.Label tarjetaValidacionTitulo;
        private System.Windows.Forms.FlowLayoutPanel flpFormulario;
        private System.Windows.Forms.Label lblEstudiante;
        private System.Windows.Forms.Label lblRespuesta;
        private System.Windows.Forms.TextBox txtContenido;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Label lblNota;
        private System.Windows.Forms.NumericUpDown numNota;
        private System.Windows.Forms.Label lblObservacion;
        private System.Windows.Forms.TextBox txtObservacion;
        private System.Windows.Forms.FlowLayoutPanel flpBotones;
        private System.Windows.Forms.Button btnConfirmar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.FlowLayoutPanel flpBarra;
        private System.Windows.Forms.Label lblEvaluacion;
        private System.Windows.Forms.ComboBox cmbEvaluacion;
    }
}
