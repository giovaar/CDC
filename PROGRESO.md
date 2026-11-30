# Progreso de CDC

Entrega final prevista para el **2 de diciembre de 2026**. Resumen actualizado el **28 de noviembre de 2026**.

Solución oficial: `07_Aplicacion_CDC/CDC.sln` (proyectos CDC y CDC.Pruebas). Las copias `CDC.slnx` de la raíz y de `07_Aplicacion_CDC/` son antiguas y no se usan. Estado, verificación y prioridades: ver [AGENTS.md](AGENTS.md).

| Fase | Estado | Resultado |
|---|---|---|
| 0 · Organización y auditoría | Cerrada con salvedad de procedencia | Tres proyectos extraídos, estructura creada y revisión estática registrada. Para CU-02 se tomó la copia disponible en `../CDC.zip`. |
| 1 · Análisis funcional y requisitos | Cerrada | Siete documentos preliminares entregados. Permisos, alcance detallado y diseño de integración pendientes de aprobación. |
| 2 · Diseño arquitectónico | Cerrada | Diseño MVC, clases, datos, autenticación, 4+1 y plan incremental documentados. |
| 3 · Azure SQL y versión demostrable | Parcial | Inspección visual de 5 tablas el 26-nov. Script de inspección entregado; la exportación completa y la auditoría de esquema siguen pendientes. Persistencia de demostración y LocalDB. Azure SQL sin probar. |
| 4 · Finalización integral | Cerrada con pendientes | Solución `CDC.sln`. Resultado histórico de 53/53 pruebas, 38 diagramas y dos documentos Word (27-nov, no reejecutados). |
| 5 · Diseñador visual | Cerrada con comprobación pendiente | 14 pantallas con `.Designer.cs` y `.resx`. Comprobación manual en Visual Studio pendiente. |
| Continuidad · 28 de noviembre | En curso | `AGENTS.md`, `README.md`, plan de integración actualizado y prioridades para la entrega. Sin cambios de código ni de datos. Espera autorización para desarrollar. |
| Verificación · 28 de noviembre | Cerrada | Compilación Debug y Release sin errores ni advertencias. 53/53 pruebas aprobadas. Aplicación inicia con LocalDB. Diseñador de Visual Studio no abierto en esta sesión. |
| Correcciones · 28 de noviembre | Cerrada | Retiro del actor Administrativo (D-39). Dos actores activos: Estudiante y Docente. 52/52 pruebas aprobadas. Inventario técnico creado. |
| Consolidación funcional · 28 de noviembre | Cerrada | Verificación de permisos por actor, pruebas negativas, revisión de los ocho casos de uso, corrección de ramas administrativas residuales, ajuste de inventario técnico. 58/58 pruebas aprobadas. |
| Consolidación documental · 28 de noviembre | Cerrada | Actualización de documento de visión, actores, requisitos, reglas de negocio, catálogo de casos de uso, especificaciones, matriz de permisos, matriz de trazabilidad técnica, alcance y prioridades; inventario de diagramas pendientes. No se modificó código ni se regeneraron diagramas/Word. |
| Generación de diagramas · 28 de noviembre | Cerrada | Respaldo de diagramas previos; corrección de `CDC.Documentacion/Diagramas.cs` para retirar actor Administrativo y reflejar arquitectura real; regeneración de 38 diagramas PNG/PUML. No se generaron documentos Word ni archivos StarUML verificables. |
| Documento semestral preliminar · 29 de noviembre | Cerrada con pendientes | Generado `04_Documentacion_Final/CDC_DOCUMENTO_SEMESTRAL_PRELIMINAR.docx` y `.pdf` (104 páginas) desde `16_DOCUMENTO_SEMESTRAL_FINAL.md`. Índice general automático, portada institucional, placeholders para diagramas y capturas. Queda pendiente insertar los diagramas y capturas definitivos. |

## Registro del 25 de noviembre de 2026

- Se crearon las carpetas `01_Material_Profesora`, `02_Documentacion_Anterior`, `03_Proyectos_Originales`, `04_Documentacion_Final`, `05_Diagramas_UML`, `06_Base_de_Datos`, `07_Aplicacion_CDC` y `08_Sustentacion`.
- Se verificó que todos los archivos de los tres ZIP estuvieran presentes en sus carpetas de extracción. Los ZIP permanecen en sus ubicaciones de origen.
- Se revisaron 64 archivos técnicos de las extracciones, incluidos archivos de solución, formularios y pruebas. La revisión fue estática. No se compiló, ejecutó ni restauraron paquetes.
- CU-01 y CU-05 siguen pendientes de recepción. También queda pendiente confirmar si `CDC.zip` corresponde exactamente a la entrega denominada `CDC(1).zip`.
- Los hallazgos y la evidencia están en [AUDITORIA_TECNICA.md](AUDITORIA_TECNICA.md). Los criterios para avanzar están en [DECISIONES.md](DECISIONES.md).

## Fase 1 · 25 de noviembre de 2026

- Se revisaron los registros de la Fase 0, el informe CU-02 y la documentación del Parcial 3 de CU-04. La consigna y rúbrica oficial del semestral, las especificaciones consolidadas anteriores y las entregas CU-01 y CU-05 siguen pendientes.
- Se documentaron tres actores, 12 requisitos funcionales, cinco no funcionales y 11 especificaciones preliminares con trazabilidad a los cinco módulos originales.
- Se recomendó CU-02.1 para los diagramas y el prototipo. El análisis quedó en `04_Documentacion_Final`; la aprobación de las propuestas y el inicio de la siguiente fase siguen pendientes.

