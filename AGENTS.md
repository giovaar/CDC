# AGENTS.md · Instrucciones para agentes en CDC

Documento de continuidad del proyecto **Campus Digital Companion (CDC)**. Cualquier agente debe leerlo antes de actuar. Actualizado el **28 de noviembre de 2026** tras la fase de autenticación y datos académicos. Entrega final prevista el **2 de diciembre de 2026**.

## 1. Solución oficial

- **Solución oficial:** `07_Aplicacion_CDC/CDC.sln`, con los proyectos **CDC** (inicio, WinForms) y **CDC.Pruebas**.
- Tecnologías: C#, .NET 10, Windows Forms, MVC y SQL Server LocalDB. Azure SQL está preparado, pero no conectado.
- Guía de uso y de estructura: `07_Aplicacion_CDC/LEEME.md`.

### Copias antiguas: no usar ni eliminar

| Ruta | Qué es | Trato |
|---|---|---|
| `07_Aplicacion_CDC/CDC.slnx` | Solución de cinco proyectos de la Fase 3.2 (Núcleo, Persistencia.Demo, Persistencia.Sql, WinForms, Pruebas). Fue reemplazada por D-30. Sus rutas `src/` y `pruebas/` ya no son la estructura vigente. | **Antigua.** No usar. |
| `CDC.slnx` (raíz) | Copia de CU-02 con un solo proyecto (`CDC/CDC.csproj`). | **Antigua.** No usar. |
| `03_Proyectos_Originales/` | Proyectos originales de CU-02, CU-03 y CU-04. | Referencia para comparar y recuperar código. No modificar. |

Las carpetas `src/` y `pruebas/` dentro de `07_Aplicacion_CDC/` también son restos de la estructura anterior. No se eliminan sin autorización. Tampoco se eliminan respaldos (`07_Aplicacion_CDC_respaldo_v1_20261127.zip`, `07_Aplicacion_CDC_respaldo_v2_20261127.zip`).

## 2. Reglas del proyecto

Reglas de `REGLAS_PROYECTO.md`:

- Conservar las fuentes originales y reutilizar el trabajo funcional existente.
- Mantener MVC y programación orientada a objetos. Atributos de dominio privados, operaciones públicas e invariantes bajo control de la clase.
- Documentar la arquitectura con el modelo 4+1 y UML. Mantener la correspondencia entre código y diagramas.
- Respetar los permisos de Estudiante y Docente. La identidad autenticada determina las operaciones y registros permitidos.
- Mantener el sistema libre de agentes y servicios de inteligencia artificial.
- Describir las funcionalidades según la evidencia disponible. Registrar decisiones, avances y pendientes.
- Mantener credenciales y cadenas de conexión fuera de informes y documentación.

Decisiones vigentes de `DECISIONES.md` que condicionan el trabajo:

- **D-02/D-30:** la base es la solución unificada `CDC.sln`, construida a partir de CU-02.
- **D-14:** no conectar a Azure SQL sin un principal de solo lectura autorizado.
- **D-15/D-19:** no migrar `CDC_DB` antes de la demostración. Probar primero en `CDC_DB_Pruebas`, con respaldo PITR, copia y script de reversión.
- **D-18:** no migrar `Respuesta.similitud` ni `Respuesta.sugerenciaIA`. Se excluye la IA.
- **D-17:** `Usuario` + `Estudiante` son la forma canónica. Los cruces se hacen con tablas de correspondencia, nunca por igualdad de IDs entre bases.
- **D-23/D-31:** la persistencia es configurable (`LocalDb` predeterminado, `Memoria`, `AzureSql`) en `cdc.config.json` o con `CDC_PERSISTENCIA`. La cadena de Azure se toma de la variable `CDC_SQL_CONEXION`.
- **D-41/D-42:** inicio y cierre de sesión por credenciales en Memoria y LocalDB. La selección directa histórica (D-26) se conserva para pruebas internas. El registro activa un perfil de estudiante previamente autorizado mediante invitación individual. Azure SQL queda pendiente.
- **D-29:** los errores técnicos se registran en `%LOCALAPPDATA%\CDC\registro.log` sin datos personales y no se muestran al usuario.
- **D-37/D-38:** las pantallas se editan en el Diseñador de Windows Forms. Los valores de color, fuente y tamaño van como literales en `.Designer.cs`.
- **D-39:** el actor Administrativo se retira del alcance activo. La interfaz, los controladores y los datos de demostración solo presentan Estudiante y Docente.

Para el listado completo y los estados de las decisiones, ver `DECISIONES.md`.

## 3. Restricciones académicas

