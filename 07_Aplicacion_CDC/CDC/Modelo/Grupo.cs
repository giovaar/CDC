using System.Collections.Frozen;

namespace CDC.Modelo;

/// <summary>
/// Grupo de una materia en un período. Reúne la asignación docente y la matrícula,
/// vínculos que determinan el ámbito de cada actor.
/// </summary>
public class Grupo
{
    private readonly int idGrupo;
    private readonly Materia materia;
    private readonly string codigo;
    private readonly string periodo;
    private readonly int idDocente;
    private readonly string horario;
    private readonly FrozenSet<int> idsEstudiantes;

    public Grupo(int idGrupo, Materia materia, string codigo, string periodo, int idDocente,
                 string horario, IEnumerable<int> idsEstudiantes)
    {
        if (idGrupo <= 0) throw new ArgumentException("El identificador de grupo no es válido.");
        ArgumentNullException.ThrowIfNull(materia);
        if (string.IsNullOrWhiteSpace(codigo)) throw new ArgumentException("El código de grupo es obligatorio.");
        this.idGrupo = idGrupo;
        this.materia = materia;
        this.codigo = codigo.Trim();
        this.periodo = (periodo ?? "").Trim();
        this.idDocente = idDocente;
        this.horario = (horario ?? "").Trim();
        this.idsEstudiantes = (idsEstudiantes ?? []).ToFrozenSet();
    }

    public int IdGrupo => idGrupo;
    public Materia Materia => materia;
    public string Codigo => codigo;
    public string Periodo => periodo;
    public int IdDocente => idDocente;
    public string Horario => horario;
    public IReadOnlyCollection<int> IdsEstudiantes => idsEstudiantes;

    public bool TieneMatriculado(int idEstudiante) => idsEstudiantes.Contains(idEstudiante);
    public bool EstaAsignadoA(int idUsuarioDocente) => idDocente == idUsuarioDocente;

    public override string ToString() => $"{materia.Nombre} · {codigo}";
}
