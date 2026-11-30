namespace CDC.Vista.Modulos
{
    partial class ModuloMaterias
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
            this.tarjetaCatalogo = new CDC.Estilos.Tarjeta();
            this.tarjetaCatalogoContenido = new System.Windows.Forms.Panel();
            this.tarjetaCatalogoCabecera = new System.Windows.Forms.Panel();
            this.tarjetaCatalogoTitulo = new System.Windows.Forms.Label();
            this.vacioMaterias = new CDC.Estilos.EstadoVacio();
            this.tablaMateriasColCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaMateriasColMateria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaMateriasColCreditos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaMateriasColGrupo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaMateriasColPeriodo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaMateriasColDocente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaMateriasColHorario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaMateriasColEstudiantes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tablaMaterias = new System.Windows.Forms.DataGridView();
            this.tarjetaCatalogo.SuspendLayout();
            this.tarjetaCatalogoContenido.SuspendLayout();
            this.tarjetaCatalogoCabecera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablaMaterias)).BeginInit();
            this.SuspendLayout();
            // 
            // tarjetaCatalogo
            // 
            this.tarjetaCatalogo.Controls.Add(this.tarjetaCatalogoContenido);
            this.tarjetaCatalogo.Controls.Add(this.tarjetaCatalogoCabecera);
            this.tarjetaCatalogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaCatalogo.Name = "tarjetaCatalogo";
            // 
            // tarjetaCatalogoContenido
            // 
            this.tarjetaCatalogoContenido.Controls.Add(this.vacioMaterias);
            this.tarjetaCatalogoContenido.Controls.Add(this.tablaMaterias);
            this.tarjetaCatalogoContenido.BackColor = System.Drawing.Color.White;
            this.tarjetaCatalogoContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaCatalogoContenido.Name = "tarjetaCatalogoContenido";
            // 
            // tarjetaCatalogoCabecera
            // 
            this.tarjetaCatalogoCabecera.Controls.Add(this.tarjetaCatalogoTitulo);
            this.tarjetaCatalogoCabecera.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaCatalogoCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.tarjetaCatalogoCabecera.Size = new System.Drawing.Size(400, 36);
            this.tarjetaCatalogoCabecera.Name = "tarjetaCatalogoCabecera";
            // 
            // tarjetaCatalogoTitulo
            // 
            this.tarjetaCatalogoTitulo.AutoSize = true;
            this.tarjetaCatalogoTitulo.BackColor = System.Drawing.Color.Transparent;
            this.tarjetaCatalogoTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tarjetaCatalogoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(43)))));
            this.tarjetaCatalogoTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tarjetaCatalogoTitulo.Text = "Catálogo";
            this.tarjetaCatalogoTitulo.Location = new System.Drawing.Point(0, 2);
            this.tarjetaCatalogoTitulo.Name = "tarjetaCatalogoTitulo";
            // 
            // vacioMaterias
            // 
            this.vacioMaterias.Text = "No hay materias en su ámbito.";
            this.vacioMaterias.Name = "vacioMaterias";
            // 
            // tablaMateriasColCodigo
            // 
            this.tablaMateriasColCodigo.DataPropertyName = "Codigo";
            this.tablaMateriasColCodigo.FillWeight = 40F;
            this.tablaMateriasColCodigo.HeaderText = "Código";
            this.tablaMateriasColCodigo.ReadOnly = true;
            this.tablaMateriasColCodigo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaMateriasColCodigo.Name = "tablaMateriasColCodigo";
            // 
            // tablaMateriasColMateria
            // 
            this.tablaMateriasColMateria.DataPropertyName = "Materia";
            this.tablaMateriasColMateria.FillWeight = 120F;
            this.tablaMateriasColMateria.HeaderText = "Materia";
            this.tablaMateriasColMateria.ReadOnly = true;
            this.tablaMateriasColMateria.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaMateriasColMateria.Name = "tablaMateriasColMateria";
            // 
            // tablaMateriasColCreditos
            // 
            this.tablaMateriasColCreditos.DataPropertyName = "Creditos";
            this.tablaMateriasColCreditos.FillWeight = 35F;
            this.tablaMateriasColCreditos.HeaderText = "Créditos";
            this.tablaMateriasColCreditos.ReadOnly = true;
            this.tablaMateriasColCreditos.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaMateriasColCreditos.Name = "tablaMateriasColCreditos";
            // 
            // tablaMateriasColGrupo
            // 
            this.tablaMateriasColGrupo.DataPropertyName = "Grupo";
            this.tablaMateriasColGrupo.FillWeight = 40F;
            this.tablaMateriasColGrupo.HeaderText = "Grupo";
            this.tablaMateriasColGrupo.ReadOnly = true;
            this.tablaMateriasColGrupo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaMateriasColGrupo.Name = "tablaMateriasColGrupo";
            // 
            // tablaMateriasColPeriodo
            // 
            this.tablaMateriasColPeriodo.DataPropertyName = "Periodo";
            this.tablaMateriasColPeriodo.FillWeight = 40F;
            this.tablaMateriasColPeriodo.HeaderText = "Período";
            this.tablaMateriasColPeriodo.ReadOnly = true;
            this.tablaMateriasColPeriodo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaMateriasColPeriodo.Name = "tablaMateriasColPeriodo";
            // 
            // tablaMateriasColDocente
            // 
            this.tablaMateriasColDocente.DataPropertyName = "Docente";
            this.tablaMateriasColDocente.FillWeight = 100F;
            this.tablaMateriasColDocente.HeaderText = "Docente";
            this.tablaMateriasColDocente.ReadOnly = true;
            this.tablaMateriasColDocente.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaMateriasColDocente.Name = "tablaMateriasColDocente";
            // 
            // tablaMateriasColHorario
            // 
            this.tablaMateriasColHorario.DataPropertyName = "Horario";
            this.tablaMateriasColHorario.FillWeight = 90F;
            this.tablaMateriasColHorario.HeaderText = "Horario";
            this.tablaMateriasColHorario.ReadOnly = true;
            this.tablaMateriasColHorario.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaMateriasColHorario.Name = "tablaMateriasColHorario";
            // 
            // tablaMateriasColEstudiantes
            // 
            this.tablaMateriasColEstudiantes.DataPropertyName = "Estudiantes";
            this.tablaMateriasColEstudiantes.FillWeight = 40F;
            this.tablaMateriasColEstudiantes.HeaderText = "Estudiantes";
            this.tablaMateriasColEstudiantes.ReadOnly = true;
            this.tablaMateriasColEstudiantes.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tablaMateriasColEstudiantes.Name = "tablaMateriasColEstudiantes";
            // 
            // tablaMaterias
            // 
            this.tablaMaterias.AllowUserToAddRows = false;
            this.tablaMaterias.AllowUserToDeleteRows = false;
            this.tablaMaterias.AllowUserToResizeRows = false;
            this.tablaMaterias.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablaMaterias.BackgroundColor = System.Drawing.Color.White;
            this.tablaMaterias.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tablaMaterias.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.tablaMaterias.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.tablaMaterias.ColumnHeadersHeight = 38;
            this.tablaMaterias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tablaMaterias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablaMaterias.EnableHeadersVisualStyles = false;
            this.tablaMaterias.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(227)))), ((int)(((byte)(220)))));
            this.tablaMaterias.MultiSelect = false;
            this.tablaMaterias.ReadOnly = true;
            this.tablaMaterias.RowHeadersVisible = false;
            this.tablaMaterias.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablaMaterias.Name = "tablaMaterias";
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
            this.tablaMaterias.AlternatingRowsDefaultCellStyle = estiloCelda3;
            this.tablaMaterias.ColumnHeadersDefaultCellStyle = estiloCelda1;
            this.tablaMaterias.DefaultCellStyle = estiloCelda2;
            this.tablaMaterias.RowTemplate.Height = 34;
            this.tablaMaterias.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tablaMateriasColCodigo,
            this.tablaMateriasColMateria,
            this.tablaMateriasColCreditos,
            this.tablaMateriasColGrupo,
            this.tablaMateriasColPeriodo,
            this.tablaMateriasColDocente,
            this.tablaMateriasColHorario,
            this.tablaMateriasColEstudiantes});
            // 
            // Contenido
            // 
            this.Contenido.Controls.Add(this.tarjetaCatalogo);
            // 
            // ModuloMaterias
            // 
            this.EsAmpliacion = true;
            this.Titulo = "Materias académicas";
            this.Descripcion = "Materias y grupos de su ámbito en el período vigente.";
            this.Size = new System.Drawing.Size(1000, 640);
            this.Name = "ModuloMaterias";
            ((System.ComponentModel.ISupportInitialize)(this.tablaMaterias)).EndInit();
            this.tarjetaCatalogoCabecera.ResumeLayout(false);
            this.tarjetaCatalogoCabecera.PerformLayout();
            this.tarjetaCatalogoContenido.ResumeLayout(false);
            this.tarjetaCatalogoContenido.PerformLayout();
            this.tarjetaCatalogo.ResumeLayout(false);
            this.tarjetaCatalogo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private CDC.Estilos.Tarjeta tarjetaCatalogo;
        private System.Windows.Forms.Panel tarjetaCatalogoContenido;
        private System.Windows.Forms.Panel tarjetaCatalogoCabecera;
        private System.Windows.Forms.Label tarjetaCatalogoTitulo;
        private CDC.Estilos.EstadoVacio vacioMaterias;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaMateriasColCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaMateriasColMateria;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaMateriasColCreditos;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaMateriasColGrupo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaMateriasColPeriodo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaMateriasColDocente;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaMateriasColHorario;
        private System.Windows.Forms.DataGridViewTextBoxColumn tablaMateriasColEstudiantes;
        private System.Windows.Forms.DataGridView tablaMaterias;
    }
}