## Fase 2 · 25 de noviembre de 2026

- Se entregaron seis documentos de arquitectura y dos de datos. Se definieron siete diagramas preliminares y se cotejaron las firmas de CU-02.1.
- Permanecen pendientes la documentación oficial de la profesora, CU-01 y CU-05, y la comprobación del esquema y las condiciones de seguridad del entorno Azure SQL.
- El diseño se mantiene documental. Los diagramas definitivos y la implementación quedan pendientes de autorización.

## Fase 3.1 · 26 de noviembre de 2026 · Inspección de Azure SQL

- Objetivo vigente: versión demostrable el 27 de noviembre y correcciones de la profesora durante el fin de semana. Se agregan el requisito de identidad visual verde FISC y las ampliaciones CU-06 a CU-08, pendientes de confirmación.
- No hubo acceso de solo lectura autorizado. El único principal disponible es el login de la aplicación, que escribe datos, y no se usó. No se ejecutó ninguna consulta en Azure.
- Se entregó `06_Base_de_Datos/00_Inspeccion_Esquema.sql`, de solo lectura y para ejecutar manualmente en SSMS. Cubre tablas, columnas, claves, restricciones, índices, módulos, triggers, permisos, presencia por módulo y calidad de datos con totales.
- Se entregaron `AUDITORIA_AZURE_SQL.md`, `COMPARACION_ESQUEMAS.md` (12 incompatibilidades y 6 entidades compartidas) y `PLAN_MIGRACION.md` (etapas M0–M7 con reversión).
- Pendiente: ejecutar el script, registrar los resultados y confirmar o descartar las incompatibilidades. No se modificaron el código C# ni los proyectos originales.

## Fase 3.2 · 26 de noviembre de 2026 · Versión funcional para la demostración

- La inspección de Azure se ejecutó y se confirmaron visualmente cinco tablas: `Estudiante` (3), `IncidenciaNotificacion` (1), `Notificacion` (9), `NotificacionDestinatario` (23) y `Usuario` (5). No hay exportación (`inspeccion.txt` o `.rpt`) en el proyecto, así que la auditoría completa sigue pendiente y no se registraron columnas ni restricciones no verificadas.
- Se creó la solución unificada `07_Aplicacion_CDC/CDC.slnx` con los proyectos Núcleo, Persistencia.Demo, Persistencia.Sql, WinForms y Pruebas (.NET 10). Se reutilizaron las reglas de CU-02, CU-03 y CU-04. CU-01 y CU-05 son **implementaciones nuevas** basadas en CU-01.1, CU-01.2 y CU-05.1.
- La interfaz tiene menú lateral por rol, encabezado institucional, panel académico, paleta verde centralizada y selección de usuario ficticio, que no es un inicio de sesión.
- La persistencia es de demostración en memoria con datos ficticios. El repositorio de notificaciones para Azure SQL compila, pero no se probó contra Azure.
- La compilación termina sin errores ni advertencias y pasan 33 de 33 pruebas automatizadas (reglas, permisos, validaciones, duración, MVC y navegación de 3 roles por 17 pantallas). La aplicación arranca.
- `sql/10_DDL_Aditivo.sql` y su reversión se ensayaron en LocalDB: el script es idempotente, aplica las restricciones, revierte sin tocar los datos de CU-02 y se bloquea en `CDC_DB`. No se ejecutó nada en Azure.
- Pendiente: exportar los resultados de la inspección, ejecutar la etapa M0 de respaldo, aplicar la migración en `CDC_DB_Pruebas` y conectar los repositorios SQL. CU-01 y CU-05 están sujetos a validación con sus fuentes originales.

## Fase 4 · 27 de noviembre de 2026 · Finalización integral

- Se guardó un respaldo de la versión funcional anterior en `07_Aplicacion_CDC_respaldo_v1_20261127.zip`.
- La solución quedó en `CDC.sln` con dos proyectos: **CDC** (carpetas Modelo, Vista, Controlador, Datos, Estilos y Recursos; es el proyecto de inicio) y **CDC.Pruebas**. La herramienta `herramientas/CDC.Documentacion` genera los diagramas y los documentos Word.
- Persistencia: LocalDB (`CDC_Demo_Local`) se crea y siembra automáticamente y conserva los datos al cerrar. Si no está disponible se usa memoria. Azure SQL está preparado, pero no se conectó.
- Mejoras: CU-02 tiene pantallas de envío (`FrmNuevoAviso`) y de consulta separadas; CU-05 filtra por materia y estado. Se corrigieron desbordes al tamaño mínimo de ventana.
- Compilación sin errores ni advertencias. Pasan 48 de 48 pruebas: se conservaron las 33 anteriores y se añadieron pruebas de persistencia LocalDB (incluido el reinicio), integridad, reversión, MVC, ausencia de IA y de credenciales, y desbordes.
- Se generaron 38 diagramas UML en `05_Diagramas_UML`, validados contra el código por reflexión, y los documentos `CDC_Documentacion_Casos_de_Uso.docx` (70 páginas) y `CDC_Documentacion_Arquitectura_4mas1.docx` (27 páginas), ambos abiertos y verificados en Word. También se actualizaron la matriz de trazabilidad y el recorrido de demostración (`08_Sustentacion`).
- Pendiente: consigna oficial (la carpeta del material de la profesora está vacía), integrantes, exportación de la inspección de Azure, migración M0–M6, tabla `IncidenciaNotificacion` y proyectos originales de CU-01 y CU-05.

