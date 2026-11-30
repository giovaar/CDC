# Requisitos de CDC

**Versión:** Consolidación para entrega final · 29 de noviembre de 2026  
**Solución oficial:** `07_Aplicacion_CDC/CDC.sln`  
**Estado de las pruebas:** 69 correctas, 0 fallidas (29 de noviembre de 2026, dos ejecuciones consecutivas desde Windows PowerShell con LocalDB y .NET 10)

---

## 1. Requisitos funcionales

| ID | Requisito | Criterio de aceptación | Caso de uso | Estado |
|---|---|---|---|---|
| RF-01 | Publicar y actualizar actividades académicas en un grupo asignado. | El docente publica una actividad con título, descripción, tipo y fecha de entrega; solo puede actualizar actividades propias; un grupo ajeno se rechaza. | CU-01.1 | Implementado (nuevo, D-24) |
| RF-02 | Consultar actividades vigentes de los grupos autorizados y permitir que el estudiante cambie el estado de su seguimiento individual. | El estudiante ve actividades de sus grupos matriculados y cambia el estado de su propio seguimiento (Pendiente, En progreso o Completada). El cambio se guarda sin alterar el avance de otros estudiantes. El docente ve actividades de sus grupos asignados. El acceso desde un grupo ajeno se rechaza. | CU-01.2 | Implementado (nuevo, D-24) |
| RF-03 | Crear y distribuir un aviso con título, mensaje, tipo y destinatarios. | El docente envía un aviso a estudiantes de sus grupos; la operación guarda el aviso y sus destinatarios sin envíos parciales; se registra el emisor. | CU-02.1 | Implementado (reutiliza CU-02) |
| RF-04 | Consultar y filtrar los avisos propios y marcar como leído un aviso disponible. | El estudiante consulta su bandeja, filtra por estado y marca lectura; el cambio persiste para ese destinatario sin afectar a otros. | CU-02.2, CU-02.3 | Implementado |
| RF-05 | Revisar una respuesta y confirmar o corregir manualmente su estado y calificación entre 0 y 100. | El docente ve evaluaciones asignadas, selecciona una respuesta, indica estado final, nota y observación; la calificación se guarda y puede modificarse con intención explícita. | CU-03.1 | Implementado (reutiliza CU-03, sin IA) |
| RF-06 | Registrar un hábito propio con materia, tema, modalidad, fecha e intervalo y actividad opcional. | El estudiante selecciona materia de sus grupos, ingresa tema, modalidad, fecha e intervalo; el sistema calcula duración, rechaza intervalos inválidos, actividad de otra materia, duplicados y solapamientos. | CU-04.1 | Implementado (reutiliza CU-04) |
| RF-07 | Consultar el historial propio de hábitos en orden cronológico descendente. | El estudiante ve sus sesiones registradas ordenadas del más reciente al más antiguo; una cuenta ajena queda sin acceso. | CU-04.2 | Implementado |
| RF-08 | Consultar el historial de actividades propias por período. | El estudiante selecciona período y filtros opcionales; el sistema muestra actividades, sesiones de estudio y evaluaciones calificadas; muestra colección vacía cuando no hay registros. | CU-05.1 | Implementado (nuevo, D-24) |
| RF-09 | Iniciar sesión con una cuenta habilitada y establecer su identidad y permisos. | Rechazar credenciales inválidas sin conceder acceso; bloquear la cuenta 15 minutos tras cinco fallos consecutivos. | CU-T01 | Implementado en Memoria y LocalDB (D-41, D-44). Azure SQL pendiente. |
| RF-10 | Cerrar sesión y bloquear el acceso posterior a pantallas y datos protegidos hasta una nueva autenticación. | La sesión se invalida y se requiere autenticación para continuar. | CU-T02 | Implementado en Memoria y LocalDB (D-41). Azure SQL pendiente. |
| RF-11 | Autorizar lecturas y escrituras según el rol, la propiedad y el ámbito del usuario seleccionado en la sesión de demostración y asociar el docente seleccionado al aviso como emisor. | Una solicitud con ID ajeno o rol no autorizado se rechaza aunque se invoque fuera de la pantalla habitual. | Todos los CU protegidos | Implementado en la sesión de demostración (D-26) |
| RF-12 | Consultar materias de referencia y actividades de estudio compatibles para CU-04. Consultar materias académicas del ámbito propio en la ampliación CU-06. | CU-04: el estudiante selecciona una materia de sus grupos matriculados y las actividades de estudio se filtran por esa materia. CU-06: el estudiante consulta materias de grupos matriculados y el docente consulta materias de grupos asignados. | CU-04, CU-06 | CU-04: implementado en el alcance activo. CU-06: Ampliación implementada, pendiente de aprobación académica (D-21). |
| RF-13 | Consultar calendario académico con fechas de entrega de actividades. | El estudiante o docente consulta eventos de un mes/año filtrados por sus grupos. | CU-07 | Ampliación implementada, pendiente de aprobación académica (D-21) |
| RF-14 | Consultar estadísticas de estudio a partir de los hábitos registrados. | El estudiante consulta totales, promedios, materia principal y modalidad frecuente en un período. | CU-08 | Ampliación implementada, pendiente de aprobación académica (D-21) |
| RF-15 | Rechazar el acceso de usuarios administrativos históricos en la demostración. | Los usuarios con `Rol.Administrativo` no aparecen en la selección y su selección explícita lanza excepción. | Sesión | Implementado (D-39) |
| RF-16 | Registrar un estudiante mediante invitación individual de un solo uso. | El estudiante introduce el correo autorizado, el código de invitación y su contraseña; la invitación se invalida tras activar la cuenta. | CU-T03 | Implementado en Memoria y LocalDB (D-42). Azure SQL pendiente. |

