using System.Security.Cryptography;
using CDC.Modelo;
using CDC.Datos.Contratos;

namespace CDC.Controlador;

public class ControladorSesion
{
    private const int LimiteFallos = 5;
    private static readonly TimeSpan DuracionBloqueo = TimeSpan.FromMinutes(15);
    private readonly IRepositorioCatalogo catalogo;
    private readonly SesionDemostracion sesion;
    private readonly IRepositorioAcceso? acceso;
    private readonly TimeProvider reloj;
    private readonly bool permitirSeleccionDemo;
    private readonly bool demostracionLocal;
    private readonly SemaphoreSlim operaciones = new(1);

    internal ControladorSesion(IRepositorioCatalogo catalogo, SesionDemostracion sesion)
        : this(catalogo, sesion, null, TimeProvider.System, true) { }

    internal ControladorSesion(IRepositorioCatalogo catalogo, SesionDemostracion sesion,
        IRepositorioAcceso? acceso, TimeProvider reloj, bool permitirSeleccionDemo, bool demostracionLocal = false)
    {
        this.catalogo = catalogo;
        this.sesion = sesion;
        this.acceso = acceso;
        this.reloj = reloj;
        this.permitirSeleccionDemo = permitirSeleccionDemo;
        this.demostracionLocal = demostracionLocal;
    }

    public SesionDemostracion Sesion => sesion;
    public int LongitudMinimaClave => ProteccionClaves.Minimo(demostracionLocal);
    public int LongitudMaximaClave => ProteccionClaves.LongitudMaxima;

    public bool EsClaveValida(string clave) => ProteccionClaves.FormatoValido(clave, demostracionLocal);

    public async Task<bool> IniciarAsync(string identificador, string clave)
    {
        await operaciones.WaitAsync();
        try
        {
            if (sesion.HayUsuario || acceso is null || identificador.Trim().Length is 0 or > 150 ||
                clave.Length is 0 or > ProteccionClaves.LongitudMaxima) return false;
            string identidad = Normalizar(identificador);
            var cuenta = await acceso.ObtenerAsync(identidad);
            for (int reintento = 0; reintento < 4; reintento++)
            {
                var ahora = reloj.GetUtcNow();
                bool correcta = await Task.Run(() => ProteccionClaves.Verificar(clave,
                    cuenta?.Salt, cuenta?.Hash, cuenta?.Iteraciones ?? 0));
                if (cuenta?.Hash is null || cuenta.BloqueoHasta > ahora) return false;
                var usuario = await catalogo.ObtenerUsuarioAsync(cuenta.IdUsuario);
                if (usuario is not { Activo: true, Rol: Rol.Estudiante or Rol.Docente }) return false;
                if (correcta)
                {
                    var perfil = usuario.Rol == Rol.Estudiante
                        ? await catalogo.ObtenerEstudiantePorUsuarioAsync(usuario.IdUsuario) : null;
                    if (usuario.Rol == Rol.Estudiante && perfil is not { Activo: true }) return false;
                    if (await acceso.ActualizarIntentosAsync(cuenta, 0, null))
                    {
                        sesion.Establecer(usuario, perfil);
                        return true;
                    }
                }
                else
                {
                    int fallos = (cuenta.BloqueoHasta is null ? cuenta.Fallos : 0) + 1;
                    DateTimeOffset? bloqueo = fallos >= LimiteFallos ? ahora + DuracionBloqueo : null;
                    if (await acceso.ActualizarIntentosAsync(cuenta, fallos, bloqueo)) return false;
                }
                cuenta = await acceso.ObtenerAsync(identidad);
            }
            return false;
        }
        finally { operaciones.Release(); }
    }

    public async Task<bool> RegistrarEstudianteAsync(string correo, string invitacion, string clave)
    {
        if (acceso is null || correo.Trim().Length is 0 or > 150 || !EsClaveValida(clave)) return false;
        var huella = ProteccionClaves.HuellaInvitacion(invitacion);
        if (huella is null) return false;
        string identidad = Normalizar(correo);
        var cuenta = await acceso.ObtenerAsync(identidad);
        if (cuenta is not { Hash: null, Invitacion: not null } || cuenta.Correo != identidad ||
            !CryptographicOperations.FixedTimeEquals(huella, cuenta.Invitacion)) return false;
        var usuario = await catalogo.ObtenerUsuarioAsync(cuenta.IdUsuario);
        if (usuario is not { Activo: true, Rol: Rol.Estudiante } ||
            await catalogo.ObtenerEstudiantePorUsuarioAsync(cuenta.IdUsuario) is not { Activo: true }) return false;
        var material = await Task.Run(() => ProteccionClaves.Crear(clave));
        return await acceso.ActivarAsync(cuenta, material.Salt, material.Hash, ProteccionClaves.Iteraciones);
    }

    public async Task CerrarAsync()
    {
        await operaciones.WaitAsync();
        try { sesion.Cerrar(); }
        finally { operaciones.Release(); }
    }

    internal async Task<bool> ProvisionarAsync(string correo, string secreto, bool invitacion)
    {
        if (acceso is null) return false;
        string identidad = Normalizar(correo);
        string alias = identidad.Split('@')[0];
        var coincidencias = (await catalogo.ObtenerUsuariosAsync()).Where(u => Normalizar(u.Correo) == identidad).ToArray();
        if (coincidencias.Length != 1 || coincidencias[0] is not { Activo: true, Rol: Rol.Estudiante or Rol.Docente } usuario)
            return false;
        if (usuario.Rol == Rol.Estudiante && await catalogo.ObtenerEstudiantePorUsuarioAsync(usuario.IdUsuario) is not { Activo: true })
            return false;
        if (invitacion)
        {
            if (usuario.Rol != Rol.Estudiante || ProteccionClaves.HuellaInvitacion(secreto) is not { } huella) return false;
            return await acceso.CrearAsync(new(usuario.IdUsuario, alias, identidad, null, null, 0, huella, 0, null, 0));
        }
        if (!EsClaveValida(secreto)) return false;
        var material = await Task.Run(() => ProteccionClaves.Crear(secreto));
        return await acceso.CrearAsync(new(usuario.IdUsuario, alias, identidad, material.Salt, material.Hash,
            ProteccionClaves.Iteraciones, null, 0, null, 0));
    }

    private static string Normalizar(string identificador) => identificador.Trim().ToUpperInvariant();

    internal async Task<IReadOnlyList<Usuario>> ObtenerUsuariosDemoAsync()
    {
        ExigirModoPruebas();
        return (await catalogo.ObtenerUsuariosAsync())
            .Where(u => u.Activo && (u.Rol == Rol.Estudiante || u.Rol == Rol.Docente))
            .OrderBy(u => u.Rol).ThenBy(u => u.Nombre).ToList();
    }

    internal async Task SeleccionarAsync(int idUsuario)
    {
        ExigirModoPruebas();
        var usuario = await catalogo.ObtenerUsuarioAsync(idUsuario)
            ?? throw new ArgumentException("Seleccione un usuario de la lista.");
        if (usuario.Rol == Rol.Administrativo)
            throw new InvalidOperationException("El rol administrativo no está habilitado.");
        var perfil = usuario.Rol == Rol.Estudiante ? await catalogo.ObtenerEstudiantePorUsuarioAsync(idUsuario) : null;
        sesion.Establecer(usuario, perfil);
    }

    private void ExigirModoPruebas()
    {
        if (!permitirSeleccionDemo) throw new InvalidOperationException("La selección directa está deshabilitada.");
    }
}
