namespace CDC.Modelo;

/// <summary>Cuenta de CDC. Corresponde a dbo.Usuario de Azure SQL.</summary>
public class Usuario
{
    private readonly int idUsuario;
    private readonly string nombre;
    private readonly string correo;
    private readonly Rol rol;
    private bool activo;

    public Usuario(int idUsuario, string nombre, string correo, Rol rol, bool activo = true)
    {
        if (idUsuario <= 0) throw new ArgumentException("El identificador de usuario no es válido.");
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El nombre es obligatorio.");
        this.idUsuario = idUsuario;
        this.nombre = nombre.Trim();
        this.correo = (correo ?? "").Trim();
        this.rol = rol;
        this.activo = activo;
    }

    public int IdUsuario => idUsuario;
    public string Nombre => nombre;
    public string Correo => correo;
    public Rol Rol => rol;
    public bool Activo => activo;

    public void Desactivar() => activo = false;
    public override string ToString() => nombre;
}
