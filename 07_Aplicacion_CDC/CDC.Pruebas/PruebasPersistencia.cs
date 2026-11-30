using CDC.Datos;
using CDC.Datos.Sql;
using CDC.Modelo;
using Microsoft.Data.SqlClient;

namespace CDC.Pruebas;

/// <summary>
/// Persistencia SQL real sobre una base LocalDB aislada y distinta en cada ejecución.
/// Se crea desde cero, se usa y se elimina. No toca la base de demostración ni Azure SQL.
/// </summary>
internal static class PruebasPersistencia
{
    private static readonly string BasePruebas = $"CDC_Pruebas_{Guid.NewGuid():N}";

    private static readonly DateTime Hoy = PruebasControladores.Hoy;
    private static readonly Lazy<Task> InstanciaLocal = new(ComprobarInstanciaAsync);

    internal static Task ExigirLocalDbAsync() => InstanciaLocal.Value;

    private static async Task ComprobarInstanciaAsync()
    {
        await using var plantilla = ConexionSql.LocalDb(BasePruebas).CrearMaster();
        var parametros = new SqlConnectionStringBuilder(plantilla.ConnectionString) { ConnectTimeout = 12 };
        await using var master = new SqlConnection(parametros.ConnectionString);
        await master.OpenAsync();
    }

    private static async Task<ContenedorAplicacion> AbrirAsync(int idUsuario)
    {
        await ExigirLocalDbAsync();
        var fuentes = await FabricaPersistencia.CrearAsync(new ConfiguracionPersistencia(ModoPersistencia.LocalDb, BasePruebas), Hoy);
        Afirmar.Igual(ModoPersistencia.LocalDb, fuentes.Modo, "Modo LocalDB (si falla, LocalDB no está disponible)");
        var app = new ContenedorAplicacion(fuentes, new RelojFijo(Hoy));
        await app.ControladorSesion.SeleccionarAsync(idUsuario);
        return app;
    }

