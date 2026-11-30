# Inventario técnico de CDC

Documento generado a partir del código real de `07_Aplicacion_CDC/CDC.sln` el **28 de noviembre de 2026**, tras retirar el actor Administrativo (D-39) y consolidar los permisos de Estudiante y Docente. Se actualizó en la fase D-41/D-42 para el acceso por credenciales y el catálogo académico. Sirve como insumo para construir diagramas UML (casos de uso, clases participantes, secuencia, comunicación, clases de diseño, paquetes, componentes, despliegue), la matriz de trazabilidad y los documentos Word sin tener que releer todo el código.

**Convenciones:**
- Los nombres de clases, métodos, atributos y espacios de nombres son exactos.
- La visibilidad se indica con los modificadores reales del código C#.
- Los tipos de retorno y parámetros se toman de las firmas.
- Los elementos **propuestos** (no implementados como funcionalidad activa) se marcan explícitamente.

---

## 1. Actores

| Actor | Descripción | Estado |
|---|---|---|
| **Estudiante** | Usuario matriculado en grupos. Puede consultar actividades, avisos, historial, hábitos, calendario y estadísticas. | Activo |
| **Docente** | Usuario con grupos asignados. Puede publicar actividades, enviar avisos a estudiantes de sus grupos, validar respuestas y consultar sus grupos. | Activo |
| Administrativo | Emisor institucional y consulta de catálogo completo. | **Retirado del alcance activo** (D-39). El valor `Rol.Administrativo` permanece en el enumerador para compatibilidad con datos históricos; la interfaz y los controladores lo rechazan. |

### Restricciones de actor

- `ControladorSesion.IniciarAsync(string identificador, string clave)` autentica únicamente cuentas activas de Estudiante y Docente. La identidad y el rol provienen de la cuenta almacenada.
- `ControladorSesion.ObtenerUsuariosDemoAsync()` y `SeleccionarAsync(int idUsuario)` son internos y exclusivos del modo de pruebas.
- `AmbitoAcademico.ObtenerGruposAsync()` lanza `UnauthorizedAccessException` para cualquier rol distinto de `Estudiante` o `Docente`.

---

## 2. Casos de uso y escenarios por actor

### 2.1 Casos de uso originales implementados

| ID | Nombre | Actor principal | Controlador | Repositorio | Vista principal |
|---|---|---|---|---|---|
| CU-01 | Gestionar actividades académicas | Estudiante / Docente | `ControladorActividades` | `IRepositorioActividades` | `ModuloActividades`, `FrmActividad` |
| CU-02 | Gestionar notificaciones académicas | Estudiante / Docente | `ControladorNotificaciones` | `IRepositorioNotificaciones` | `ModuloNotificaciones`, `FrmNuevoAviso` |
| CU-03 | Revisar y validar respuestas | Docente | `ControladorEvaluaciones` | `IRepositorioEvaluaciones` | `ModuloValidacion` |
| CU-04 | Registrar hábitos de estudio | Estudiante | `ControladorHabitos` | `IRepositorioHabitos` | `ModuloHabitos` |
| CU-05 | Consultar historial académico | Estudiante | `ControladorHistorial` | `IRepositorioActividades`, `IRepositorioHabitos`, `IRepositorioEvaluaciones`, `IRepositorioCatalogo` | `ModuloHistorial` |

### 2.2 Ampliaciones propuestas (pendientes de confirmación docente, D-21)

| ID | Nombre | Actor principal | Controlador | Vista |
|---|---|---|---|---|
| CU-06 | Consultar materias académicas | Estudiante / Docente | `ControladorMaterias` | `ModuloMaterias` |
| CU-07 | Consultar calendario académico | Estudiante / Docente | `ControladorCalendario` | `ModuloCalendario` |
| CU-08 | Consultar estadísticas de estudio | Estudiante | `ControladorEstadisticas` | `ModuloEstadisticas` |

### 2.3 Caso de uso central de la defensa

- **CU-02.1 · Enviar un aviso académico**: Docente abre `ModuloNotificaciones`, pulsa *Nuevo aviso*, selecciona estudiantes de sus grupos en `FrmNuevoAviso`, completa título/mensaje/tipo y confirma. `ControladorNotificaciones.EnviarAsync` valida y persiste el aviso con destinatarios.
- **CU-02.2 · Consultar bandeja**: Estudiante abre `ModuloNotificaciones` y ve los avisos cuyo destinatario es él.
- **CU-02.3 · Marcar aviso como leído**: Estudiante selecciona un aviso disponible y pulsa *Marcar como leída*.

### 2.4 Escenarios detallados

#### Escenario E-01: Docente publica una actividad (CU-01)

1. El docente inicia sesión por credenciales (`ControladorSesion.IniciarAsync`).
2. Navega a `ModuloActividades` (`FrmPrincipal.NavegarAsync`).
3. Pulsa *Nueva actividad*; se abre `FrmActividad` con los grupos del docente (`ControladorActividades.ObtenerGruposAsync`).
4. Completa grupo, título, descripción, tipo y fecha de entrega.
5. `FrmActividad` invoca la función `guardar` que llama a `ControladorActividades.PublicarAsync`.
6. El controlador:
   - Verifica `Sesion.ExigirRol(Rol.Docente)`.
   - Obtiene el grupo con `AmbitoAcademico.ExigirGrupoAsync`.
   - Crea `ActividadAcademica` y la registra con `IRepositorioActividades.RegistrarAsync`, que crea un `SeguimientoActividad` Pendiente por estudiante.
7. La vista recarga la lista.

**Validaciones:** título vacío, título > 150, descripción > 1000, fecha de entrega anterior a publicación.
**Flujo alterno:** si el grupo no pertenece al docente, `UnauthorizedAccessException`.

#### Escenario E-02: Estudiante actualiza su seguimiento (CU-01)

1. El estudiante abre `ModuloActividades`.
2. Selecciona una actividad y un nuevo estado en `cmbMiEstado`.
3. Pulsa *Actualizar mi avance*.
4. `ModuloActividades` llama `ControladorActividades.CambiarMiEstadoAsync(idActividad, nuevoEstado)`.
5. El controlador:
   - Obtiene `Sesion.IdEstudianteActual`.
   - Verifica que la actividad pertenezca a un grupo del estudiante (`AmbitoAcademico.ExigirGrupoAsync`).
   - Recupera el seguimiento y llama a `SeguimientoActividad.CambiarEstado`.
   - Persiste con `IRepositorioActividades.ActualizarSeguimientoAsync`.

**Validaciones:** no se permite cambiar al mismo estado (`InvalidOperationException`); el estudiante solo ve actividades de sus grupos.

#### Escenario E-03: Docente envía un aviso (CU-02.1)

1. El docente abre `ModuloNotificaciones`.
2. Pulsa *Nuevo aviso*.
3. `ModuloNotificaciones.AbrirNuevoAvisoAsync` obtiene destinatarios con `ControladorNotificaciones.ObtenerDestinatariosAsync`.
4. Se abre `FrmNuevoAviso` con la lista filtrada a estudiantes de los grupos del docente.
5. El docente selecciona destinatarios, completa título, mensaje y tipo.
6. `FrmNuevoAviso.btnEnviar_Click` invoca `enviar(...)`.
7. `ControladorNotificaciones.EnviarAsync`:
   - Verifica `Sesion.ExigirRol(Rol.Docente)`.
   - Valida título, mensaje y destinatarios.
   - Obtiene destinatarios permitidos y comprueba que todos los ids estén en ese conjunto.
   - Crea `Notificacion` y llama a `IRepositorioNotificaciones.RegistrarEnvioAsync`.
8. La vista recarga enviadas.

**Validaciones:** título/mensaje vacíos, longitudes máximas, sin destinatarios, destinatario fuera de ámbito.

#### Escenario E-04: Estudiante marca aviso como leído (CU-02.3)