- Mantener arquitectura MVC, orientación a objetos y el diseño verde FISC (`Estilos/Tema.cs`).
- Mantener los atributos de dominio privados y encapsulados. Los métodos funcionales son públicos según el diseño y los auxiliares son privados cuando corresponde.
- Asegurar correspondencia exacta entre las clases, atributos, métodos, parámetros, retornos y relaciones de UML y el código C#.
- Nombrar las asociaciones y justificar cada multiplicidad. Agregación, composición, herencia y dependencia requieren evidencia en el código.
- Reutilizar las clases existentes. Añadir clases solo para responsabilidades necesarias y concretas.
- Mantener los formularios editables desde Windows Forms Designer. La Vista se comunica con Controlador y Modelo. El acceso SQL se encapsula en Datos.
- Conservar la solución sencilla de dos proyectos, `CDC` y `CDC.Pruebas`.
- No incorporar inteligencia artificial en CDC.
- La autenticación local y el registro de estudiantes están autorizados por D-41. Las cuentas docentes se aprovisionan previamente.
- Conservar los dos perfiles activos: estudiante y docente. El perfil administrativo fue retirado del alcance activo por decisión docente (D-39); el valor `Rol.Administrativo` se conserva en el enumerador solo para compatibilidad con datos históricos.
- CU-06, CU-07 y CU-08 son **ampliaciones propuestas** hasta confirmación docente.
- **CU-02, envío de notificaciones (CU-02.1), es la propuesta de caso central para la defensa.** Los subcasos CU-02.2 y CU-02.3 son bandeja y lectura.

## 4. Restricciones de trabajo vigentes

Cada fase define su alcance. Si una tarea no lo dice de forma expresa, aplican estas reglas por defecto:

- No modificar código C#, documentos Word ni diagramas UML sin autorización.
- No compilar, ejecutar pruebas ni instalar dependencias sin autorización.
- No modificar bases de datos. No conectar a Azure SQL sin principal de solo lectura autorizado.
- No eliminar archivos, respaldos ni originales.
- No inicializar Git. No hacer commits, pushes ni despliegues.
- No exponer credenciales, cadenas de conexión ni sus valores en la documentación.
- No inventar resultados de pruebas. Un resultado histórico se cita como tal, con su fecha.
- Escribir la documentación en español, en Markdown y con rutas relativas.
- Optimizar el consumo de tokens: leer solo lo necesario y evitar auditorías repetidas.

## 5. Estado de verificación

### 5.1 Funcionalidades implementadas en la solución oficial

Cinco casos de uso obligatorios: CU-01 a CU-05. Tres ampliaciones propuestas: CU-06 a CU-08. Dos actores activos: Estudiante y Docente.

- Menú lateral por rol, encabezado institucional y paleta verde FISC.
- Pantallas de los dos roles activos, con variantes que se muestran u ocultan en ejecución.
- CU-02: envío (Docente) y consulta (Estudiante) de notificaciones, con pantallas separadas (`FrmNuevoAviso` y bandeja). El envío se limita a estudiantes de los grupos del docente.
- CU-03: validación manual de respuestas y calificación. Sin heurística de similitud ni referencias a IA.
- CU-04: catálogo, registro e historial de hábitos.
- CU-01 y CU-05: implementaciones **nuevas** basadas en sus especificaciones (D-24). Los proyectos originales de estos dos casos no se han recibido.
- Persistencia LocalDB (`CDC_Demo_Local`) con siembra automática, y persistencia en memoria como respaldo.
- El actor Administrativo fue retirado del alcance activo (D-39); su valor en el enumerador `Rol` solo se conserva para compatibilidad.

### 5.2 Resultados de la fase de autenticación · 28 de noviembre de 2026

- Debug de la solución oficial: 0 advertencias, 0 errores.
- Suite completa: 60 correctas, siete fallidas por el error de arranque de la instancia LocalDB. Acceso en memoria y regresión autenticada verificados. Migración y persistencia de cuentas pendientes de ejecución contra LocalDB operativo.
- Los formularios de acceso y registro pasaron los controles estáticos y por reflexión. Su apertura visual en el Diseñador queda pendiente.

### 5.3 Resultados históricos previos a la fase de autenticación · 28 de noviembre de 2026

- Compilación de `07_Aplicacion_CDC/CDC.sln` en Debug y Release: **0 advertencias, 0 errores**.
- Ejecución de `CDC.Pruebas`: **58 correctas, 0 fallidas** (verificación funcional previa a la autenticación).
- La aplicación inicia con LocalDB (`CDC_Demo_Local`) sin errores. No se usó `--restablecer-demo`.
- Estructura de 14 componentes visuales: todos tienen `.Designer.cs` y `.resx`, con controles reales y valores literales. **El Diseñador de Visual Studio no se abrió en esta sesión; esa comprobación sigue siendo manual.**

### 5.3 Resultados históricos anteriores (27 de noviembre de 2026)

- 38 diagramas UML generados desde el código y validados por reflexión.
- `CDC_Documentacion_Casos_de_Uso.docx` (70 páginas) y `CDC_Documentacion_Arquitectura_4mas1.docx` (27 páginas), abiertos y verificados en Word.
- Inspección visual de Azure SQL el 26 de noviembre: se observaron las tablas `Estudiante` (3), `IncidenciaNotificacion` (1), `Notificacion` (9), `NotificacionDestinatario` (23) y `Usuario` (5). **Eran observaciones visuales, no una auditoría.**

### 5.5 Comprobaciones pendientes

