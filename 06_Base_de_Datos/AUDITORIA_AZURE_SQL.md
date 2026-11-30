# Auditoría de Azure SQL

**Fase 3.1 · 26 de noviembre de 2026 · Estado: inspección preparada, pendiente de ejecución manual**

## Acceso

| Aspecto | Situación |
|---|---|
| Acceso autorizado de solo lectura | **No disponible.** La única vía observada es el login de la aplicación CU-02 (`cdc_app`), cuya contraseña reside en una variable de entorno del usuario. Ese principal escribe en `Notificacion` y `NotificacionDestinatario`, por lo que no satisface la condición «solo lectura». No se intentó conectar. |
| Herramienta local | `sqlcmd` (ODBC 17) está instalado. SSMS o Azure Data Studio son suficientes. |
| Base objetivo | `CDC_DB` en el servidor Azure SQL del equipo. El nombre del servidor se omite en este informe. |
| Credenciales | No se leyeron ni se copiaron. La [auditoría técnica](../AUDITORIA_TECNICA.md) registra como expuesta la contraseña de respaldo de la entrega original de CU-02. La copia de trabajo `CDC/Datos/ConexionBD.cs` ya no contiene ese respaldo y solo usa la variable de entorno. |

**Recomendación:** que el administrador del servidor cree un usuario contenido con permisos de lectura (`db_datareader` + `VIEW DEFINITION`) y ejecute [00_Inspeccion_Esquema.sql](00_Inspeccion_Esquema.sql). Si eso no es posible antes de la demostración, puede ejecutarlo el responsable de CU-02 con su cuenta actual: el script no escribe datos.

## Qué inspecciona el script

| Bloque | Contenido | Datos personales |
|---|---|---|
| 0 | Edición, versión, compatibilidad, intercalación, aislamiento | No |
| 1–2 | Tablas, recuento de filas, columnas y tipos completos, nulabilidad, identity, default, columnas calculadas | No |
| 3–5 | PK, UQ, FK con acciones y confiabilidad, CHECK, DEFAULT | No |
| 6 | Índices, columnas clave e incluidas, filtros | No |
| 7 | Vistas, procedimientos, funciones, triggers, definiciones y dependencias rotas | No; revisar las definiciones antes de compartirlas |
| 8 | Roles y permisos efectivos del principal que ejecuta; recuento de principals por tipo | Solo el nombre del principal propio |
| 9 | Presencia de las tablas esperadas por módulo y columnas usadas por el código que faltan | No |
| 10 | Columnas homónimas con tipos distintos (`id*`, `docenteId`, `estado`…) | No |
| 11 | Duplicados, huérfanos, avisos sin emisor o sin destinatarios, cuentas con varios perfiles, notas repetidas, hábitos inconsistentes | Solo totales |

Todas las consultas leen vistas de catálogo `sys.*` o devuelven agregados. El script se envuelve en una transacción que termina con `ROLLBACK`.

## Ejecución

1. Conectarse a `CDC_DB` (no a `master`) en SSMS.
2. Abrir el script y ejecutar con **Results to Grid**.
3. Guardar cada cuadrícula como CSV en `06_Base_de_Datos/resultados/` con el número de bloque (`01_tablas.csv`, `02_columnas.csv`…).
4. Revisar que los resultados no contengan secretos, y luego volver a solicitar el cotejo.

Alternativa por consola, con autenticación interactiva de Entra ID para no escribir contraseñas:

```powershell
sqlcmd -S <servidor>.database.windows.net -d CDC_DB -G -i 06_Base_de_Datos\00_Inspeccion_Esquema.sql -o 06_Base_de_Datos\resultados\inspeccion.txt -W -s "|"
```

## Estado esperado según la evidencia actual

Mientras no haya resultados reales, este es el esquema que el código y los scripts de referencia indican para `CDC_DB`. La [comparación de esquemas](COMPARACION_ESQUEMAS.md) detalla cada conflicto.

| Tabla | Evidencia | Confianza |
|---|---|---|
| `Usuario` (`idUsuario`, `nombre`, `correo`, `rol`, `activo`) | Consultas de `RepositorioNotificacion` | Media: columnas usadas, sin DDL |
| `Estudiante` (`idEstudiante`, `idUsuario`, `codigoEstudiante`, `carrera`) | Consultas de CU-02. `carrera` es texto, no FK | Media |
| `Notificacion`, `NotificacionDestinatario` | DDL reconstruido `02_Crear_Tablas_CU02_REFERENCIA.sql` y consultas | Media: reconstrucción documental, no exportación |
| `IncidenciaNotificacion` | Solo mencionada en `08_Exportar_Esquema_Original.sql` | Baja: propósito desconocido |
| Tablas de CU-03 y CU-04 | Residen en LocalDB y en la base `CDC_CU04_MVC` | Se esperan **ausentes** en `CDC_DB` |
| Vistas, procedimientos, triggers | Ningún módulo los invoca | Se espera ninguno |

## Registro de resultados

Completar tras la ejecución.

| Bloque | Resultado | Diferencia frente a lo esperado |
|---|---|---|
| 1 · Tablas | — | — |
| 2 · Columnas | — | — |
| 3–5 · Restricciones | — | — |
| 6 · Índices | — | — |
| 7 · Módulos y triggers | — | — |
| 8 · Permisos de `cdc_app` | — | Confirmar si tiene `ALTER` o `db_owner` (mínimo privilegio) |
| 9–10 · Presencia y tipos | — | — |
| 11 · Calidad de datos | — | — |