1. El estudiante abre `ModuloNotificaciones`.
2. Selecciona un aviso de `tablaBandeja`.
3. Pulsa *Marcar como leída*.
4. `ModuloNotificaciones.MarcarLeidaAsync` llama `ControladorNotificaciones.MarcarComoLeidaAsync(idAsignacion)`.
5. El controlador:
   - Obtiene `Sesion.IdEstudianteActual`.
   - Recupera la asignación con `IRepositorioNotificaciones.ObtenerAsignacionAsync`.
   - Verifica propiedad (`asignacion.IdEstudiante == idEstudiante`).
   - Llama a `NotificacionDestinatario.MarcarComoLeida(ahora)`.
   - Persiste con `IRepositorioNotificaciones.RegistrarLecturaAsync`.

**Validaciones:** no se puede marcar dos veces; no se puede marcar un aviso de otro estudiante.

#### Escenario E-05: Docente valida una respuesta (CU-03)

1. El docente abre `ModuloValidacion`.
2. `ModuloValidacion.CargarAsync` carga evaluaciones con `ControladorEvaluaciones.ObtenerEvaluacionesAsync`.
3. Selecciona una evaluación; se cargan respuestas con `ObtenerRespuestasAsync`.
4. Selecciona una respuesta, indica estado final, nota y observación.
5. Pulsa *Confirmar validación* (o *Modificar*).
6. `ControladorEvaluaciones.ValidarAsync`:
   - Verifica `Sesion.ExigirRol(Rol.Docente)`.
   - Recupera la respuesta y la evaluación; comprueba que la evaluación esté asignada al docente.
   - Crea `Calificacion` y llama a `Respuesta.RegistrarValidacion`.
   - Persiste con `IRepositorioEvaluaciones.GuardarValidacionAsync`.

**Validaciones:** nota 0–100, estado no puede ser `Pendiente`, no confirmar dos veces sin marcar *Modificar*, no modificar sin calificación previa.

#### Escenario E-06: Estudiante registra un hábito de estudio (CU-04)

1. El estudiante abre `ModuloHabitos`.
2. Selecciona materia, actividad de estudio opcional, fecha, hora inicio/fin, tema y modalidad.
3. Pulsa *Registrar*.
4. `ModuloHabitos` llama `ControladorHabitos.RegistrarAsync(...)`.
5. El controlador:
   - Verifica `Sesion.ExigirRol(Rol.Estudiante)` y obtiene `IdEstudianteActual`.
   - Comprueba que la materia pertenezca a un grupo del estudiante.
   - Si hay actividad, verifica que pertenezca a la materia.
   - Crea `HabitoEstudio`.
   - Verifica duplicados y solapamientos contra `ObtenerPorEstudianteAsync`.
   - Persiste con `IRepositorioHabitos.RegistrarAsync`.

**Validaciones:** fecha futura rechazada, hora fin posterior a inicio, tema vacío, modalidad no válida, materia no matriculada, duplicado, solapamiento, actividad de otra materia.

#### Escenario E-07: Estudiante consulta su historial (CU-05)

1. El estudiante abre `ModuloHistorial`.
2. Selecciona período y filtros opcionales.
3. `ModuloHistorial` llama `ControladorHistorial.ConsultarAsync(desde, hasta, idMateria?, estado?)`.
4. El controlador:
   - Verifica `Sesion.ExigirRol(Rol.Estudiante)`.
   - Valida el período (`ValidarPeriodo`).
   - Obtiene grupos del estudiante, actividades académicas, seguimientos, hábitos y respuestas calificadas.
   - Construye registros `RegistroHistorial` ordenados descendentemente.

**Validaciones:** período máximo 366 días, fecha inicial no posterior a final.

---

## 3. Requisitos funcionales

| ID | Descripción | Clases / métodos involucrados | Estado |
|---|---|---|---|
| RF-01 | El docente publica actividades en sus grupos. | `ActividadAcademica`, `ControladorActividades.PublicarAsync`, `IRepositorioActividades.RegistrarAsync` | Implementado |
| RF-02 | El docente actualiza actividades propias. | `ControladorActividades.ActualizarAsync` | Implementado |
| RF-03 | El estudiante consulta actividades de sus grupos y cambia su seguimiento. | `ControladorActividades.ObtenerActividadesAsync`, `CambiarMiEstadoAsync`, `SeguimientoActividad.CambiarEstado` | Implementado |
| RF-04 | El docente envía avisos a estudiantes de sus grupos. | `ControladorNotificaciones.EnviarAsync`, `Notificacion`, `NotificacionDestinatario` | Implementado |
| RF-05 | El estudiante consulta su bandeja y marca avisos como leídos. | `ControladorNotificaciones.ObtenerBandejaAsync`, `MarcarComoLeidaAsync` | Implementado |
| RF-06 | El docente valida respuestas de evaluaciones propias. | `ControladorEvaluaciones.ValidarAsync`, `Respuesta.RegistrarValidacion`, `Calificacion` | Implementado |
| RF-07 | El estudiante registra sesiones de estudio. | `ControladorHabitos.RegistrarAsync`, `HabitoEstudio` | Implementado |
| RF-08 | El estudiante consulta su historial académico. | `ControladorHistorial.ConsultarAsync` | Implementado |
| RF-09 | Consultas de materias, calendario y estadísticas. | `ControladorMaterias`, `ControladorCalendario`, `ControladorEstadisticas` | Propuesto (D-21) |
| Acceso D-41 | Inicio y cierre de sesión por credenciales. | `SesionDemostracion`, `ControladorSesion` | Implementado para Memoria y LocalDB |

### Requisitos no funcionales

| ID | Descripción | Evidencia |
|---|---|---|
| RNF-01 | Separación MVC. | Modelo no referencia `System.Windows.Forms` ni `Microsoft.Data.SqlClient`; pruebas estáticas en `CDC.Pruebas` |
| RNF-02 | Persistencia intercambiable. | `FabricaPersistencia`, `IRepositorio*`, modos `Memoria`/`LocalDb`/`AzureSql` |
| RNF-03 | Sin IA en el producto. | Sin referencias a IA; D-04, D-18 |
| RNF-04 | Sin credenciales en código. | `ConexionSql` lee `CDC_SQL_CONEXION` del entorno |
| RNF-05 | Diseño verde FISC. | `Estilos/Tema.cs` |
| RNF-06 | Interfaces editables en el Diseñador. | Todas las pantallas tienen `.Designer.cs` y `.resx` |
| RNF-07 | Errores técnicos no visibles. | `Mensajes`, `SesionDemostracion`, D-29 |

---

## 4. Modelo de dominio (`CDC.Modelo`)

### 4.1 Enumeraciones

```csharp
public enum Rol { Estudiante, Docente, Administrativo }
public enum TipoAviso { Aviso, Recordatorio, Entrega, Actividad }
public enum EstadoAviso { Pendiente, Disponible, Leida }
public enum EstadoSeguimiento { Pendiente, EnProgreso, Completada }
public enum TipoActividad { Tarea, Laboratorio, Proyecto, Examen, Lectura }
public enum EstadoRespuesta { Pendiente, Correcta, ParcialmenteCorrecta, Incorrecta }
public enum ModoPersistencia { Memoria, LocalDb, AzureSql }
```

`Rol.Administrativo` está retirado del uso activo.

### 4.2 Clases con atributos, tipos y visibilidad

#### `Usuario`

```csharp
public class Usuario
{
    private readonly int idUsuario;
    private readonly string nombre;
    private readonly string correo;
    private readonly Rol rol;
    private bool activo;

    public Usuario(int idUsuario, string nombre, string correo, Rol rol, bool activo = true)
    public int IdUsuario { get; }
    public string Nombre { get; }
    public string Correo { get; }
    public Rol Rol { get; }
    public bool Activo { get; }
    public void Desactivar();
    public override string ToString();
}
```

#### `Estudiante`

```csharp
public class Estudiante
{
    private readonly int idEstudiante;
    private readonly Usuario usuario;
    private readonly string codigoEstudiante;
    private readonly string carrera;

    public Estudiante(int idEstudiante, Usuario usuario, string codigoEstudiante, string carrera)
    public int IdEstudiante { get; }
    public int IdUsuario { get; }
    public string Nombre { get; }
    public string Correo { get; }
    public string CodigoEstudiante { get; }
    public string Carrera { get; }
    public bool Activo { get; }
    public override string ToString();
}
```

#### `Grupo`

