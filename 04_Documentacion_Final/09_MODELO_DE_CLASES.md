# Modelo de clases

Fase 2 · Diseño propuesto. Las clases con nombres reutilizados describen su destino, no su estado actual.

## Convenciones

`-` privado, `+` público, `~` interno al ensamblado. Los campos de dominio son privados. Sus claves y datos consultables se exponen como propiedades públicas de solo lectura del mismo tipo para proyección y persistencia. `T?` indica opcional. Identificadores enteros de dominio usan `int` como propuesta, con mapeo de claves de origen. Los instantes son UTC. `CT` equivale a `CancellationToken`. `Lista<T>` equivale a `IReadOnlyList<T>`. Los constructores de hidratación e invariantes de persistencia se concretan con el mapeo físico.

## Dominio

| Clase pública | Responsabilidad y atributos privados | Operaciones públicas principales |
|---|---|---|
| Usuario | Cuenta lógica. `id:int, principalDb:byte[], nombre:string, correo:string, rol:Rol, habilitado:bool, gestionaMaterias:bool`. | `PuedeAcceder():bool`. |
| Estudiante | Perfil académico compartido. `id:int, usuarioId:int, carreraId:int, codigo:string, cedula:string?`. | `EsTitular(usuarioId:int):bool`. |
| Facultad | Referencia de organización. `id:int, nombre:string`. | Consultar propiedades de solo lectura. |
| Carrera | Plan académico asociado a facultad. `id:int, facultadId:int, nombre:string`. | Consultar propiedades de solo lectura. |
| Materia | Entrada del catálogo. `id:int, nombre:string, activa:bool`. | `Crear(nombre:string):Materia` estático, `Renombrar(nombre:string):void`, `Desactivar():void`. |
| Grupo | Ámbito académico de una materia. `id:int, materiaId:int, periodo:string, codigo:string, activo:bool`. | `EstaActivo():bool`. |
| ActividadEstudio | Ejercicio de referencia para CU-04. `id:int, materiaId:int, nombre:string`. | `PerteneceAMateria(materiaId:int):bool`. |
| Notificacion | Aviso y conjunto de destinatarios. `id:int?, solicitudId:Guid, emisorId:int, titulo:string, mensaje:string, tipo:TipoAviso, destinatarios:Lista<NotificacionDestinatario>`. La fecha de creación la asigna la base. | `Crear(solicitudId:Guid, emisorId:int, titulo:string, mensaje:string, tipo:TipoAviso, idsEstudiantes:Lista<int>):Notificacion` estático. Valida campos, tipo y conjunto no vacío de IDs positivos distintos y crea una asignación por estudiante. |
| NotificacionDestinatario | Asignación y lectura independiente. `notificacionId:int?, estudianteId:int, estado:EstadoAviso, disponibleUtc:DateTimeOffset?, lecturaUtc:DateTimeOffset?`. Antes de guardar, la clave y fecha de disponibilidad están pendientes. | `Preparar(estudianteId:int):NotificacionDestinatario` estático e interno al dominio por uso, `MarcarLeida(ahoraUtc:DateTimeOffset):bool`. La escritura SQL aplica la misma transición bajo autorización. |
| Evaluacion | Pregunta y criterio de revisión. `id:int, docenteUsuarioId:int, titulo:string, pregunta:string, criterio:string`. | `PerteneceADocente(usuarioId:int):bool`. |
| Formulario | Agrupa respuestas y vincula una evaluación. `id:int, evaluacionId:int, nombre:string`. | Consultar propiedades de solo lectura. |
| Respuesta | Entrega individual con decisión manual. `id:int, formularioId:int, estudianteId:int, contenido:string, estado:EstadoRespuesta`. | `Validar(estado:EstadoRespuesta):void`. Solo admite estados finales válidos. |
| Calificacion | Nota y observación. `respuestaId:int, nota:decimal, observacion:string?`. | `Crear(respuestaId:int, nota:decimal, observacion:string?):Calificacion` estático, `Corregir(nota:decimal, observacion:string?):void`. Rango 0 a 100. |
| HabitoEstudio | Sesión de estudio del titular. `id:int?, estudianteId:int, materiaId:int, actividadId:int?, fecha:DateOnly, inicio:TimeOnly, fin:TimeOnly, tema:string, modalidad:ModalidadEstudio`. | `Crear(estudianteId:int, materiaId:int, actividadId:int?, fecha:DateOnly, inicio:TimeOnly, fin:TimeOnly, tema:string, modalidad:ModalidadEstudio):HabitoEstudio` estático, `CalcularDuracion():int`. Intervalo dentro del día, precisión de minutos y duración positiva. |

