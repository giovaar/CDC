namespace CDC.Vista.Modulos
{
    partial class ModuloEstadisticas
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
            this.tarjetaGrafico = new CDC.Estilos.Tarjeta();
            this.tarjetaGraficoContenido = new System.Windows.Forms.Panel();
            this.tarjetaGraficoCabecera = new System.Windows.Forms.Panel();
            this.tarjetaGraficoTitulo = new System.Windows.Forms.Label();
            this.grafico = new CDC.Estilos.GraficoBarras();
            this.tlpIndicadores = new System.Windows.Forms.TableLayoutPanel();
            this.indSesiones = new CDC.Estilos.TarjetaIndicador();
            this.indTiempo = new CDC.Estilos.TarjetaIndicador();
            this.indPromedio = new CDC.Estilos.TarjetaIndicador();
            this.indMateria = new CDC.Estilos.TarjetaIndicador();
            this.flpPeriodo = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDesde = new System.Windows.Forms.Label();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new System.Windows.Forms.Label();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.tarjetaGrafico.SuspendLayout();
            this.tarjetaGraficoContenido.SuspendLayout();
            this.tarjetaGraficoCabecera.SuspendLayout();
            this.tlpIndicadores.SuspendLayout();
            this.flpPeriodo.SuspendLayout();
            this.SuspendLayout();
            // 
            // tarjetaGrafico
            // 
            this.tarjetaGrafico.Controls.Add(this.tarjetaGraficoContenido);
            this.tarjetaGrafico.Controls.Add(this.tarjetaGraficoCabecera);
            this.tarjetaGrafico.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaGrafico.Name = "tarjetaGrafico";
            // 
            // tarjetaGraficoContenido
            // 
            this.tarjetaGraficoContenido.Controls.Add(this.grafico);
            this.tarjetaGraficoContenido.BackColor = System.Drawing.Color.White;
            this.tarjetaGraficoContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaGraficoContenido.Name = "tarjetaGraficoContenido";
            // 
            // tarjetaGraficoCabecera
            // 
            this.tarjetaGraficoCabecera.Controls.Add(this.tarjetaGraficoTitulo);
            this.tarjetaGraficoCabecera.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaGraficoCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaGraficoCabecera.Size = new System.Drawing.Size(400, 36);
            this.tarjetaGraficoCabecera.Name = "tarjetaGraficoCabecera";
            // 
            // tarjetaGraficoTitulo
            // 
            this.tarjetaGraficoTitulo.AutoSize = true;
            this.tarjetaGraficoTitulo.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaGraficoTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarjetaGraficoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.tarjetaGraficoTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tarjetaGraficoTitulo.Text = "Minutos de estudio por materia";
            this.tarjetaGraficoTitulo.Location = new System.Drawing.Point(0, 2);
            this.tarjetaGraficoTitulo.Name = "tarjetaGraficoTitulo";
            // 
            // grafico
            // 
            this.grafico.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grafico.Name = "grafico";
            // 
            // tlpIndicadores
            // 
            this.tlpIndicadores.Controls.Add(this.indSesiones, 0, 0);
            this.tlpIndicadores.Controls.Add(this.indTiempo, 1, 0);
            this.tlpIndicadores.Controls.Add(this.indPromedio, 2, 0);
            this.tlpIndicadores.Controls.Add(this.indMateria, 3, 0);
            this.tlpIndicadores.BackColor = System.Drawing.Color.Transparent;
            this.tlpIndicadores.ColumnCount = 4;
            this.tlpIndicadores.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpIndicadores.Margin = new System.Windows.Forms.Padding(0);
            this.tlpIndicadores.RowCount = 1;
            this.tlpIndicadores.Size = new System.Drawing.Size(1000, 128);
            this.tlpIndicadores.Name = "tlpIndicadores";
            this.tlpIndicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpIndicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpIndicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpIndicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpIndicadores.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // indSesiones
            // 
            this.indSesiones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indSesiones.Titulo = "Sesiones";
            this.indSesiones.Icono = "\uE823";
            this.indSesiones.Name = "indSesiones";
            // 
            // indTiempo
            // 
            this.indTiempo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indTiempo.Titulo = "Tiempo total";
            this.indTiempo.Icono = "\uE916";
            this.indTiempo.Name = "indTiempo";
            // 
            // indPromedio
            // 
            this.indPromedio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indPromedio.Titulo = "Promedio por sesión";
            this.indPromedio.Icono = "\uE9D9";
            this.indPromedio.Name = "indPromedio";
            // 
            // indMateria
            // 
            this.indMateria.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indMateria.Titulo = "Materia con más estudio";
            this.indMateria.Icono = "\uE8F1";
            this.indMateria.Name = "indMateria";
            // 
            // flpPeriodo
            // 
            this.flpPeriodo.Controls.Add(this.lblDesde);
            this.flpPeriodo.Controls.Add(this.dtpDesde);
            this.flpPeriodo.Controls.Add(this.lblHasta);
            this.flpPeriodo.Controls.Add(this.dtpHasta);
            this.flpPeriodo.Controls.Add(this.btnActualizar);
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
            // btnActualizar
            // 
            this.btnActualizar.AutoSize = true;
            this.btnActualizar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnActualizar.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(122)))), ((int)(((byte)(72)))));
            this.btnActualizar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(98)))), ((int)(((byte)(57)))));
            this.btnActualizar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.btnActualizar.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // Contenido
            // 
            this.Contenido.Controls.Add(this.tarjetaGrafico);
            this.Contenido.Controls.Add(this.tlpIndicadores);
            this.Contenido.Controls.Add(this.flpPeriodo);
            // 
            // ModuloEstadisticas
            // 
            this.EsAmpliacion = true;
            this.Titulo = "Estadísticas de estudio";
            this.Descripcion = "Resumen de sus hábitos de estudio registrados en el período.";
            this.Size = new System.Drawing.Size(1000, 640);
            this.Name = "ModuloEstadisticas";
            this.flpPeriodo.ResumeLayout(false);
            this.flpPeriodo.PerformLayout();
            this.tlpIndicadores.ResumeLayout(false);
            this.tlpIndicadores.PerformLayout();
            this.tarjetaGraficoCabecera.ResumeLayout(false);
            this.tarjetaGraficoCabecera.PerformLayout();
            this.tarjetaGraficoContenido.ResumeLayout(false);
            this.tarjetaGraficoContenido.PerformLayout();
            this.tarjetaGrafico.ResumeLayout(false);
            this.tarjetaGrafico.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private CDC.Estilos.Tarjeta tarjetaGrafico;
        private System.Windows.Forms.Panel tarjetaGraficoContenido;
        private System.Windows.Forms.Panel tarjetaGraficoCabecera;
        private System.Windows.Forms.Label tarjetaGraficoTitulo;
        private CDC.Estilos.GraficoBarras grafico;
        private System.Windows.Forms.TableLayoutPanel tlpIndicadores;
        private CDC.Estilos.TarjetaIndicador indSesiones;
        private CDC.Estilos.TarjetaIndicador indTiempo;
        private CDC.Estilos.TarjetaIndicador indPromedio;
        private CDC.Estilos.TarjetaIndicador indMateria;
        private System.Windows.Forms.FlowLayoutPanel flpPeriodo;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Button btnActualizar;
    }
}