```csharp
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
    public int IdGrupo { get; }
    public Materia Materia { get; }
    public string Codigo { get; }
    public string Periodo { get; }
    public int IdDocente { get; }
    public string Horario { get; }
    public IReadOnlyCollection<int> IdsEstudiantes { get; }
    public bool TieneMatriculado(int idEstudiante);
    public bool EstaAsignadoA(int idUsuarioDocente);
    public override string ToString();
}
```

#### `Materia`

```csharp
public class Materia
{
    private readonly int idMateria;
    private readonly string codigo;
    private readonly string nombre;
    private readonly int creditos;
    private bool activa;

    public Materia(int idMateria, string codigo, string nombre, int creditos, bool activa = true)
    public int IdMateria { get; }
    public string Codigo { get; }
    public string Nombre { get; }
    public int Creditos { get; }
    public bool Activa { get; }
    public void Desactivar();
    public override string ToString();
}
```

#### `ActividadAcademica`

```csharp
public class ActividadAcademica
{
    public const int LongitudMaximaTitulo = 150;
    public const int LongitudMaximaDescripcion = 1000;

    private int idActividad;
    private readonly int idGrupo;
    private readonly int idDocente;
    private string titulo = "";
    private string descripcion = "";
    private TipoActividad tipo;
    private DateTime fechaEntrega;
    private readonly DateTime fechaPublicacion;
    private DateTime fechaActualizacion;

    public ActividadAcademica(int idGrupo, int idDocente, string titulo, string descripcion,
                              TipoActividad tipo, DateTime fechaEntrega, DateTime fechaPublicacion)
    public int IdActividad { get; }
    public int IdGrupo { get; }
    public int IdDocente { get; }
    public string Titulo { get; }
    public string Descripcion { get; }
    public TipoActividad Tipo { get; }
    public DateTime FechaEntrega { get; }
    public DateTime FechaPublicacion { get; }
    public DateTime FechaActualizacion { get; }
    public void AsignarIdentificador(int id);
    public void Actualizar(string nuevoTitulo, string nuevaDescripcion, TipoActividad nuevoTipo,
                           DateTime nuevaFechaEntrega, DateTime ahora);
    public bool PerteneceA(int idUsuarioDocente);
    public bool EstaVencida(DateTime ahora);
}
```

#### `SeguimientoActividad`

```csharp
public class SeguimientoActividad
{
    private readonly int idActividad;
    private readonly int idEstudiante;
    private EstadoSeguimiento estado;
    private DateTime fechaActualizacion;

    public SeguimientoActividad(int idActividad, int idEstudiante, EstadoSeguimiento estado, DateTime fecha)
    public int IdActividad { get; }
    public int IdEstudiante { get; }
    public EstadoSeguimiento Estado { get; }
    public DateTime FechaActualizacion { get; }
    public void CambiarEstado(EstadoSeguimiento nuevoEstado, DateTime ahora);
}
```

#### `Notificacion`

```csharp
public class Notificacion
{
    public const int LongitudMaximaTitulo = 150;
    public const int LongitudMaximaMensaje = 1000;

    private int idNotificacion;
    private readonly int? idEmisor;
    private readonly string titulo;
    private readonly string mensaje;
    private readonly TipoAviso tipo;
    private readonly DateTime fechaCreacion;

    public Notificacion(int? idEmisor, string titulo, string mensaje, TipoAviso tipo, DateTime fechaCreacion)
    public int IdNotificacion { get; }
    public int? IdEmisor { get; }
    public string Titulo { get; }
    public string Mensaje { get; }
    public TipoAviso Tipo { get; }
    public DateTime FechaCreacion { get; }
    public void AsignarIdentificador(int id);
}
```

#### `NotificacionDestinatario`

```csharp
public class NotificacionDestinatario
{
    private int idNotificacionDestinatario;
    private readonly Notificacion notificacion;
    private readonly int idEstudiante;
    private EstadoAviso estado;
    private DateTime? fechaDisponibilidad;
    private DateTime? fechaLectura;

    public NotificacionDestinatario(int idNotificacionDestinatario, Notificacion notificacion, int idEstudiante,
                                    EstadoAviso estado, DateTime? fechaDisponibilidad, DateTime? fechaLectura)
    public static NotificacionDestinatario CrearDisponible(Notificacion notificacion, int idEstudiante, DateTime ahora);
    public int IdNotificacionDestinatario { get; }
    public Notificacion Notificacion { get; }
    public int IdEstudiante { get; }
    public EstadoAviso Estado { get; }
    public DateTime? FechaDisponibilidad { get; }
    public DateTime? FechaLectura { get; }
    public bool EstaLeida { get; }
    public void AsignarIdentificador(int id);
    public void MarcarComoLeida(DateTime ahora);
}
```

#### `Evaluacion`

```csharp
public class Evaluacion
{
    private readonly int idEvaluacion;
    private readonly int idDocente;
    private readonly int idGrupo;
    private readonly string titulo;
    private readonly string pregunta;
    private readonly string criterioReferencia;

    public Evaluacion(int idEvaluacion, int idDocente, int idGrupo, string titulo, string pregunta,
                      string criterioReferencia)
    public int IdEvaluacion { get; }
    public int IdDocente { get; }
    public int IdGrupo { get; }
    public string Titulo { get; }
    public string Pregunta { get; }
    public string CriterioReferencia { get; }
    public bool EstaAsignadaA(int idUsuarioDocente);
    public override string ToString();
}
```

#### `Respuesta`

```csharp
public class Respuesta
{
    private readonly int idRespuesta;
    private readonly int idEvaluacion;
    private readonly int idEstudiante;
    private readonly string nombreEstudiante;
    private readonly string contenido;
    private readonly DateTime fechaEnvio;
    private EstadoRespuesta estado;
    private Calificacion? calificacion;

    public Respuesta(int idRespuesta, int idEvaluacion, int idEstudiante, string nombreEstudiante,
                     string contenido, DateTime fechaEnvio, EstadoRespuesta estado = EstadoRespuesta.Pendiente,
                     Calificacion? calificacion = null)
    public int IdRespuesta { get; }
    public int IdEvaluacion { get; }
    public int IdEstudiante { get; }
    public string NombreEstudiante { get; }
    public string Contenido { get; }
    public DateTime FechaEnvio { get; }
    public EstadoRespuesta Estado { get; }
    public Calificacion? Calificacion { get; }
    public bool EstaCalificada { get; }
    public void RegistrarValidacion(EstadoRespuesta estadoFinal, Calificacion nuevaCalificacion, bool modificar);
}
```

#### `Calificacion`

```csharp
public class Calificacion
{
    public const int LongitudMaximaObservacion = 500;

    private readonly decimal nota;
    private readonly string observacion;
    private readonly DateTime fechaRegistro;

    public Calificacion(decimal nota, string observacion, DateTime fechaRegistro)
    public decimal Nota { get; }
    public string Observacion { get; }
    public DateTime FechaRegistro { get; }
}
```

#### `HabitoEstudio`

```csharp
public class HabitoEstudio
{
    public const int LongitudMaximaTema = 500;
    public static readonly IReadOnlyList<string> Modalidades = ["Presencial", "Virtual", "Autodidacta", "Híbrida"];

    private int idHabito;
    private readonly int idEstudiante;
    private readonly int idMateria;
    private readonly int? idActividad;
    private readonly DateTime fechaEstudio;
    private readonly TimeSpan horaInicio;
    private readonly TimeSpan horaFin;
    private readonly string temaEstudiado;
    private readonly string modalidad;
    private readonly int duracionMinutos;

    public HabitoEstudio(int idEstudiante, int idMateria, int? idActividad, DateTime fechaEstudio,
                         TimeSpan horaInicio, TimeSpan horaFin, string temaEstudiado, string modalidad,
                         DateTime hoy)
    public int IdHabito { get; }
    public int IdEstudiante { get; }
    public int IdMateria { get; }
    public int? IdActividad { get; }
    public DateTime FechaEstudio { get; }
    public TimeSpan HoraInicio { get; }
    public TimeSpan HoraFin { get; }
    public string TemaEstudiado { get; }
    public string Modalidad { get; }
    public int DuracionMinutos { get; }
    public decimal Horas { get; }
    public void AsignarIdentificador(int id);
    public bool EsMismaSesion(HabitoEstudio otro);
    public bool SeSolapaCon(HabitoEstudio otro);
    public static bool ValidarHorario(TimeSpan inicio, TimeSpan fin);
    public static int CalcularDuracion(TimeSpan inicio, TimeSpan fin);
}
```