Las relaciones de dominio usan IDs salvo la composición del aviso en memoria. Los vínculos de matrícula, asignación docente y ámbito administrativo se modelan como asociaciones y tablas de unión. El detalle recibido de CU-01 determinará si su actividad publicada se relaciona con `ActividadEstudio`. CU-05 se reserva como consulta y no introduce una entidad persistente hasta conocer su fuente.

| Asociación nombrada | Extremo A | Extremo B | Justificación |
|---|---|---|---|
| identifica | Usuario `1` | Estudiante `0..1` | Perfil único por cuenta. Se exige en rol Estudiante mediante regla de acceso. |
| agrupa | Facultad `1` | Carrera `0..*` | Una facultad obligatoria por carrera. |
| cursa | Carrera `1` | Estudiante `0..*` | Carrera obligatoria en el modelo de perfil propuesto. |
| organiza | Materia `1` | Grupo `0..*` | Una materia obligatoria por grupo. |
| matricula | Estudiante `0..*` | Grupo `0..*` | Vínculo por par único. |
| imparte | Usuario docente `0..*` | Grupo `0..*` | Vínculo por par único y rol comprobado. |
| autoriza emisión en | Usuario administrativo `0..*` | Grupo `0..*` | Concesión explícita por par único. |
| pertenece a | Materia `1` | ActividadEstudio `0..*` | Toda actividad de referencia tiene materia. |
| emite | Usuario `1` | Notificacion `0..*` | El envío integrado siempre vincula al emisor. Los datos históricos desconocidos se tratan aparte. |
| distribuye a través de | Notificacion `1` | NotificacionDestinatario `1..*` | Composición. Un envío válido tiene al menos una asignación, creada en la misma transacción. |
| recibe | Estudiante `1` | NotificacionDestinatario `0..*` | Cada asignación corresponde a un titular. Par notificación y titular único. |
| supervisa | Usuario docente `1` | Evaluacion `0..*` | Responsable obligatorio propuesto. |
| usa | Evaluacion `1` | Formulario `0..*` | Hasta confirmar si debe limitarse a uno. |
| contiene | Formulario `1` | Respuesta `0..*` | Respuesta asociada a formulario obligatorio. |
| presenta | Estudiante `1` | Respuesta `0..*` | Titular obligatorio. |
| obtiene | Respuesta `1` | Calificacion `0..1` | Una calificación efectiva por respuesta. |
| registra | Estudiante `1` | HabitoEstudio `0..*` | Titular obligatorio. |
| corresponde a | Materia `1` | HabitoEstudio `0..*` | Cada hábito tiene materia. |
| referencia | ActividadEstudio `0..1` | HabitoEstudio `0..*` | El hábito puede carecer de actividad y la actividad elegida comparte materia. |

## Contratos y objetos de aplicación

En las interfaces todas las operaciones son públicas y no hay estado. `Resultado<T>` y las proyecciones son registros inmutables con propiedades públicas de solo lectura, campos de respaldo privados y constructor con los mismos tipos y orden indicados. `Unidad` indica una operación sin carga útil. Los controladores devuelven errores de negocio tipados y la vista los presenta.

