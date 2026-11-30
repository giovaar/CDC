# Banco de preguntas de defensa

Las respuestas distinguen requisitos académicos y estado verificable. Las declaraciones dependientes de cambios pendientes se marcan **provisional**.

## 1. Visión y alcance

**¿Qué hace CDC?**  
Centraliza actividades académicas, avisos, validación manual de respuestas, sesiones de estudio e historial académico en una aplicación Windows Forms.

**¿Cuáles son los actores activos?**  
Estudiante y Docente. Administrativo fue retirado del alcance activo por la decisión académica vigente. El valor histórico del enumerador puede conservarse por compatibilidad.

**¿Cuáles son los cinco casos originales?**  
CU-01 actividades y seguimiento, CU-02 avisos, CU-03 validación de respuestas, CU-04 hábitos de estudio y CU-05 historial académico.

**¿CU-06 a CU-08 son obligatorios?**  
No. Son ampliaciones propuestas implementadas, pendientes de aprobación académica.

## 2. Arquitectura MVC

**¿Qué responsabilidad tiene la Vista?**  
Recoge interacción, presenta datos y llama a controladores. No debe contener acceso directo a SQL ni reglas centrales de negocio.

**¿Qué responsabilidad tiene el Controlador?**  
Orquesta la operación, obtiene identidad de sesión, valida entrada y rol, aplica el alcance y coordina modelo y repositorios.

**¿Qué responsabilidad tiene el Modelo?**  
Conservar entidades, atributos encapsulados e invariantes de dominio.

**¿Qué responsabilidad tiene Datos?**  
Implementar contratos de persistencia y mapear el modelo a los mecanismos de memoria, LocalDB o SQL.

**¿Cómo evita CDC que las vistas accedan a SQL?**  
Mediante controladores y contratos `IRepositorio*`; la Vista recibe composición desde el contenedor de la aplicación y no se comunica con repositorios concretos.

## 3. Arquitectura 4+1

**¿Qué son las cinco vistas 4+1?**  
Escenarios para actores y casos de uso, procesos para secuencia e interacción, lógica para responsabilidades y relaciones, desarrollo para componentes y física para despliegue.

**¿Qué diagrama representa escenarios?**  
`CU_General`, complementado por los casos y participantes por CU.

**¿Qué diagrama representa procesos?**  
Las secuencias y diagramas de comunicación.

**¿Qué diagrama representa la vista lógica?**  
`Logica_Paquetes` y `Logica_Modelo`.

**¿Qué diagrama representa la vista de desarrollo?**  
`Desarrollo_Componentes`.

**¿Qué diagrama representa la vista física?**  
`Fisica_Despliegue_Demostracion` y `Fisica_Despliegue_Objetivo`.

## 4. Encapsulamiento

**¿Cómo se representan atributos privados?**  
Con visibilidad `-` en las clases UML de diseño.

**¿Cómo se representan operaciones públicas?**  
Con visibilidad `+` cuando forman parte del contrato funcional de la clase.

**¿Por qué no se exponen atributos mediante métodos innecesarios?**  
Las operaciones funcionales controlan cambios y invariantes; los auxiliares internos deben mantenerse privados.

**¿Qué clase de dominio ejemplifica la invariantes?**  
Las clases como `Calificacion`, `HabitoEstudio` y `SeguimientoActividad` tienen operaciones que validan cambios; los nombres concretos deben cotejarse con el código definitivo antes de afirmar la firma.

## 5. Relaciones UML y multiplicidades

**¿Cómo se lee `Estudiante 0..1 --> 1 Usuario`?**  
Un usuario puede tener un perfil de estudiante; el perfil estudiantil es opcional en el modelo general. La orientación debe confirmarse con el diagrama definitivo.

**¿Qué significa `NotificacionDestinatario "*" --> "1" Estudiante`?**  
Una asignación individual pertenece a un estudiante y un estudiante puede recibir cero o muchas asignaciones.

**¿Qué representa `HabitoEstudio 0..* --> 0..1 ActividadEstudio`?**  
Una sesión de estudio puede estar asociada a cero o una actividad opcional.

**¿Qué relación existe entre `Respuesta` y `Calificacion`?**  
La representación indica que una respuesta puede tener una calificación vigente o ninguna. El historial de modificaciones debe verificarse contra el código final.

**¿Qué diferencia asociación, dependencia y realización?**  
Una asociación expresa vínculo estructural; una dependencia indica uso temporal o creación; una realización indica que una clase o componente cumple un contrato o interfaz.

**¿Cuándo es composición o agregación?**  
Solo si existe evidencia de propiedad exclusiva y ciclo de vida. No se debe declarar por apariencia, sino por una relación comprobable en dominio o persistencia.

## 6. Secuencia y comunicación

**¿Qué muestra un diagrama de secuencia?**  
Participantes, orden temporal, mensajes, retornos y fragmentos alternativos o condicionales.

**¿Qué muestra un diagrama de comunicación?**  
Los objetos, enlaces y mensajes numerados que permiten seguir una interacción sin representar explícitamente cada eje temporal.

**¿Cómo se valida correspondencia?**  
Los nombres de operaciones, emisores, receptores y orden deben coincidir con la secuencia y con las clases de diseño. El código final debe verificar las firmas concretas.

**¿Por qué CU-02.1 es central?**  
Combina reglas de rol, alcance, emisor, destinatarios, persistencia y control de alternativas. Es un candidato de defensa sujeto a confirmación académica.

**¿Qué comunicaciones faltan?**  
Las comunicaciones de las secuencias CU-06 y CU-07 por rol y CU-08 siguen pendientes según el inventario. No deben presentarse como entregables obligatorios sin aprobación.

