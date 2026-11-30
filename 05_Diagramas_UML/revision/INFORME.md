# Revisión de la fase de diagramas UML

**Fecha** · 28 de noviembre de 2026

## Entrega y respaldo

| Tipo | Diagramas |
|---|---:|
| Casos de uso | 1 |
| Clases participantes (análisis) | 8 |
| Clases de diseño por CU | 12 |
| Clases generales y persistencia | 2 |
| Secuencia | 16 |
| Comunicación | 11 |
| Paquetes | 1 |
| Componentes | 1 |
| Despliegue | 2 |
| **Total** | **54** |

- [Respaldo anterior a los cambios](respaldo_previo_20261128.zip) con 38 fuentes, 38 PNG y el LEEME previo.
- Se agregaron 16 pares. Son seis secuencias y diez comunicaciones. Se actualizó la comunicación central existente `Procesos_Comunicacion_CU02` y se regeneraron las vistas generales. Se conservaron 14 PNG de clases y persistencia cuya estructura ya estaba cubierta por el generador.
- [Inventario definitivo y enlaces por caso](../../04_Documentacion_Final/15_INVENTARIO_DIAGRAMAS.md). La [matriz de trazabilidad](../../04_Documentacion_Final/06_MATRIZ_TRAZABILIDAD.md) enlaza las fuentes de cada requisito o regla.

## Consistencia

- Estudiante y Docente son los únicos actores del diagrama general. CU-02.3 extiende CU-02.2 cuando el destinatario decide marcar un aviso como leído.
- CU-01 y CU-02 separan interacción de docente y estudiante. CU-04 distingue registro e historial. CU-06 y CU-07 tienen secuencias por rol. CU-06 a CU-08 figuran como ampliaciones implementadas pendientes de aprobación académica.
- Las 16 secuencias se comprobaron contra nombres de operaciones, constructores y propiedades del ensamblado local ya disponible. Los eventos de usuario, callbacks y retornos se identifican como tales. La revisión puntual del código cubrió, entre otros, confirmación y ámbito de CU-02.1, propietario de la actividad, evaluación asignada e historial propio.
- Las 11 comunicaciones usan los mismos emisores, receptores y mensajes de llamada que sus secuencias. La numeración plana expresa el orden de lectura. Las guardas y los retornos se detallan en las secuencias.
- La validación de asociaciones en las clases redibujadas comprobó referencias o identificadores disponibles en el ensamblado. En el modelo general, matrícula, docente del grupo y emisor del aviso se representan mediante los identificadores de las clases de diseño correspondientes. Las relaciones con el motor de persistencia se muestran en las vistas específicas.
- El proyecto `CDC.Pruebas` figura como soporte de verificación. LocalDB se distingue por el arranque históricamente verificado el 28 de noviembre. En Azure, el enlace hacia `CDC_DB_Pruebas` es previsto y requiere autorización.

## Renderizado y revisión visual

- Los 54 PNG tienen fuente homónima. Sus dimensiones van de 1552 a 4110 píxeles de ancho y de 618 a 3192 píxeles de alto. Se regeneraron imágenes con el motor local `CDC.Documentacion` a escala 2×. Las fuentes PlantUML se revisaron estructuralmente y PlantUML queda pendiente de ejecutar para comprobar su sintaxis y los trazados generados por ese motor.
- Se revisaron miniaturas de los 54 diagramas. Se corrigió el trazado del caso de uso general y se reorganizaron las clases participantes de CU-02. En comunicación, los PNG disponen los números sobre enlaces y presentan el texto completo por número debajo del grafo.
- **Pendientes de revisión visual a tamaño de inserción en Word** · los 54 diagramas. Conviene comprobar a página completa `CU02_Secuencia_Enviar`, `Procesos_Comunicacion_CU02`, `CU03_Secuencia_Validar`, `CU05_Secuencia_Consultar`, `Logica_Modelo` y `Desarrollo_Componentes` por densidad. La revisión de miniaturas comprobó disposición general y cortes visibles a esa escala.
- Parte de los PNG de diseño usa la presentación histórica de firmas. Las fuentes son la referencia para anotaciones de nulabilidad corregidas. Las operaciones auxiliares privadas de las secuencias se comprobaron por reflexión y algunas quedan resumidas en las vistas de clases de diseño.
- [Estado StarUML](../staruml/LEEME.md). La aplicación mostró un error de Windows antes de abrir el proyecto de prueba. Se entregan 0 archivos `.mdj`.

## Inconsistencias pendientes

- `10_ARQUITECTURA_4_MAS_1.md` y `11_ESPECIFICACION_DIAGRAMAS_UML.md` conservan referencias históricas a modelos de fases anteriores. El inventario de esta fase y la matriz apuntan a los diagramas vigentes.
- Continúan pendientes la aprobación académica de CU-06 a CU-08, la consigna oficial y la validación de Azure SQL. CU-01 y CU-05 siguen sujetos a contraste con sus originales cuando se reciban.
- Las comprobaciones de la aplicación y de la base de datos se mantienen como registros históricos. No hubo ejecución de la aplicación ni de sus pruebas durante esta fase.

## Seguimiento de StarUML

Se realizó un único intento adicional de iniciar StarUML sin pasarle ningún archivo. Windows volvió a mostrar «StarUML.exe - Error de la aplicación» y no apareció la ventana principal. La excepción 0x80000003 corresponde al cierre informado por el usuario. El fallo también se reproduce sin pasar el proyecto, por lo que sigue pendiente comprobar la apertura de un proyecto mínimo y validar un archivo .mdj. Se cerró la recuperación tras ese intento.