| Tipo público | Responsabilidad y datos | Operaciones |
|---|---|---|
| Sesion | Identidad activa. `-usuarioId:int, -rol:Rol, -estudianteId:int?, -emitidaUtc:DateTimeOffset, -venceUtc:DateTimeOffset`. | `+EstaVigente(ahoraUtc:DateTimeOffset):bool`. |
| ContextoSesion | Posee `-actual:Sesion?`. | `+Establecer(sesion:Sesion):void`, `+ObtenerActiva():Sesion?`, `+Limpiar():void`. |
| IAccesoSesion | Abrir o disponer el canal del principal. | `AbrirAsync(usuario:string, clave:string, ct:CT):Task<Resultado<Sesion>>`, `CerrarAsync():Task`. |
| ISesionControlador | Operaciones requeridas por la vista de acceso. | `IniciarAsync(usuario:string, clave:string, ct:CT):Task<Resultado<Sesion>>`, `CerrarAsync():Task`. |
| ControladorSesion | Realiza `ISesionControlador`. `-acceso:IAccesoSesion, -contexto:ContextoSesion`. | Implementa los dos métodos del contrato. Establece y limpia el contexto de aplicación. |
| IEnvioNotificacionControlador | Entrada de envío y consulta de elegibilidad. | `CargarDestinatariosAsync(ct:CT):Task<Resultado<Lista<EstudianteResumen>>>`, `EnviarAsync(datos:SolicitudAviso, ct:CT):Task<Resultado<int>>`. |
| IBandejaControlador | Entrada para consulta y marcado propio. | `ConsultarAsync(filtro:EstadoAviso?, ct:CT):Task<Resultado<Lista<AvisoRecibido>>>`, `MarcarLeidaAsync(avisoId:int, ct:CT):Task<Resultado<Unidad>>`. |
| ControladorNotificacion | Realiza ambos contratos de CU-02. `-sesion:ContextoSesion, -repo:IRepositorioNotificacion`. | Implementa ambos contratos. Obtiene sesión, verifica rol, crea `Notificacion` y delega. |
| IRepositorioNotificacion | Ejecuta operaciones de lectura, escritura y ámbito desde el principal. | `ListarElegiblesAsync(ct:CT):Task<Resultado<Lista<EstudianteResumen>>>`, `GuardarEnvioAsync(aviso:Notificacion, ct:CT):Task<Resultado<int>>`, `ConsultarBandejaAsync(filtro:EstadoAviso?, ct:CT):Task<Resultado<Lista<AvisoRecibido>>>`, `MarcarLeidaAsync(avisoId:int, ct:CT):Task<Resultado<Unidad>>`. |
| IValidacionControlador | Entrada de revisión manual. | `ListarEvaluacionesAsync(ct:CT):Task<Resultado<Lista<Evaluacion>>>`, `ListarRespuestasAsync(evaluacionId:int, ct:CT):Task<Resultado<Lista<RevisionEvaluacion>>>`, `GuardarValidacionAsync(respuestaId:int, estado:EstadoRespuesta, nota:decimal, observacion:string?, corregir:bool, ct:CT):Task<Resultado<Unidad>>`. |
| ControladorEvaluacion | Realiza `IValidacionControlador`. `-sesion:ContextoSesion, -repo:IRepositorioEvaluacion`. | Implementa el contrato y valida los valores manuales. |
| IRepositorioEvaluacion | Lista datos asignados y guarda respuesta y nota bajo una transacción. | `ListarEvaluacionesAsync(ct:CT):Task<Resultado<Lista<Evaluacion>>>`, `ListarRespuestasAsync(evaluacionId:int, ct:CT):Task<Resultado<Lista<RevisionEvaluacion>>>`, `GuardarValidacionAsync(respuestaId:int, estado:EstadoRespuesta, nota:decimal, observacion:string?, corregir:bool, ct:CT):Task<Resultado<Unidad>>`. |
| IHabitosControlador | Entrada de registro e historial propio. | `RegistrarAsync(materiaId:int, actividadId:int?, fecha:DateOnly, inicio:TimeOnly, fin:TimeOnly, tema:string, modalidad:ModalidadEstudio, ct:CT):Task<Resultado<int>>`, `ConsultarHistorialAsync(ct:CT):Task<Resultado<Lista<HabitoEstudio>>>`. |
| ControladorHabito | Realiza `IHabitosControlador`. `-sesion:ContextoSesion, -repo:IRepositorioHabito`. | Implementa el contrato y construye el hábito con el estudiante autenticado. |
| IRepositorioHabito | Registra hábito y consulta historial sin escribir perfil. | `GuardarAsync(habito:HabitoEstudio, ct:CT):Task<Resultado<int>>`, `ConsultarHistorialAsync(ct:CT):Task<Resultado<Lista<HabitoEstudio>>>`. |
| ICatalogoControlador | Entrada de consulta y mantenimiento de materias. | `ListarMateriasAsync(ct:CT):Task<Resultado<Lista<Materia>>>`, `ListarActividadesAsync(materiaId:int, ct:CT):Task<Resultado<Lista<ActividadEstudio>>>`, `CrearMateriaAsync(nombre:string, ct:CT):Task<Resultado<int>>`, `RenombrarMateriaAsync(id:int, nombre:string, ct:CT):Task<Resultado<Unidad>>`, `DesactivarMateriaAsync(id:int, ct:CT):Task<Resultado<Unidad>>`. |
| ControladorCatalogo | Realiza `ICatalogoControlador`. `-sesion:ContextoSesion, -repo:IRepositorioCatalogo`. | Implementa el contrato. Consulta para flujos habilitados y escritura para administrativos autorizados. |
| IRepositorioCatalogo | Consultas y mantenimiento bajo autorización SQL. | Mismas firmas de `ICatalogoControlador`. |
| SolicitudAviso | Entrada inmutable de envío. `solicitudId:Guid, titulo:string, mensaje:string, tipo:TipoAviso, idsEstudiantes:Lista<int>`. | Constructor por los campos indicados. No acepta emisor. |
| EstudianteResumen | Proyección mínima de selección. `id:int, nombre:string, codigo:string`. | Constructor por los campos indicados. |
| AvisoRecibido | Proyección de bandeja. `id:int, titulo:string, mensaje:string, tipo:TipoAviso, estado:EstadoAviso, disponibleUtc:DateTimeOffset?, lecturaUtc:DateTimeOffset?`. | Constructor por los campos indicados. |
| RevisionEvaluacion | Proyección compuesta de revisión. `respuesta:Respuesta, calificacion:Calificacion?`. | Constructor por los campos indicados. |
| Resultado<T> | Resultado tipado. `codigo:CodigoResultado, valor:T?`, con valor sólo en éxito. | `+Exito(valor:T):Resultado<T>`, `+Fallo(codigo:CodigoResultado):Resultado<T>`, estáticos. |