## 7. Participantes y clases

**¿Qué diferencia `<<boundary>>`, `<<control>>` y `<<entity>>`?**  
Boundary representa interacción con el usuario, control coordina el caso y entity conserva o modela información del dominio.

**¿Qué contienen las clases de diseño?**  
Vista, controlador, entidades, contratos y operaciones usadas en el escenario, además de atributos privados y relaciones justificadas.

**¿Por qué hay diseños A y B?**  
Dividen información densa para mejorar la legibilidad impresa sin crear tipos distintos.

## 8. Componentes y despliegue

**¿Qué representan los componentes?**  
Ejecutables, ensamblados, módulos de datos y contratos que producen o requieren interfaces.

**¿Qué interfaz proporciona el adaptador SQL?**  
Implementa los contratos `IRepositorio*`; la Vista no consume el adaptador directamente.

**¿Qué diferencia proporciona y requiere?**  
Proporcionada significa que el componente ofrece la interfaz; requerida significa que el consumidor la necesita.

**¿Qué falta en el diagrama de componentes existente?**  
La revisión académica dejó pendiente representar explícitamente sesión, registro y sus contratos de autenticación; no debe afirmarse que ya están diagramados.

**¿Dónde se ejecuta el sistema hoy?**  
Provisional: una estación Windows con .NET 10 y Windows Forms. LocalDB es el modo predeterminado; Memoria es respaldo.

**¿Dónde se ejecuta Azure SQL?**  
En un entorno objetivo o integración pendiente. No se considera validado ni migrado para la demostración final.

**¿Qué significan los artefactos en despliegue?**  
`CDC.exe` inicia la aplicación y `CDC.dll` contiene la lógica ensamblada. Los detalles definitivos del empaquetado deben cotejarse con el código.

## 9. Persistencia y base de datos

**¿Qué modos de persistencia existen?**  
Memoria, LocalDB y Azure SQL como modo configurado. Memoria y LocalDB están disponibles para demostración; Azure SQL requiere integración y validación.

**¿Cómo se conservan datos en LocalDB?**  
Se utiliza la base local de demostración con siembra automática. La conservación al reiniciar debe confirmarse con la ejecución final.

**¿Qué ocurre si LocalDB falla?**  
La aplicación puede usar Memoria como respaldo durante el proceso, pero no conserva datos al cerrar.

**¿Qué datos se excluyen de migración Azure?**  
No se deben migrar `Respuesta.similitud` ni `Respuesta.sugerenciaIA`; CDC excluye IA.

**¿Por qué no se debe usar Azure SQL sin validación?**  
El esquema real no está completamente auditado y la integración requiere una base de pruebas y principal autorizado.

**¿Qué tablas son relevantes para el dominio?**  
Usuario, Estudiante, Grupo, Materia, matrícula, actividades, seguimientos, notificaciones, asignaciones, evaluaciones, respuestas, calificaciones y sesiones de estudio. Los nombres finales deben verificarse contra el inventario de base disponible.

## 10. Autenticación y permisos

**¿Cómo se identifica al usuario hoy?**  
El acceso normal previsto usa credenciales en Memoria o LocalDB; la selección directa histórica solo sirve como demostración interna.

**¿Quién puede registrarse?**  
Un estudiante mediante invitación individual vinculada a un perfil autorizado. El docente se aprovisiona previamente.

**¿Qué ocurre al cerrar sesión?**  
Debe invalidarse el contexto activo y bloquearse el acceso posterior. Confirmar implementación y método con el código definitivo.

**¿Cómo se protege una operación?**  
Se verifica rol, propiedad y ámbito. El docente solo opera sobre sus grupos o evaluaciones asignadas; el estudiante solo sobre sus recursos propios.

**¿Qué hace el actor Administrativo?**  
No forma parte del alcance activo. El valor histórico permanece solo por compatibilidad.

**¿Qué políticas de credenciales están vigentes?**  
Para demostración se permiten contraseñas nuevas de 6 a 128 caracteres; no se deben publicar cadenas ni contraseñas reales.

## 11. Matriz de trazabilidad

**¿Qué representa la matriz?**  
Relación entre requisito, caso de uso, criterio de aceptación, elemento técnico, prueba y diagrama.

**¿Qué diferencia requisito, caso de uso y prueba?**  
El requisito expresa necesidad, el caso describe interacción y aceptación, y la prueba verifica comportamiento técnico.

**¿Qué relación existe con UML?**  
Los diagramas relacionados representan análisis, diseño o proceso del requisito, pero no sustituyen su definición ni su criterio de aceptación.

**¿Se puede presentar una prueba como aprobación académica?**  
No necesariamente. Una prueba técnica confirma comportamiento verificable; la aprobación formal depende de la consigna y rúbrica docentes.

**¿Qué estado previo de pruebas puede citarse?**  
Solo como registro histórico si el documento correspondiente lo demuestra. No afirmar resultados actuales sin volver a ejecutar o verificar el estado final.

## 12. Preguntas visuales

**¿Cómo se explica una multiplicidad?**  
Definir cantidad mínima y máxima por lado de la asociación, justificarla con matrícula o propiedad de dominio y evitar cardinalidades sin evidencia.

**¿Cómo se explica una asociación nombrada?**  
Indicar quién participa y qué función cumple, por ejemplo «recibe», «se publica en» o «pertenece a».

**¿Cómo se distingue asociación y herencia?**  
Usar herencia solo si existe especialización con sustitución comprobable; no usarla por semejanza superficial.

**¿Qué revisar antes de insertar un diagrama en el video?**  
Tamaño legible, orientación estable, nombres completos, leyenda visible y ausencia de elementos administrativos o de IA.
