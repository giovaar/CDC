# Especificaciones de casos de uso de CDC

**Versión:** Consolidación para entrega final · 29 de noviembre de 2026  
**Solución oficial:** `07_Aplicacion_CDC/CDC.sln`  
**Actores activos:** Estudiante, Docente

Los códigos CU-01 a CU-05 se conservan como casos originales. CU-06 a CU-08 son ampliaciones propuestas implementadas, pendientes de aprobación académica (D-21). Los casos transversales CU-T01 a CU-T03 están implementados en Memoria y LocalDB (D-41, D-42, D-44). Todos los casos académicos requieren sesión autenticada y autorización por rol. En flujos con escritura, una alternativa que rechaza la operación deja los datos sin cambios.

---

## CU-01.1 · Publicar o actualizar una actividad académica

- **Descripción:** Poner a disposición del grupo una actividad académica o modificar una actividad propia.
- **Actor:** Docente.
- **Precondiciones:** El docente ha iniciado la sesión de demostración y tiene al menos un grupo asignado.

**Flujo normal**

1. El docente abre el módulo de actividades.
2. Pulsa *Nueva actividad* o selecciona una actividad propia y pulsa *Editar*.
3. En `FrmActividad`, elige grupo (solo los de su ámbito), indica título, descripción, tipo y fecha de entrega.
4. Confirma el guardado.
5. `ControladorActividades.PublicarAsync` o `ActualizarAsync` valida los datos, verifica el ámbito y persiste.
6. CDC muestra la actividad en la lista.

**Flujos alternativos**

- 3a. Si faltan datos obligatorios, exceden longitudes o la fecha de entrega es anterior a la publicación, CDC señala el error y vuelve al paso 3.
- 3b. Si el grupo o la actividad quedan fuera de su ámbito, CDC deniega la operación.
- 5a. Si falla la persistencia, CDC informa sin confirmar el cambio.

**Postcondiciones:** Actividad publicada o actualizada en el grupo; se crea un seguimiento individual Pendiente por estudiante al publicar.

**Requerimientos especiales:** RF-01, RF-11, RN-01, RN-02.

---

## CU-01.2 · Consultar actividades académicas y actualizar avance

- **Descripción:** Conocer las actividades disponibles en los grupos autorizados y, para el estudiante, cambiar su seguimiento individual.
- **Actores:** Estudiante, Docente.
- **Precondiciones:** Matrícula o asignación de grupo vigente.

**Flujo normal**

1. El actor abre el módulo de actividades.
2. CDC presenta las actividades de sus grupos ordenadas por fecha de entrega.
3. El estudiante selecciona una actividad y un nuevo estado en `cmbMiEstado`, luego pulsa *Actualizar mi avance*.
4. `ControladorActividades.CambiarMiEstadoAsync` verifica propiedad y ámbito, cambia el estado y persiste.
5. El docente selecciona una actividad propia y consulta el avance individual de los estudiantes.

**Flujos alternativos**

- 2a. Si no existen actividades visibles, CDC muestra el estado vacío.
- 3a. Si el estudiante intenta cambiar al mismo estado, CDC indica que no hay cambio.
- 4a. Si la actividad no pertenece a un grupo del estudiante, CDC deniega la operación.

**Postcondiciones:** Se presenta el detalle autorizado; el avance del estudiante queda registrado sin afectar a otros.

**Requerimientos especiales:** RF-02, RF-11, RN-02, RN-03.

---

## CU-02.1 · Enviar un aviso académico

- **Descripción:** Informar a uno o más estudiantes de los grupos asignados.
- **Actor:** Docente.
- **Precondiciones:** El docente tiene sesión de demostración activa y al menos un grupo asignado con estudiantes matriculados.

**Flujo normal**

1. El docente abre el módulo de notificaciones.
2. Pulsa *Nuevo aviso*.
3. `FrmNuevoAviso` muestra los estudiantes de los grupos del docente.
4. El docente escribe título y mensaje, elige tipo y selecciona destinatarios.
5. Confirma el envío.
6. `ControladorNotificaciones.EnviarAsync` verifica rol, valida campos, comprueba que todos los destinatarios estén en el ámbito y persiste el aviso con destinatarios.
7. CDC confirma el envío y muestra el aviso en la lista de enviados.