Tipos enumerados propuestos: `Rol` (Estudiante, Docente, Administrativo), `TipoAviso` (Aviso, Recordatorio, Entrega, Actividad), `EstadoAviso` (Pendiente histórico, Disponible, Leida), `EstadoRespuesta` (Pendiente, Correcta, Parcial, Incorrecta, etiquetas finales por cotejar), `ModalidadEstudio` (valores a mapear desde CU-04), `CodigoResultado` (Exito, SinSesion, Denegado, Invalido, NoEncontrado, Conflicto, ErrorPersistencia, ResultadoIncierto).

## Vistas y persistencia

| Clase y visibilidad | Atributos privados y responsabilidad | Operaciones del diseño |
|---|---|---|
| `~Program` | Punto de composición sin estado de negocio. | `-Main():void` estático. |
| `~FrmPrincipal` | `-contexto:ContextoSesion, -sesion:ISesionControlador`. Navega y finaliza sesión. | `-CerrarSesionAsync():Task`. |
| `~FrmAcceso` | `-controlador:ISesionControlador`. Captura credenciales. | `-SolicitarAccesoAsync(ct:CT):Task`. |
| `~FrmCrearNotificacion` | `-controlador:IEnvioNotificacionControlador, -solicitudId:Guid`. Presenta formulario y resultado. | `+AbrirEnvioAsync(ct:CT):Task`, `+ConfirmarEnvioAsync(ct:CT):Task`. |
| `~FrmNotificaciones` | `-controlador:IBandejaControlador`. Presenta la bandeja. | `-CargarAsync(filtro:EstadoAviso?, ct:CT):Task`, `-MarcarLeidaAsync(avisoId:int, ct:CT):Task`. |
| `~VistaValidacionForms` | `-controlador:IValidacionControlador`. Presenta revisión. | `-CargarRespuestasAsync(evaluacionId:int, ct:CT):Task`, `-ConfirmarAsync(respuestaId:int, estado:EstadoRespuesta, nota:decimal, observacion:string?, corregir:bool, ct:CT):Task`. |
| `~VistaHabitos` | `-controlador:IHabitosControlador, -catalogo:ICatalogoControlador`. Captura hábitos y presenta historial. | `-RegistrarAsync(ct:CT):Task`, `-ActualizarHistorialAsync(ct:CT):Task`. |
| `~FrmMaterias` | `-controlador:ICatalogoControlador`. Presenta el catálogo. | `-CargarAsync(ct:CT):Task`, `-CrearAsync(nombre:string, ct:CT):Task`, `-RenombrarAsync(id:int, nombre:string, ct:CT):Task`, `-DesactivarAsync(id:int, ct:CT):Task`. |
| `+AccesoSql` | `-conexion:SqlConnection?, -configuracion:string, -exclusion:SemaphoreSlim`. Realiza `IAccesoSesion`. | Operaciones públicas del contrato y `~EjecutarAsync<T>(operacion:Func<SqlConnection,CT,Task<T>>, ct:CT):Task<T>` para repositorios. |
| `+RepositorioNotificacionSql` | `-acceso:AccesoSql`. Traduce contratos de aviso a operaciones SQL. | Métodos públicos de `IRepositorioNotificacion`. |
| `+RepositorioEvaluacionSql` | `-acceso:AccesoSql`. Traduce contratos de evaluación a operaciones SQL. | Métodos públicos de `IRepositorioEvaluacion`. |
| `+RepositorioHabitoSql` | `-acceso:AccesoSql`. Traduce contratos de hábitos a operaciones SQL. | Métodos públicos de `IRepositorioHabito`. |
| `+RepositorioCatalogoSql` | `-acceso:AccesoSql`. Traduce contratos de catálogos a operaciones SQL. | Métodos públicos de `IRepositorioCatalogo`. |