#### `ActividadEstudio`

```csharp
public class ActividadEstudio
{
    private readonly int idActividad;
    private readonly int idMateria;
    private readonly string nombre;

    public ActividadEstudio(int idActividad, int idMateria, string nombre)
    public int IdActividad { get; }
    public int IdMateria { get; }
    public string Nombre { get; }
    public bool PerteneceA(int idMateriaConsultada);
    public override string ToString();
}
```

#### `SesionDemostracion`

```csharp
public class SesionDemostracion
{
    private Usuario? usuario;
    private Estudiante? perfilEstudiante;

    public event EventHandler? Cambio;
    public bool HayUsuario { get; }
    public Usuario Usuario { get; }
    public Rol Rol { get; }
    public Estudiante? PerfilEstudiante { get; }

    internal void Establecer(Usuario nuevoUsuario, Estudiante? perfil);
    public void Cerrar();
    public void ExigirRol(params Rol[] permitidos);
    public int IdEstudianteActual { get; }
}
```

### 4.3 Relaciones del modelo con multiplicidades

| Asociación | Multiplicidad | Justificación |
|---|---|---|
| `Usuario` → `Estudiante` | 1..1 para estudiantes | `Estudiante` recibe un `Usuario` con `Rol.Estudiante` en su constructor; `Estudiante.IdUsuario` deriva de él. |
| `Grupo` → `Materia` | 1..1 | Cada `Grupo` se construye con una instancia de `Materia`. |
| `Grupo` → `Usuario` (docente) | 1..1 por `idDocente` | `Grupo` almacena `idDocente`; `EstaAsignadoA` compara con `Usuario.IdUsuario`. |
| `Grupo` → `Estudiante` | 0..* | `Grupo.idsEstudiantes` es un `FrozenSet<int>` con los IDs de estudiantes matriculados. |
| `ActividadAcademica` → `Grupo` | 1..1 por `idGrupo` | La actividad se publica en un único grupo. |
| `ActividadAcademica` → `Usuario` (docente) | 1..1 por `idDocente` | `PerteneceA` valida la propiedad. |
| `SeguimientoActividad` → `ActividadAcademica` + `Estudiante` | 1..1 cada uno | Clave compuesta `(idActividad, idEstudiante)` en SQL y lógica en memoria. |
| `Notificacion` → `Usuario` (emisor) | 0..1 por `idEmisor` | `IdEmisor` es nullable para avisos históricos. |
| `NotificacionDestinatario` → `Notificacion` | 1..1 | Contiene la instancia `Notificacion`. |
| `NotificacionDestinatario` → `Estudiante` | 1..1 por `idEstudiante` | Identifica al destinatario. |
| `Evaluacion` → `Usuario` (docente) | 1..1 por `idDocente` | `EstaAsignadaA` valida propiedad. |
| `Evaluacion` → `Grupo` | 0..1 por `idGrupo` | `idGrupo` es `int` (no nullable en modelo, aunque SQL lo permite). |
| `Respuesta` → `Evaluacion` | 1..1 por `idEvaluacion` | Cada respuesta pertenece a una evaluación. |
| `Respuesta` → `Estudiante` | 1..1 por `idEstudiante` | El estudiante que respondió. |
| `Respuesta` → `Calificacion` | 0..1 | `Calificacion` es nullable; se crea al validar. |
| `HabitoEstudio` → `Estudiante` | 1..1 por `idEstudiante` | Solo el estudiante registra su sesión. |
| `HabitoEstudio` → `Materia` | 1..1 por `idMateria` | La sesión corresponde a una materia. |
| `HabitoEstudio` → `ActividadEstudio` | 0..1 por `idActividad` | Actividad opcional; si existe, la FK compuesta en SQL exige que pertenezca a la misma materia. |
| `ActividadEstudio` → `Materia` | 1..1 por `idMateria` | Cada actividad de estudio pertenece a una materia. |

---

## 5. Controladores (`CDC.Controlador`)

### 5.1 Controladores principales

#### `AmbitoAcademico`

```csharp
public class AmbitoAcademico(IRepositorioCatalogo catalogo, SesionDemostracion sesion)
{
    public SesionDemostracion Sesion { get; }
    public async Task<IReadOnlyList<Grupo>> ObtenerGruposAsync();
    public async Task<Grupo> ExigirGrupoAsync(int idGrupo);
}
```

- `ObtenerGruposAsync`:
  - `Rol.Estudiante`: grupos donde `TieneMatriculado(IdEstudianteActual)`.
  - `Rol.Docente`: grupos donde `EstaAsignadoA(Usuario.IdUsuario)`.
  - Otro rol: `UnauthorizedAccessException`.

#### `ControladorSesion`

```csharp
internal ControladorSesion(IRepositorioCatalogo catalogo, SesionDemostracion sesion);
internal ControladorSesion(IRepositorioCatalogo catalogo, SesionDemostracion sesion,
    IRepositorioAcceso? acceso, TimeProvider reloj, bool permitirSeleccionDemo, bool demostracionLocal = false);
public SesionDemostracion Sesion { get; }
public int LongitudMinimaClave { get; }
public int LongitudMaximaClave { get; }
public bool EsClaveValida(string clave);
public Task<bool> IniciarAsync(string identificador, string clave);
public Task<bool> RegistrarEstudianteAsync(string correo, string invitacion, string clave);
public Task CerrarAsync();
internal Task<bool> ProvisionarAsync(string correo, string secreto, bool invitacion);
internal Task<IReadOnlyList<Usuario>> ObtenerUsuariosDemoAsync();
internal Task SeleccionarAsync(int idUsuario);
```

Los colaboradores `catalogo`, `sesion`, `acceso`, `reloj`, `permitirSeleccionDemo` `demostracionLocal` y `operaciones` son campos privados. La selección directa funciona únicamente en contenedores de prueba. El registro requiere una invitación individual que habilita un perfil de Estudiante existente. Los permisos de grupo se conservan en las matrículas previas.

#### `ControladorActividades`

```csharp
public class ControladorActividades(AmbitoAcademico ambito, IRepositorioActividades repositorio,
                                     IRepositorioCatalogo catalogo, TimeProvider reloj)
{
    public async Task<IReadOnlyList<Grupo>> ObtenerGruposAsync();
    public async Task<IReadOnlyList<FilaActividad>> ObtenerActividadesAsync(int? idGrupo = null);
    public async Task<int> PublicarAsync(int idGrupo, string titulo, string descripcion,
                                          TipoActividad tipo, DateTime fechaEntrega);
    public async Task ActualizarAsync(int idActividad, string titulo, string descripcion,
                                       TipoActividad tipo, DateTime fechaEntrega);
    public async Task<IReadOnlyList<FilaSeguimiento>> ObtenerSeguimientoAsync(int idActividad);
    public async Task CambiarMiEstadoAsync(int idActividad, EstadoSeguimiento nuevoEstado);
}
```

#### `ControladorNotificaciones`

```csharp
public class ControladorNotificaciones(AmbitoAcademico ambito, IRepositorioNotificaciones repositorio,
                                        IRepositorioCatalogo catalogo, TimeProvider reloj)
{
    public async Task<IReadOnlyList<FilaAviso>> ObtenerBandejaAsync();
    public async Task MarcarComoLeidaAsync(int idAsignacion);
    public async Task<IReadOnlyList<Estudiante>> ObtenerDestinatariosAsync();
    public async Task<int> EnviarAsync(string titulo, string mensaje, TipoAviso tipo,
                                        IReadOnlyCollection<int> idsEstudiantes);
    public async Task<IReadOnlyList<ResumenEnvio>> ObtenerEnviadasAsync();
}
```

- `ObtenerBandejaAsync` usa `Sesion.IdEstudianteActual`.
- `EnviarAsync` exige `Rol.Docente`; filtra destinatarios por grupos del docente.

