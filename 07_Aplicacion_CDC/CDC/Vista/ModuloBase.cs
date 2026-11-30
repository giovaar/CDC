using System.ComponentModel;
using CDC.Estilos;

namespace CDC.Vista;

/// <summary>
/// Base visual de todos los módulos: encabezado uniforme (título, descripción, insignia de ampliación)
/// y el panel protegido <see cref="Contenido"/>, donde cada módulo coloca sus controles en el diseñador.
/// No es abstracta para que el Diseñador de Windows Forms pueda instanciarla.
/// </summary>
public partial class ModuloBase : UserControl
{
    public ModuloBase()
    {
        InitializeComponent();
    }

    [Category("CDC"), Description("Título del módulo en el encabezado."), DefaultValue("Título del módulo")]
    public string Titulo
    {
        get => lblTitulo.Text;
        set => lblTitulo.Text = value;
    }

    [Category("CDC"), Description("Descripción breve del módulo."), DefaultValue("Descripción del módulo")]
    public string Descripcion
    {
        get => lblDescripcion.Text;
        set => lblDescripcion.Text = value;
    }

    [Category("CDC"), Description("Muestra la insignia de ampliación propuesta."), DefaultValue(false)]
    public bool EsAmpliacion
    {
        get => insAmpliacion.Visible;
        set => insAmpliacion.Visible = value;
    }

    /// <summary>Carga los datos del módulo al mostrarlo. Cada módulo la redefine.</summary>
    public virtual Task CargarAsync() => Task.CompletedTask;

    protected static Task<bool> Ejecutar(Func<Task> accion) => Mensajes.EjecutarAsync(accion);

    protected static void Enlazar<T>(DataGridView tabla, IReadOnlyList<T> datos, EstadoVacio? vacio = null)
    {
        tabla.DataSource = datos.ToList();
        tabla.ClearSelection();
        if (vacio is not null)
        {
            vacio.Visible = datos.Count == 0;
            if (vacio.Visible) vacio.BringToFront();
        }
    }

    protected static T? Seleccionado<T>(DataGridView tabla) where T : class =>
        tabla.CurrentRow?.DataBoundItem as T;

    protected static bool HaySeleccion(DataGridView tabla) => tabla.Rows.Cast<DataGridViewRow>().Any(r => r.Selected);
}
