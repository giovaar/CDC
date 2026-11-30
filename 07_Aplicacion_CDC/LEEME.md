# CDC · Aplicación integrada

Campus Digital Companion es una aplicación en C#, Windows Forms y .NET 10, organizada con MVC y programación orientada a objetos. Incluye los cinco casos de uso originales y tres ampliaciones propuestas.

## Ejecutar

1. Abre `CDC.sln` en Visual Studio 2022 17.14 o posterior (o Visual Studio 2026) con el SDK de .NET 10.
2. Pulsa F5. **CDC** es el proyecto de inicio predeterminado.
3. Aprovisiona las cuentas ficticias según la [guía de acceso](ACCESO_DEMOSTRACION.md). Inicia sesión con alias o correo y contraseña. Usa **Cerrar sesión** para volver al formulario de acceso.

Por consola:

```powershell
dotnet run --project 07_Aplicacion_CDC\CDC
```

Para volver a crear la base local con los datos ficticios originales:

```powershell
dotnet run --project 07_Aplicacion_CDC\CDC -- --restablecer-demo
```

> El formulario **Registro de estudiante** requiere una invitación individual para un perfil previamente autorizado. Los datos de demostración son ficticios.

## Persistencia (`CDC/cdc.config.json`)

| Modo | Uso | Estado |
|---|---|---|
| `LocalDb` (predeterminado) | Base `CDC_Demo_Local` en `(localdb)\MSSQLLocalDB`. Se crea y siembra automáticamente y los datos se conservan al cerrar. | Implementado y probado |
| `Memoria` | Datos ficticios en memoria; se usa como respaldo si LocalDB falla. | Implementado y probado |
| `AzureSql` | `CDC_DB` con la cadena tomada de la variable de entorno `CDC_SQL_CONEXION`. Exige el esquema migrado (`10_DDL_Aditivo.sql`). | Integración pendiente. La aplicación utiliza Memoria cuando se selecciona este modo durante la fase de acceso. |

La variable de entorno `CDC_PERSISTENCIA` puede reemplazar el modo configurado. El código no contiene credenciales.

## Estructura

```
CDC.sln
├─ CDC/                      Aplicación (proyecto de inicio)
│  ├─ Modelo/                Entidades con atributos privados y operaciones públicas
│  ├─ Vista/                 Cada pantalla: .cs (eventos) + .Designer.cs (controles) + .resx
│  │  └─ Modulos/            ModuloInicio, ModuloActividades, FrmActividad, ModuloNotificaciones, FrmNuevoAviso,
│  │                         ModuloValidacion, ModuloHabitos, ModuloHistorial, ModuloMaterias, ModuloCalendario, ModuloEstadisticas
│  ├─ Controlador/           Un controlador por caso de uso, más AmbitoAcademico
│  ├─ Datos/
│  │  ├─ Contratos/          IRepositorio* (5 interfaces)
│  │  ├─ Sql/                ConexionSql, Repositorio*Sql, InicializadorBaseLocal, VerificadorEsquema
│  │  ├─ Demo/               AlmacenDemostracion, DatosDemostracion, Repositorio*Demo
│  │  ├─ Scripts/            01_Esquema_Base_Local.sql, 10_DDL_Aditivo.sql, 10_DDL_Aditivo_REVERTIR.sql
│  │  └─ ConfiguracionPersistencia.cs
│  ├─ Estilos/               Tema (paleta verde FISC), Diseno, Mensajes y Controles/ (controles propios usados en el diseñador)
│  ├─ Recursos/
│  ├─ ContenedorAplicacion.cs  Composición: une repositorios y controladores
│  └─ Program.cs
├─ CDC.Pruebas/              67 pruebas automatizadas (ejecutable sin paquetes externos)
└─ herramientas/CDC.Documentacion/  Genera los diagramas UML y los documentos Word (no forma parte de la entrega)
```

## Pruebas

```powershell
dotnet run --project 07_Aplicacion_CDC\CDC.Pruebas
```

Las pruebas cubren reglas, permisos, validaciones, persistencia en una base LocalDB aislada (incluido el reinicio, la integridad y la reversión), separación MVC, ausencia de IA y de credenciales, navegación de los tres roles y desbordes al tamaño mínimo de ventana. Las capturas se guardan en `%TEMP%\CDC_capturas`, o en la carpeta que se pase como argumento.

## Regenerar diagramas y documentos

```powershell
dotnet run --project 07_Aplicacion_CDC\herramientas\CDC.Documentacion -- . 08_Sustentacion\capturas
```

Ejecútalo desde la raíz del proyecto CDC.

## Edición visual (Diseñador de Windows Forms)

Cada pantalla es una clase `partial` con su `.Designer.cs` y su `.resx`, y se abre con **Shift + F7** o **Ver diseñador**:

- Las ventanas independientes (`FrmPrincipal`, `FrmSeleccionUsuario`, `FrmActividad`, `FrmNuevoAviso`) son `Form`.
- Las pantallas del menú son `UserControl` derivados de `ModuloBase`. Cada una coloca sus controles dentro del panel heredado `Contenido`, y el título y la descripción se editan en Properties, en la categoría **CDC**.
- Los controles propios (`Tarjeta`, `TarjetaIndicador`, `Insignia`, `EstadoVacio`, `BotonMenu`, `EncabezadoInstitucional`, `GraficoBarras`) aparecen en el Toolbox después de compilar.
- Algunos elementos se generan en ejecución porque dependen de los datos o del rol: los botones del menú lateral, las insignias del usuario y el contenido de las tablas y listas.