    public static void Registrar(Ejecutor e)
    {
        var conexion = ConexionSql.LocalDb(BasePruebas);

        e.Agregar("Persistencia LocalDB", "Crea la base aislada, aplica los scripts y siembra datos ficticios", async () =>
        {
            var app = await AbrirAsync(1);
            Afirmar.Igual(0, (await VerificadorEsquema.TablasFaltantesAsync(conexion)).Count, "Tablas requeridas");
            Afirmar.Igual(6, (await app.ControladorSesion.ObtenerUsuariosDemoAsync()).Count, "Usuarios sembrados");
            Afirmar.Igual(5, (await app.Habitos.ObtenerHistorialAsync()).Count, "Hábitos de Ana");
        });

        e.Agregar("Persistencia LocalDB", "Los scripts son idempotentes (segunda preparación sin cambios)", async () =>
        {
            await ExigirLocalDbAsync();
            await new InicializadorBaseLocal(conexion).PrepararAsync(Hoy);
            Afirmar.Igual(6, (await new RepositorioCatalogoSql(conexion).ObtenerUsuariosAsync()).Count, "Sin duplicar usuarios");
        });

        int idHabito = 0, idActividad = 0, idAviso = 0;
        e.Agregar("Persistencia LocalDB", "Operaciones de los cinco casos originales se guardan en SQL", async () =>
        {
            var ana = await AbrirAsync(1);
            idHabito = await ana.Habitos.RegistrarAsync(1, 3, Hoy.Date, new(5, 0, 0), new(6, 15, 0), "Persistencia SQL", "Virtual");
            var pendiente = (await ana.Actividades.ObtenerActividadesAsync(1)).First(f => f.Estado == "Pendiente");
            await ana.Actividades.CambiarMiEstadoAsync(pendiente.IdActividad, EstadoSeguimiento.EnProgreso);
            var aviso = (await ana.Notificaciones.ObtenerBandejaAsync()).First(a => !a.Leida);
            await ana.Notificaciones.MarcarComoLeidaAsync(aviso.IdAsignacion);

            var elena = await AbrirAsync(10);
            idActividad = await elena.Actividades.PublicarAsync(1, "Actividad persistida", "Prueba SQL", TipoActividad.Tarea, Hoy.AddDays(3));
            await elena.Actividades.ActualizarAsync(idActividad, "Actividad persistida (editada)", "Prueba SQL", TipoActividad.Proyecto, Hoy.AddDays(4));
            idAviso = await elena.Notificaciones.EnviarAsync("Aviso persistido", "Mensaje de prueba", TipoAviso.Aviso, [1, 2]);
            var r = (await elena.Evaluaciones.ObtenerRespuestasAsync(1)).First(x => !x.EstaCalificada);
            await elena.Evaluaciones.ValidarAsync(r.IdRespuesta, EstadoRespuesta.Correcta, 91.5m, "Persistida", false);
        });

        e.Agregar("Persistencia LocalDB", "Los registros se conservan al reiniciar la aplicación", async () =>
        {
            SqlConnection.ClearAllPools();
            var ana = await AbrirAsync(1);
            var habito = (await ana.Habitos.ObtenerHistorialAsync()).Single(h => h.IdHabito == idHabito);
            Afirmar.Igual(75, habito.Minutos, "Duración calculada y guardada");
            Afirmar.Verdadero((await ana.Notificaciones.ObtenerBandejaAsync()).Any(a => a.Titulo == "Aviso persistido" && !a.Leida), "Aviso recibido");
            Afirmar.Verdadero((await ana.Actividades.ObtenerActividadesAsync(1)).Any(f => f.Estado == "En progreso"), "Avance guardado");
            var elena = await AbrirAsync(10);
            var act = (await elena.Actividades.ObtenerActividadesAsync(1)).Single(f => f.IdActividad == idActividad);
            Afirmar.Igual("Actividad persistida (editada)", act.Titulo, "Actividad editada");
            Afirmar.Igual(TipoActividad.Proyecto, act.Tipo, "Tipo editado");
            Afirmar.Igual(4, (await elena.Actividades.ObtenerSeguimientoAsync(idActividad)).Count, "Seguimientos creados");
            Afirmar.Verdadero((await elena.Evaluaciones.ObtenerRespuestasAsync(1)).Any(x => x.Calificacion?.Nota == 91.5m), "Calificación guardada");
            Afirmar.Igual(2, (await elena.Notificaciones.ObtenerEnviadasAsync()).Single(x => x.IdNotificacion == idAviso).Destinatarios, "Destinatarios");
        });

        e.Agregar("Persistencia LocalDB", "Integridad: duplicados y restricciones de la base", async () =>
        {
            var ana = await AbrirAsync(1);
            await Afirmar.LanzaAsync<InvalidOperationException>(
                () => ana.Habitos.RegistrarAsync(1, 3, Hoy.Date, new(5, 0, 0), new(6, 15, 0), "Persistencia SQL", "Virtual"), "Sesión duplicada");
            var repo = new RepositorioHabitosSql(conexion);
            // Actividad de LP-II (4) asociada a ISW-II (1): la FK compuesta debe rechazarla aunque se omita el controlador.
            var invalido = new HabitoEstudio(1, 1, 4, Hoy.Date, new(22, 0, 0), new(22, 30, 0), "X", "Virtual", Hoy);
            await Afirmar.LanzaAsync<SqlException>(() => repo.RegistrarAsync(invalido), "FK actividad–materia");
        });

        e.Agregar("Persistencia LocalDB", "La reversión elimina solo lo creado por la migración", async () =>
        {
            await ExigirLocalDbAsync();
            await using (var cn = conexion.Crear())
            {
                await cn.OpenAsync();
                foreach (string lote in InicializadorBaseLocal.Lotes(InicializadorBaseLocal.LeerScript("10_DDL_Aditivo_REVERTIR.sql")))
                    await new SqlCommand(lote, cn).ExecuteNonQueryAsync();
            }
            var faltantes = await VerificadorEsquema.TablasFaltantesAsync(conexion);
            Afirmar.Igual(10, faltantes.Count, "Tablas eliminadas por la reversión");
            Afirmar.Verdadero(!faltantes.Contains("Usuario") && !faltantes.Contains("NotificacionDestinatario"), "Tablas de CU-02 intactas");
            await new InicializadorBaseLocal(conexion).EliminarAsync();
        });

        e.Agregar("Persistencia LocalDB", "Azure SQL sin configurar: se informa y no se simula la conexión", async () =>
        {
            if (ConexionSql.AzureConfigurada)
            {
                Console.WriteLine("        (omitida: CDC_SQL_CONEXION está configurada; la prueba nunca se conecta a Azure)");
                return;
            }
            Afirmar.Lanza<InvalidOperationException>(() => ConexionSql.DesdeVariableAzure(), "Sin variable de entorno");
            var fuentes = await FabricaPersistencia.CrearAsync(new ConfiguracionPersistencia(ModoPersistencia.AzureSql), Hoy);
            Afirmar.Igual(ModoPersistencia.Memoria, fuentes.Modo, "Respaldo en memoria");
            Afirmar.Verdadero(fuentes.Descripcion.Contains("Azure SQL sin configurar"), "Motivo visible");
        });
    }
}
