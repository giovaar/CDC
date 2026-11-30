# Plan de demostración final

**Duración objetivo:** 2:30 minutos dentro del video general.  
**Modo recomendado:** LocalDB con datos ficticios y acceso normal si el código definitivo lo permite.

## Preparación

1. Abrir `07_Aplicacion_CDC/CDC.sln`.
2. Confirmar el modo de persistencia y el resultado del arranque.
3. No mostrar cadenas de conexión, credenciales reales ni datos personales.
4. Preparar estudiantes y docentes ficticios antes de grabar.
5. Si falla LocalDB, documentar el respaldo en Memoria como escenario alternativo.
6. Mantener las capturas originales en `08_Sustentacion/capturas/` solo como respaldo.

## Recorrido como Estudiante

### Acceso

- Abrir el formulario de acceso.
- Iniciar sesión con una cuenta ficticia de estudiante.
- Confirmar el menú específico del rol.

**Provisional:** si el acceso final aún usa selección directa, decirlo explícitamente y no presentarlo como autenticación real.

### CU-01.2 · Actividades y avance propio

**Acción válida:**

- Abrir Actividades.
- Seleccionar una actividad pendiente de un grupo matriculado.
- Cambiar su estado propio.
- Mostrar confirmación y persistencia del avance.

**Escenario inválido:**

- Intentar modificar una actividad ajena o no matriculada mediante el medio disponible.
- Confirmar que se rechace o no se muestre.

**Evidencia:** captura de la actividad, estado inicial, estado actualizado y mensaje de resultado.

### CU-02.2/02.3 · Bandeja y lectura

**Acción válida:**

- Abrir Notificaciones.
- Seleccionar una asignación dirigida al estudiante.
- Marcarla como leída.
- Verificar que el cambio afecte únicamente al estudiante titular.

**Escenario inválido:**

- Intentar reutilizar una asignación ajena o repetir una acción ya concluida.
- Verificar rechazo, idempotencia o mensaje válido.

**Evidencia:** captura de bandeja antes, detalle y estado leído después.

### CU-04 · Registrar sesión de estudio

**Acción válida:**

- Abrir Hábitos.
- Elegir una materia matriculada.
- Ingresar horas válidas y registrar.
- Mostrar la duración calculada y el nuevo registro.

**Escenarios inválidos:**

- Registrar horario duplicado o solapado.
- Usar datos incompletos o duración inválida si está disponible en la interfaz.
- Confirmar mensaje comprensible sin detalles técnicos.

**Evidencia:** captura del formulario y del historial actualizado.

### CU-05 · Historial académico

**Acción válida:**

- Abrir Historial.
- Aplicar período y filtros por materia o estado si corresponde.
- Mostrar actividades, sesiones y evaluaciones relacionadas.

**Escenario inválido:**

- Elegir período fuera del límite permitido o fechas invertidas.
- Confirmar rechazo.

**Evidencia:** captura de filtros y registros del período.

## Recorrido como Docente

### Cambio de identidad

- Cerrar sesión o cambiar de cuenta según el acceso disponible.
- Iniciar sesión con docente ficticio.
- Confirmar que el menú corresponde al rol.

### CU-01.1 · Publicar o actualizar actividad

**Acción válida:**

- Abrir Actividades.
- Crear una actividad en un grupo asignado.
- Guardarla y verificar que aparezca para el ámbito correspondiente.

**Escenario inválido:**

- Intentar escoger o modificar un grupo ajeno.
- Confirmar rechazo de ámbito.

**Evidencia:** formulario de actividad, grupo elegido y confirmación.

### CU-02.1 · Enviar aviso académico

**Acción válida:**

- Abrir el módulo de Notificaciones.
- Crear un aviso con título, mensaje y destinatarios elegibles.
- Confirmar envío a estudiantes de los grupos asignados.
- Verificar emisor registrado y disponibilidad en bandeja.

**Escenario inválido:**

- Intentar enviar sin selección o a destinatario fuera del ámbito.
- Confirmar rechazo y no generar envío parcial.

**Evidencia:** diálogo de nuevo aviso, destinatarios y confirmación.

### CU-03.1 · Validar respuesta

**Acción válida:**

- Abrir Validación.
- Elegir una evaluación asignada y una respuesta propia del ámbito.
- Confirmar estado y nota dentro de 0 a 100.
- Mostrar observación y guardado.

**Escenario inválido:**

- Confirmar dos veces sin indicar modificación, si esta protección sigue implementada.
- Intentar nota fuera de rango o acceder a evaluación ajena.
- Confirmar rechazo.

**Evidencia:** respuesta seleccionada, nota, estado y mensaje.

## Caso central recomendado

Para la defensa priorizar CU-02.1 como caso central:

1. Inicio o selección de identidad.
2. Apertura del envío.
3. Carga de destinatarios elegibles.
4. Validación de rol y ámbito.
5. Confirmación de contenido.
6. Persistencia.
7. Visualización del aviso enviado y en bandeja.

Comparar con el diagrama de secuencia y comunicación correspondiente sin afirmar operaciones no verificadas en el código definitivo.

## Persistencia y cierre

- Reiniciar la aplicación.
- Verificar que los datos de LocalDB y la autenticación disponible continúan según el estado final.
- Cerrar sesión y confirmar que el usuario no puede seguir operando en vistas protegidas.
- Si se usa Memoria, explicar que los datos no sobreviven al cierre.
- No presentar Azure SQL como integrado hasta que exista prueba verificable.

## Evidencias que debemos capturar

| Evidencia | Formato | Responsable |
|---|---|---|
| Inicio y identificación del usuario o modo demostrativo | Captura de pantalla | Giovanny Arpaia |
| Menú Estudiante y CU-01 válido | Captura de pantalla | Giovanny Arpaia |
| AVANCE propio e intento ajeno | Captura o video corto | Giovanny Arpaia |
| Bandeja CU-02 antes y después de lectura | Dos capturas | Frida Leis |
| CU-04 registro válido y duplicado | Dos capturas | Frida Leis |
| CU-05 filtros válidos e inválidos | Dos capturas | Frida Leis |
| Menú Docente y actividad propia | Captura | Luis Chung |
| Envío CU-02 válido y destino ajeno rechazado | Dos capturas | Luis Chung |
| Validación CU-03 válida e inválida | Dos capturas | Luis Chung |
| MVC y estructura de carpetas | Captura del editor o pantalla compartida | David Delgado |
| Imágenes UML prioritarias | Captura o archivo PNG | Vicente Cen |
| Persistencia activa y reinicio | Captura o video corto | Luis Chung |
| Cierre de sesión | Captura o video corto | Luis Chung |

No capturar contraseñas, cadenas de conexión, datos reales ni registros de errores técnicos.