## Fase 5 · 27 de noviembre de 2026 · Diseñador visual

- Se guardó un respaldo en `07_Aplicacion_CDC_respaldo_v2_20261127.zip`.
- Las 14 pantallas tienen `.Designer.cs` y `.resx` con sus controles reales en `InitializeComponent()`, mientras que los eventos y el comportamiento siguen en el `.cs`.
- `ModuloBase` dejó de ser abstracta; su panel `Contenido` es protegido y heredable.
- `ModulosAmpliacion.cs` se dividió en `ModuloMaterias`, `ModuloCalendario` y `ModuloEstadisticas`.
- Los controles propios pasaron a `Estilos/Controles`, son públicos y tienen constructor sin parámetros.
- Compilación sin errores ni advertencias. Pasan 53 de 53 pruebas: las 48 anteriores y 5 de compatibilidad con el diseñador.
- Las capturas, los 38 diagramas y los dos documentos Word se regeneraron.
- No se pudo abrir el Diseñador de Visual Studio desde esta sesión: la compatibilidad se verificó de forma estática y por reflexión.

## Registro del 28 de noviembre de 2026 · Continuidad

- Se crearon `AGENTS.md` (instrucciones, reglas, estado de verificación y prioridades) y `README.md` (entrada breve que remite a `07_Aplicacion_CDC/LEEME.md`).
- Se actualizó el plan de integración (`04_Documentacion_Final/13_PLAN_INTEGRACION.md`) con el estado actual de cada paso.
- Se identificó la solución oficial y se marcaron como antiguas las copias `CDC.slnx` de la raíz y de `07_Aplicacion_CDC/`. No se eliminaron.
- Solo se modificó documentación Markdown. No se compiló, no se ejecutaron pruebas, no se conectó a Azure SQL y no se usó Git.
- Pendiente de revisión: el fragmento truncado en la línea 75 de `DECISIONES.md`.

## Registro del 28 de noviembre de 2026 · Verificación funcional

### Alcance autorizado

- Compilar la solución oficial `07_Aplicacion_CDC/CDC.sln` en Debug y Release.
- Ejecutar las 53 pruebas automatizadas de `CDC.Pruebas`.
- Verificar la estructura de los 14 formularios y UserControls (`.Designer.cs` y `.resx`).
- Comprobar el inicio de la aplicación con LocalDB.
- Identificar funcionalidades incompletas, simuladas o desconectadas.
- Corregir el fragmento documental roto de `DECISIONES.md`.

No se autorizó modificar código C#, bases de datos, diagramas, documentos Word, diseño visual, arquitectura, autenticación, IA ni eliminar respaldos.

### Resultados de compilación

- **Debug:** éxito, 0 advertencias, 0 errores.
- **Release:** éxito, 0 advertencias, 0 errores.

### Resultados de pruebas

- **53 correctas, 0 fallidas.**
- Cubrieron: sesión de demostración y selección por rol, CU-01 a CU-05, ampliaciones CU-06 a CU-08, navegación de los tres roles, persistencia LocalDB (creación, idempotencia, reinicio, integridad, reversión), separación MVC, ausencia de IA y credenciales, y compatibilidad con el diseñador visual.

### Inicio con LocalDB

- La aplicación inició sin errores usando el modo `LocalDb` predeterminado.
- Se terminó el proceso manualmente tras comprobar el arranque; no se usó `--restablecer-demo`, por lo que los datos locales existentes no se eliminaron.
- Las pruebas validaron la creación, siembra, conservación entre reinicios y scripts idempotentes de `CDC_Demo_Local`.

### Estructura de pantallas

Se verificó que los 14 componentes visuales tienen su archivo `.Designer.cs` y `.resx`:

| # | Componente | Tipo | Designer.cs | .resx |
|---|---|---|---|---|
| 1 | FrmPrincipal | Form | Sí | Sí |
| 2 | FrmSeleccionUsuario | Form | Sí | Sí |
| 3 | ModuloBase | UserControl (base) | Sí | Sí |
| 4 | ModuloInicio | UserControl | Sí | Sí |
| 5 | ModuloActividades | UserControl | Sí | Sí |
| 6 | FrmActividad | Form | Sí | Sí |
| 7 | ModuloNotificaciones | UserControl | Sí | Sí |
| 8 | FrmNuevoAviso | Form | Sí | Sí |
| 9 | ModuloValidacion | UserControl | Sí | Sí |
| 10 | ModuloHabitos | UserControl | Sí | Sí |
| 11 | ModuloHistorial | UserControl | Sí | Sí |
| 12 | ModuloMaterias | UserControl | Sí | Sí |
| 13 | ModuloCalendario | UserControl | Sí | Sí |
| 14 | ModuloEstadisticas | UserControl | Sí | Sí |

- Los archivos `.Designer.cs` revisados contienen `InitializeComponent()` con controles reales y valores literales, consistentes con D-37.
- **No se pudo abrir el Diseñador de Visual Studio en esta sesión.** Esa comprobación sigue siendo manual y queda pendiente.

