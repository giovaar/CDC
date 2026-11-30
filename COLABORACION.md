# Colaboración · CDC · Grupo 2

| Rama | Uso |
|---|---|
| main | Versión estable |
| dev | Integración de avances |
| uml | Diagramas StarUML y fuentes UML |
| docs | Documentación académica |
| sustentacion | Presentación, guion y video |

1. Acepta la invitación al repositorio privado y clona el proyecto.
2. Cambia a la rama temática, actualízala y crea una rama de trabajo. Por ejemplo, para un diagrama:

   ```powershell
   git switch uml
   git pull --ff-only
   git switch -c trabajo/ajuste-diagrama
   ```

3. Antes de editar un Word o MDJ, indica al equipo el archivo y quién lo editará. Una persona edita cada archivo a la vez. La siguiente empieza desde la versión ya integrada.
4. Revisa `git status` y `git diff`. Agrega solo los archivos de tu tarea, crea un commit descriptivo y publica tu rama con `git push -u origin HEAD`.
5. Abre una solicitud de cambios hacia la rama temática. Coordina la integración a `dev` y la promoción a `main`.
6. Registra los avances en [PROGRESO.md](PROGRESO.md) y las decisiones acordadas en [DECISIONES.md](DECISIONES.md).

Mantén las credenciales, datos personales innecesarios, bases locales y respaldos fuera de Git. Consulta [AGENTS.md](AGENTS.md) antes de trabajar en la aplicación congelada.