- Abrir el Diseñador de Visual Studio y revisar las pantallas, incluidas las dos de acceso. La compatibilidad se verificó solo de forma estática y por reflexión; el diseñador no se abrió en esta fase.
- Ejecutar `06_Base_de_Datos/00_Inspeccion_Esquema.sql` con un principal de solo lectura, exportar los resultados y completar `AUDITORIA_AZURE_SQL.md`. Falta confirmar o descartar las 12 incompatibilidades de `COMPARACION_ESQUEMAS.md`.
- Validar la tabla `IncidenciaNotificacion`. La Fase 3.2 la registró como observada, pero la Fase 4 la sigue listando como pendiente.
- Conectar los repositorios SQL (`Repositorio*Sql`) y probarlos contra `CDC_DB_Pruebas`. Hoy no están conectados ni probados contra Azure.
- Confirmar que `CDC.zip` y `CDC(1).zip` son equivalentes (D-01).
- Validar CU-01 y CU-05 contra sus fuentes originales cuando se reciban (D-24).
- Decidir la versión unificada de `Microsoft.Data.SqlClient` (D-13). Las versiones originales son 7.1.2 en CU-02/CU-03 y 6.1.3 en CU-04.
- Regenerar diagramas UML y documentos Word a partir del inventario técnico cuando se autorice.

## 6. Pendientes y prioridades para la entrega del 2 de diciembre

**Prioridad 1 · Imprescindible antes de la entrega**

1. Confirmar con la profesora la consigna y la rúbrica oficiales. La carpeta `01_Material_Profesora` está vacía. Confirmar también el formato de CU-02.1 (D-09, D-34) y el estatus de CU-06 a CU-08 (D-21).
2. Mantener verificable la suite completa en Windows con .NET 10 y registrar el resultado por fase.
3. Revisar en Visual Studio las pantallas del Diseñador, sin cambiar su contenido sin autorización.
4. Ensayar el recorrido de `08_Sustentacion/RECORRIDO_DEMOSTRACION.md` con Estudiante y Docente y datos ficticios. Confirmar el arranque en LocalDB y en memoria.
5. Tratar la credencial expuesta en la configuración de respaldo de CU-02, que está en el plan de integración, paso 1. La acción corresponde al titular de la cuenta. No reproducir el valor en ningún documento.

**Prioridad 2 · Importante para la defensa**

6. Ejecutar la inspección de solo lectura de Azure, con un principal autorizado, y completar la auditoría de esquema.
7. Confirmar `IncidenciaNotificacion` y la equivalencia `CDC.zip`/`CDC(1).zip`.
8. Recibir y validar los proyectos originales de CU-01 y CU-05.
9. Corregir el fragmento truncado en la línea 75 de `DECISIONES.md` (texto `egistro.log`. |` suelto bajo D-29). Requiere autorización, porque el archivo no está en el alcance de esta fase.
10. Ensayar la sustentación con un guion breve que cubra CU-02.1, la matriz de trazabilidad y los diagramas.

**Prioridad 3 · Después de la entrega o en la fase de integración**

11. Integración con Azure SQL: migración M0 a M6 en `CDC_DB_Pruebas`, con respaldo y reversión (D-15, D-19). No migrar `CDC_DB` antes de la demostración.
12. Integrar el acceso con Azure SQL solo en una fase autorizada (D-41, D-42).
13. Ampliaciones CU-06 a CU-08, solo si la docente las confirma.
14. Regenerar los 54 diagramas y los dos Word con `07_Aplicacion_CDC/herramientas/CDC.Documentacion` si el código cambia.

## 7. Mapa de documentos

| Documento | Uso |
|---|---|
| `README.md` | Entrada rápida al proyecto. |
| `AGENTS.md` | Este documento: estado, reglas y prioridades. |
| `REGLAS_PROYECTO.md` | Reglas de proyecto y alcance de la fase. |
| `DECISIONES.md` | Registro de decisiones D-01 a D-42. |
| `PROGRESO.md` | Resumen de estado y registro histórico por fase. |
| `AUDITORIA_TECNICA.md` | Auditoría estática de la Fase 0. |
| `07_Aplicacion_CDC/LEEME.md` | Guía de ejecución, persistencia, pruebas y diseñador. |
| `04_Documentacion_Final/13_PLAN_INTEGRACION.md` | Plan incremental de integración. |
| `04_Documentacion_Final/14_INVENTARIO_TECNICO.md` | Inventario de clases, métodos, interfaces, actores y relaciones para diagramas. |
| `04_Documentacion_Final/15_INVENTARIO_DIAGRAMAS.md` | Inventario de diagramas UML necesarios, existentes, con correcciones pendientes y faltantes. |
| `06_Base_de_Datos/` | Inspección, auditoría, comparación y plan de migración de Azure SQL. |
| `08_Sustentacion/RECORRIDO_DEMOSTRACION.md` | Guion de demostración. |

## 8. Antes de empezar

1. Leer este documento y, si la tarea afecta al diseño, `DECISIONES.md`.
2. Confirmar el alcance y los permisos de la fase. Si no están claros, preguntar antes de actuar.
3. Trabajar siempre sobre `07_Aplicacion_CDC/CDC.sln`.
4. Registrar cada cambio en `PROGRESO.md` sin borrar el historial.