### Funcionalidades por rol

Según las pruebas ejecutadas:

- **Estudiante:** ve actividades de sus grupos, bandeja de notificaciones, historial de hábitos, historial académico, calendario, estadísticas y materias. No puede emitir avisos ni validar evaluaciones.
- **Docente:** publica y actualiza actividades en sus grupos, valida respuestas de sus evaluaciones, consulta el avance individual y ve sus grupos en materias.
- **Administrativo:** puede emitir avisos institucionales y consultar el catálogo de materias. El ámbito exacto de emisión institucional está pendiente de definición (D-07).

### Funcionalidades incompletas, simuladas o desconectadas

| # | Funcionalidad | Estado | Detalle |
|---|---|---|---|
| 1 | Autenticación real | Simulada | La selección de usuario es ficticia (D-26). No hay inicio de sesión ni contraseñas. |
| 2 | Azure SQL | Desconectada | El modo `AzureSql` está preparado en código, pero no se ha configurado ni probado contra Azure. Si se selecciona sin configurar, cae a memoria. |
| 3 | Ámbito institucional administrativo | Pendiente | `AmbitoAcademico` y `ModuloInicio` indican que el alcance de emisión institucional requiere definición docente (D-07). |
| 4 | CU-06, CU-07, CU-08 | Ampliaciones propuestas | Funcionan en modo de consulta con datos ficticios, pero están desacopladas y pendientes de confirmación docente (D-21). |
| 5 | Proyectos originales CU-01 y CU-05 | Pendientes de recepción | Las funcionalidades actuales son implementaciones nuevas basadas en especificaciones (D-24). |
| 6 | Credencial expuesta en respaldo de CU-02 | Pendiente | Identificada en el plan de integración original. No se expone el valor; requiere acción del titular. |

### Correcciones realizadas

