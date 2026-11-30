# Decisiones de CDC

Registro del **25 de noviembre de 2026**.

| ID | Decisión | Justificación y seguimiento |
|---|---|---|
| D-01 | Usar `../CDC.zip` como evidencia disponible de CU-02. | Contiene la solución principal y sus archivos C#, SQL y proyecto coinciden por hash con la copia local revisada. La equivalencia con `CDC(1).zip` queda pendiente de confirmación. |
| D-02 | Adoptar CU-02 como candidato a aplicación base. | Tiene navegación principal y un flujo de notificaciones con separación MVC y persistencia Azure SQL. La adopción definitiva depende de identidad y permisos, configuración segura, esquema común y validación de los módulos restantes. |
| D-03 | Proponer un contrato de identidad y datos central. | Los tres módulos consultan estructuras distintas para estudiantes. Se deberá verificar el esquema Azure y acordar claves, propiedad de datos y permisos antes de migrar. |
| D-04 | Conservar el flujo manual de CU-03 en la propuesta de integración. | La validación y calificación manual ya están conectadas a la vista. Dejar fuera del alcance de integración la heurística de similitud y las referencias IA, conforme a la regla del proyecto. |
| D-05 | Reutilizar la lógica de hábitos evitando escrituras de perfil desde el caso de uso integrado. | CU-04 valida y guarda hábitos, pero su repositorio también crea o actualiza al estudiante. La integración debe resolverlo con la identidad autenticada y el propietario del perfil. |

D-02 a D-05 orientan la evaluación. Su ejecución requiere autorización para la siguiente fase.

## Fase 1 · Estado de decisiones

| ID | Estado | Decisión o propuesta |
|---|---|---|
| D-01 | Aplicada en Fase 0, equivalencia pendiente | La auditoría se apoya en la copia local `CDC.zip`. Falta confirmar el ZIP nombrado originalmente. |
| D-02 | Pendiente de aprobación | CU-02 como candidato a base de integración. |
| D-03 | Requisito aprobado, diseño pendiente | Mantener Azure SQL centralizado. Aprobar posteriormente fuente de identidad, claves, esquema y migración. |
| D-04 | Exclusión de IA aprobada, adaptación pendiente | Conservar la revisión manual en CU-03. Aprobar la adaptación de campos y persistencia antes de tocar código. |
| D-05 | Pendiente de aprobación | Integrar hábitos con la identidad autenticada y separar escrituras sobre el perfil. |
| D-06 | Aprobada por la autorización de Fase 1 | Conservar los cinco identificadores originales. CDC complementa la actividad académica y se excluyen la sustitución de Moodle y las integraciones directas con Moodle o Microsoft Forms sin evidencia. |
| D-07 | Pendiente de aprobación | Validar la matriz de permisos por pertenencia, asignación y propiedad. Definir quién mantiene materias, cuál es el ámbito de emisión administrativo y cómo se resuelven cuentas con varios roles. |
| D-08 | Pendiente de aprobación | Validar los flujos de CU-01 y CU-05 con sus fuentes. Confirmar la diferencia entre historial de actividades e historial de hábitos. |
| D-09 | Pendiente de aprobación | Usar CU-02.1 para secuencia, comunicación, clases y prototipo, sujeto a la consigna oficial. |
| D-10 | Pendiente de aprobación | Diferir calendario, estadísticas nuevas, metas y edición de perfil. Mantener los conteos de bandeja y priorizar sesión y catálogo de consulta. |

La autorización de Fase 1 se limita al análisis y la documentación. La siguiente fase requiere autorización.

## Fase 2 · Estado actualizado de decisiones

