using System.Security.Cryptography;
using CDC.Datos;
using CDC.Datos.Contratos;
using CDC.Datos.Demo;
using CDC.Datos.Sql;
using CDC.Modelo;
using Microsoft.Data.SqlClient;

namespace CDC.Pruebas;

internal static class PruebasAcceso
{
    private const string Ana = "ana.rivera@demo.cdc.local";
    private const string Luis = "luis.castillo@demo.cdc.local";
    private const string Elena = "elena.morales@demo.cdc.local";
    private static readonly DateTime Hoy = PruebasControladores.Hoy;

    public static void Registrar(Ejecutor e)
    {
        e.Agregar("Acceso", "Credenciales válidas e inválidas por alias o correo; rol desde la cuenta", async () =>
        {
            var app = Memoria();
            string clave = new string('a', 6);
            Afirmar.Verdadero(!ProteccionClaves.FormatoValido(clave), "La política predeterminada conserva el mínimo de 12");
            Afirmar.Verdadero(!app.ControladorSesion.EsClaveValida(new string(' ', 6)), "Solo espacios se rechaza");
            Afirmar.Verdadero(!app.ControladorSesion.EsClaveValida(new string('a', 129)), "Máximo de 128");
            Afirmar.Verdadero(!await app.ControladorSesion.ProvisionarAsync(Ana, clave[..5], false), "Cinco caracteres se rechazan");
            Afirmar.Verdadero(await app.ControladorSesion.ProvisionarAsync(Ana, clave, false), "Seis minúsculas se aceptan");
            Afirmar.Verdadero(!await app.ControladorSesion.IniciarAsync("ana.rivera", Token()), "Clave incorrecta");
            Afirmar.Verdadero(!await app.ControladorSesion.IniciarAsync("no-existe", clave), "Identidad desconocida");
            Afirmar.Verdadero(await app.ControladorSesion.IniciarAsync(" ANA.RIVERA ", clave), "Alias normalizado");
            Afirmar.Igual(Rol.Estudiante, app.Sesion.Rol, "Rol de la cuenta");
            await app.ControladorSesion.CerrarAsync();
            Afirmar.Verdadero(await app.ControladorSesion.IniciarAsync(Ana, clave), "Correo");
            await app.ControladorSesion.CerrarAsync();
            Afirmar.Verdadero(await app.ControladorSesion.ProvisionarAsync(Elena, clave, false), "Docente preautorizado");
            Afirmar.Verdadero(await app.ControladorSesion.IniciarAsync(Elena, clave), "Acceso docente");
            Afirmar.Igual(Rol.Docente, app.Sesion.Rol, "Rol derivado del perfil");
        });

        e.Agregar("Acceso", "Cuentas inactivas y administrativas se rechazan aun con clave correcta", async () =>
        {
            var almacen = AlmacenDemostracion.CrearConDatos(Hoy);
            almacen.Usuarios.Single(u => u.Correo == Ana).Desactivar();
            var administrativo = new Usuario(19, "Perfil histórico", "historico@demo.cdc.local", Rol.Administrativo);
            almacen.Usuarios.Add(administrativo);
            var acceso = new RepositorioAccesoDemo();
            var controlador = new Controlador.ControladorSesion(new RepositorioCatalogoDemo(almacen),
                new SesionDemostracion(), acceso, TimeProvider.System, false);
            string clave = Token();
            var material = ProteccionClaves.Crear(clave);
            foreach (var u in almacen.Usuarios.Where(u => u.Correo == Ana || u == administrativo))
            {
                string correo = u.Correo.ToUpperInvariant();
                await acceso.CrearAsync(new CredencialAcceso(u.IdUsuario, correo.Split('@')[0], correo, material.Salt,
                    material.Hash, ProteccionClaves.Iteraciones, null, 0, null, 0));
                Afirmar.Verdadero(!await controlador.IniciarAsync(u.Correo, clave), "Acceso rechazado");
            }
            Afirmar.Verdadero(!controlador.Sesion.HayUsuario, "Sin sesión");
        });

        e.Agregar("Acceso", "Bloqueo por cinco fallos compartido por alias y correo y vencimiento", async () =>
        {
            var reloj = new RelojAcceso(new DateTimeOffset(Hoy, TimeSpan.Zero));
            var app = Memoria(reloj);
            string clave = Token();
            await app.ControladorSesion.ProvisionarAsync(Ana, clave, false);
            for (int i = 0; i < 5; i++)
                Afirmar.Verdadero(!await app.ControladorSesion.IniciarAsync(i % 2 == 0 ? "ana.rivera" : Ana, Token()), "Fallo");
            Afirmar.Verdadero(!await app.ControladorSesion.IniciarAsync(Ana, clave), "Bloqueada con una clave válida");
            reloj.Ahora += TimeSpan.FromMinutes(15);
            Afirmar.Verdadero(await app.ControladorSesion.IniciarAsync(Ana, clave), "Expiración");
        });

        e.Agregar("Acceso", "Registro autorizado es individual, de un solo uso y conserva matrícula", async () =>
        {
            var app = Memoria();
            string codigo = Token(), clave = new string('a', 6);
            Afirmar.Verdadero(await app.ControladorSesion.ProvisionarAsync(Luis, codigo, true), "Invitación");
            Afirmar.Verdadero(!await app.ControladorSesion.RegistrarEstudianteAsync(Ana, codigo, clave), "Otro perfil");
            Afirmar.Verdadero(!await app.ControladorSesion.RegistrarEstudianteAsync(Luis, Token(), clave), "Código incorrecto");
            Afirmar.Verdadero(!await app.ControladorSesion.RegistrarEstudianteAsync(Luis, codigo, clave[..5]), "Clave corta no consume la invitación");
            var intentos = await Task.WhenAll(Enumerable.Range(0, 2)
                .Select(_ => app.ControladorSesion.RegistrarEstudianteAsync(Luis, codigo, clave)));
            Afirmar.Igual(1, intentos.Count(x => x), "Una activación");
            Afirmar.Verdadero(!await app.ControladorSesion.RegistrarEstudianteAsync(Luis, codigo, Token()), "Duplicado");
            Afirmar.Verdadero(await app.ControladorSesion.IniciarAsync(Luis, clave), "Sesión activada");
            Afirmar.Igual(2, app.Sesion.IdEstudianteActual, "Perfil existente");
            Afirmar.Igual(3, (await app.Materias.ObtenerMateriasAsync()).Count, "Matrículas existentes");
        });

        e.Agregar("Acceso", "El registro rechaza docentes y la selección directa queda deshabilitada", async () =>
        {
            var app = Memoria();
            string codigo = Token();
            Afirmar.Verdadero(!await app.ControladorSesion.ProvisionarAsync(Elena, codigo, true), "Invitación a docente");
            Afirmar.Verdadero(!await app.ControladorSesion.RegistrarEstudianteAsync(Elena, codigo, Token()), "Registro como docente");
            await Afirmar.LanzaAsync<InvalidOperationException>(() => app.ControladorSesion.SeleccionarAsync(10), "Sin selección directa");
        });

        e.Agregar("Acceso", "Cerrar invalida el contexto anterior y sus permisos", async () =>
        {
            var app = Memoria();
            string clave = Token();
            await app.ControladorSesion.ProvisionarAsync(Ana, clave, false);
            await app.ControladorSesion.IniciarAsync(Ana, clave);
            await app.ControladorSesion.CerrarAsync();
            Afirmar.Verdadero(!app.Sesion.HayUsuario, "Sesión cerrada");
            await Afirmar.LanzaAsync<InvalidOperationException>(() => app.Notificaciones.ObtenerBandejaAsync(), "Bandeja sin sesión");
        });

        e.Agregar("Acceso", "Memoria comparte credenciales entre sesiones de una misma ejecución", async () =>
        {
            var app = Memoria();
            string clave = Token();
            await app.ControladorSesion.ProvisionarAsync(Ana, clave, false);
            await app.ControladorSesion.ProvisionarAsync(Elena, clave, false);
            var a = await app.Fuentes.Acceso!.ObtenerAsync("ANA.RIVERA");
            var b = await app.Fuentes.Acceso.ObtenerAsync("ELENA.MORALES");
            Afirmar.Verdadero(a?.Salt is not null && b?.Salt is not null && !a.Salt.SequenceEqual(b.Salt), "Salt individual");
            var nuevo = new ContenedorAplicacion(app.Fuentes, null, false);
            Afirmar.Verdadero(await nuevo.ControladorSesion.IniciarAsync(Ana, clave), "La ejecución conserva la cuenta");
            Afirmar.Verdadero(!await Memoria().ControladorSesion.IniciarAsync(Ana, clave), "Un almacén nuevo queda vacío");
        });


        e.Agregar("Acceso", "Regresión de publicación, avisos, validación, hábitos e historial con sesión autenticada", async () =>
        {
            var docente = Memoria();
            string claveDocente = Token(), claveEstudiante = Token();
            await docente.ControladorSesion.ProvisionarAsync(Elena, claveDocente, false);
            await docente.ControladorSesion.ProvisionarAsync(Ana, claveEstudiante, false);
            Afirmar.Verdadero(await docente.ControladorSesion.IniciarAsync(Elena, claveDocente), "Ingreso docente");
            int actividad = await docente.Actividades.PublicarAsync(1, "Prueba autenticada", "Guía", TipoActividad.Tarea, Hoy.AddDays(3));
            await docente.Notificaciones.EnviarAsync("Aviso de prueba autenticada", "Guía", TipoAviso.Aviso, [1]);
            var evaluacion = (await docente.Evaluaciones.ObtenerEvaluacionesAsync()).Single();
            var respuesta = (await docente.Evaluaciones.ObtenerRespuestasAsync(evaluacion.IdEvaluacion)).First(r => !r.EstaCalificada);
            await docente.Evaluaciones.ValidarAsync(respuesta.IdRespuesta, EstadoRespuesta.Correcta, 90, "Revisada", false);
            await docente.ControladorSesion.CerrarAsync();

            var estudiante = new ContenedorAplicacion(docente.Fuentes, new RelojFijo(Hoy), false);
            Afirmar.Verdadero(await estudiante.ControladorSesion.IniciarAsync(Ana, claveEstudiante), "Ingreso estudiante");
            await estudiante.Actividades.CambiarMiEstadoAsync(actividad, EstadoSeguimiento.EnProgreso);
            var aviso = (await estudiante.Notificaciones.ObtenerBandejaAsync()).Single(a => a.Titulo == "Aviso de prueba autenticada");
            await estudiante.Notificaciones.MarcarComoLeidaAsync(aviso.IdAsignacion);
            await estudiante.Habitos.RegistrarAsync(1, null, Hoy.Date, new(6, 0, 0), new(6, 30, 0), "Repaso autenticado", "Virtual");
            Afirmar.Verdadero((await estudiante.Historial.ConsultarAsync(Hoy.AddDays(-15), Hoy.AddDays(15))).Count > 0, "Historial propio");
            await Afirmar.LanzaAsync<UnauthorizedAccessException>(() => estudiante.Notificaciones.EnviarAsync("X", "Y", TipoAviso.Aviso, [1]), "Rol denegado");
        });


        e.Agregar("Acceso", "Aprovisiona varias cuentas en un lote y conserva la contraseña anterior", async () =>
        {
            var app = Memoria();
            string[] sufijos = ["ANA", "LUIS", "MARIA", "CARLOS", "ELENA", "RICARDO"];
            var anteriores = sufijos.SelectMany(s => new[] { "CDC_CLAVE_DEMO_" + s, "CDC_INVITACION_DEMO_" + s })
                .ToDictionary(s => s, s => Environment.GetEnvironmentVariable(s));
            string clave = new string('a', 6);
            try
            {
                foreach (string variable in anteriores.Keys) Environment.SetEnvironmentVariable(variable, null);
                Environment.SetEnvironmentVariable("CDC_CLAVE_DEMO_ANA", clave);
                Environment.SetEnvironmentVariable("CDC_CLAVE_DEMO_ELENA", clave);
                Afirmar.Igual((2, 2), await CDC.Program.ProvisionarDemostracionAsync(app.ControladorSesion), "Un lote");
                Afirmar.Verdadero(Environment.GetEnvironmentVariable("CDC_CLAVE_DEMO_ANA") is null, "Secreto de proceso consumido");
                Environment.SetEnvironmentVariable("CDC_CLAVE_DEMO_ANA", new string('b', 6));
                Afirmar.Igual((0, 1), await CDC.Program.ProvisionarDemostracionAsync(app.ControladorSesion), "Cuenta existente");
                Afirmar.Verdadero(await app.ControladorSesion.IniciarAsync(Ana, clave), "Clave original conservada");
            }
            finally
            {
                foreach (var (variable, valor) in anteriores) Environment.SetEnvironmentVariable(variable, valor);
            }
        });

        e.Agregar("Acceso", "Prepara los siete perfiles definitivos con una sola clave y aplica su ámbito", async () =>
        {
            var fuentes = FabricaPersistencia.Memoria(Hoy, null, definitiva: true);
            var app = new ContenedorAplicacion(fuentes, null, false);
            string clave = Token();
            Afirmar.Igual(7, await CDC.Program.ProvisionarClaveComunAsync(app.ControladorSesion, clave), "Siete altas");
            Afirmar.Igual(0, await CDC.Program.ProvisionarClaveComunAsync(app.ControladorSesion, Token()), "El lote no sustituye claves");
            foreach (string alias in new[] { "giovanny", "david", "vicente", "luis", "frida", "gloria", "misael" })
            {
                Afirmar.Verdadero(await app.ControladorSesion.IniciarAsync(alias, clave), $"Acceso de {alias}");
                var grupos = await app.Fuentes.Catalogo.ObtenerGruposAsync();
                var usuario = app.ControladorSesion.Sesion.Usuario;
                if (alias is "gloria" or "misael")
                {
                    Afirmar.Igual(Rol.Docente, usuario.Rol, $"Rol de {alias}");
                    var propios = grupos.Where(g => g.EstaAsignadoA(usuario.IdUsuario)).ToArray();
                    Afirmar.Igual(alias == "gloria" ? 1 : 4, propios.Length, $"Grupos de {alias}");
                    if (alias == "gloria") Afirmar.Igual("ISW-II", propios.Single().Materia.Codigo, "Asignación de Gloria");
                }
                else
                {
                    Afirmar.Igual(Rol.Estudiante, usuario.Rol, $"Rol de {alias}");
                    Afirmar.Verdadero((await app.Notificaciones.ObtenerBandejaAsync()).Count > 0, $"Bandeja de {alias}");
                }
                await app.ControladorSesion.CerrarAsync();
            }
        });

        e.Agregar("Acceso LocalDB", "Invitación, cuenta, bloqueo y datos sobreviven a una nueva conexión", PersistenciaAsync);
    }

