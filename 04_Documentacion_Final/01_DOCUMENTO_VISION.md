# Documento de visión de Campus Digital Companion (CDC)

**Proyecto:** Campus Digital Companion (CDC)  
**Asignatura:** Ingeniería de Software II  
**Universidad:** Universidad Tecnológica de Panamá (UTP), Grupo 2  
**Profesora:** Gloria Bennett  
**Integrantes:** Giovanny Arpaia, David Delgado, Vicente Cen, Luis Chung, Frida Leis  
**Versión:** Consolidación para entrega final · 29 de noviembre de 2026  
**Solución oficial:** `07_Aplicacion_CDC/CDC.sln`

---

## 1. Organización y contexto académico

CDC es una aplicación de escritorio desarrollada como propuesta estudiantil para apoyar la organización académica, la comunicación entre docentes y estudiantes, y el seguimiento del estudio en el entorno de la UTP. La aplicación complementa los sistemas institucionales existentes sin sustituirlos.

## 2. Problema y justificación

Los prototipos originales de los casos de uso CU-01 a CU-05 estaban dispersos en aplicaciones separadas. CDC los reúne en una solución unificada que:

- Mantiene responsabilidades diferenciadas por rol.
- Conserva los datos de cada usuario acotados a su ámbito académico.
- Facilita el seguimiento de actividades, avisos, respuestas evaluadas y hábitos de estudio.

## 3. Objetivo general

Reunir los flujos complementarios de organización y seguimiento académico en una aplicación de escritorio con acceso según rol, ámbito y propiedad, usando C#, Windows Forms, MVC y persistencia configurable.

## 4. Objetivos específicos

| ID | Objetivo |
|---|---|
| OBJ-01 | Permitir al docente publicar, actualizar y dar seguimiento a actividades académicas en sus grupos asignados. |
| OBJ-02 | Permitir al estudiante consultar las actividades de sus grupos y registrar su avance individual. |
| OBJ-03 | Permitir al docente enviar avisos académicos a estudiantes de sus grupos y consultar los envíos realizados. |
| OBJ-04 | Permitir al estudiante consultar su bandeja de avisos y marcarlos como leídos. |
| OBJ-05 | Permitir al docente revisar y calificar manualmente las respuestas de evaluaciones bajo su responsabilidad. |
| OBJ-06 | Permitir al estudiante registrar sesiones de estudio y consultar su historial de hábitos. |
| OBJ-07 | Permitir al estudiante reconstruir su historial académico combinando actividades, sesiones de estudio y evaluaciones calificadas. |
| OBJ-08 | Mantener una interfaz con identidad visual verde FISC, menú lateral por rol y pantallas editables en el Diseñador de Windows Forms. |
| OBJ-09 | Soportar persistencia en memoria, LocalDB y Azure SQL preparado, sin exponer credenciales en el código. |
| OBJ-10 | Proveer inicio de sesión, cierre de sesión y registro de estudiante autorizado por invitación individual en Memoria y LocalDB. |

## 5. Alcance

### 5.1 Incluido en la entrega

- Cinco casos de uso originales:
  - **CU-01** · Gestionar actividades académicas (publicar, actualizar, consultar y seguimiento individual).
  - **CU-02** · Gestionar notificaciones académicas (enviar, bandeja y lectura).
  - **CU-03** · Revisar y validar respuestas de evaluaciones (calificación manual, sin IA).
  - **CU-04** · Registrar hábitos de estudio (registro e historial propio).
  - **CU-05** · Consultar historial académico (actividades, hábitos y evaluaciones calificadas por período).
- Selección de usuario ficticia para pruebas internas; el acceso normal es por credenciales (D-41, D-44).
- Persistencia LocalDB (`CDC_Demo_Local`) con siembra automática y persistencia en memoria como respaldo.
- Menú lateral por rol, encabezado institucional y paleta verde FISC.
- Pruebas automatizadas (verificación definitiva del 29 de noviembre de 2026: 69 correctas, 0 fallidas, en dos ejecuciones consecutivas desde Windows PowerShell con LocalDB y .NET 10; acceso con las cuentas nuevas confirmado por el usuario).

### 5.2 Ampliaciones propuestas (implementadas, pendientes de aprobación académica)

- **CU-06** · Consultar materias académicas.
- **CU-07** · Consultar calendario académico.
- **CU-08** · Consultar estadísticas de estudio.

### 5.3 Exclusiones

- Autenticación con Azure SQL (CU-T01 / CU-T02 / CU-T03 contra la nube): pendiente de una fase autorizada. El inicio de sesión, el cierre de sesión y el registro por invitación están implementados en Memoria y LocalDB (D-41, D-42, D-44).
- Integración directa con Moodle, Microsoft Forms o sustitución de estos sistemas.
- Inteligencia artificial, análisis automático de similitud o sugerencias generadas por IA (D-04, D-18).
- Gestión de perfiles, altas/bajas de cuentas y administración de catálogos por un rol administrativo.
- El actor Administrativo fue retirado del alcance activo por indicación docente (D-39).

## 6. Restricciones principales

| ID | Restricción |
|---|---|
| R-01 | Mantener MVC y programación orientada a objetos. |
| R-02 | Mantener el diseño verde FISC y la edición de pantallas en el Diseñador de Windows Forms. |
| R-03 | No incorporar inteligencia artificial en el producto. |
| R-04 | No implementar autenticación real sin autorización explícita. |
| R-05 | Conservar dos perfiles activos: Estudiante y Docente. |
| R-06 | No modificar Azure SQL ni conectar sin principal de solo lectura autorizado (D-14). |
| R-07 | No eliminar registros históricos, respaldos ni soluciones antiguas. |
| R-08 | No exponer credenciales ni cadenas de conexión en documentación ni código. |
| R-09 | Documentar en español, en Markdown y con rutas relativas. |
| R-10 | Diferenciar claramente las funcionalidades implementadas de las propuestas. |

## 7. Supuestos

- La consigna y rúbrica oficiales del semestral aún no han sido recibidas en `01_Material_Profesora`.
- Los proyectos originales de CU-01 y CU-05 no han sido entregados; las funcionalidades correspondientes son implementaciones nuevas basadas en sus especificaciones (D-24).
- Azure SQL está preparado en código pero no conectado ni probado.
- La suite de 69 pruebas quedó verificada sin fallos en dos ejecuciones consecutivas; StarUML y la apertura visual del Diseñador de Visual Studio siguen sin verificarse.

## 8. Referencias

- `AGENTS.md`
- `REGLAS_PROYECTO.md`
- `DECISIONES.md`
- `07_Aplicacion_CDC/LEEME.md`
- `04_Documentacion_Final/14_INVENTARIO_TECNICO.md`