| ID | Estado | Decisión o propuesta |
|---|---|---|
| D-02 | Aprobada para diseño | CU-02 es la base provisional. Confirmar su procedencia y verificar integración antes de consolidarla. |
| D-03 | Aprobada para diseño, esquema pendiente | C#, WinForms, MVC, persistencia separada y Azure SQL centralizado. Validar claves, datos y restricciones del recurso desplegado. |
| D-04 | Aprobada para diseño | Excluir IA del destino integrado y conservar revisión manual. |
| D-05 | Propuesta de diseño | Asociar hábitos al estudiante autenticado y separar cambios de perfil. Confirmar el cruce de identidades. |
| D-07 | Roles aprobados, permisos detallados pendientes | Estudiante, Docente y Administrativo. Está autorizada la propuesta de gestión de materias por Administrativo habilitado. Confirmar habilitación, fuente de grupos, alcance de emisión y cuentas con varios roles. |
| D-08 | Pendiente de recepción | Reservar integración de CU-01 y CU-05. Validar comportamiento, fuentes y esquema al recibirlos. |
| D-09 | Aprobada como candidatura | CU-02.1 es el candidato principal de sustentación. Confirmar formato y contenido con la consigna oficial de la profesora. |
| D-10 | Aprobada para diseño | Priorizar los cinco módulos originales sobre mejoras opcionales. |
| D-11 | Propuesta de diseño | Autenticación centralizada con hash seguro. Evaluar cuentas contenidas individuales, su política de credenciales, aprovisionamiento y permisos SQL por principal. |
| D-12 | Propuesta de diseño | Transacción de envío en Azure SQL con verificación de ámbito y clave de solicitud. Validar aislamiento y compatibilidad con datos históricos. |
| D-13 | Propuesta de diseño | Solución con WinForms, Núcleo, Sql y Tests. Confirmar versión unificada de SqlClient en entorno autorizado. |

Las aprobaciones de esta fase aplican al diseño. La ejecución de la integración, los cambios de datos y la elaboración de diagramas definitivos requieren la autorización y evidencia correspondientes.

## Fase 3.1 · 26 de noviembre de 2026

| ID | Estado | Decisión o propuesta |
|---|---|---|
| D-14 | Aplicada | No conectar a Azure SQL sin un principal de solo lectura autorizado. La inspección se realiza mediante el script manual `00_Inspeccion_Esquema.sql`. |
| D-15 | Propuesta | Consolidar en `CDC_DB` con cambios solo aditivos, probados primero en la copia `CDC_DB_Pruebas`, con respaldo PITR, copia y BACPAC, y script de reversión por etapa. |
| D-16 | Propuesta | Renombrar la `Actividad` de CU-04 a `ActividadEstudio` en destino y reservar `ActividadAcademica` para CU-01. |
| D-17 | Propuesta | `Usuario` + `Estudiante` de CU-02 son la forma canónica. `Docente` de CU-03 pasa a `Usuario` con rol Docente. Los cruces se hacen con tablas de correspondencia, nunca por igualdad de IDs entre bases. |
| D-18 | Aplicación de D-04 | No migrar `Respuesta.similitud` ni `Respuesta.sugerenciaIA`. Los datos se conservan en el origen. |
| D-19 | Propuesta para la demostración | No migrar `CDC_DB` antes del 27 de noviembre. Demostrar CU-02 sobre la base actual y CU-03 y CU-04 sobre la copia de pruebas si se autoriza, o sobre sus bases originales. Usar solo identidades de prueba. |
| D-20 | Requisito registrado, provisional | Identidad visual verde FISC: #123D2B, #247A48, #4CAF70, fondo #F2F6F3 y paneles #FFFFFF. Ventana principal con menú lateral y navegación adaptada al rol. Se implementará en una fase posterior. |
| D-21 | Pendiente de confirmación docente | CU-06 a CU-08 son ampliaciones desacopladas y de solo lectura. Los cinco casos originales tienen prioridad. Se mantiene la exclusión de inicio de sesión, gestión de cuentas e IA. |

## Fase 3.2 · 26 de noviembre de 2026