Cada vista **invoca** un controlador por contrato por referencia declarada (`1` por campo, `0..*` vistas por instancia). Cada controlador que usa sesión **consulta** un contexto (`1`, compartible por varios controladores), y **delega en** un repositorio o acceso por contrato (`1`, compartible por varios controladores). `ContextoSesion` **mantiene** `0..1` sesión y la sesión activa pertenece a un solo contexto. Cada repositorio **usa** un `AccesoSql` compartido (`1` por repositorio, `0..*` repositorios por acceso), y cada acceso **mantiene** `0..1` conexión autenticada. Las relaciones de realización y dependencia entre tipos se representan sin multiplicidades. Los parámetros del constructor de cada clase de colaboración coinciden con sus dependencias declaradas.

## Unificación

- Centralizar los tres `ConexionBD` en `AccesoSql`. Sus configuraciones originales se conservan como evidencia.
- Combinar los perfiles `Estudiante` de CU-02 y CU-04 mediante `Usuario` y un perfil académico compartido. Reemplazar el texto de estudiante en CU-03 por una referencia con proyección de lectura.
- Un solo `Program` conserva el arranque de CU-02. Los dos `Form1` de plantilla quedan fuera de composición.
- `Docente` se representa mediante `Usuario` con rol Docente y asignaciones. El flujo útil de `GestorValidacion` se integra en controlador y repositorio. La actividad de CU-04 mantiene su significado como `ActividadEstudio` hasta validar CU-01.
