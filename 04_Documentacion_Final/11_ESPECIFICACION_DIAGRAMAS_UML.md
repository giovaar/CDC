# Especificación de los siete diagramas UML

Fase 2 · Contenido previsto, sujeto a la consigna oficial

| ID y diagrama | Elementos que debe contener |
|---|---|
| UML-01 · Casos de uso | Límite CDC. Actores Estudiante, Docente y Administrativo. Casos derivados de CU-01 a CU-05 y CU-T01/CU-T02 con las asociaciones de Fase 1. Añadir «Gestionar materias» como transversal propuesto para Administrativo habilitado. Marcar CU-01 y CU-05 pendientes de validación. Proponer «extend» de CU-02.3 a CU-02.2 en «detalle de aviso disponible», con acción voluntaria. La sesión válida se documenta como precondición. |
| UML-02 · Secuencia | Actor emisor, vista, controlador, contexto, aviso y asignaciones, repositorio, acceso SQL y operación Azure SQL. Dibujar la apertura y la confirmación en orden temporal, retornos, esperas y fragmentos `alt` para las alternativas. Representar la transacción como interacción referenciada dentro de Azure SQL. |
| UML-03 · Comunicación | Los mismos objetos y enlaces por los que pasan mensajes. Usar los números jerárquicos de la tabla de mensajes y condiciones para alternativas. Identificar las creaciones y la referencia a la interacción transaccional. |
| UML-04 · Paquetes | Vistas, Controladores, Dominio, Contratos, Seguridad, Conexión y Repositorios. Agrupar por proyectos y señalar dependencias dirigidas. Identificar los cinco módulos y sus puntos de incorporación, además de sesión y catálogo. |
| UML-05 · Clases | Mostrar FrmCrearNotificacion, ControladorNotificacion y los contratos de entrada y repositorio, ContextoSesion, Sesion, SolicitudAviso, Notificacion, NotificacionDestinatario, Usuario, Estudiante, RepositorioNotificacionSql y AccesoSql. Incluir nombres, tipos, visibilidad, firmas usadas en la interacción, realizaciones y multiplicidades justificadas. Mostrar EstudianteResumen y Resultado sin saturar el foco si la rúbrica permite remitirlos al catálogo. |
| UML-06 · Componentes | Vistas WinForms, controladores, modelo central y adaptadores SQL. Dibujar interfaces proporcionadas y requeridas según la tabla siguiente. Identificar `CDC.WinForms.exe`, `CDC.Nucleo.dll` y `CDC.Sql.dll` como artefactos. Mostrar puntos de entrada de módulos pendientes con nota. |
| UML-07 · Despliegue | Nodo estación Windows con entorno .NET y los tres artefactos. Nodo lógico Azure SQL Database con esquema y operaciones SQL propuestas. Camino de comunicación directo SQL/TLS con principal individual. Dejar topología de red, reglas de acceso y recurso real por verificar. |

## Interfaces del diagrama de componentes

| Interfaz | Proporcionada por | Requerida por |
|---|---|---|
| `ISesionControlador` | ControladorSesion | Vista de acceso y navegación principal |
| `IEnvioNotificacionControlador`, `IBandejaControlador` | ControladorNotificacion | Vistas de envío y bandeja, respectivamente |
| `IValidacionControlador` | ControladorEvaluacion | Vista de validación |
| `IHabitosControlador` | ControladorHabito | Vista de hábitos |
| `ICatalogoControlador` | ControladorCatalogo | Vistas de materias y hábitos |
| `IAccesoSesion` | AccesoSql por el contrato del núcleo | ControladorSesion |
| `IRepositorioNotificacion`, `IRepositorioEvaluacion`, `IRepositorioHabito`, `IRepositorioCatalogo` | Adaptador SQL correspondiente por contrato del modelo | Controlador del módulo correspondiente |

Los controladores usan entidades y reglas ofrecidas por el modelo mediante dependencia al núcleo. La declaración del contrato reside en el núcleo y el adaptador implementa el servicio que el controlador requiere. Modelar SQL/TLS como protocolo en el despliegue.

## CU-02.1 · Interacción de referencia

Docente o Administrativo con sesión activa. La UX conserva el contenido al corregir errores. La selección inicial presenta estudiantes elegibles. Al confirmar, CDC vuelve a comprobar todos los destinatarios dentro de la transacción. Guardar genera disponibilidad inmediata y un ID de aviso.

