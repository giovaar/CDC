# Plan de integración incremental

Fase 2 · Plan para ejecución posterior a autorización
Actualizado el 28 de noviembre de 2026 (continuidad). Las columnas de estado describen la solución `07_Aplicacion_CDC/CDC.sln` según la documentación registrada; no se verificó de nuevo en esta actualización.

## Cambios respecto del plan original

- La base de integración ya no es "una copia futura de CU-02". Desde la Fase 4 (D-30) es la solución unificada `07_Aplicacion_CDC/CDC.sln`, con los proyectos CDC y CDC.Pruebas.
- CU-01 y CU-05 se implementaron como **funcionalidades nuevas** a partir de sus especificaciones (D-24). Se revalidarán cuando lleguen sus proyectos originales.
- CU-03 se integró en modo manual, sin heurística de similitud ni IA (D-04, D-18).
- La persistencia de demostración usa LocalDB y memoria. Azure SQL está preparado, pero no conectado.

## Pasos

| Paso | Trabajo propuesto | Criterio para avanzar | Estado al 28-nov-2026 |
|---|---|---|---|
| 0 · Evidencia y entorno | Confirmar procedencia de CU-02 y obtener rúbrica, permisos y acceso de solo lectura al esquema. Inventariar claves, columnas, constraints, usuarios y muestras desidentificadas. Acordar entorno aislado. | Mapeo revisado, permisos concedidos y origen de identidades conocido. | **Parcial.** La procedencia de CU-02 usa `../CDC.zip`; falta confirmar `CDC(1).zip`. La rúbrica no está en el material. El acceso de solo lectura no está autorizado. La inspección se entregó como script manual; falta exportar sus resultados. |
| 1 · Base y acceso | Partir de la solución unificada `07_Aplicacion_CDC/CDC.sln`. Conservar menú y formularios. Crear composición, contratos y conexión individual. Elegir SqlClient tras restauración y prueba autorizadas. Retirar configuración de respaldo y resolver el tratamiento de la credencial expuesta. | Compila en Windows, sesión y acceso directo por cuenta cumplen PV-09. | **Parcial.** Composición (`ContenedorAplicacion`) y contratos `IRepositorio*` implementados. Versión de SqlClient pendiente (D-13). La credencial expuesta sigue pendiente de tratamiento por su titular. La compilación se registró el 27-nov; no se repitió. |
| 2 · CU-02 | Adaptar envío, bandeja y lectura. Incorporar ámbito, emisor y clave de solicitud. Mantener transacción y pantallas. Preservar emisores históricos desconocidos sin asignarles una identidad ficticia. | PV-03 y PV-04, incluida reversión, doble envío, reintento con misma clave y cambios de ámbito. | **Parcial.** Pantallas de envío y bandeja separadas en la solución unificada, con persistencia de demostración y LocalDB. El repositorio SQL para Azure compila, pero no se probó contra Azure. Las pruebas PV-03 y PV-04 contra Azure siguen pendientes. |
| 3 · CU-03 | Integrar formulario y revisión manual. Mapear identificadores y calificaciones. Retirar dependencias y referencias a IA en la copia integrada. Incorporar consultas asíncronas y escritura atómica. | PV-05, roles y ausencia de referencias a IA en el producto. | **Parcial.** Flujo manual integrado en la solución unificada, sin heurística de similitud ni IA. Pruebas de ausencia de IA registradas (27-nov, histórico). Persistencia SQL de CU-03 y consultas asíncronas pendientes de verificar. |
| 4 · CU-04 | Integrar catálogo consultable, registro e historial de hábitos. Adaptar propiedad y claves. Desacoplar el guardado del perfil y diferenciar el historial de actividades. | PV-06 y PV-07 en base aislada. Las pruebas que escriben usan datos desechables. | **Pendiente.** Catálogo y registro de hábitos integrados en modo demostración. El desacoplamiento del guardado de perfil (D-05) y la prueba en base aislada siguen pendientes. |
| 5 · CU-01 y CU-05 | Validar las funcionalidades nuevas contra los proyectos originales cuando se reciban. Comparar uso de grupos y estados de actividades con el catálogo. Revisar la consulta por período del historial. | PV-01, PV-02 y PV-08 diseñadas con evidencia y ejecutadas tras implementar. | **Pendiente de recepción.** Las funcionalidades existen como implementaciones nuevas (D-24). Falta la comparación con las fuentes originales. |
| 6 · Cierre | Verificar regresiones con los tres roles, trazabilidad y consistencia entre artefactos académicos y solución. | PV-10, decisión sobre despliegue y validación de la profesora. | **Pendiente.** Se requiere la validación de la profesora y las pruebas de regresión en Windows. |

## Criterios generales

Preparar un mapeo por origen e ID, detectar colisiones e inconsistencias y reconciliar conteos en un entorno aislado antes de aprobar cualquier cambio de Azure SQL. Conservar una fuente de recuperación previa a cada corte (respaldo PITR, copia y BACPAC, según D-15). Si una etapa falla, mantener el último conjunto de módulos validado. Los proyectos originales siguen siendo la referencia para comparaciones y recuperación del código. Las mejoras opcionales (CU-06 a CU-08) se revisan después de los cinco módulos originales.

Para las prioridades de la entrega del 2 de diciembre, ver [AGENTS.md](../AGENTS.md), sección 6.