| ID | Estado | Decisión |
|---|---|---|
| D-22 | Aplicada | La solución unificada vive en `07_Aplicacion_CDC` con cinco proyectos: Núcleo (modelo y controladores, sin WinForms), Persistencia.Demo, Persistencia.Sql, WinForms (vistas) y Pruebas. Desarrolla D-13; los proyectos originales no se modificaron. |
| D-23 | Aplicada | La demostración usa persistencia en memoria con datos ficticios, porque el esquema de Azure no está verificado por completo. Los contratos `IRepositorio*` permiten pasar a Azure SQL desde `ContenedorAplicacion` sin tocar las vistas. |
| D-24 | Aplicada | CU-01 y CU-05 se implementaron como nuevos a partir de las especificaciones, por no haberse recibido sus proyectos. CU-01 añade seguimiento individual (Pendiente, En progreso, Completada). CU-05 combina actividades, sesiones de estudio y evaluaciones calificadas del período. |
| D-25 | Aplicada | `Grupo` reúne asignación docente y matrícula en el modelo de dominio, sin clases redundantes. En SQL se mantienen las tablas `Grupo` y `Matricula` del modelo conceptual. |
| D-26 | Histórica, sustituida en el acceso normal por D-41 | La selección de usuario ficticio es solo para la demostración y se rotula como tal. Los controladores verifican rol y ámbito en cada operación. |
| D-27 | Propuesta | En la migración M3, `HabitoEstudio.duracionMinutos` es una columna calculada persistida, y una FK compuesta valida la relación actividad–materia. Requiere aprobación antes de M6. |
| D-28 | Aplicada | Tema visual centralizado en `Estilos/Tema.cs` con la paleta provisional de D-20 y formato regional es-PA. |
| D-29 | Aplicada | Los errores técnicos no se muestran al usuario: se registran sin datos personales en `%LOCALAPPDATA%\CDC\registro.log`. |

## Fase 4 · 27 de noviembre de 2026

| ID | Estado | Decisión |
|---|---|---|
| D-30 | Aplicada | Se fusionaron los cinco proyectos en **CDC** y **CDC.Pruebas**. MVC se distingue por carpetas y espacios de nombres. Pruebas estáticas impiden que Modelo y Controlador dependan de la Vista o de SQL. Reemplaza D-22. |
| D-31 | Aplicada | El modo de persistencia se configura de forma centralizada en `cdc.config.json` (`LocalDb` predeterminado, `Memoria`, `AzureSql`) o con la variable `CDC_PERSISTENCIA`. El inicializador solo opera sobre LocalDB, y Azure exige el esquema completo, verificado con una consulta de solo lectura. |
| D-32 | Aplicada | Las columnas DATETIME2 guardan UTC (convención de CU-02); DATE y TIME guardan la hora local. |
| D-33 | Aplicada | Los datos ficticios tienen una sola fuente (`DatosDemostracion`), que se usa tanto en memoria como para sembrar LocalDB con los mismos identificadores. |
| D-34 | Propuesta | CU-02 se mantiene con su número y se documenta como subcasos CU-02.1 (enviar) y CU-02.2/02.3 (bandeja y lectura). Hay que consultar a la profesora si conviene separarlos formalmente. |
| D-35 | Aplicada | Los diagramas UML se generan desde el código: las relaciones y los mensajes se validan por reflexión. Las asociaciones por identificador reflejan las claves foráneas. Los diagramas de diseño grandes se dividen en dos partes para que se lean impresos. No se generaron archivos `.mdj` de StarUML porque no se pudieron validar. |
| D-36 | Aplicada | Los documentos Word se generan como OOXML propio, sin dependencias nuevas, y se validan abriéndolos en Word. No se incluyeron logos oficiales porque no hay un archivo en el material. |

## Fase 5 · 27 de noviembre de 2026

| ID | Estado | Decisión |
|---|---|---|
| D-37 | Aplicada | Todas las pantallas se editan en el Diseñador de Windows Forms: las ventanas independientes son `Form` y los módulos del menú, `UserControl`. Los colores, fuentes y tamaños se guardan como valores literales en `.Designer.cs` para que puedan editarse. `Tema` se conserva para los elementos creados en ejecución. |
| D-38 | Aplicada | `ModuloBase` es instanciable (`CargarAsync` es virtual) y expone `Titulo`, `Descripcion` y `EsAmpliacion` en Properties. Las variantes por rol se diseñan juntas y se muestran u ocultan en ejecución. |

## Fase 6 · 28 de noviembre de 2026 · Correcciones académicas finales

