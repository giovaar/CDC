# Recorrido de demostración de CDC (≈ 5 minutos)

**Antes de empezar:** abre `07_Aplicacion_CDC/CDC.sln` en Visual Studio y pulsa F5. **CDC** es el proyecto de inicio. Si quieres empezar con los datos ficticios originales, ejecuta antes este comando:

```powershell
dotnet run --project 07_Aplicacion_CDC\CDC -- --restablecer-demo
```

| Min. | Qué mostrar | Qué decir |
|---|---|---|
| 0:00 | **Selección de usuario** (`Dialogo_SeleccionUsuario.png`) | «Son usuarios ficticios solo para la demostración; no es un inicio de sesión. Abajo se ve la persistencia activa: LocalDB local, no Azure.» |
| 0:30 | **Estudiante · Ana Rivera** → Inicio | Menú lateral según el rol, encabezado de la FISC, panel académico con indicadores calculados a partir de los datos. |
| 1:00 | Actividades → elegir una pendiente → «Actualizar mi avance» | CU-01: el avance es individual y no cambia el de los demás estudiantes. |
| 1:20 | Notificaciones → seleccionar un aviso en negrita → «Marcar como leída» | CU-02: bandeja del estudiante con estado leído y no leído. |
| 1:40 | Hábitos → cambiar las horas (la duración se recalcula) → «Registrar sesión». Repetir para mostrar el aviso de duplicado. | CU-04: duración automática, validación de horario, duplicados y solapamientos. |
| 2:10 | Historial → filtro de materia y estado | CU-05: lee CU-01, CU-03 y CU-04 sin duplicar datos. |
| 2:30 | Materias, Calendario y Estadísticas (insignia «Ampliación propuesta») | CU-06, CU-07 y CU-08: pendientes de aprobación y calculados a partir de los datos reales. |
| 3:00 | **Cambiar usuario → Docente · Prof. Elena Morales** → Actividades → «+ Nueva actividad» | CU-01: publicación en un grupo asignado y seguimiento individual a la derecha. |
| 3:30 | Notificaciones → «+ Nuevo aviso» → enviar a dos estudiantes | CU-02: pantalla de envío separada de la consulta, como en el proyecto original; se registra el emisor. |
| 3:50 | Validar respuestas → elegir la respuesta de Luis → estado y nota → «Confirmar validación» | CU-03: revisión manual, sin IA. |
| 4:15 | **Cambiar usuario → Administrativo · Patricia Núñez** | Menú reducido: Inicio, Notificaciones y Materias. El ámbito del administrativo está pendiente de definir. |
| 4:30 | Cerrar CDC y volver a abrirlo | Persistencia: el aviso y la sesión registrados siguen ahí (LocalDB). |
| 4:45 | En Visual Studio: carpetas `Modelo`, `Vista`, `Controlador` y `Datos` | MVC: las vistas solo llaman a los controladores, y los controladores dependen de interfaces `IRepositorio*`. Hay 53 pruebas automatizadas. Con Shift + F7 se muestra cualquier pantalla en el diseñador. |

**Si algo falla:** si LocalDB no está disponible, CDC arranca en modo memoria y lo indica en la barra de estado. La demostración funciona igual, salvo que los datos no se conservan al cerrar.

Las capturas de cada pantalla están en `08_Sustentacion/capturas/`.