RF-09 y RF-10 se implementaron en la fase de autenticación (D-41); la selección directa de D-26 quedó limitada a pruebas internas. RF-16 cubre el registro estudiantil por invitación (D-42).

## 2. Requisitos no funcionales

| ID | Requisito | Verificación | Estado |
|---|---|---|---|
| RNF-01 | Mantener persistencia en memoria y LocalDB, con integración prevista para Azure SQL, y conservar la consistencia de envíos, calificaciones y hábitos ante fallos durante el guardado. | Memoria: verificación funcional documentada. LocalDB: creación, idempotencia, conservación de datos, integridad y reversión. Azure SQL: integración y validación con conexión autorizada pendientes. | Memoria y LocalDB verificados. Integración y validación con Azure SQL pendientes. |
| RNF-02 | Proteger credenciales, aplicar mínimo privilegio y no exponer secretos en pantallas ni registros. | `ConexionSql` lee la cadena de Azure de la variable de entorno `CDC_SQL_CONEXION`; `cdc.config.json` no contiene credenciales; pruebas de calidad confirman ausencia de credenciales. | Implementado |
| RNF-03 | Mantener C#, WinForms, MVC y orientación a objetos. La documentación 4+1 y UML debe corresponder a las responsabilidades y multiplicidades comprobadas. | MVC: pruebas de separación de responsabilidades y dependencias entre capas. UML: regeneración definitiva en curso por revisión coordinada; las fuentes vigentes aún no reflejan el acceso por credenciales. | MVC: verificado por pruebas. UML: regeneración definitiva pendiente. |
| RNF-04 | Mantener la revisión de evaluaciones manual y el producto libre de servicios y agentes de IA. | Verificación de dependencias y de ausencia de columnas `similitud` / `sugerenciaIA`; pruebas de calidad. | Implementado |
| RNF-05 | Mostrar estados vacíos y mensajes de error comprensibles en los flujos principales sin revelar detalles técnicos. | Controles `EstadoVacio` y `Mensajes`; errores técnicos se registran en `%LOCALAPPDATA%\CDC\registro.log` (D-29). | Implementado |
| RNF-06 | Conservar compatibilidad con el Diseñador de Windows Forms. | Todas las pantallas tienen `.Designer.cs` y `.resx`; clase base `ModuloBase` es instanciable; controles propios son públicos y sin parámetros. Comprobación estática y por reflexión. | Apertura y revisión visual de las 14 pantallas en el Diseñador de Visual Studio pendientes. |
| RNF-07 | Permitir la ejecución de pruebas automatizadas sin dependencias externas. | `CDC.Pruebas` es un proyecto de consola que ejecuta 69 pruebas sin paquetes NuGet adicionales. | Implementado |
| RNF-08 | Soportar persistencia intercambiable (memoria, LocalDB, Azure SQL) sin cambiar controladores ni vistas. | `FabricaPersistencia`, `IRepositorio*` y `ContenedorAplicacion` permiten cambiar el modo de persistencia. | Configuración implementada. Memoria y LocalDB verificados. Integración y validación con Azure SQL pendientes. |

