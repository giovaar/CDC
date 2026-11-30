namespace CDC.Modelo;

/// <summary>Contexto de identidad y permisos de la sesión local de CDC.</summary>
public class SesionDemostracion
{
    private Usuario? usuario;
    private Estudiante? perfilEstudiante;

    public event EventHandler? Cambio;

    public bool HayUsuario => usuario is not null;
    public Usuario Usuario => usuario ?? throw new InvalidOperationException("Inicie sesión para continuar.");
    public Rol Rol => Usuario.Rol;
    public Estudiante? PerfilEstudiante => perfilEstudiante;

    internal void Establecer(Usuario nuevoUsuario, Estudiante? perfil)
    {
        ArgumentNullException.ThrowIfNull(nuevoUsuario);
        if (nuevoUsuario.Rol is not (Rol.Estudiante or Rol.Docente))
            throw new InvalidOperationException("El rol de la cuenta no está habilitado.");
        if (!nuevoUsuario.Activo) throw new InvalidOperationException("La cuenta seleccionada está deshabilitada.");
        if (nuevoUsuario.Rol == Rol.Estudiante && (perfil is null || perfil.IdUsuario != nuevoUsuario.IdUsuario))
            throw new InvalidOperationException("El usuario no tiene un perfil de estudiante asociado.");
        usuario = nuevoUsuario;
        perfilEstudiante = nuevoUsuario.Rol == Rol.Estudiante ? perfil : null;
        Cambio?.Invoke(this, EventArgs.Empty);
    }

    public void Cerrar()
    {
        usuario = null;
        perfilEstudiante = null;
        Cambio?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Lanza UnauthorizedAccessException si el rol actual no está entre los permitidos.</summary>
    public void ExigirRol(params Rol[] permitidos)
    {
        if (!permitidos.Contains(Usuario.Rol))
            throw new UnauthorizedAccessException("Su rol no tiene permiso para esta operación.");
    }

    public int IdEstudianteActual
    {
        get
        {
            ExigirRol(Rol.Estudiante);
            return perfilEstudiante!.IdEstudiante;
        }
    }
}
