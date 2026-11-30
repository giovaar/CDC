namespace CDC.Modelo;

/// <summary>Perfil académico de un usuario con rol Estudiante (forma canónica de CU-02, D-17).</summary>
public class Estudiante
{
    private readonly int idEstudiante;
    private readonly Usuario usuario;
    private readonly string codigoEstudiante;
    private readonly string carrera;

    public Estudiante(int idEstudiante, Usuario usuario, string codigoEstudiante, string carrera)
    {
        if (idEstudiante <= 0) throw new ArgumentException("El identificador de estudiante no es válido.");
        ArgumentNullException.ThrowIfNull(usuario);
        if (usuario.Rol != Rol.Estudiante)
            throw new ArgumentException("El perfil de estudiante exige un usuario con rol Estudiante.");
        this.idEstudiante = idEstudiante;
        this.usuario = usuario;
        this.codigoEstudiante = (codigoEstudiante ?? "").Trim();
        this.carrera = (carrera ?? "").Trim();
    }

    public int IdEstudiante => idEstudiante;
    public int IdUsuario => usuario.IdUsuario;
    public string Nombre => usuario.Nombre;
    public string Correo => usuario.Correo;
    public string CodigoEstudiante => codigoEstudiante;
    public string Carrera => carrera;
    public bool Activo => usuario.Activo;

    public override string ToString() => $"{Nombre} · {codigoEstudiante}";
}
