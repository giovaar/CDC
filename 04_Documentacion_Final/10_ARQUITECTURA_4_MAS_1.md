# Arquitectura 4+1

Fase 2 · Propuesta documental. La consigna oficial y la rúbrica siguen pendientes. Los siete artefactos se prepararán después de cotejarlas.

| Vista | Pregunta que responde | Diagramas previstos | Cobertura |
|---|---|---|---|
| +1 · Escenarios | Qué objetivos sirven a los actores y qué acceso requieren | UML-01 Casos de uso | Todo CDC. CU-01 a CU-05, sesión y propuesta de gestión de materias. |
| Procesos | Cómo interactúan los objetos al enviar un aviso y cómo se protege el resultado | UML-02 Secuencia y UML-03 Comunicación | CU-02.1. Trabajo asíncrono de WinForms, autorización vigente, transacción y resultados. |
| Lógica | Qué responsabilidades y relaciones sostienen el comportamiento | UML-04 Paquetes y UML-05 Clases | Paquetes de todo CDC. Clases del CU-02.1 y sus contratos inmediatos. |
| Desarrollo | Qué componentes se ensamblan y de qué contratos dependen | UML-06 Componentes | Todo CDC, con puntos pendientes para CU-01 y CU-05. |
| Física | Dónde se ejecutan el cliente y el motor de datos y cómo se conectan | UML-07 Despliegue | Todo CDC. Estación Windows y Azure SQL Database mediante conexión cifrada. |

## Cruce de vistas para CU-02.1

El escenario asigna el envío a Docente y Administrativo según su ámbito. Los objetos de proceso consumen los contratos de las clases. Esos contratos delimitan la comunicación entre componentes dentro del ejecutable. En despliegue, vista, controlador, modelo y biblioteca SQL se ejecutan en la misma estación. La biblioteca SQL transmite la operación al motor Azure, que comprueba identidad, alcanza los datos y controla la transacción. La documentación de Fase 1 aporta RF-03, RF-11, RNF-01, RNF-02 y PV-03.

Antes de dibujar, cotejar la asociación de cada actor con la matriz de permisos, el inventario de mensajes con las operaciones, los contratos proporcionados y requeridos y las multiplicidades con sus fuentes. Los elementos marcados como previstos representan diseño. [Especificación de los siete diagramas](11_ESPECIFICACION_DIAGRAMAS_UML.md).