#### `ControladorEvaluaciones`

```csharp
public class ControladorEvaluaciones(IRepositorioEvaluaciones repositorio, SesionDemostracion sesion,
                                      TimeProvider reloj)
{
    public static IReadOnlyList<EstadoRespuesta> EstadosFinales { get; }
    public async Task<IReadOnlyList<Evaluacion>> ObtenerEvaluacionesAsync();
    public async Task<IReadOnlyList<Respuesta>> ObtenerRespuestasAsync(int idEvaluacion);
    public async Task ValidarAsync(int idRespuesta, EstadoRespuesta estadoFinal, decimal nota,
                                    string observacion, bool modificar);
}
```

#### `ControladorHabitos`

```csharp
public class ControladorHabitos(AmbitoAcademico ambito, IRepositorioHabitos repositorio,
                                 IRepositorioCatalogo catalogo, TimeProvider reloj)
{
    public IReadOnlyList<string> Modalidades { get; }
    public static int CalcularDuracion(TimeSpan inicio, TimeSpan fin);
    public async Task<IReadOnlyList<Materia>> ObtenerMateriasAsync();
    public async Task<IReadOnlyList<ActividadEstudio>> ObtenerActividadesAsync(int idMateria);
    public async Task<int> RegistrarAsync(int idMateria, int? idActividad, DateTime fecha,
                                           TimeSpan inicio, TimeSpan fin, string tema, string modalidad);
    public async Task<IReadOnlyList<FilaHabito>> ObtenerHistorialAsync();
}
```

#### `ControladorHistorial`

```csharp
public class ControladorHistorial(AmbitoAcademico ambito, IRepositorioActividades actividades,
                                    IRepositorioHabitos habitos, IRepositorioEvaluaciones evaluaciones,
                                    IRepositorioCatalogo catalogo)
{
    public const int DiasMaximosPeriodo = 366;
    public static void ValidarPeriodo(DateTime desde, DateTime hasta);
    public async Task<IReadOnlyList<Materia>> ObtenerMateriasAsync();
    public async Task<IReadOnlyList<RegistroHistorial>> ConsultarAsync(DateTime desde, DateTime hasta,
                                                                       int? idMateria = null,
                                                                       EstadoSeguimiento? estado = null);
}
```

#### `ControladorInicio`

```csharp
public class ControladorInicio(AmbitoAcademico ambito, ControladorActividades actividades,
                                IRepositorioNotificaciones notificaciones, IRepositorioHabitos habitos,
                                IRepositorioEvaluaciones evaluaciones, TimeProvider reloj)
{
    public async Task<ResumenInicio> ObtenerResumenAsync();
}
```

- Caso `Rol.Estudiante`: devuelve actividades pendientes, avisos sin leer, minutos de estudio de la última semana y próximas actividades.
- Caso `Rol.Docente`: devuelve actividades vigentes, respuestas por validar, avisos enviados y próximas actividades.
- Cualquier otro rol: lanza `UnauthorizedAccessException` (D-39).

#### Controladores de ampliaciones

Los tres controladores de ampliación se declaran en el mismo archivo fuente `Controlador/ControladoresAmpliacion.cs` y están marcados como propuestas (D-21).

```csharp
// Archivo: CDC.Controlador.ControladoresAmpliacion.cs
public class ControladorMaterias(AmbitoAcademico ambito, IRepositorioCatalogo catalogo)
{
    public async Task<IReadOnlyList<FilaMateria>> ObtenerMateriasAsync();
}

public class ControladorCalendario(AmbitoAcademico ambito, IRepositorioActividades actividades)
{
    public async Task<IReadOnlyList<EventoCalendario>> ObtenerEventosAsync(int anio, int mes);
}

public class ControladorEstadisticas(AmbitoAcademico ambito, IRepositorioHabitos habitos,
                                      IRepositorioCatalogo catalogo)
{
    public async Task<ResumenEstadisticas> ObtenerResumenAsync(DateTime desde, DateTime hasta);
}
```

### 5.2 Registros de proyección (DTOs de lectura)

```csharp
public sealed record FilaActividad(int IdActividad, int IdGrupo, string Materia, string Grupo, string Titulo,
                                    string Descripcion, TipoActividad Tipo, DateTime FechaEntrega,
                                    string Estado, bool Vencida, bool EsPropia);
public sealed record FilaSeguimiento(string Estudiante, string Codigo, string Estado, DateTime Actualizado);
public sealed record FilaAviso(int IdAsignacion, string Titulo, string Mensaje, TipoAviso Tipo,
                                DateTime Fecha, string Estado, bool Leida);
public sealed record FilaHabito(int IdHabito, DateTime Fecha, string Materia, string Actividad, string Horario,
                                 int Minutos, string Tema, string Modalidad);
public sealed record FilaMateria(string Codigo, string Materia, int Creditos, string Grupo, string Periodo,
                                  string Docente, string Horario, int Estudiantes);
public sealed record EventoCalendario(DateTime Fecha, string Materia, string Titulo, TipoActividad Tipo);
public sealed record EstadisticaMateria(string Materia, int Sesiones, int Minutos);
public sealed record ResumenEstadisticas(int Sesiones, int MinutosTotales, decimal PromedioMinutos,
                                          string MateriaPrincipal, string ModalidadFrecuente,
                                          IReadOnlyList<EstadisticaMateria> PorMateria);
public sealed record ResumenInicio(int ActividadesPendientes, int AvisosSinLeer, int MinutosSemana,
                                    int RespuestasPorValidar, int AvisosEnviados,
                                    IReadOnlyList<FilaActividad> Proximas);
public sealed record RegistroHistorial(DateTime Fecha, string Tipo, string Materia, string Descripcion, string Estado);
```

---

## 6. Vista (`CDC.Vista`)

### 6.1 Formularios (`Form`)

| Clase | Constructor de producción | Responsabilidad |
|---|---|---|
| `FrmPrincipal` | `FrmPrincipal(ContenedorAplicacion app)` | Ventana principal; crea botones de menú según `DefinicionModulo.Roles`; navega entre módulos. |
| `FrmInicioSesion` | `FrmInicioSesion()`, `FrmInicioSesion(ControladorSesion controlador, string persistencia)` | Entrada normal. Autentica y abre el registro. |
| `FrmRegistroEstudiante` | `FrmRegistroEstudiante()`, `FrmRegistroEstudiante(ControladorSesion controlador)` | Activa un perfil estudiantil mediante invitación. |
| `FrmSeleccionUsuario` | `FrmSeleccionUsuario(ControladorSesion controlador, string persistencia = "")` | Interfaz histórica retenida para pruebas, separada del flujo normal. |
| `FrmActividad` | `FrmActividad(IReadOnlyList<Grupo> grupos, ActividadAcademica? existente, DateTime hoy, Func<...> guardar)` | Diálogo para publicar/editar actividad. |
| `FrmNuevoAviso` | `FrmNuevoAviso(IReadOnlyList<Estudiante> destinatarios, string ambito, Func<...> enviar)` | Diálogo para enviar aviso. |

### 6.2 Módulos (`UserControl` heredados de `ModuloBase`)

| Clase | Actor | Método principal | Responsabilidad |
|---|---|---|---|
| `ModuloInicio` | Ambos | `CargarAsync()` | Indicadores del panel de inicio. |
| `ModuloActividades` | Estudiante / Docente | `CargarAsync()` | Lista actividades; docente publica/edita/ve seguimiento; estudiante cambia avance. |
| `ModuloNotificaciones` | Estudiante / Docente | `CargarAsync()` | Bandeja del estudiante; enviadas del docente; abre `FrmNuevoAviso`. |
| `ModuloValidacion` | Docente | `CargarAsync()` | Evaluaciones y respuestas; validación manual. |
| `ModuloHabitos` | Estudiante | `CargarAsync()` | Registro e historial de hábitos. |
| `ModuloHistorial` | Estudiante | `CargarAsync()` | Consulta de historial académico. |
| `ModuloMaterias` | Estudiante / Docente | `CargarAsync()` | Ampliación CU-06. |
| `ModuloCalendario` | Estudiante / Docente | `CargarAsync()` | Ampliación CU-07. |
| `ModuloEstadisticas` | Estudiante | `CargarAsync()` | Ampliación CU-08. |

