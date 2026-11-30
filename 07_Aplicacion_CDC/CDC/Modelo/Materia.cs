namespace CDC.Modelo;

/// <summary>Materia académica (catálogo de CU-04, compartido con CU-01, CU-06 y CU-07).</summary>
public class Materia
{
    private readonly int idMateria;
    private readonly string codigo;
    private readonly string nombre;
    private readonly int creditos;
    private bool activa;

    public Materia(int idMateria, string codigo, string nombre, int creditos, bool activa = true)
    {
        if (idMateria <= 0) throw new ArgumentException("El identificador de materia no es válido.");
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El nombre de la materia es obligatorio.");
        if (creditos < 0) throw new ArgumentException("Los créditos no pueden ser negativos.");
        this.idMateria = idMateria;
        this.codigo = (codigo ?? "").Trim();
        this.nombre = nombre.Trim();
        this.creditos = creditos;
        this.activa = activa;
    }

    public int IdMateria => idMateria;
    public string Codigo => codigo;
    public string Nombre => nombre;
    public int Creditos => creditos;
    public bool Activa => activa;

    public void Desactivar() => activa = false;
    public override string ToString() => nombre;
}