| N.º | Emisor → receptor | Operación y retorno esperado |
|---|---|---|
| 1 | Emisor → vista:`FrmCrearNotificacion` | `AbrirEnvioAsync(ct)` → `Task`. |
| 1.1 | Vista → controlador:`IEnvioNotificacionControlador` | `CargarDestinatariosAsync(ct)` → `Task<Resultado<Lista<EstudianteResumen>>>`. |
| 1.1.1 | Controlador → contexto:`ContextoSesion` | `ObtenerActiva()` → `Sesion?`. Comprobar rol en la sesión. |
| 1.1.2 | Controlador → repositorio:`IRepositorioNotificacion` | `ListarElegiblesAsync(ct)` → `Task<Resultado<Lista<EstudianteResumen>>>`. |
| 1.1.2.1 | Repositorio → acceso:`AccesoSql` | `EjecutarAsync<T>(operacion, ct)`, con `T = Resultado<Lista<EstudianteResumen>>`. |
| 1.1.2.1.1 | Acceso → Azure SQL | `ListarDestinatariosElegibles()` → filas autorizadas derivadas del principal. |
| 2 | Emisor → vista | Tras ingresar título, mensaje, tipo y selección, `ConfirmarEnvioAsync(ct)` → `Task`. |
| 2.1 | Vista → controlador | `EnviarAsync(datos, ct)` → `Task<Resultado<int>>`. `datos` es `SolicitudAviso`. |
| 2.1.1 | Controlador → contexto | `ObtenerActiva()` → `Sesion?`. Comprobar vigencia y rol. |
| 2.1.2 | Controlador → `Notificacion` | `Crear(solicitudId, emisorId, titulo, mensaje, tipo, idsEstudiantes)` → `Notificacion`. Emisor del contexto. |
| 2.1.2.1 | Aviso → `NotificacionDestinatario` | `Preparar(estudianteId)` → `NotificacionDestinatario` por participante. |
| 2.1.3 | Controlador → repositorio | `GuardarEnvioAsync(aviso, ct)` → `Task<Resultado<int>>`. |
| 2.1.3.1 | Repositorio → acceso | `EjecutarAsync<T>(operacion, ct)`, con `T = Resultado<int>`. |
| 2.1.3.1.1 | Acceso → Azure SQL | `RegistrarEnvio(solicitudId, titulo, mensaje, tipo, idsEstudiantes)` → código de resultado e ID en éxito. |

Las llamadas .NET se verificaron contra el [modelo de clases](09_MODELO_DE_CLASES.md). Las dos llamadas del motor corresponden a las firmas SQL del [modelo conceptual](../06_Base_de_Datos/MODELO_CONCEPTUAL_DATOS.md). Registrar `Crear` y `Preparar` como operaciones estáticas de fábrica y anotar la creación de sus objetos. Los retornos son respuestas a esas operaciones. Las validaciones de rol y campos, el refresco de controles y las etapas internas SQL son acciones, no mensajes a clases inventadas.

### Transacción de RegistrarEnvio

1. Abrir la transacción. Resolver cuenta habilitada, rol y permisos desde el principal autenticado. Proteger la comprobación de ámbitos y membresías ante cambios concurrentes con una estrategia de aislamiento a verificar en base de pruebas.
2. Verificar los campos normalizados y el conjunto de IDs sin duplicados. Si la clave de solicitud ya está registrada para el mismo emisor habilitado y coincide todo el contenido, incluidos los destinatarios, devolver el ID ya registrado sin un nuevo envío. Si no coincide, devolver conflicto. Serializar el acceso por emisor y clave para evitar carreras.
3. Para un envío nuevo, comprobar la elegibilidad de cada estudiante en el ámbito vigente. Insertar el aviso y todas las asignaciones con estado Disponible y marca UTC única, sin lectura.
4. Confirmar la transacción. Entregar el ID solo después de confirmar. Ante un fallo confirmado antes de confirmar, revertir todas las escrituras de este intento. El fallo de transporte puede impedir conocer si la confirmación ocurrió.

### Alternativas y resultados

- **1.1.1 o 2.1.1 · Sin sesión o rol incompatible.** Cerrar el flujo protegido o denegar acceso. Si no hay destinatarios elegibles en 1.1.2, presentar el estado vacío.
- **2.1.2 · Campos vacíos, tipo inválido o selección inválida.** Indicar qué corregir. No invocar el repositorio.
- **2.1.3.1.1 · Cuenta deshabilitada, ámbito revocado o destinatario ajeno.** Rechazar el envío completo. Los permisos efectivos se resuelven en Azure SQL aunque la vista aún muestre al estudiante.
- **2.1.3.1.1 · Conflicto de clave.** Mostrar conflicto si una clave existente corresponde a otro contenido. Bloquear el doble clic y mantener la misma clave para el mismo borrador durante un reintento incierto.
- **2.1.3.1.1 · Fallo SQL o interrupción.** Si se confirma la reversión, mostrar un error de persistencia. Si se pierde la respuesta durante la confirmación, mostrar resultado incierto. Una vez recuperada la sesión, reintentar con el mismo contenido y clave para confirmar el resultado sin duplicar. Si se perdió el contexto en memoria y no puede recuperarse la clave, revisar el resultado por un procedimiento de soporte autorizado antes de reenviar.
- **2.1 · Éxito.** Mostrar confirmación y deshabilitar el reenvío del borrador confirmado.

En ambos diagramas usar el mismo recorrido, el mismo orden de mensajes y los mismos guardas. La numeración de comunicación puede anotarse también en la secuencia para facilitar cotejo.
