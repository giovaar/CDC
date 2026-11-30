# StarUML

## Proyecto nativo final

- Archivo: `CDC_FINAL.mdj`
- Versión comprobada de StarUML: 7.1.1
- Diagrams nativos: 62
- Validación estructural: 62 diagramas, 1.378 identificadores únicos y 2.655 referencias sin referencias faltantes.
- Diagramas sin vistas: 0
- Archivos PNG insertados como sustituto: 0

El proyecto contiene elementos nativos de actores, casos de uso, clases, interfaces, atributos, operaciones, asociaciones, secuencias, comunicaciones, paquetes, componentes y nodos.

## Intento de apertura y exportación

Se usó el formato `.mdj` del proyecto y la CLI oficial `StarUML.exe image ...` con formato PNG y selección `@Diagram`.

El intento produjo 0 archivos de exportación. El intento de abrir `CDC_FINAL.mdj` terminó con el proceso visual identificado como «Error» y la aplicación no mostró la ventana editable.

En comprobaciones anteriores ya se había observado el diálogo «StarUML.exe - Error de la aplicación» y la excepción 0x80000003 al arrancar sin proyecto. También se probó el arranque con `--disable-gpu --no-sandbox`, sin que se produjera exportación ni ventana.

Por tanto:
- validación estructural: aprobada;
- validación visual del archivo: pendiente por bloqueo local de StarUML;
- apertura comprobada: no confirmada;
- licencia y instalación: no modificadas.

## Estado final de esta fase

No se creó un archivo `.mdj` y no se afirmó la apertura o edición correcta de StarUML. Las fuentes PlantUML y PNG son la colección verificable. No se intentó reinstalar ni modificar licencia.

La instalación de StarUML incluye una plantilla 4+1. Se usó esa estructura para preparar un proyecto de prueba agrupado por arquitectura, escenarios y CU-01 a CU-08. Durante el intento de apertura Windows mostró «StarUML.exe - Error de la aplicación» antes de que se pudiera verificar la carga. La entrega de esta fase incluye 0 archivos `.mdj`.

Las [fuentes PlantUML](../fuentes/) y los [PNG](../png/) contienen los 54 diagramas. El [inventario](../../04_Documentacion_Final/15_INVENTARIO_DIAGRAMAS.md) agrupa los archivos por caso de uso y vista 4+1.

## Comprobación de arranque sin proyecto

Se realizó un único intento adicional de iniciar StarUML sin pasarle ningún archivo. Windows volvió a mostrar «StarUML.exe - Error de la aplicación» y no apareció la ventana principal. La excepción 0x80000003 corresponde al cierre informado por el usuario. El fallo también se reproduce sin pasar el proyecto, por lo que sigue pendiente comprobar la apertura de un proyecto mínimo y validar un archivo .mdj.