    private static async Task PersistenciaAsync()
    {
        await PruebasPersistencia.ExigirLocalDbAsync();
        string baseDatos = $"CDC_PruebaAcceso_{Guid.NewGuid():N}";
        var conexion = ConexionSql.LocalDb(baseDatos);
        var inicializador = new InicializadorBaseLocal(conexion);
        bool preparada = false;
        try
        {
            await inicializador.PrepararAsync(Hoy);
            preparada = true;
            ContenedorAplicacion NuevaSesion() =>
                new(FabricaPersistencia.Sql(conexion, ModoPersistencia.LocalDb, "Prueba aislada"), null, false);
            var inicial = NuevaSesion();
            string invitacion = Token(), clave = Token();
            Afirmar.Verdadero(await inicial.ControladorSesion.ProvisionarAsync(Luis, invitacion, true), "Invitación persistida");
            var siguiente = NuevaSesion();
            Afirmar.Verdadero(await siguiente.ControladorSesion.RegistrarEstudianteAsync(Luis, invitacion, clave), "Activación SQL");
            await inicializador.PrepararAsync(Hoy);
            Afirmar.Verdadero(await NuevaSesion().ControladorSesion.IniciarAsync(Luis, clave), "Cuenta después de preparar de nuevo");
            for (int i = 0; i < 5; i++)
                Afirmar.Verdadero(!await NuevaSesion().ControladorSesion.IniciarAsync(Luis, Token()), "Fallo persistido");
            Afirmar.Verdadero(!await NuevaSesion().ControladorSesion.IniciarAsync(Luis, clave), "Bloqueo persistido");
            Afirmar.Igual(5, (await siguiente.Fuentes.Catalogo.ObtenerMateriasAsync()).Count, "Catálogo académico nuevo");

            // Simula un catálogo previo dentro de la base aislada, conservando sus claves y relaciones.
            await using var cn = conexion.Crear();
            await cn.OpenAsync();
            await using var legado = new SqlCommand("""
                UPDATE dbo.Materia SET codigo=N'BD-II', nombreMateria=N'Base de Datos II' WHERE codigo=N'LP-II';
                UPDATE dbo.Materia SET codigo=N'POO', nombreMateria=N'Programación Orientada a Objetos' WHERE codigo=N'CL';
                """, cn);
            await legado.ExecuteNonQueryAsync();
            await inicializador.PrepararAsync(Hoy);
            await inicializador.PrepararAsync(Hoy);
            var materias = await siguiente.Fuentes.Catalogo.ObtenerMateriasAsync();
            Afirmar.Igual(7, materias.Count, "Migración aditiva e idempotente");
            Afirmar.Verdadero(materias.Any(m => m.IdMateria == 2 && m.Codigo == "BD-II"), "Materia anterior intacta");
            Afirmar.Verdadero(materias.Any(m => m.Codigo == "LP-II" && m.IdMateria != 2), "Materia nueva con identificador propio");
            await inicializador.PrepararAsync(Hoy, definitiva: true);
            await inicializador.PrepararAsync(Hoy.AddDays(1), definitiva: true);
            var final = NuevaSesion();
            Afirmar.Igual(13, (await final.Fuentes.Catalogo.ObtenerUsuariosAsync()).Count, "Históricos y definitivos sin duplicados");
            Afirmar.Verdadero((await final.Fuentes.Catalogo.ObtenerUsuariosAsync()).Any(u => u.IdUsuario == 2 && string.Equals(u.Correo, Luis, StringComparison.OrdinalIgnoreCase)),
                "La identidad histórica conserva su ID");
            Afirmar.Igual(7, await CDC.Program.ProvisionarClaveComunAsync(final.ControladorSesion, clave), "Siete accesos definitivos en SQL");
            Afirmar.Verdadero(await NuevaSesion().ControladorSesion.IniciarAsync("frida", clave), "Acceso definitivo persistido");
        }
        finally
        {
            if (preparada) await inicializador.EliminarAsync();
        }
    }

    private static ContenedorAplicacion Memoria(TimeProvider? reloj = null) =>
        new(FabricaPersistencia.Memoria(Hoy), reloj ?? new RelojFijo(Hoy), false);

    private static string Token() => Convert.ToHexString(RandomNumberGenerator.GetBytes(16));

    private sealed class RelojAcceso(DateTimeOffset ahora) : TimeProvider
    {
        public DateTimeOffset Ahora { get; set; } = ahora;
        public override DateTimeOffset GetUtcNow() => Ahora;
    }
}