**Flujos alternativos**

- 3a. Si no hay destinatarios disponibles, se indica el estado vacío.
- 4a. Si faltan destinatarios o datos obligatorios, CDC señala qué corregir.
- 6a. Si un destinatario está fuera de ámbito, CDC lanza `UnauthorizedAccessException` y cancela el envío completo.
- 6b. Si falla la persistencia, CDC informa sin confirmar el envío.

**Postcondiciones:** Aviso disponible para los destinatarios y asociado al emisor autenticado.

**Requerimientos especiales:** RF-03, RF-11, RN-04, RN-05.

---

## CU-02.2 · Consultar la bandeja académica

- **Descripción:** Leer el contenido de avisos recibidos.
- **Actor:** Estudiante.
- **Precondiciones:** Cuenta habilitada en la demostración.

**Flujo normal**

1. El estudiante abre el módulo de notificaciones.
2. CDC lista solo los avisos cuyo destinatario es el estudiante actual y permite filtrar por leídos/no leídos/todos.
3. El estudiante elige un aviso y CDC muestra su detalle.

**Flujos alternativos**

- 2a. Si el filtro queda vacío, CDC lo indica y permite cambiarlo.
- 3a. Si el identificador no pertenece a su bandeja, CDC deniega el acceso.

**Postcondiciones:** Detalle visible para el destinatario. La consulta por sí sola no marca lectura.

**Requerimientos especiales:** RF-04, RF-11.

---

## CU-02.3 · Marcar un aviso como leído

- **Descripción:** Registrar que se leyó un aviso.
- **Actor:** Estudiante.
- **Precondiciones:** Aviso propio seleccionado y disponible en la bandeja.

**Flujo normal**

1. El estudiante solicita marcar el aviso como leído.
2. `ControladorNotificaciones.MarcarComoLeidaAsync` verifica que la asignación pertenezca al estudiante y que no esté ya leída.
3. CDC guarda la fecha de lectura.
4. CDC actualiza el estado en la bandeja.

**Flujos alternativos**

- 2a. Si el aviso ya figura como leído, CDC conserva el estado y refresca.
- 2b. Si el aviso es ajeno o indisponible, CDC rechaza la modificación.
- 3a. Si falla el guardado, CDC informa sin confirmar el cambio.

**Postcondiciones:** La asignación del estudiante queda leída con su fecha registrada.

**Requerimientos especiales:** RF-04, RF-11, RN-06.

---

## CU-03.1 · Validar una respuesta de evaluación

- **Descripción:** Revisar y calificar manualmente una respuesta, incluida su corrección cuando corresponda.
- **Actor:** Docente.
- **Precondiciones:** Evaluación asignada al docente y respuestas disponibles para revisión.

**Flujo normal**

1. El docente abre el módulo de validación.
2. CDC muestra las evaluaciones asignadas al docente.
3. El docente elige una evaluación y CDC muestra sus respuestas.
4. El docente selecciona una respuesta, indica estado final, nota y observación.
5. El docente confirma. `ControladorEvaluaciones.ValidarAsync` guarda el estado y la nota de forma atómica.
6. CDC muestra el resultado.

**Flujos alternativos**

- 2a. Sin evaluaciones asignadas, CDC muestra el estado vacío.
- 3a. Sin respuestas, CDC muestra el estado vacío.
- 4a. Con estado inválido o nota fuera de 0 a 100, solicita corrección.
- 5a. Si la respuesta ya fue calificada, exige la acción explícita de *Modificar* antes de guardar.
- 5b. Si la respuesta es ajena o falla la escritura, no confirma el cambio.

**Postcondiciones:** Quedan guardados estado, nota y observación de la respuesta autorizada.

**Requerimientos especiales:** RF-05, RF-11, RNF-04, RN-07, RN-08, RN-09.

---

## CU-04.1 · Registrar una sesión de estudio

- **Descripción:** Guardar un hábito propio y conocer su duración.
- **Actor:** Estudiante.
- **Precondiciones:** Cuenta identificada en la demostración y materias disponibles en sus grupos.

