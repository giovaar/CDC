# CDC · Versión final 2026-11-29

Implementación congelada el 29 de noviembre de 2026. La solución oficial es `CDC.sln`, con `CDC` para la aplicación y `CDC.Pruebas` para la suite.

## Arquitectura y alcance

C# sobre .NET 10, Windows Forms, MVC y SQL Server LocalDB. El modelo encapsula el dominio, los controladores aplican permisos y coordinan operaciones, las vistas presentan la interfaz y Datos concentra los repositorios. La persistencia predeterminada usa `CDC_Demo_Local`. El modo Memoria conserva el trabajo durante la ejecución.

- **CU-01** · Actividades académicas y seguimiento individual.
- **CU-02** · Envío, consulta y lectura de notificaciones en el ámbito autorizado.
- **CU-03** · Validación manual de respuestas y calificaciones.
- **CU-04** · Registro y consulta de hábitos de estudio.
- **CU-05** · Historial académico del estudiante.
- Acceso y cierre por credenciales, registro estudiantil por invitación y aprovisionamiento de cinco estudiantes y dos docentes. Los permisos se aplican según la identidad y los grupos asignados.

## Verificación confirmada

El usuario confirmó el 29 de noviembre de 2026, desde Windows PowerShell, el arranque de `MSSQLLocalDB` con SQL Server LocalDB **17.0.4025.3**. Dos ejecuciones consecutivas de la suite completa obtuvieron **69 correctas y 0 fallidas en cada ejecución**. También confirmó el aprovisionamiento y el inicio de sesión de las nuevas cuentas.

Se conservaron [17 capturas automatizadas](evidencias/2026-11-29/LEEME.md) revisadas visualmente. Muestran los datos ficticios de las pruebas en Memoria. El [manifiesto SHA-256](MANIFIESTO_SHA256.txt) usa rutas relativas a esta carpeta y cubre el código, los recursos, los scripts y la configuración de compilación de la solución, además del generador documental incluido como herramienta.

## Ejecución

Desde la carpeta de esta solución, en Windows con .NET 10 y los paquetes disponibles en la caché indicada por `nuget.config`:

```powershell
dotnet build .\CDC.sln -c Debug
.\CDC\bin\Debug\net10.0-windows\CDC.exe
```

Para preparar cuentas en LocalDB, agregue `--provisionar-demo` al ejecutar `CDC.exe` y capture la contraseña común en el cuadro enmascarado. Para usar Memoria, establezca `$env:CDC_PERSISTENCIA = 'Memoria'` antes de abrir la aplicación. Los alias y el registro individual están en la [guía de acceso](ACCESO_DEMOSTRACION.md).

## Limitaciones pendientes

- Validación remota de Azure SQL.
- Apertura y revisión visual de todos los formularios en Visual Studio Designer.
- Aprobación académica de CU-06 a CU-08, ampliaciones propuestas.