## 3. Reglas de negocio

| ID | Regla | Casos afectados | Evidencia en código |
|---|---|---|---|
| RN-01 | Un docente solo publica o actualiza actividades en grupos que tiene asignados. | CU-01.1 | `ControladorActividades.PublicarAsync`, `AmbitoAcademico.ExigirGrupoAsync` |
| RN-02 | Un estudiante solo cambia su propio seguimiento y solo en actividades de grupos donde está matriculado. | CU-01.2 | `ControladorActividades.CambiarMiEstadoAsync` |
| RN-03 | El avance de un estudiante no afecta el avance de los demás. | CU-01.2 | `SeguimientoActividad` identificado por `(idActividad, idEstudiante)` |
| RN-04 | Un docente solo envía avisos a estudiantes matriculados en sus grupos asignados. | CU-02.1 | `ControladorNotificaciones.EnviarAsync`, `ObtenerDestinatariosAsync` |
| RN-05 | Un aviso se registra con el docente seleccionado en la sesión de demostración como emisor. | CU-02.1 | `Notificacion.IdEmisor` recibe `Sesion.Usuario.IdUsuario` |
| RN-06 | Un estudiante solo marca como leídos avisos cuyo destinatario sea él. | CU-02.3 | `ControladorNotificaciones.MarcarComoLeidaAsync` verifica `IdEstudiante` |
| RN-07 | Una respuesta solo puede ser validada por el docente asignado a la evaluación correspondiente. | CU-03.1 | `ControladorEvaluaciones.ValidarAsync`, `ExigirEvaluacionPropiaAsync` |
| RN-08 | La nota de una validación está en el rango 0 a 100. | CU-03.1 | `Calificacion` valida rango en `Respuesta.RegistrarValidacion` |
| RN-09 | Una respuesta calificada solo se modifica cuando el docente marca explícitamente la opción de modificar. | CU-03.1 | Parámetro `modificar` en `ControladorEvaluaciones.ValidarAsync` |
| RN-10 | Un estudiante solo registra hábitos de estudio en materias de sus grupos matriculados. | CU-04.1 | `ControladorHabitos.RegistrarAsync` |
| RN-11 | No se permiten sesiones de estudio duplicadas ni solapadas para el mismo estudiante el mismo día. | CU-04.1 | `HabitoEstudio.EsMismaSesion`, `SeSolapaCon` |
| RN-12 | El período de consulta del historial académico no puede superar 366 días. | CU-05.1 | `ControladorHistorial.DiasMaximosPeriodo = 366` |
| RN-13 | El estudiante solo consulta su propio historial académico y sus propios hábitos. | CU-04.2, CU-05.1 | `Sesion.IdEstudianteActual`, `ExigirRol(Rol.Estudiante)` |
| RN-14 | Los errores técnicos no se muestran al usuario; se registran sin datos personales. | Todos | `Mensajes`, `SesionDemostracion`, `D-29` |
| RN-15 | Los usuarios administrativos históricos no pueden acceder a las funciones activas ni aparecer en la selección de demostración. | Sesión | `ControladorSesion` (D-39) |
| RN-16 | La contraseña se almacena como hash PBKDF2-SHA256 con sal individual; no se conserva en texto plano. | Acceso, registro | `ProteccionClaves`, `CredencialAcceso`, `dbo.AccesoCuenta` (D-41) |
| RN-17 | Una invitación de registro es de un solo uso y se invalida tras activarse. | Registro | `ProteccionClaves.HuellaInvitacion`, `CredencialAcceso.Invitacion` (D-42) |
| RN-18 | El bloqueo por intentos fallidos se aplica por cuenta durante 15 minutos tras cinco fallos consecutivos. | Acceso | `ControladorSesion.IniciarAsync` (D-41) |

## 4. Referencias

- `04_Documentacion_Final/01_DOCUMENTO_VISION.md`
- `04_Documentacion_Final/02_ACTORES_Y_PERMISOS.md`
- `04_Documentacion_Final/05_ESPECIFICACIONES_CASOS_DE_USO.md`
- `04_Documentacion_Final/06_MATRIZ_TRAZABILIDAD.md`
- `04_Documentacion_Final/14_INVENTARIO_TECNICO.md`
- `DECISIONES.md`