| ID | Estado | Decisión |
|---|---|---|
| D-39 | Aplicada | Retirar el actor Administrativo del alcance activo por indicación docente. La interfaz, los controladores y los datos de demostración solo presentan Estudiante y Docente. El valor `Rol.Administrativo` se conserva en el enumerador para no invalidar datos históricos ni el esquema SQL existente. |

## Fase 7 · 28 de noviembre de 2026 · Consolidación documental semestral

| ID | Estado | Decisión |
|---|---|---|
| D-40 | Aplicada | Consolidar la documentación académica final (`01_DOCUMENTO_VISION.md`, `02_ACTORES_Y_PERMISOS.md`, `03_REQUISITOS.md`, `04_CATALOGO_CASOS_DE_USO.md`, `05_ESPECIFICACIONES_CASOS_DE_USO.md`, `06_MATRIZ_TRAZABILIDAD.md`, `07_ALCANCE_Y_PRIORIDADES.md`) con dos actores activos, CU-06 a CU-08 como ampliaciones propuestas y CU-T01/CU-T02 fuera de alcance. Crear `15_INVENTARIO_DIAGRAMAS.md` con el estado de los diagramas UML existentes. No regenerar diagramas ni documentos Word en esta fase hasta contar con consigna/rúbrica oficiales. |

## Fase de autenticación y datos académicos · 28 de noviembre de 2026

| ID | Estado | Decisión |
|---|---|---|
| D-41 | Autorizada para Memoria y LocalDB | Implementar inicio y cierre de sesión local con alias o correo. Usar rol del perfil existente, PBKDF2-SHA256 con salt individual y bloqueo de 15 minutos tras cinco fallos. Conservar la selección directa de D-26 solo para pruebas. Esta decisión sustituye la exclusión previa del acceso por credenciales. No amplía roles activos ni autoriza Azure SQL. |
| D-42 | Autorizada | Activar cuentas de estudiantes con invitación individual de un solo uso vinculada a un perfil previamente autorizado. Las matrículas permanecen asignadas de origen. El acceso docente es por aprovisionamiento previo. Las bases LocalDB nuevas reciben el catálogo ficticio actualizado. Las bases ficticias anteriores incorporan grupos y ejemplos por adición, conservando registros e identificadores previos. |

## Simplificación de credenciales de demostración

| ID | Estado | Decisión |
|---|---|---|
| D-43 | Aplicada | Para demostración en Memoria y LocalDB, las contraseñas nuevas admiten de 6 a 128 caracteres, sin reglas de composición. La política predeterminada conserva el mínimo de 12 para futuros entornos. Registro y aprovisionamiento comparten la validación. El lote emite un único resumen y conserva las cuentas existentes. |

## Cierre de la aplicación · 29 de noviembre de 2026

| ID | Estado | Decisión |
|---|---|---|
| D-44 | Implementada, pendiente de verificar en LocalDB | Usar siete perfiles definitivos de demostración. Capturar la contraseña común una vez en un cuadro enmascarado. Las cuentas existentes conservan su acceso y cada alta guarda una sal independiente. Conservar el registro individual mediante invitación. Memoria y LocalDB comparten la siembra del catálogo definitivo. Al migrar LocalDB se asignan claves locales nuevas, se reutiliza el catálogo coincidente y se preservan las filas y claves históricas. Gloria Bennett tiene Ingeniería de Software II y los cuatro grupos de Misael Reyes son simulados. |

## Congelación · 29 de noviembre de 2026

| ID | Estado | Decisión |
|---|---|---|
| D-45 | Aplicada | Congelar la implementación de `07_Aplicacion_CDC/CDC.sln` como **CDC · Versión final 2026-11-29**. Queda confirmada la verificación local de D-44 según las dos ejecuciones de 69/69 en Windows PowerShell, el aprovisionamiento y el inicio de sesión reportados por el usuario. El respaldo ZIP y el manifiesto SHA-256 fijan el contenido de la versión. Siguen pendientes la validación remota de Azure SQL, la revisión visual en Visual Studio Designer y la aprobación de CU-06 a CU-08. |