**Flujo normal**

1. El estudiante abre el módulo de hábitos.
2. Selecciona materia de sus grupos y, cuando corresponde, una actividad de estudio.
3. Ingresa tema, modalidad, fecha e intervalo horario.
4. CDC valida los datos, calcula la duración, guarda el hábito y confirma.

**Flujos alternativos**

- 3a. Si el intervalo es inválido o faltan datos, se informa el motivo.
- 4a. Si la sesión está duplicada, se solapa con otra del mismo día, la actividad es de otra materia o la fecha es futura, CDC rechaza el guardado.
- 4b. Si falla la persistencia, informa sin confirmar el registro.

**Postcondiciones:** El hábito queda disponible en el historial propio; el perfil académico permanece intacto.

**Requerimientos especiales:** RF-06, RF-11, RF-12, RN-10, RN-11.

---

## CU-04.2 · Consultar el historial de hábitos

- **Descripción:** Revisar las sesiones de estudio registradas.
- **Actor:** Estudiante.
- **Precondiciones:** Cuenta habilitada.

**Flujo normal**

1. El estudiante abre el módulo de hábitos.
2. CDC recupera solo las sesiones del estudiante actual.
3. El estudiante revisa los registros ordenados del más reciente al más antiguo.

**Flujos alternativos**

- 2a. Si no existen hábitos, se informa el estado vacío.
- 2b. Si falla la consulta, CDC informa y permite reintentar.

**Postcondiciones:** El estudiante ve sus hábitos sin modificar los registros.

**Requerimientos especiales:** RF-07, RF-11, RN-13.

---

## CU-05.1 · Consultar el historial de actividades

- **Descripción:** Recuperar el recorrido académico propio registrado en CDC.
- **Actor:** Estudiante.
- **Precondiciones:** Cuenta habilitada.

**Flujo normal**

1. El estudiante abre el módulo de historial.
2. Selecciona el período de consulta (máximo 366 días) y filtros opcionales por materia y estado.
3. CDC recupera actividades académicas, sesiones de estudio y evaluaciones calificadas vinculadas a su identidad.
4. CDC presenta los registros ordenados descendentemente.

**Flujos alternativos**

- 2a. Si el período es inválido, solicita corregirlo.
- 3a. Si no hay registros, muestra el estado vacío.
- 3b. Si la consulta falla, informa y permite reintentar.

**Postcondiciones:** Se muestra el historial propio para el período, sin escribir datos.

**Requerimientos especiales:** RF-08, RF-11, RN-12, RN-13.

---

## CU-06.1 · Consultar materias académicas

- **Descripción:** Consultar las materias asociadas al ámbito del usuario.
- **Actor:** Estudiante, Docente.
- **Precondiciones:** Sesión de demostración activa.

**Flujo normal**

1. El actor abre el módulo de materias.
2. CDC recupera los grupos del actor: matriculados para el estudiante, asignados para el docente.
3. CDC presenta las materias con código, nombre, créditos, grupo, período, docente, horario y cantidad de estudiantes.

**Flujos alternativos**

- 2a. Si no tiene grupos, muestra estado vacío.

**Postcondiciones:** Consulta de solo lectura.

**Requerimientos especiales:** RF-12. Ampliación propuesta (D-21).

---

## CU-07.1 · Consultar calendario académico

- **Descripción:** Consultar fechas de entrega de actividades en un mes/año.
- **Actor:** Estudiante, Docente.
- **Precondiciones:** Sesión de demostración activa.

**Flujo normal**

1. El actor abre el módulo de calendario.
2. Selecciona año y mes.
3. CDC recupera actividades de sus grupos cuya fecha de entrega caiga en el período seleccionado.
4. CDC presenta los eventos ordenados por fecha.

**Flujos alternativos**

- 3a. Si no hay actividades, muestra estado vacío.
- 3b. Si el mes/año es inválido, informa el error.

**Postcondiciones:** Consulta de solo lectura.

**Requerimientos especiales:** RF-13. Ampliación propuesta (D-21).

---

## CU-08.1 · Consultar estadísticas de estudio

- **Descripción:** Consultar métricas de estudio a partir de los hábitos registrados.
- **Actor:** Estudiante.
- **Precondiciones:** Cuenta habilitada.