### 6.3 Clases auxiliares de vista

```csharp
public partial class ModuloBase : UserControl
{
    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public bool EsAmpliacion { get; set; }
    protected Panel Contenido { get; }
    public virtual Task CargarAsync();
}

public sealed record DefinicionModulo(string Clave, string Texto, string Icono, Rol[] Roles, bool Ampliacion,
                                       Func<ModuloBase> Crear);
```

Controles propios en `CDC.Estilos.Controles`: `BotonMenu`, `EncabezadoInstitucional`, `Tarjeta`, `TarjetaIndicador`, `Insignia`, `EstadoVacio`, `GraficoBarras`.

---

## 7. Datos (`CDC.Datos`)

### 7.1 Contratos de repositorio

```csharp
public interface IRepositorioCatalogo
{
    Task<IReadOnlyList<Usuario>> ObtenerUsuariosAsync();
    Task<Usuario?> ObtenerUsuarioAsync(int idUsuario);
    Task<IReadOnlyList<Estudiante>> ObtenerEstudiantesAsync();
    Task<Estudiante?> ObtenerEstudiantePorUsuarioAsync(int idUsuario);
    Task<IReadOnlyList<Materia>> ObtenerMateriasAsync();
    Task<IReadOnlyList<Grupo>> ObtenerGruposAsync();
    Task<IReadOnlyList<ActividadEstudio>> ObtenerActividadesEstudioAsync(int idMateria);
}

public interface IRepositorioActividades
{
    Task<IReadOnlyList<ActividadAcademica>> ObtenerPorGruposAsync(IReadOnlyCollection<int> idsGrupos);
    Task<ActividadAcademica?> ObtenerAsync(int idActividad);
    Task<int> RegistrarAsync(ActividadAcademica actividad, IReadOnlyCollection<int> idsEstudiantes);
    Task ActualizarAsync(ActividadAcademica actividad);
    Task<IReadOnlyList<SeguimientoActividad>> ObtenerSeguimientosAsync(int idActividad);
    Task<IReadOnlyList<SeguimientoActividad>> ObtenerSeguimientosEstudianteAsync(int idEstudiante);
    Task ActualizarSeguimientoAsync(SeguimientoActividad seguimiento);
}

public interface IRepositorioNotificaciones
{
    Task<IReadOnlyList<NotificacionDestinatario>> ObtenerBandejaAsync(int idEstudiante);
    Task<NotificacionDestinatario?> ObtenerAsignacionAsync(int idNotificacionDestinatario);
    Task RegistrarLecturaAsync(NotificacionDestinatario asignacion);
    Task<int> RegistrarEnvioAsync(Notificacion notificacion, IReadOnlyCollection<int> idsEstudiantes, DateTime ahora);
    Task<IReadOnlyList<ResumenEnvio>> ObtenerEnviadasAsync(int idEmisor);
}

public interface IRepositorioEvaluaciones
{
    Task<IReadOnlyList<Evaluacion>> ObtenerPorDocenteAsync(int idDocente);
    Task<Evaluacion?> ObtenerAsync(int idEvaluacion);
    Task<IReadOnlyList<Respuesta>> ObtenerRespuestasAsync(int idEvaluacion);
    Task<Respuesta?> ObtenerRespuestaAsync(int idRespuesta);
    Task<IReadOnlyList<Respuesta>> ObtenerRespuestasEstudianteAsync(int idEstudiante);
    Task GuardarValidacionAsync(Respuesta respuesta);
}

public interface IRepositorioHabitos
{
    Task<IReadOnlyList<HabitoEstudio>> ObtenerPorEstudianteAsync(int idEstudiante);
    Task<int> RegistrarAsync(HabitoEstudio habito);
}
```

### 7.2 Implementaciones

| Contrato | Demo | SQL |
|---|---|---|
| `IRepositorioCatalogo` | `RepositorioCatalogoDemo` | `RepositorioCatalogoSql` |
| `IRepositorioActividades` | `RepositorioActividadesDemo` | `RepositorioActividadesSql` |
| `IRepositorioNotificaciones` | `RepositorioNotificacionesDemo` | `RepositorioNotificacionesSql` |
| `IRepositorioEvaluaciones` | `RepositorioEvaluacionesDemo` | `RepositorioEvaluacionesSql` |
| `IRepositorioHabitos` | `RepositorioHabitosDemo` | `RepositorioHabitosSql` |

### 7.3 Configuración y fábrica

```csharp
public sealed class ConfiguracionPersistencia(ModoPersistencia modo, string baseLocal = "CDC_Demo_Local")
{
    public const string Archivo = "cdc.config.json";
    public const string VariableModo = "CDC_PERSISTENCIA";
    public ModoPersistencia Modo { get; }
    public string BaseLocal { get; }
    public static ConfiguracionPersistencia Cargar(string carpeta);
}

public static class FabricaPersistencia
{
    public static FuentesDatos Memoria(DateTime hoy, string? motivo = null);
    public static FuentesDatos Sql(ConexionSql conexion, ModoPersistencia modo, string descripcion);
    public static async Task<FuentesDatos> CrearAsync(ConfiguracionPersistencia cfg, DateTime hoy);
}

public sealed record FuentesDatos(IRepositorioCatalogo Catalogo, IRepositorioActividades Actividades,
                                   IRepositorioNotificaciones Notificaciones, IRepositorioEvaluaciones Evaluaciones,
                                   IRepositorioHabitos Habitos, ModoPersistencia Modo, string Descripcion);
```

### 7.4 Conexiones SQL

```csharp
public sealed class ConexionSql
{
    public const string ServidorLocal = @"(localdb)\MSSQLLocalDB";
    public const string VariableAzure = "CDC_SQL_CONEXION";
    public string Servidor { get; }
    public string BaseDatos { get; }
    public bool EsLocal { get; }
    public static ConexionSql LocalDb(string baseDatos);
    public static bool AzureConfigurada { get; }
    public static ConexionSql DesdeVariableAzure();
    public SqlConnection Crear();
}
```

---

## 8. Persistencia: tablas y relaciones

### 8.1 Tablas del esquema LocalDB

El script `01_Esquema_Base_Local.sql` crea las tablas compartidas y de CU-02. El script `10_DDL_Aditivo.sql` añade las tablas de CU-01, CU-03 y CU-04.

| Tabla | Propósito | Clave primaria | Claves foráneas principales |
|---|---|---|---|
| `dbo.Usuario` | Cuentas de usuario | `idUsuario` | — |
| `dbo.Estudiante` | Perfil de estudiante | `idEstudiante` | `idUsuario` → `Usuario` |
| `dbo.Notificacion` | Avisos académicos | `idNotificacion` | `idEmisor` → `Usuario` (nullable) |
| `dbo.NotificacionDestinatario` | Estado por destinatario | `idNotificacionDestinatario` | `idNotificacion`, `idEstudiante` |
| `dbo.Materia` | Catálogo de materias | `idMateria` | — |
| `dbo.ActividadEstudio` | Actividades de estudio por materia | `idActividad` | `idMateria` |
| `dbo.Grupo` | Grupos de materia | `idGrupo` | `idMateria`, `idDocente` → `Usuario` |
| `dbo.Matricula` | Matrícula vigente | `(idEstudiante, idGrupo)` | `idEstudiante`, `idGrupo` |
| `dbo.ActividadAcademica` | Actividades publicadas por docentes | `idActividad` | `idGrupo`, `idDocente` |
| `dbo.SeguimientoActividad` | Avance individual | `(idActividad, idEstudiante)` | `idActividad`, `idEstudiante` |
| `dbo.Evaluacion` | Evaluaciones de docentes | `idEvaluacion` | `idDocente`, `idGrupo` |
| `dbo.Respuesta` | Respuestas de estudiantes | `idRespuesta` | `idEvaluacion`, `idEstudiante` |
| `dbo.Calificacion` | Nota de respuesta | `idRespuesta` | `idRespuesta` → `Respuesta` |
| `dbo.HabitoEstudio` | Sesiones de estudio | `idHabito` | `idEstudiante`, `idMateria`, `(idActividad, idMateria)` |

