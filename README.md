# Campus Digital Companion · CDC

Proyecto del Grupo 2 de Ingeniería de Software II, Universidad Tecnológica de Panamá.

**Integrantes** — Giovanny Arpaia, David Delgado, Frida Leis, Vicente Cen y Luis Chung.

CDC permite a estudiantes y docentes consultar actividades, gestionar notificaciones, validar respuestas y registrar hábitos de estudio. Está implementado en C# con .NET 10, Windows Forms y SQL Server LocalDB. El Modelo encapsula las reglas de dominio, la Vista presenta la interfaz y los controladores coordinan los casos de uso. Los repositorios encapsulan el acceso a datos.

## Abrir, ejecutar y probar

En Windows, instala el SDK de .NET 10 y Visual Studio con la carga de trabajo de desarrollo de escritorio de .NET. Para el modo predeterminado, instala SQL Server Express LocalDB. Abre [la solución oficial](07_Aplicacion_CDC/CDC.sln), selecciona CDC como proyecto de inicio y pulsa F5.

LocalDB usa la instancia `(localdb)\MSSQLLocalDB` y crea y siembra `CDC_Demo_Local` al iniciar. Puedes revisar la instancia con `sqllocaldb info MSSQLLocalDB` o iniciarla con `sqllocaldb start MSSQLLocalDB`. Para trabajar en memoria configura `CDC_PERSISTENCIA=Memoria` en el entorno del proceso. Consulta la [guía de acceso de demostración](07_Aplicacion_CDC/ACCESO_DEMOSTRACION.md).

Desde la raíz, ejecuta las pruebas con `dotnet run --project 07_Aplicacion_CDC\CDC.Pruebas`. La suite completa requiere LocalDB. La congelación del 29 de noviembre de 2026 registró dos ejecuciones consecutivas con 69 pruebas correctas en cada una.

Azure SQL está pendiente de integración. La configuración reserva `CDC_PERSISTENCIA=AzureSql` y la variable `CDC_SQL_CONEXION` para la cadena de conexión. Mantén esa cadena fuera de Git y de la documentación. La inspección requiere un principal de solo lectura autorizado y las pruebas de integración se planifican en `CDC_DB_Pruebas`. Consulta la [guía de aplicación](07_Aplicacion_CDC/LEEME.md) y [las decisiones](DECISIONES.md).

## Estructura y estado

| Carpeta | Contenido y estado |
|---|---|
| `07_Aplicacion_CDC/` | Versión congelada, solución oficial, código, pruebas, herramientas de generación y evidencias de verificación. |
| `04_Documentacion_Final/` | Requisitos, matriz de trazabilidad, inventarios y arquitectura. El Word y el PDF semestrales son preliminares. |
| `05_Diagramas_UML/` | Fuentes y exportaciones UML. Los archivos StarUML MDJ siguen en corrección. |
| `06_Base_de_Datos/` | Scripts e informes de esquema. La verificación remota de Azure SQL sigue pendiente. |
| `08_Sustentacion/` | Guion, recorrido de demostración y material de defensa. |

CU-01 a CU-05 están implementados para los roles activos de Estudiante y Docente. CU-06 a CU-08 siguen sujetos a confirmación docente. También queda por completar la revisión visual de los formularios en el Diseñador de Visual Studio. Consulta [PROGRESO.md](PROGRESO.md) y [AGENTS.md](AGENTS.md) para el historial y los pendientes.

## Colaborar

`main` mantiene la versión estable y `dev` reúne los avances revisados. Usa `uml`, `docs` y `sustentacion` según el material asignado. Sigue las [instrucciones de colaboración](COLABORACION.md) y acuerda con el equipo quién edita cada archivo Word o MDJ.

