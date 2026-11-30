namespace CDC.Modelo;

/// <summary>Actividad de estudio de una materia (dbo.Actividad de CU-04, renombrada por D-16).</summary>
public class ActividadEstudio
{
    private readonly int idActividad;
    private readonly int idMateria;
    private readonly string nombre;

    public ActividadEstudio(int idActividad, int idMateria, string nombre)
    {
        if (idActividad <= 0 || idMateria <= 0) throw new ArgumentException("Identificadores no válidos.");
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El nombre de la actividad es obligatorio.");
        this.idActividad = idActividad;
        this.idMateria = idMateria;
        this.nombre = nombre.Trim();
    }

    public int IdActividad => idActividad;
    public int IdMateria => idMateria;
    public string Nombre => nombre;

    public bool PerteneceA(int idMateriaConsultada) => idMateria == idMateriaConsultada;
    public override string ToString() => nombre;
}