**Flujo normal**

1. El estudiante abre el módulo de estadísticas.
2. Selecciona período de consulta.
3. CDC recupera los hábitos del estudiante en el período.
4. CDC calcula y presenta sesiones, minutos totales, promedio, materia principal, modalidad frecuente y desglose por materia.

**Flujos alternativos**

- 3a. Si no hay hábitos en el período, muestra resumen vacío.

**Postcondiciones:** Consulta de solo lectura.

**Requerimientos especiales:** RF-14. Ampliación propuesta (D-21).

---

## CU-T01 · Iniciar sesión

- **Descripción:** Acceder con la identidad y permisos de la cuenta.
- **Actor:** Estudiante, Docente.
- **Precondiciones:** Cuenta habilitada en Memoria o LocalDB.

**Flujo normal**

1. El actor solicita acceso en `FrmInicioSesion` y proporciona su alias o correo y contraseña.
2. `ControladorSesion.IniciarAsync` verifica el hash PBKDF2-SHA256 con sal individual y resuelve rol y ámbito desde la cuenta almacenada.
3. CDC abre la navegación autorizada.

**Flujos alternativos**

- 2a. Si la autenticación falla, la cuenta está deshabilitada o el bloqueo por intentos fallidos está activo, CDC muestra un mensaje genérico y permite reintentar sin abrir la sesión.

**Postcondiciones:** Sesión activa asociada a una identidad autenticada.

**Requerimientos especiales:** RF-09, RF-11, RNF-02, RN-16, RN-18.

**Estado:** Implementado en Memoria y LocalDB (D-41, D-44). Azure SQL pendiente. La selección directa (D-26) queda limitada a pruebas internas.

---

## CU-T02 · Cerrar sesión

- **Descripción:** Finalizar el acceso de la cuenta.
- **Actor:** Estudiante, Docente.
- **Precondiciones:** Sesión activa.

**Flujo normal**

1. El actor elige cerrar sesión.
2. CDC invalida la sesión y elimina el contexto activo de las pantallas protegidas.
3. CDC vuelve al acceso.

**Flujos alternativos**

- 2a. Si la sesión ya expiró, CDC limpia el contexto y continúa al paso 3.

**Postcondiciones:** Los datos y operaciones protegidos requieren una nueva autenticación.

**Requerimientos especiales:** RF-10, RNF-02.

**Estado:** Implementado en Memoria y LocalDB (D-41). El cierre invalida el contexto de sesión y regresa a `FrmInicioSesion`.

---

## CU-T03 · Registrar estudiante

- **Descripción:** Activar una cuenta de estudiante mediante invitación individual.
- **Actor:** Estudiante.
- **Precondiciones:** El estudiante posee una invitación individual de un solo uso vinculada a un perfil previamente autorizado (D-42).

**Flujo normal**

1. El estudiante abre `FrmRegistroEstudiante`.
2. Ingresa el correo autorizado (`alias@demo.cdc.local`), el código de invitación de 32 dígitos hexadecimales y su contraseña.
3. `ControladorSesion` valida la invitación, el correo y la política de contraseña (6 a 128 caracteres en demostración; D-43).
4. CDC activa la cuenta y asocia el rol Estudiante con las matrículas asignadas de origen.
5. CDC abre la navegación autorizada.

**Flujos alternativos**

- 3a. Si la invitación ya fue usada, el correo no coincide o la contraseña no cumple la longitud, CDC informa el error sin activar la cuenta.

**Postcondiciones:** Cuenta de estudiante activa; la invitación queda invalidada.

**Requerimientos especiales:** RF-16, RNF-02, RN-17.

**Estado:** Implementado en Memoria y LocalDB (D-42). Azure SQL pendiente.

---

## Referencias

- `04_Documentacion_Final/04_CATALOGO_CASOS_DE_USO.md`
- `04_Documentacion_Final/03_REQUISITOS.md`
- `04_Documentacion_Final/06_MATRIZ_TRAZABILIDAD.md`
- `04_Documentacion_Final/14_INVENTARIO_TECNICO.md`
- `DECISIONES.md`
