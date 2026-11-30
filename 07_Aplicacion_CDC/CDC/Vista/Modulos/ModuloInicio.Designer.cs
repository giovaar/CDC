namespace CDC.Vista.Modulos
{
    partial class ModuloInicio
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
            this.tarjetaProximas = new CDC.Estilos.Tarjeta();
            this.tarjetaProximasContenido = new System.Windows.Forms.Panel();
            this.tarjetaProximasCabecera = new System.Windows.Forms.Panel();
            this.tarjetaProximasTitulo = new System.Windows.Forms.Label();
            this.vacioProximas = new CDC.Estilos.EstadoVacio();
            this.tablaProximasColFechaEntrega = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaProximasColMateria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaProximasColTitulo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaProximasColTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaProximasColEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaProximas = new System.Windows.Forms.DataGridView();
            this.tlpIndicadores = new System.Windows.Forms.TableLayoutPanel();
            this.indicador1 = new CDC.Estilos.TarjetaIndicador();
            this.indicador2 = new CDC.Estilos.TarjetaIndicador();
            this.indicador3 = new CDC.Estilos.TarjetaIndicador();
            this.tarjetaProximas.SuspendLayout();
            this.tarjetaProximasContenido.SuspendLayout();
            this.tarjetaProximasCabecera.SuspendLayout();
            this.tlpIndicadores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablaProximas)).BeginInit();
            this.SuspendLayout();
            // 
            // tarjetaProximas
            // 
            this.tarjetaProximas.Controls.Add(this.tarjetaProximasContenido);
            this.tarjetaProximas.Controls.Add(this.tarjetaProximasCabecera);
            this.tarjetaProximas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaProximas.Name = "tarjetaProximas";
            // 
            // tarjetaProximasContenido
            // 
            this.tarjetaProximasContenido.Controls.Add(this.vacioProximas);
            this.tarjetaProximasContenido.Controls.Add(this.tablaProximas);
            this.tarjetaProximasContenido.BackColor = System.Drawing.Color.White;
            this.tarjetaProximasContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaProximasContenido.Name = "tarjetaProximasContenido";
            // 
            // tarjetaProximasCabecera
            // 
            this.tarjetaProximasCabecera.Controls.Add(this.tarjetaProximasTitulo);
            this.tarjetaProximasCabecera.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaProximasCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaProximasCabecera.Size = new System.Drawing.Size(400, 36);
            this.tarjetaProximasCabecera.Name = "tarjetaProximasCabecera";
            // 
            // tarjetaProximasTitulo
            // 
            this.tarjetaProximasTitulo.AutoSize = true;
            this.tarjetaProximasTitulo.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaProximasTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarjetaProximasTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.tarjetaProximasTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tarjetaProximasTitulo.Text = "Próximas entregas";
            this.tarjetaProximasTitulo.Location = new System.Drawing.Point(0, 2);
            this.tarjetaProximasTitulo.Name = "tarjetaProximasTitulo";
            // 
            // vacioProximas
            // 
            this.vacioProximas.Text = "No hay entregas próximas.";
            this.vacioProximas.Name = "vacioProximas";
            // 
            // tablaProximasColFechaEntrega
            // 
            this.tablaProximasColFechaEntrega.DataPropertyName = "FechaEntrega";
            this.tablaProximasColFechaEntrega.FillWeight = 70F;
            this.tablaProximasColFechaEntrega.HeaderText = "Entrega";
            this.tablaProximasColFechaEntrega.ReadOnly = true;
            this.tablaProximasColFechaEntrega.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaProximasColFechaEntrega.Name = "tablaProximasColFechaEntrega";
            estiloCelda4.Format = "ddd dd/MM · HH:mm";
            this.tablaProximasColFechaEntrega.DefaultCellStyle = estiloCelda4;
            // 
            // tablaProximasColMateria
            // 
            this.tablaProximasColMateria.DataPropertyName = "Materia";
            this.tablaProximasColMateria.FillWeight = 90F;
            this.tablaProximasColMateria.HeaderText = "Materia";
            this.tablaProximasColMateria.ReadOnly = true;
            this.tablaProximasColMateria.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaProximasColMateria.Name = "tablaProximasColMateria";
            // 
            // tablaProximasColTitulo
            // 
            this.tablaProximasColTitulo.DataPropertyName = "Titulo";
            this.tablaProximasColTitulo.FillWeight = 140F;
            this.tablaProximasColTitulo.HeaderText = "Actividad";
            this.tablaProximasColTitulo.ReadOnly = true;
            this.tablaProximasColTitulo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaProximasColTitulo.Name = "tablaProximasColTitulo";
            // 
            // tablaProximasColTipo
            // 
            this.tablaProximasColTipo.DataPropertyName = "Tipo";
            this.tablaProximasColTipo.FillWeight = 50F;
            this.tablaProximasColTipo.HeaderText = "Tipo";
            this.tablaProximasColTipo.ReadOnly = true;
            this.tablaProximasColTipo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaProximasColTipo.Name = "tablaProximasColTipo";
            // 
            // tablaProximasColEstado
            // 
            this.tablaProximasColEstado.DataPropertyName = "Estado";
            this.tablaProximasColEstado.FillWeight = 60F;
            this.tablaProximasColEstado.HeaderText = "Estado";
            this.tablaProximasColEstado.ReadOnly = true;
            this.tablaProximasColEstado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaProximasColEstado.Name = "tablaProximasColEstado";
            // 
            // tablaProximas
            // 
            this.tablaProximas.AllowUserToAddRows = false;
            this.tablaProximas.AllowUserToDeleteRows = false;
            this.tablaProximas.AllowUserToResizeRows = false;
            this.tablaProximas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablaProximas.BackgroundColor = System.Drawing.Color.White;
            this.tablaProximas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tablaProximas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.tablaProximas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.tablaProximas.ColumnHeadersHeight = 38;
            this.tablaProximas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tablaProximas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablaProximas.EnableHeadersVisualStyles = false;
            this.tablaProximas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(227)))), ((int)(((byte)(220)))));
            this.tablaProximas.MultiSelect = false;
            this.tablaProximas.ReadOnly = true;
            this.tablaProximas.RowHeadersVisible = false;
            this.tablaProximas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablaProximas.Name = "tablaProximas";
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
            this.tablaProximas.AlternatingRowsDefaultCellStyle = estiloCelda3;
            this.tablaProximas.ColumnHeadersDefaultCellStyle = estiloCelda1;
            this.tablaProximas.DefaultCellStyle = estiloCelda2;
            this.tablaProximas.RowTemplate.Height = 34;
            this.tablaProximas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tablaProximasColFechaEntrega,
            this.tablaProximasColMateria,
            this.tablaProximasColTitulo,
            this.tablaProximasColTipo,
            this.tablaProximasColEstado});
            // 
            // tlpIndicadores
            // 
            this.tlpIndicadores.Controls.Add(this.indicador1, 0, 0);
            this.tlpIndicadores.Controls.Add(this.indicador2, 1, 0);
            this.tlpIndicadores.Controls.Add(this.indicador3, 2, 0);
            this.tlpIndicadores.BackColor = System.Drawing.Color.Transparent;
            this.tlpIndicadores.ColumnCount = 3;
            this.tlpIndicadores.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpIndicadores.Margin = new System.Windows.Forms.Padding(0);
            this.tlpIndicadores.RowCount = 1;
            this.tlpIndicadores.Size = new System.Drawing.Size(1000, 128);
            this.tlpIndicadores.Name = "tlpIndicadores";
            this.tlpIndicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3F));
            this.tlpIndicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3F));
            this.tlpIndicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.4F));
            this.tlpIndicadores.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // indicador1
            // 
            this.indicador1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indicador1.Titulo = "Actividades pendientes";
            this.indicador1.Icono = "\uE8FD";
            this.indicador1.Name = "indicador1";
            // 
            // indicador2
            // 
            this.indicador2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indicador2.Titulo = "Avisos sin leer";
            this.indicador2.Icono = "\uEA8F";
            this.indicador2.Name = "indicador2";
            // 
            // indicador3
            // 
            this.indicador3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indicador3.Titulo = "Estudio de los últimos 7 días";
            this.indicador3.Icono = "\uE823";
            this.indicador3.Name = "indicador3";
            // 
            // Contenido
            // 
            this.Contenido.Controls.Add(this.tarjetaProximas);
            this.Contenido.Controls.Add(this.tlpIndicadores);
            // 
            // ModuloInicio
            // 
            this.Titulo = "Hola";
            this.Descripcion = "Organice sus actividades, revise sus avisos y registre sus sesiones de estudio.";
            this.Size = new System.Drawing.Size(1000, 640);
            this.Name = "ModuloInicio";
            ((System.ComponentModel.ISupportInitialize)(this.tablaProximas)).EndInit();
            this.tlpIndicadores.ResumeLayout(false);
            this.tlpIndicadores.PerformLayout();
            this.tarjetaProximasCabecera.ResumeLayout(false);
            this.tarjetaProximasCabecera.PerformLayout();
            this.tarjetaProximasContenido.ResumeLayout(false);
            this.tarjetaProximasContenido.PerformLayout();
            this.tarjetaProximas.ResumeLayout(false);
            this.tarjetaProximas.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private CDC.Estilos.Tarjeta tarjetaProximas;
        private System.Windows.Forms.Panel tarjetaProximasContenido;
        private System.Windows.Forms.Panel tarjetaProximasCabecera;
        private System.Windows.Forms.Label tarjetaProximasTitulo;
        private CDC.Estilos.EstadoVacio vacioProximas;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaProximasColFechaEntrega;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaProximasColMateria;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaProximasColTitulo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaProximasColTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaProximasColEstado;
        private System.Windows.Forms.DataGridView tablaProximas;
        private System.Windows.Forms.TableLayoutPanel tlpIndicadores;
        private CDC.Estilos.TarjetaIndicador indicador1;
        private CDC.Estilos.TarjetaIndicador indicador2;
        private CDC.Estilos.TarjetaIndicador indicador3;
    }
}
