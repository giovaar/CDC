# Reglas del proyecto CDC

- Conservar las fuentes originales y reutilizar el trabajo funcional existente. El desarrollo debe continuar a partir de ese código.
- Mantener MVC y programación orientada a objetos. Usar atributos de dominio privados y operaciones públicas cuando corresponda. Mantener las invariantes del dominio bajo control de sus clases.
- Documentar la arquitectura con el modelo 4+1 y las convenciones UML. Mantener la correspondencia entre código y diagramas, nombrar las asociaciones y justificar las multiplicidades con requisitos, código o restricciones verificadas.
- Mantener una base de datos Azure SQL centralizada y respetar los permisos de estudiantes, docentes y administrativos. La identidad autenticada debe determinar las operaciones y registros permitidos.
- Mantener el sistema libre de agentes y servicios de inteligencia artificial.
- Describir funcionalidades según la evidencia disponible. Registrar decisiones, avances y pendientes en cada fase.
- Mantener credenciales y cadenas de conexión confidenciales fuera de informes y documentación.

## Alcance autorizado de la Fase 0

Organización y revisión estática de código, soluciones, dependencias, formularios, modelos, controladores, repositorios, scripts SQL y pruebas existentes. Excluir `bin`, `obj`, `.vs` y otros artefactos generados innecesarios. Conservar los archivos originales. La fase no autoriza cambios al código, nuevas funciones, operaciones en Azure SQL, eliminación de originales, push a GitHub, Computer Use ni instalación de dependencias.
