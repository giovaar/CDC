# Acceso de demostración de CDC

| Persona | Alias | Rol |
|---|---|---|
| Giovanny Arpaia | **giovanny** | Estudiante |
| David Delgado | **david** | Estudiante |
| Vicente Cen | **vicente** | Estudiante |
| Luis Chung | **luis** | Estudiante |
| Frida Leis | **frida** | Estudiante |
| Gloria Bennett | **gloria** | Docente |
| Misael Reyes | **misael** | Docente |

El correo completo de acceso es el alias seguido de `@demo.cdc.local`. Las matrículas y los registros académicos son simulados. Gloria Bennett tiene el grupo de Ingeniería de Software II. Misael Reyes tiene grupos simulados de Lenguaje de Programación II, Herramientas de Programación Aplicada III, Estructuras de Datos I y Circuitos Lógicos.

## LocalDB

Desde la carpeta de la solución oficial, después de compilar Debug, abra el asistente de aprovisionamiento en la sesión de Windows que controla LocalDB.

```powershell
$env:CDC_PERSISTENCIA = "LocalDb"
Start-Process ".\CDC\bin\Debug\net10.0-windows\CDC.exe" -ArgumentList "--provisionar-demo" -Wait
```

Escriba una vez en el cuadro enmascarado la contraseña común de demostración de 6 a 128 caracteres. El programa guarda un hash con sal aleatoria independiente por cuenta. Los comandos y los archivos de configuración quedan libres de la contraseña. El resumen indica las altas nuevas. Las credenciales y las invitaciones existentes mantienen su valor al repetir el lote.

Abra después `CDC.exe` sin argumentos, elija un alias e ingrese la contraseña. Use **Cerrar sesión** en el menú para pasar al otro rol. La preparación agrega el conjunto definitivo en una transacción, conserva las filas y las claves históricas, y registra la versión en `dbo.CdcMigracionDemo`. Para aplicar la migración y conservar los datos, utilice el arranque normal o el aprovisionamiento.

## Memoria

Establezca `$env:CDC_PERSISTENCIA = "Memoria"` y abra el mismo ejecutable sin argumentos. La aplicación solicita la contraseña común y luego abre el inicio de sesión. Las cuentas y los cambios duran hasta cerrar el proceso. Si un arranque normal configurado para LocalDB queda en memoria, el pie de la pantalla identifica el modo activo.

## Registro con invitación individual

Para probar el registro con un estudiante que aún carece de cuenta, prepare primero una invitación individual. En la misma sesión de PowerShell y con LocalDB activo, ejecute lo siguiente. El ejemplo usa el perfil de Frida. Entregue el código por un canal autorizado.

```powershell
$invitacionCdc = Read-Host "Código individual (32 caracteres hexadecimales aleatorios)" -AsSecureString
try {
    $env:CDC_INVITACION_DEMO_FRIDA = [Net.NetworkCredential]::new("", $invitacionCdc).Password
    Start-Process ".\CDC\bin\Debug\net10.0-windows\CDC.exe" -ArgumentList "--provisionar-demo" -Wait
} finally {
    Remove-Item Env:CDC_INVITACION_DEMO_FRIDA -ErrorAction SilentlyContinue
    $invitacionCdc.Dispose()
}
```

Use **Registro de estudiante** con el correo completo, el código de un solo uso y la contraseña elegida por el estudiante. Si luego prepara las demás cuentas con la clave común, el lote respeta el acceso individual. Los sufijos de invitación corresponden a los cinco alias estudiantiles en mayúsculas.