- Se eliminó el fragmento truncado `egistro.log`. |` en `DECISIONES.md` (línea 75). Era un residuo duplicado de la fila D-29; el contenido original ya estaba completo en la línea anterior.

### Pendientes que requieren autorización para avanzar

1. Abrir realmente el Diseñador de Visual Studio y revisar las 14 pantallas.
2. Conectar y probar Azure SQL con un principal de solo lectura autorizado.
3. Definir autenticación y permisos reales.
4. Recibir los proyectos originales de CU-01 y CU-05.
5. Confirmar con la docente el alcance de CU-06 a CU-08.

## Registro del 28 de noviembre de 2026 · Correcciones académicas finales

### Alcance

- Trabajar exclusivamente sobre `07_Aplicacion_CDC/CDC.sln`.
- Retirar el actor Administrativo del alcance activo por decisión docente (D-39).
- Mantener Estudiante y Docente como actores principales.
- No transferir permisos administrativos al docente.
- Conservar CU-06, CU-07 y CU-08 como ampliaciones propuestas.
- Mantener compatibilidad con Windows Forms Designer.
- Adaptar datos de demostración sin eliminar registros históricos ni restablecer bases de datos.
- Actualizar pruebas y documentación Markdown.
- Generar inventario técnico para diagramas posteriores.

### Respaldo

- Se creó `07_Aplicacion_CDC_respaldo_v3_20261128.zip` con la versión anterior a las correcciones.

### Cambios en código

- `Datos/Demo/DatosDemostracion.cs`: se eliminó el usuario administrativo Patricia Núñez (id 20). El aviso "Calendario de sustentaciones" ahora tiene como emisor al docente Ricardo Gómez (id 11).
- `Vista/FrmPrincipal.cs`: los módulos `inicio`, `notificaciones` y `materias` ya no incluyen `Rol.Administrativo`.
- `Vista/Modulos/ModuloInicio.cs` y `.Designer.cs`: se eliminó el caso administrativo y el control `lblInfoAdministrativo`.
- `Vista/Modulos/ModuloNotificaciones.cs`: se actualizó el ámbito de envío a "estudiantes de sus grupos" (solo Docente).
- `Controlador/ControladorNotificaciones.cs`: envío, destinatarios y enviadas ahora exigen solo `Rol.Docente`.
- `Controlador/AmbitoAcademico.cs`: el caso por defecto ahora lanza `UnauthorizedAccessException`; no hay ámbito administrativo.
- `Modelo/Enumeraciones.cs`: se conserva `Rol.Administrativo` para compatibilidad con datos históricos, pero no se usa.

### Cambios en pruebas

- `CDC.Pruebas/PruebasControladores.cs`: seis usuarios ficticios; se eliminaron las pruebas de administrativo; se ajustó CU-02 para validar envío docente.
- `CDC.Pruebas/PruebasInterfaz.cs`: se eliminó el usuario 20 (administrativo) del recorrido de navegación.
- `CDC.Pruebas/PruebasPersistencia.cs`: ajuste de conteos de usuarios sembrados a 6.

### Documentación

- Se creó `04_Documentacion_Final/14_INVENTARIO_TECNICO.md` con actores, casos de uso, requisitos, clases, controladores, vistas, datos, patrones, despliegue y matriz de permisos.
- Se actualizaron `AGENTS.md` y `DECISIONES.md` (D-39).

### Verificación

- **Debug:** 0 advertencias, 0 errores.
- **Release:** 0 advertencias, 0 errores.
- **Pruebas:** 52 correctas, 0 fallidas.
- **Arranque:** la aplicación inicia con LocalDB sin errores.
- **Diseñador:** no se abrió Visual Studio en esta sesión; la compatibilidad se verificó por reflexión.

### Notas

- El esquema SQL LocalDB aún permite el valor `'Administrativo'` en la restricción `CK_Usuario_Rol`, por compatibilidad con bases existentes. La aplicación no lo crea ni lo selecciona.
- No se regeneraron diagramas UML ni documentos Word.

## Registro del 28 de noviembre de 2026 · Consolidación funcional final

### Alcance

- Trabajar exclusivamente sobre `07_Aplicacion_CDC/CDC.sln`.
- Garantizar que los usuarios administrativos históricos no aparezcan en la selección ni accedan a funciones activas.
- Verificar permisos de Estudiante y Docente, especialmente el envío de notificaciones limitado a sus grupos.
- Agregar pruebas negativas de permisos y corregir regresiones.
- Revisar los ocho casos de uso (CU-01 a CU-08) y corregir errores funcionales evidentes sin ampliar el alcance.
- Comprobar la persistencia LocalDB sin restablecer ni eliminar datos.
- Conservar la compatibilidad con Windows Forms Designer.
- Completar `14_INVENTARIO_TECNICO.md` con nombres exactos, atributos, métodos, relaciones, multiplicidades, secuencias de llamadas, dependencias y patrones.
- Identificar las pruebas asociadas a cada requisito y caso de uso para la matriz de trazabilidad.
- Documentar dependencias reales entre paquetes, componentes e interfaces, y los patrones efectivamente implementados.

### Correcciones de errores funcionales

| Archivo | Problema | Corrección |
|---|---|---|
| `Controlador/ControladorInicio.cs` | La rama `default` del `switch` por rol aún simulaba un resumen administrativo y llamaba a `ObtenerEnviadasAsync`, que rechaza roles no docentes. | Se reemplazó por `throw new UnauthorizedAccessException` para cualquier rol distinto de Estudiante o Docente. |
| `Vista/Modulos/ModuloInicio.cs` | La rama `default` mostraba indicadores de estudiante para cualquier rol no contemplado. | Se reemplazó por `throw new InvalidOperationException`. |
| `Controlador/ControladorHabitos.cs` | `ObtenerActividadesAsync` no exigía rol Estudiante. | Se agregó `Sesion.ExigirRol(Rol.Estudiante)`. |
| `Controlador/ControladoresAmpliacion.cs` | `ControladorMaterias.ObtenerMateriasAsync` no exigía rol activo explícitamente; `ControladorEstadisticas.ObtenerResumenAsync` delegaba la validación a `IdEstudianteActual`. | Se agregó `ExigirRol` en ambos métodos. |

### Pruebas agregadas

- `PruebasControladores.cs`:
  - Usuario administrativo no aparece en la selección.
  - Selección de administrativo rechazada.
  - Aviso histórico reasignado a docente aparece en enviadas y bandeja.
  - Docente no envía fuera de sus grupos.
  - Estudiante no accede a funciones exclusivas del docente.
  - Docente no accede a funciones exclusivas del estudiante.

### Verificación

- **Debug:** 0 advertencias, 0 errores.
- **Release:** 0 advertencias, 0 errores.
- **Pruebas:** 58 correctas, 0 fallidas.
- **Arranque con LocalDB:** correcto; no se usó `--restablecer-demo`.
- **Diseñador:** no se abrió Visual Studio en esta sesión; compatibilidad verificada por reflexión.

### Inventario técnico

- Se actualizó `04_Documentacion_Final/14_INVENTARIO_TECNICO.md`:
  - Se corrigió la ubicación de `ControladorMaterias`, `ControladorCalendario` y `ControladorEstadisticas`: se definen en `Controlador/ControladoresAmpliacion.cs`.
  - Se actualizó la descripción de `ControladorInicio` y `ControladorHabitos` con las validaciones de rol agregadas.
  - Se ajustó la tabla de pruebas para mostrar las pruebas relacionadas por funcionalidad y el total de la suite (58/58).
  - Se mantuvieron los nombres exactos de clases, atributos, métodos, parámetros, retornos, relaciones, multiplicidades, secuencias de llamadas, interfaces de repositorios, tablas, dependencias, patrones y matriz de permisos.

### Pendientes

1. Abrir el Diseñador de Visual Studio y revisar las 14 pantallas (comprobación manual).
2. Conectar y probar Azure SQL con un principal de solo lectura autorizado.
3. Recibir y validar los proyectos originales de CU-01 y CU-05.
4. Confirmar con la docente el alcance de CU-06 a CU-08.
5. Regenerar diagramas UML y documentos Word a partir del inventario técnico cuando se autorice.

## Registro del 28 de noviembre de 2026 · Consolidación documental semestral

### Alcance

- Preparar la documentación final para Ingeniería de Software II, UTP, Grupo 2, profesora Gloria Bennett.
- Trabajar exclusivamente sobre `07_Aplicacion_CDC/CDC.sln` como solución oficial.
- No modificar el código de la aplicación.
- No reincorporar el actor Administrativo ni la autenticación real.
- No modificar Azure SQL ni eliminar archivos históricos.
- No instalar herramientas ni realizar gastos.
- No regenerar diagramas UML ni documentos Word definitivos en esta fase.

### Documentos actualizados o creados

| Archivo | Acción | Contenido principal |
|---|---|---|
| `04_Documentacion_Final/01_DOCUMENTO_VISION.md` | Actualizado | Visión, objetivos generales y específicos, alcance, exclusiones, restricciones, supuestos. |
| `04_Documentacion_Final/02_ACTORES_Y_PERMISOS.md` | Actualizado | Actores activos (Estudiante, Docente), actor retirado (Administrativo), descripción de actores, matriz de permisos, reglas de control de acceso. |
| `04_Documentacion_Final/03_REQUISITOS.md` | Actualizado | Requisitos funcionales, no funcionales y reglas de negocio con trazabilidad a casos de uso. |
| `04_Documentacion_Final/04_CATALOGO_CASOS_DE_USO.md` | Actualizado | Casos originales implementados, ampliaciones propuestas, casos transversales fuera de alcance, relaciones UML. |
| `04_Documentacion_Final/05_ESPECIFICACIONES_CASOS_DE_USO.md` | Actualizado | Especificaciones completas de CU-01.1 a CU-08.1 y CU-T01/T02, con flujos normales, alternativos y requerimientos especiales. |
| `04_Documentacion_Final/06_MATRIZ_TRAZABILIDAD.md` | Actualizado | Matriz completa con identificador, tipo, fuente, objetivo, caso de uso, criterio de aceptación, prueba, estado, vista, controlador, modelo, persistencia/tabla y diagramas relacionados. |
| `04_Documentacion_Final/07_ALCANCE_Y_PRIORIDADES.md` | Actualizado | Clasificación de funcionalidades, fuentes y faltantes, caso central de defensa, orden propuesto, decisiones pendientes. |
| `04_Documentacion_Final/15_INVENTARIO_DIAGRAMAS.md` | Creado | Inventario de 30 diagramas necesarios, estado (existente/corrección/faltante), inconsistencias detectadas y recomendaciones. |

### Decisiones documentales relevantes

- Se conservan los identificadores históricos RF-01 a RF-12, RNF-01 a RNF-05 y CU-01 a CU-05.
- Se agregan RF-13 (calendario), RF-14 (estadísticas) y RF-15 (rechazo de administrativos) para reflejar el estado actual.
- Se agregan reglas de negocio RN-01 a RN-15 documentadas en `03_REQUISITOS.md`.
- CU-06, CU-07 y CU-08 se mantienen como ampliaciones propuestas implementadas, pendientes de aprobación académica (D-21).
- CU-T01 y CU-T02 se documentan como fuera del alcance activo porque la selección de usuario es ficticia (D-26).

### Verificación

- No se ejecutaron compilaciones ni pruebas en esta fase porque no se modificó código.
- La última verificación funcional previa registró 58 pruebas correctas, 0 fallidas (28 de noviembre de 2026).
- No se modificaron archivos de código C#, bases de datos, diagramas ni documentos Word.

### Inconsistencias detectadas

1. Los diagramas UML existentes (`05_Diagramas_UML`) aún reflejan tres actores incluyendo Administrativo; deben corregirse antes de la entrega final.
2. Los diagramas de paquetes y componentes de la Fase 2 describen una arquitectura de tres proyectos (`CDC.WinForms`, `CDC.Nucleo`, `CDC.Sql`) que no se implementó; la solución real tiene dos proyectos (`CDC`, `CDC.Pruebas`) según D-30.
3. No existe un diagrama de comunicación individual por caso de uso; solo hay `Procesos_Comunicacion_CU02`.
4. `01_Material_Profesora` y `02_Documentacion_Anterior` están vacíos; no se cuenta con consigna ni rúbrica oficial del semestral.

### Pendientes

1. Confirmar con la profesora la consigna y rúbrica oficiales.
2. Corregir los diagramas UML para reflejar dos actores activos y la arquitectura real.
3. Abrir el Diseñador de Visual Studio y revisar las 14 pantallas.
4. Ejecutar las 58 pruebas en Windows con .NET 10.
5. Regenerar documentos Word y diagramas definitivos cuando se autorice.
6. Recibir y validar proyectos originales de CU-01 y CU-05.
7. Conectar y probar Azure SQL con principal de solo lectura autorizado.

Quedo a la espera de instrucciones para la siguiente fase.


## 28 de noviembre de 2026 · Generación definitiva de diagramas UML

- Respaldo previo en `05_Diagramas_UML/revision/respaldo_previo_20261128.zip` con 38 fuentes y 38 imágenes.
- Catálogo de 54 pares PlantUML y PNG. Agregadas seis secuencias y diez comunicaciones. Actualizado CU-02.1 y separadas las interacciones de Estudiante y Docente. CU-06 a CU-08 identificados como ampliaciones implementadas pendientes de aprobación académica.
- Actualizadas las vistas generales de casos de uso, clases, paquetes, componentes y despliegue. Distinción explícita entre el arranque histórico en LocalDB, la integración pendiente con Azure y el proyecto de verificación `CDC.Pruebas`.
- Actualizadas las referencias de la matriz de trazabilidad y el inventario. Comprobados los nombres de operaciones de las 16 secuencias contra el ensamblado disponible. Revisadas miniaturas de los 54 PNG y registrada la revisión pendiente a tamaño de inserción en Word.
- StarUML mostró un error de Windows antes de abrir el proyecto de prueba. Se conserva la colección en fuentes PlantUML y PNG y se detalla el intento en `05_Diagramas_UML/staruml/LEEME.md`.
- Fase cerrada con alcances y pendientes en `05_Diagramas_UML/revision/INFORME.md`. Sin cambios en código de aplicación, bases de datos ni documentos Word.

### Seguimiento de StarUML

- Un intento de arranque sin archivo volvió a mostrar un error de aplicación de Windows. La validación de un proyecto mínimo y del archivo maestro queda pendiente. Se conservaron los diagramas, la matriz y el inventario.

## 28 de noviembre de 2026 · Correcciones documentales académicas

- Actualizados los requisitos y reglas para explicitar el cambio de estado del seguimiento individual, la selección de usuario en la demostración, el alcance histórico de RF-09 y RF-10, las materias de CU-04 frente a CU-06 y el límite de 366 días.
- Separadas la trazabilidad académica y la técnica con los mismos 38 identificadores. Se distinguieron las pruebas MVC, la revisión documental UML, la revisión visual pendiente del Diseñador y la verificación de Memoria y LocalDB frente a la integración pendiente de Azure SQL.
- El inventario distingue 54 diagramas lógicos, 54 PNG y 54 fuentes PlantUML. Vincula las 11 comunicaciones existentes con sus secuencias e identifica cinco pendientes de las ampliaciones CU-06 a CU-08. Se mantuvo su estado de aprobación académica pendiente.
- Verificación documental de identificadores y enlaces. Sin cambios en código, diagramas, archivos Word ni bases de datos.

## 28 de noviembre de 2026 · Autenticación y datos académicos

- Respaldo previo `07_Aplicacion_CDC_respaldo_pre_autenticacion_20261128_223230.zip`, con 122 entradas y sin `bin` ni `obj`. Se trabajó sobre `07_Aplicacion_CDC/CDC.sln`.
- Acceso con alias o correo, contraseña PBKDF2-SHA256 (600 000 iteraciones, salt aleatorio individual y comparación segura), bloqueo de 15 minutos tras cinco fallos y cierre del contexto de sesión. El rol proviene del perfil activo. La selección directa se limita a pruebas.
- Registro de estudiante mediante invitación individual de un solo uso. Se conservan las matrículas autorizadas. Los seis perfiles ficticios se aprovisionan según `07_Aplicacion_CDC/ACCESO_DEMOSTRACION.md`. Las credenciales se suministran por proceso.
- Catálogo ficticio de cinco materias y ejemplos coherentes. Scripts `20_Acceso_Aditivo.sql`, su reversión condicionada y `21_Catalogo_Demo_Local.sql` para bases ficticias anteriores. La migración conserva filas e identificadores anteriores. Azure SQL queda pendiente.
- Debug de la solución oficial: 0 advertencias y 0 errores. Se ejecutaron las 67 pruebas (58 previas y nueve nuevas). Resultado: **60 correctas y siete fallidas**. Las siete dependen de LocalDB. `MSSQLLocalDB` devolvió error 50, «Cannot create an automatic instance», antes de ejecutar SQL. El arranque manual de la instancia devolvió el mismo fallo. Pasaron las pruebas del acceso en memoria, de regresión con sesión autenticada y de estructura estática de formularios.
- Pendientes la prueba de migración y de persistencia real de cuentas en LocalDB, y la apertura visual de los dos formularios nuevos en el Diseñador. No se ejecutaron scripts en una base de demostración ni se contactó Azure SQL. Los 54 diagramas y los Word quedan para la fase documental posterior.

## Simplificación de credenciales de demostración · D-43

- Registro y aprovisionamiento comparten la validación de 6 a 128 caracteres para Memoria y LocalDB de demostración, sin exigir mayúsculas, números ni símbolos. La política predeterminada mantiene un mínimo de 12. Los hashes y las cuentas previas se conservan.
- La guía de acceso permite preparar varias cuentas con una sola ejecución de `--provisionar-demo` y un solo resumen. Se comprueba que repetir el lote no sustituya contraseñas existentes.
- Debug compiló con 0 advertencias y 0 errores. Resultado actual de la suite: 61 correctas y 7 fallidas. Pasaron las pruebas de longitud, registro y aprovisionamiento en memoria. Las siete de LocalDB fallaron en este entorno antes de ejecutar SQL con el error 50 al iniciar la instancia automática. La ejecución manual anterior en Windows, reportada por el usuario, registró 67 correctas y 0 fallidas antes de esta corrección.

## 29 de noviembre de 2026 · Cierre de la aplicación

- Implementada D-44 en `07_Aplicacion_CDC/CDC.sln`. La captura enmascarada de la contraseña común prepara los siete perfiles definitivos y conserva las credenciales e invitaciones emitidas. Se mantuvo la política previa de D-43 y el registro individual de D-42.
- La misma siembra prepara en Memoria y LocalDB las cinco materias, grupos, matrículas, tareas, evaluaciones, avisos y hábitos. Gloria Bennett tiene Ingeniería de Software II. Los cuatro grupos asignados a Misael Reyes son simulados. La migración local usa claves asignadas por la base, conserva los registros anteriores y registra su versión en la misma transacción.
- Se cerró la exposición mutable de las matrículas de `Grupo`. Se mantuvo el controlador de sesión y se reutilizó el formulario de acceso para la captura. Pasaron las comprobaciones de separación MVC y de compatibilidad estructural con el Diseñador.
- Debug compiló con 0 advertencias y 0 errores, pasando `TargetPlatformMoniker` en la línea de comandos para evitar la consulta de una ruta de SDK inaccesible desde el entorno. La suite final arrojó 62 correctas y 7 fallidas. Pasaron CU-01 a CU-05, acceso, registro, cierre, roles, permisos y la nueva prueba de las siete cuentas en memoria.
- Las siete fallidas requieren una instancia LocalDB que pudo abrirse en fases históricas, pero en esta sesión devolvió el error 50 al intentar crear la instancia automática, antes de ejecutar SQL. Quedan pendientes la prueba real de la migración y de persistencia de cuentas, y la apertura visual en el Diseñador de Visual Studio. El entorno de verificación no aplicó la migración ni eliminó datos existentes.
- Se actualizaron las instrucciones de acceso, decisiones e inventario técnico. Los diagramas UML y documentos académicos quedaron fuera de la edición coordinada. CU-06 a CU-08 siguen pendientes de aprobación. La demostración en Memoria está verificada; el congelamiento para LocalDB queda pendiente.

## 29 de noviembre de 2026 · Congelación de la versión final

- Congelada la implementación identificada como **CDC · Versión final 2026-11-29** en `07_Aplicacion_CDC/CDC.sln`.
- El usuario confirmó desde Windows PowerShell que `MSSQLLocalDB` inició con SQL Server LocalDB 17.0.4025.3. Dos ejecuciones consecutivas de la suite completa registraron **69 correctas y 0 fallidas** en cada ejecución. También confirmó el aprovisionamiento y el inicio de sesión con las nuevas cuentas.
- Se verificaron las 155 entradas del respaldo `07_Aplicacion_CDC_version_final_20261129.zip` y las 133 huellas de `07_Aplicacion_CDC/MANIFIESTO_SHA256.txt`. Se conservaron 17 capturas de la ejecución automatizada en `07_Aplicacion_CDC/evidencias/2026-11-29/` tras revisar que no mostraran contraseñas.
- La validación remota de Azure SQL, la apertura visual de todos los formularios en Visual Studio Designer y la aprobación académica de CU-06 a CU-08 siguen pendientes.

## 29 de noviembre de 2026 · Generación del documento semestral preliminar en Word

### Alcance

- Crear una versión preliminar avanzada del documento semestral final de CDC, lista para recibir los diagramas StarUML definitivos.
- No modificar el código C#, las bases de datos, los diagramas UML, el documento maestro Markdown ni los documentos Word anteriores.
- No instalar herramientas adicionales fuera del entorno virtual ya creado.

### Archivos generados

| Archivo | Descripción |
|---|---|
| `04_Documentacion_Final/CDC_DOCUMENTO_SEMESTRAL_PRELIMINAR.docx` | Word preliminar con portada, índice automático, contenido académico, placeholders para diagramas y capturas. |
| `04_Documentacion_Final/CDC_DOCUMENTO_SEMESTRAL_PRELIMINAR.pdf` | Exportación para revisión visual; 104 páginas. |

### Cambios en el script de generación

- `04_Documentacion_Final/generar_docx_preliminar.py`:
  - Se conserva la portada institucional del maestro Markdown.
  - Se elimina el índice general manual y se reemplaza por un marcador `[TOC_PLACEHOLDER]` que Word convierte en un TOC automático actualizado.
  - Se corrige la salida de la tabla de metadatos para que el contenido posterior no quede anidado dentro de ella.
  - Se ajustan los encabezados importados: la portada usa estilos Título/Subtítulo y el contenido se eleva un nivel (Heading 2 → Heading 1).
  - Se insertan recuadros placeholder para ocho figuras principales y las capturas históricas disponibles, con notas de estado.

### Validación

- **Páginas:** 104.
- **Párrafos:** 678.
- **Tablas:** 35.
- **Imágenes inline:** 6.
- **Encabezados:** 24 Heading 1, 58 Heading 2, 22 Heading 3.
- **Marcadores residuales:** ninguno (`[TOC_PLACEHOLDER]`, `[[FIGURA_*]]`, `[[CAPTURAS_INTERFAZ]]` no aparecen en el documento).
- **Índice general:** automático, con hipervínculos y números de página.

### Pendientes

1. Esperar la entrega definitiva de los diagramas StarUML y reemplazar los placeholders (secciones 7.2, 10, 11, 13 y 14).
2. Regenerar las capturas de los formularios de acceso y registro tras abrirlos en el Diseñador.
3. Actualizar los índices de figuras y tablas en Word una vez insertados los elementos definitivos.
4. Revisar el documento en Word antes de la entrega del 2 de diciembre de 2026.

## 29 de noviembre de 2026 · Preparación local para GitHub

- Se inicializó Git en la rama `main` y se prepararon la guía de inicio y el flujo de colaboración del Grupo 2.
- Se excluyeron originales, respaldos, copias antiguas, datos locales, secretos y archivos generados. Los archivos locales se conservaron.
- La publicación queda a cargo del titular desde PowerShell General. La revisión de seguridad de los documentos y las capturas pendientes debe completarse antes del primer commit. La aplicación congelada y sus pruebas no se modificaron.
- El entorno denegó la creación de `.git/index.lock` durante `git add`. El índice quedó vacío y aún no hay commit inicial ni ramas de colaboración materializadas.
