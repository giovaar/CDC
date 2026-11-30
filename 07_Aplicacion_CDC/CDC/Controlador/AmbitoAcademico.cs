using CDC.Modelo;
using CDC.Datos.Contratos;

namespace CDC.Controlador;

/// <summary>
/// Resuelve el ámbito del usuario actual: grupos matriculados (Estudiante) o grupos asignados
/// (Docente). Lo comparten los controladores para no repetir la regla.
/// </summary>
public class AmbitoAcademico
{
    private readonly IRepositorioCatalogo catalogo;
    private readonly SesionDemostracion sesion;

    public AmbitoAcademico(IRepositorioCatalogo catalogo, SesionDemostracion sesion)
    {
        this.catalogo = catalogo;
        this.sesion = sesion;
    }

    public SesionDemostracion Sesion => sesion;

    public async Task<IReadOnlyList<Grupo>> ObtenerGruposAsync()
    {
        var grupos = await catalogo.ObtenerGruposAsync();
        return sesion.Rol switch
        {
            Rol.Estudiante => grupos.Where(g => g.TieneMatriculado(sesion.IdEstudianteActual)).ToList(),
            Rol.Docente => grupos.Where(g => g.EstaAsignadoA(sesion.Usuario.IdUsuario)).ToList(),
            _ => throw new UnauthorizedAccessException("El rol actual no tiene ámbito académico definido.")
        };
    }

    public async Task<Grupo> ExigirGrupoAsync(int idGrupo)
    {
        var grupo = (await ObtenerGruposAsync()).FirstOrDefault(g => g.IdGrupo == idGrupo);
        return grupo ?? throw new UnauthorizedAccessException("El grupo seleccionado está fuera de su ámbito.");
    }
}
