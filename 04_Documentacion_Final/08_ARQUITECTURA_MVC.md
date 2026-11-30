# Arquitectura MVC de CDC

Fase 2 · Diseño propuesto · 25 de noviembre de 2026

CU-02 es la base provisional. Se conserva la navegación WinForms y se adaptan los flujos existentes en una copia de trabajo futura. Los contratos y estructuras de este documento describen el destino del diseño. La referencia de implementación actual sigue siendo la [auditoría](../AUDITORIA_TECNICA.md).

## Solución futura

Ubicación propuesta: `07_Aplicacion_CDC/CDC.slnx`. Un ejecutable, dos bibliotecas y un proyecto de pruebas.

| Proyecto | Carpetas y responsabilidad | Referencias |
|---|---|---|
| `CDC.WinForms` | `Vistas/` aloja formularios por módulo y navegación. `Controladores/` orquesta entrada, sesión y contratos de negocio. `Program.cs` compone dependencias y arranca la aplicación. | `CDC.Nucleo`. Solo el punto de composición usa clases de `CDC.Sql`. |
| `CDC.Nucleo` | `Dominio/` agrupa entidades por Académico, Notificaciones, Evaluaciones y Hábitos. `Contratos/` declara operaciones de persistencia, identidad e intercambio con controladores. `Seguridad/` define sesión y decisiones de autorización de la aplicación. | Biblioteca de tipos de .NET. |
| `CDC.Sql` | `Conexion/` concentra configuración TLS y canal autenticado. `Repositorios/` implementa contratos, parametriza llamadas y mapea resultados. `Mapeo/` se justifica solo si varios repositorios comparten conversiones comprobadas. | `CDC.Nucleo` y una versión acordada de `Microsoft.Data.SqlClient`. |
| `CDC.Tests` | `Dominio/`, `Controladores/` y `Integracion/` cubren reglas, contratos y operaciones SQL en una base aislada. | Los proyectos que pruebe y MSTest. Las pruebas de controlador pueden apuntar a Windows. |

El ejecutable conserva como objetivo inicial `net10.0-windows`. Núcleo y persistencia pueden apuntar a `net10.0` si las referencias finales lo permiten. La versión de SqlClient queda pendiente de verificación. Un solo ensamblado de persistencia y un solo punto de composición cubren los módulos. Los casos nuevos se incorporan por carpeta cuando exista su entrega.

## Responsabilidades y dependencias

- La **vista** recoge datos, espera operaciones asíncronas y muestra resultados. Carece de acceso directo a SQL.
- El **controlador** traduce la entrada en operaciones del caso, obtiene la identidad de sesión, valida datos, coordina el modelo y transforma errores en resultados de presentación.
- El **modelo** contiene entidades, invariantes y contratos de consulta y escritura. La **persistencia** realiza esos contratos y aplica el acceso autorizado en Azure SQL.
- Los contratos de entrada de controlador se declaran junto a los controladores. Los contratos del modelo se declaran en el núcleo. Las dependencias de compilación anteriores y la dirección de llamadas en ejecución tienen propósitos distintos.
- CU-01 dispondrá de un punto de composición para publicación y consulta autorizadas. CU-05 dispondrá de un punto de composición de consultas por identidad y período. Sus contratos físicos quedan pendientes de la evidencia original.

El catálogo de materias se plantea como función transversal del administrativo habilitado. La sesión permanece en memoria y los repositorios usan un canal autenticado individual. Véanse el [diseño de seguridad](12_DISENO_AUTENTICACION_Y_PERMISOS.md) y el [catálogo de clases](09_MODELO_DE_CLASES.md).