### 8.2 Restricciones relevantes

- `CK_Usuario_Rol`: permite `Estudiante`, `Docente`, `Administrativo` (conservado por compatibilidad).
- `CK_Notificacion_Tipo`, `CK_Notificacion_Titulo`, `CK_Notificacion_Mensaje`.
- `CK_ND_Estado`, `CK_ND_Fechas`.
- `CK_ActividadAcademica_Titulo`, `CK_ActividadAcademica_Tipo`, `CK_ActividadAcademica_Fechas`.
- `CK_Seguimiento_Estado`.
- `CK_Respuesta_Estado`.
- `CK_Calificacion_Nota`.
- `CK_Habito_Horario`, `CK_Habito_Duracion`, `CK_Habito_Tema`, `CK_Habito_Modalidad`.
- `UX_Habito_Sesion`: unicidad natural de sesión.

### 8.3 Notas sobre datos históricos

- `dbo.Usuario` puede contener registros con `rol = N'Administrativo'` en bases creadas antes de D-39. La autenticación y la selección interna de pruebas los rechazan.
- `dbo.Notificacion.idEmisor` admite `NULL` para avisos históricos sin emisor registrado.
- La columna `idSolicitud` fue añadida aditivamente para envíos nuevos; los registros históricos la tienen `NULL`.

---

## 9. Composición y punto de entrada

### 9.1 `ContenedorAplicacion`

```csharp
public sealed class ContenedorAplicacion
{
    public ContenedorAplicacion(TimeProvider? reloj = null);
    public ContenedorAplicacion(FuentesDatos fuentes, TimeProvider? reloj = null);

    public TimeProvider Reloj { get; }
    public FuentesDatos Fuentes { get; }
    public string DescripcionPersistencia { get; }
    public SesionDemostracion Sesion { get; }
    public ControladorSesion ControladorSesion { get; }
    public ControladorInicio Inicio { get; }
    public ControladorActividades Actividades { get; }
    public ControladorNotificaciones Notificaciones { get; }
    public ControladorEvaluaciones Evaluaciones { get; }
    public ControladorHabitos Habitos { get; }
    public ControladorHistorial Historial { get; }
    public ControladorMaterias Materias { get; }
    public ControladorCalendario Calendario { get; }
    public ControladorEstadisticas Estadisticas { get; }
    public DateTime Hoy { get; }
}
```

### 9.2 `Program`

```csharp
internal static class Program
{
    [STAThread]
    static void Main(string[] args);
}
```

Flujo:
1. Lee `cdc.config.json` y variable `CDC_PERSISTENCIA`.
2. Crea `FuentesDatos` con `FabricaPersistencia.CrearAsync`.
3. Crea `ContenedorAplicacion`.
4. Abre `FrmInicioSesion`. Cuando las credenciales son válidas abre `FrmPrincipal` con el rol almacenado. Cerrar sesión invalida ese contexto y vuelve al formulario de acceso.

---

## 10. Dependencias entre paquetes y componentes

### 10.1 Espacios de nombres

```
CDC
├── CDC.Modelo          (sin dependencias de WinForms ni SQL)
├── CDC.Controlador     → CDC.Modelo, CDC.Datos.Contratos
├── CDC.Datos
│   ├── CDC.Datos.Contratos  → CDC.Modelo
│   ├── CDC.Datos.Demo       → CDC.Modelo, CDC.Datos.Contratos
│   ├── CDC.Datos.Sql        → CDC.Modelo, CDC.Datos.Contratos, Microsoft.Data.SqlClient
│   └── ConfiguracionPersistencia, FabricaPersistencia
├── CDC.Vista           → CDC.Modelo, CDC.Controlador, CDC.Estilos
├── CDC.Estilos         → System.Windows.Forms, System.Drawing
└── CDC.Pruebas         → CDC, CDC.Modelo, CDC.Controlador, CDC.Datos.Demo, CDC.Datos.Sql
```

### 10.2 Reglas de dependencia

- `CDC.Modelo` no depende de `CDC.Vista`, `CDC.Controlador`, `CDC.Datos` ni `System.Windows.Forms`.
- `CDC.Controlador` no depende de `CDC.Vista` ni de `System.Windows.Forms`.
- `CDC.Vista` no depende directamente de `CDC.Datos` ni de `Microsoft.Data.SqlClient`; recibe controladores desde `ContenedorAplicacion`.
- `ContenedorAplicacion` es el único punto que conoce la persistencia concreta.

### 10.3 Componentes de despliegue

| Componente | Tecnología | Ubicación |
|---|---|---|
| Aplicación WinForms | .NET 10, C#, Windows Forms | `CDC/CDC.csproj` |
| Pruebas automatizadas | .NET 10, MSTest (sin paquetes externos) | `CDC.Pruebas/CDC.Pruebas.csproj` |
| Persistencia LocalDB | SQL Server LocalDB `(localdb)\MSSQLLocalDB` | Base `CDC_Demo_Local` |
| Persistencia Azure SQL | SQL Server Azure (preparado, no conectado) | Bases `CDC_DB` / `CDC_DB_Pruebas` |
| Generador de documentación | .NET 10, OOXML propio, reflexión | `herramientas/CDC.Documentacion` |

---

## 11. Patrones de diseño efectivamente implementados

| Patrón | Evidencia en el código |
|---|---|
| **MVC (Modelo-Vista-Controlador)** | Espacios de nombres separados; modelo sin referencias a vista ni SQL; controlador sin referencias a WinForms. |
| **Repositorio** | Interfaces `IRepositorio*` con implementaciones `Demo` y `Sql`. |
| **Fábrica** | `FabricaPersistencia` decide qué implementación crear según `ModoPersistencia`. |
| **Inyección de dependencias manual** | `ContenedorAplicacion` recibe `FuentesDatos` e inyecta repositorios en controladores. |
| **Estrategia** | Modos de persistencia intercambiables (`Memoria`, `LocalDb`, `AzureSql`) sin cambiar controladores ni vistas. |
| **Template Method / Base común** | `ModuloBase` define estructura común para módulos del menú. |
| **DTO / Proyección de lectura** | Records `Fila*` transportan datos de controlador a vista sin exponer el modelo completo. |
| **Singleton de configuración** | `ConfiguracionPersistencia.Cargar` lee un único archivo `cdc.config.json`. |

---

## 12. Matriz de permisos por actor

| Operación | Estudiante | Docente | Administrativo |
|---|---|---|---|
| Ver inicio | Sí | Sí | Retirado |
| Ver actividades (CU-01) | Sí (solo sus grupos) | Sí (publicar/actualizar propias) | Retirado |
| Enviar avisos (CU-02.1) | No | Sí (sus grupos) | Retirado |
| Consultar bandeja (CU-02.2) | Sí | No aplica | Retirado |
| Validar respuestas (CU-03) | No | Sí (evaluaciones propias) | Retirado |
| Registrar hábitos (CU-04) | Sí | No | Retirado |
| Consultar historial (CU-05) | Sí | No | Retirado |
| Consultar materias (CU-06) | Sí (matriculadas) | Sí (asignadas) | Retirado |
| Consultar calendario (CU-07) | Sí | Sí | Retirado |
| Consultar estadísticas (CU-08) | Sí | No | Retirado |

---

## 13. Pruebas relacionadas con cada funcionalidad

Las pruebas están en `CDC.Pruebas` y se ejecutan con `dotnet run --project 07_Aplicacion_CDC\CDC.Pruebas`.

