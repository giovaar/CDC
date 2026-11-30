using CDC.Controlador;
using CDC.Estilos;
using CDC.Modelo;

namespace CDC.Vista.Modulos;

/// <summary>
/// CU-01 · Gestionar actividades académicas (docente) y seguimiento individual (estudiante).
/// Controles en ModuloActividades.Designer.cs; aquí solo eventos y comportamiento.
/// </summary>
public partial class ModuloActividades : ModuloBase
{
    private readonly ContenedorAplicacion app;
    private readonly bool esDocente;
    private bool cargandoGrupos;

    public ModuloActividades(ContenedorAplicacion app)
    {
        InitializeComponent();
        Diseno.PrepararVista(this);
        this.app = app;
        esDocente = app.Sesion.Rol == Rol.Docente;
        if (esDocente)
        {
            Descripcion = "Publique y actualice actividades en sus grupos y revise el avance individual de cada estudiante.";
            tablaActividadesColEstado.HeaderText = "Avance";
        }
        // Cada rol ve solo sus controles: el docente edita y revisa el seguimiento; el estudiante actualiza su avance.
        btnNueva.Visible = flpBotonesDocente.Visible = lblSeguimiento.Visible = tablaSeguimiento.Visible = esDocente;
        lblMiAvance.Visible = cmbMiEstado.Visible = flpBotonesEstudiante.Visible = !esDocente;
        cmbMiEstado.DataSource = Enum.GetValues<EstadoSeguimiento>()
            .Select(e => new KeyValuePair<EstadoSeguimiento, string>(e, TextosEnumeraciones.Texto(e))).ToList();
        cmbMiEstado.DisplayMember = "Value";
        cmbMiEstado.ValueMember = "Key";
    }

    public override async Task CargarAsync()
    {
        cargandoGrupos = true;
        var opciones = new List<KeyValuePair<int, string>> { new(0, "Todos mis grupos") };
        opciones.AddRange((await app.Actividades.ObtenerGruposAsync()).Select(g => new KeyValuePair<int, string>(g.IdGrupo, g.ToString())));
        cmbGrupo.DataSource = opciones;
        cmbGrupo.DisplayMember = "Value";
        cmbGrupo.ValueMember = "Key";
        cargandoGrupos = false;
        await CargarActividadesAsync();
    }

    private int? GrupoSeleccionado => cmbGrupo.SelectedValue is int id && id > 0 ? id : null;

    private async Task CargarActividadesAsync(int? seleccionar)
    {
        var filas = await app.Actividades.ObtenerActividadesAsync(GrupoSeleccionado);
        Enlazar(tablaActividades, filas, vacioActividades);
        if (seleccionar is int id)
            foreach (DataGridViewRow r in tablaActividades.Rows)
                if (r.DataBoundItem is FilaActividad f && f.IdActividad == id) { r.Selected = true; tablaActividades.CurrentCell = r.Cells[0]; }
        await MostrarDetalleAsync();
    }

    private Task CargarActividadesAsync() => CargarActividadesAsync(null);

    private async Task MostrarDetalleAsync()
    {
        var f = Seleccionado<FilaActividad>(tablaActividades);
        if (f is null || !HaySeleccion(tablaActividades))
        {
            lblDetalleTitulo.Text = "Seleccione una actividad";
            lblDetalleMeta.Text = lblDetalleDescripcion.Text = "";
            btnAvance.Enabled = btnEditar.Enabled = false;
            if (esDocente) tablaSeguimiento.DataSource = null;
            return;
        }
        lblDetalleTitulo.Text = f.Titulo;
        lblDetalleMeta.Text = $"{f.Materia} · Grupo {f.Grupo} · {f.Tipo} · Entrega {f.FechaEntrega:dd/MM/yyyy HH:mm}" +
                              (f.Vencida ? " · VENCIDA" : "");
        lblDetalleDescripcion.Text = string.IsNullOrWhiteSpace(f.Descripcion) ? "Sin descripción." : f.Descripcion;
        if (esDocente)
        {
            btnEditar.Enabled = f.EsPropia;
            tablaSeguimiento.DataSource = f.EsPropia ? (await app.Actividades.ObtenerSeguimientoAsync(f.IdActividad)).ToList() : null;
        }
        else
        {
            cmbMiEstado.SelectedValue = Enum.GetValues<EstadoSeguimiento>().First(e => TextosEnumeraciones.Texto(e) == f.Estado);
            btnAvance.Enabled = true;
        }
    }

    private async Task ActualizarAvanceAsync()
    {
        if (Seleccionado<FilaActividad>(tablaActividades) is not { } f) throw new ArgumentException("Seleccione una actividad.");
        await app.Actividades.CambiarMiEstadoAsync(f.IdActividad, (EstadoSeguimiento)cmbMiEstado.SelectedValue!);
        await CargarActividadesAsync(f.IdActividad);
        Mensajes.Exito("Su avance se actualizó correctamente.");
    }

    private async Task AbrirEditorAsync(FilaActividad? existente)
    {
        var grupos = await app.Actividades.ObtenerGruposAsync();
        using var editor = new FrmActividad(grupos, existente, app.Hoy, async datos =>
        {
            if (existente is null)
            {
                int id = await app.Actividades.PublicarAsync(datos.IdGrupo, datos.Titulo, datos.Descripcion, datos.Tipo, datos.Entrega);
                await CargarActividadesAsync(id);
                Mensajes.Exito("La actividad se publicó y se creó el seguimiento de cada estudiante del grupo.");
            }
            else
            {
                await app.Actividades.ActualizarAsync(existente.IdActividad, datos.Titulo, datos.Descripcion, datos.Tipo, datos.Entrega);
                await CargarActividadesAsync(existente.IdActividad);
                Mensajes.Exito("La actividad se actualizó correctamente.");
            }
        });
        editor.ShowDialog(FindForm());
    }

    // ---------------------------------------------------------------- eventos del diseñador
    private async void cmbGrupo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!cargandoGrupos) await Ejecutar(CargarActividadesAsync);
    }

    private async void btnNueva_Click(object? sender, EventArgs e) => await AbrirEditorAsync(null);

    private async void btnEditar_Click(object? sender, EventArgs e)
    {
        if (Seleccionado<FilaActividad>(tablaActividades) is { } f) await AbrirEditorAsync(f);
    }

    private async void btnAvance_Click(object? sender, EventArgs e) => await Ejecutar(ActualizarAvanceAsync);

    private async void tablaActividades_SelectionChanged(object? sender, EventArgs e) => await Ejecutar(MostrarDetalleAsync);

    private void tablaActividades_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex >= 0 && tablaActividades.Rows[e.RowIndex].DataBoundItem is FilaActividad { Vencida: true } && e.CellStyle is not null)
            e.CellStyle.ForeColor = Tema.TextoSecundario;
    }

    private void flpDetalle_Resize(object? sender, EventArgs e)
    {
        int ancho = Math.Max(160, flpDetalle.ClientSize.Width - 8);
        lblDetalleTitulo.MaximumSize = lblDetalleDescripcion.MaximumSize = lblDetalleMeta.MaximumSize = new Size(ancho, 0);
        tablaSeguimiento.Width = ancho;
        // La tabla de seguimiento ocupa el alto restante del panel (sin barras de desplazamiento del panel).
        tablaSeguimiento.Height = Math.Max(120, flpDetalle.ClientSize.Height - tablaSeguimiento.Top - 6);
        cmbMiEstado.Width = Math.Min(260, ancho);
        flpBotonesDocente.MaximumSize = flpBotonesEstudiante.MaximumSize = new Size(ancho, 0);
    }
}