| Funcionalidad | Pruebas clave (nombre en salida) |
|---|---|
| Sesión de demostración | Seis usuarios ficticios y selección por rol; Usuario inexistente rechazado; Usuario administrativo no aparece en la selección; Selección de administrativo rechazada. |
| CU-01 Actividades | Docente publica en su grupo; Validaciones; Ámbito; Docente actualiza; Seguimiento individual; Estudiante solo ve sus grupos; El avance no modifica el de los demás. |
| CU-02 Notificaciones | Envío con emisor registrado; Marcar como leída; Validaciones; Estudiante no emite; Aviso histórico reasignado; Docente no envía fuera de sus grupos. |
| CU-03 Validación | Docente ve evaluaciones; Confirmar dos veces; Rango de nota; Evaluación ajena. |
| CU-04 Hábitos | Cálculo de duración; Registro; Duplicado/solapamiento; Validaciones; Historial solo del estudiante. |
| CU-05 Historial | Historial del período; Período inválido; Filtros por materia y estado. |
| Permisos negativos | Estudiante no accede a funciones exclusivas del docente; Docente no accede a funciones exclusivas del estudiante. |
| CU-06/07/08 Ampliaciones | Materias, calendario y estadísticas del estudiante; Docente ve sus grupos; Calendario refleja actividades; Estadísticas se recalculan. |
| Interfaz y navegación | Menú por rol; Módulo no autorizado no se abre; Hábitos; Historial; Diálogos; Error inesperado. |
| Persistencia LocalDB | Crea base; Scripts idempotentes; Operaciones en SQL; Registros se conservan; Integridad; Reversión; Azure SQL sin configurar. |
| Separación MVC | Modelo independiente; Controladores sin vistas/SQL; Vistas sin repositorios/SQL. |
| Calidad | Sin IA; Sin credenciales. |
| Diseñador visual | .Designer.cs y .resx; Clase base instanciable; InitializeComponent serializable; Controles propios públicos. |

**Resultado final confirmado el 29 de noviembre de 2026.** Dos ejecuciones consecutivas desde Windows PowerShell registraron **69 correctas, 0 fallidas** cada una con SQL Server LocalDB 17.0.4025.3. El usuario también confirmó el aprovisionamiento y el inicio de sesión. Las 58 pruebas correctas corresponden a la verificación histórica previa a la autenticación. Véase [VERSIÓN FINAL](../07_Aplicacion_CDC/VERSION_FINAL.md).

---

## 14. Pendientes técnicos documentados

1. El Diseñador de Visual Studio no se abrió en esta sesión; la compatibilidad se verificó por reflexión.
2. Azure SQL sigue sin conectar ni probar.
3. Los proyectos originales de CU-01 y CU-05 no se han recibido.
4. CU-06 a CU-08 permanecen como ampliaciones propuestas (D-21).
5. La integración del acceso con Azure SQL está pendiente y los diagramas y Word anteriores requieren actualización posterior.
6. Los diagramas UML y documentos Word aún no se regeneran a partir de este inventario.


## 15. Diferencias técnicas de D-41/D-42 para la próxima regeneración UML

- `SesionDemostracion` conserva el nombre histórico por compatibilidad con los controladores de casos de uso. `Establecer(Usuario nuevoUsuario, Estudiante? perfil)` es interno y rechaza roles retirados. `Cerrar()` elimina usuario y perfil. La entrada normal crea un contexto nuevo al volver a iniciar sesión.
- `ProteccionClaves` es una clase estática interna de Modelo. Métodos internos `Minimo(bool demostracionLocal): int`, `FormatoValido(string clave, bool demostracionLocal = false): bool`, `Crear(string clave): (byte[] Salt, byte[] Hash)`, `Verificar(string clave, byte[]? salt, byte[]? hash, int iteraciones): bool`, `HuellaInvitacion(string codigo): byte[]?`. Método privado `Derivar(string clave, byte[] salt, int iteraciones): byte[]`.
- `CredencialAcceso` es un registro interno de transporte de Datos.Contratos. Parámetros `int IdUsuario, string Alias, string Correo, byte[]? Salt, byte[]? Hash, int Iteraciones, byte[]? Invitacion, int Fallos, DateTimeOffset? BloqueoHasta, long Version`. Su representación SQL es `dbo.AccesoCuenta`, con FK a `dbo.Usuario` y una cuenta como máximo por usuario.
- `IRepositorioAcceso` es interno. Operaciones `ObtenerAsync(string identificador): Task<CredencialAcceso?>`, `CrearAsync(CredencialAcceso entrada): Task<bool>`, `ActualizarIntentosAsync(CredencialAcceso anterior, int fallos, DateTimeOffset? bloqueoHasta): Task<bool>` y `ActivarAsync(CredencialAcceso anterior, byte[] salt, byte[] hash, int iteraciones): Task<bool>`. Lo realizan `RepositorioAccesoDemo` y `RepositorioAccesoSql`. Ambos comparan la versión para evitar sobrescrituras concurrentes e impedir la reutilización de una invitación.
- `FuentesDatos.Acceso` es una propiedad interna `IRepositorioAcceso?` con acceso `get; init;`. `ContenedorAplicacion(FuentesDatos fuentes, TimeProvider? reloj, bool permitirSeleccionDemo)` es interno y determina si se habilita la selección directa. La Vista depende de `ControladorSesion`, que usa el contrato de acceso y el catálogo. La persistencia concreta queda en Datos.
- `FrmPrincipal.VolverAlAcceso` es interna de tipo `bool` con setter privado. El botón Cerrar sesión invoca `CerrarAsync()` y cierra la ventana del contexto anterior.
- El docente sigue siendo un `Usuario` con `Rol.Docente` vinculado por `Grupo.IdDocente`. Estudiante mantiene su perfil y sus matrículas. No se creó una clase Docente adicional. Memoria y LocalDB comparten los cinco cursos del catálogo para bases nuevas. En bases heredadas las referencias académicas previas conservan sus identificadores y los registros nuevos se agregan por claves de catálogo y correos ficticios.
- Incompatibilidades para la próxima regeneración. El actor inicia sesión con credenciales, el registro tiene flujo propio, el cierre invalida la sesión, el contrato de acceso y `dbo.AccesoCuenta` amplían el modelo de datos, y el formulario histórico ya no es el punto de entrada. Contrastar también la visibilidad de `SesionDemostracion.Establecer` y los métodos internos de selección.

**Verificación histórica de la fase de autenticación.** Debug compiló sin advertencias ni errores. La suite registró 60 pruebas correctas y siete fallidas por el arranque de LocalDB antes de ejecutar SQL. El acceso en memoria quedó verificado. La validación en una instancia LocalDB operativa quedó pendiente en esa fase y se confirmó en la congelación (D-45).

**Política de creación de claves (D-43).** El contenedor activa la política de demostración para Memoria y LocalDB. Registro y aprovisionamiento validan el mismo intervalo de 6 a 128 caracteres mediante `ControladorSesion.EsClaveValida(string clave)`. La política predeterminada conserva el mínimo de 12. `Program.ProvisionarDemostracionAsync(ControladorSesion controlador, bool definitiva = false)` es interno, devuelve `Task<(int Creados, int Solicitados)>` y procesa las cuentas indicadas en un lote.

### Cierre de la demostración (D-44)

- `DatosDemostracion.Cargar(AlmacenDemostracion a, DateTime hoy, bool definitiva = false)` siembra los perfiles y relaciones académicas. `DatosDemostracion.Correo(string alias)` forma el correo del perfil. `AlmacenDemostracion.CrearConDatos(DateTime hoy, bool definitiva)` construye el conjunto elegido.
- `FabricaPersistencia.Memoria(DateTime hoy, string? motivo, bool definitiva)` y `CrearAsync(ConfiguracionPersistencia cfg, DateTime hoy, bool definitiva)` permiten seleccionar el conjunto definitivo en el arranque. `InicializadorBaseLocal.PrepararAsync(DateTime hoy, bool definitiva)` ejecuta la preparación local y registra la versión de la siembra en `dbo.CdcMigracionDemo`.
- `FrmInicioSesion.CapturarClaveDemostracion(ControladorSesion controlador, string persistencia)` devuelve `string?` desde un diálogo enmascarado. `Program.ProvisionarClaveComunAsync(ControladorSesion controlador, string clave)` devuelve `Task<int>` y usa el controlador de sesión existente para cada alta.
- Cada grupo referencia una materia y un docente. Un estudiante se puede matricular en varios grupos y un grupo admite cero o más estudiantes. `Grupo.IdsEstudiantes` devuelve una vista de solo lectura respaldada por un `FrozenSet<int>`. Cada evaluación tiene un grupo y un docente. Cada respuesta corresponde a una evaluación y un estudiante y admite cero o una calificación.
