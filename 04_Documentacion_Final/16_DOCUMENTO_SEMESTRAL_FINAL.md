<!-- PORTADA INSTITUCIONAL · Al convertir a Word, esta sección ocupa la primera página y el índice general inicia en página nueva. -->

# Universidad Tecnológica de Panamá

## Facultad de Ingeniería de Sistemas Computacionales (FISC)

&nbsp;

# Campus Digital Companion (CDC)
## Documento semestral final

&nbsp;

| | |
|---|---|
| **Asignatura** | Ingeniería de Software II |
| **Grupo** | Grupo 2 |
| **Profesora** | Gloria Bennett |
| **Integrantes** | Giovanny Arpaia |
| | David Delgado |
| | Vicente Cen |
| | Luis Chung |
| | Frida Leis |
| **Solución oficial** | `07_Aplicacion_CDC/CDC.sln` |
| **Fecha** | 29 de noviembre de 2026 |

&nbsp;

**Versión:** Consolidación para entrega final · sincronizada con el cierre de la aplicación (D-44)  
**Estado:** Documento maestro listo para conversión a Word. El código está congelado y la suite quedó verificada (69/69 en dos ejecuciones consecutivas). Las secciones marcadas con «[Sincronizar con el inventario definitivo de diagramas]» quedan preparadas para recibir la colección definitiva de Copilot antes de generar el Word.

---

## Índice general

1. [Presentación del sistema](#1-presentación-del-sistema)
2. [Documento visión](#2-documento-visión)
3. [Objetivos y alcance](#3-objetivos-y-alcance)
4. [Actores y permisos](#4-actores-y-permisos)
5. [Requisitos funcionales y no funcionales](#5-requisitos-funcionales-y-no-funcionales)
6. [Reglas de negocio](#6-reglas-de-negocio)
7. [Catálogo y especificaciones de casos de uso](#7-catálogo-y-especificaciones-de-casos-de-uso)
8. [Inicio de sesión, cierre de sesión y registro autorizado](#8-inicio-de-sesión-cierre-de-sesión-y-registro-autorizado)
9. [Matriz de trazabilidad académica y técnica](#9-matriz-de-trazabilidad-académica-y-técnica)
10. [Arquitectura 4+1](#10-arquitectura-41)
11. [Fundamentos del patrón MVC](#11-fundamentos-del-patrón-mvc)
12. [Patrones de diseño](#12-patrones-de-diseño)
13. [Estructura de las secciones de diagramas UML](#13-estructura-de-las-secciones-de-diagramas-uml)
14. [Diseño de interfaces](#14-diseño-de-interfaces)
15. [Pruebas y criterios de aceptación](#15-pruebas-y-criterios-de-aceptación)
16. [Tres conclusiones](#16-tres-conclusiones)
17. [Tres aprendizajes](#17-tres-aprendizajes)
18. [Dificultades y soluciones](#18-dificultades-y-soluciones)
19. [Bibliografía verificable](#19-bibliografía-verificable)

---

## Índice de figuras

> Estructura preparada para completarse al insertar las imágenes definitivas en Word (secciones 13 y 14; fuentes en `05_Diagramas_UML/png/` y `08_Sustentacion/capturas/`).

| Figura | Título | Fuente | Estado |
|---|---|---|---|
| Figura 1 | Diagrama general de casos de uso | `05_Diagramas_UML/png/CU_General.png` | — completar en Word |
| Figura 2 | Secuencia de CU-02.1 · Enviar un aviso académico | `05_Diagramas_UML/png/CU02_Secuencia_Enviar.png` | — completar en Word |
| Figura 3 | Comunicación de CU-02.1 · Procesos de envío y consulta | `05_Diagramas_UML/png/Procesos_Comunicacion_CU02.png` | — completar en Word |
| Figura 4 | Diagrama de paquetes (vista lógica) | `05_Diagramas_UML/png/Logica_Paquetes.png` | — completar en Word |
| Figura 5 | Diagrama de clases (vista lógica) | `05_Diagramas_UML/png/Logica_Modelo.png` | — completar en Word |
| Figura 6 | Diagrama de componentes (vista de desarrollo) | `05_Diagramas_UML/png/Desarrollo_Componentes.png` | — completar en Word |
| Figura 7 | Diagrama de despliegue · Demostración LocalDB | `05_Diagramas_UML/png/Fisica_Despliegue_Demostracion.png` | — completar en Word |
| Figura 8 | Diagrama de despliegue · Objetivo Azure SQL | `05_Diagramas_UML/png/Fisica_Despliegue_Objetivo.png` | — completar en Word |

Las figuras restantes (participantes, diseño y secuencias de CU-01 a CU-08) se insertan en la sección 7 junto a cada especificación de caso de uso y en la sección 13; su numeración final se ajusta en Word.

## Índice de tablas

> Estructura preparada para completarse al convertir a Word. Las tablas conservan sus títulos de sección como referencia.

| Tabla | Título | Sección |
|---|---|---|
| Tabla 1 | Objetivos específicos | 2.4 |
| Tabla 2 | Restricciones principales | 2.6 |
| Tabla 3 | Clasificación de funcionalidades | 3.1 |
| Tabla 4 | Actores activos | 4.1 |
| Tabla 5 | Actor retirado del alcance activo | 4.2 |
| Tabla 6 | Matriz de permisos | 4.4 |
| Tabla 7 | Requisitos funcionales | 5.1 |
| Tabla 8 | Requisitos no funcionales | 5.2 |
| Tabla 9 | Reglas de negocio | 6 |
| Tabla 10 | Casos de uso originales implementados | 7.1.1 |
| Tabla 11 | Ampliaciones propuestas implementadas | 7.1.2 |
| Tabla 12 | Casos transversales implementados | 7.1.3 |
| Tabla 13 | Matriz de trazabilidad académica | 9.1 |
| Tabla 14 | Matriz de trazabilidad técnica | 9.2 |
| Tabla 15 | Vistas del modelo 4+1 | 10.1 |
| Tabla 16 | Despliegue por entorno | 10.3 |
| Tabla 17 | Patrones de diseño identificados | 12 |
| Tabla 18 | Inventario de diagramas UML | 13.1 |
| Tabla 19 | Componentes visuales | 14.2 |
| Tabla 20 | Resultados documentados de pruebas | 15.2 |
| Tabla 21 | Categorías de pruebas | 15.3 |
| Tabla 22 | Dificultades y soluciones | 18 |

---

## 1. Presentación del sistema

Campus Digital Companion (CDC) es una aplicación de escritorio desarrollada como propuesta estudiantil para apoyar la organización académica, la comunicación entre docentes y estudiantes, y el seguimiento del estudio en el entorno de la Facultad de Ingeniería de Sistemas Computacionales (FISC) de la UTP.

La aplicación complementa los sistemas institucionales existentes sin sustituirlos. Reúne cinco casos de uso originales —actividades académicas, notificaciones, validación de respuestas, hábitos de estudio e historial académico— en una solución unificada construida con C#, Windows Forms, .NET 10, MVC y persistencia configurable.

CDC mantiene responsabilidades diferenciadas por rol, conserva los datos de cada usuario acotados a su ámbito académico y permite que docentes y estudiantes ejecuten operaciones de consulta y escritura dentro de los límites de su matrícula o asignación de grupos.

**Estado actual de la implementación**

- Cinco casos de uso originales implementados (CU-01 a CU-05).
- Tres ampliaciones propuestas implementadas, pendientes de aprobación académica (CU-06 a CU-08).
- Autenticación local implementada para Memoria y LocalDB mediante inicio de sesión, cierre de sesión y registro de estudiante por invitación (D-41, D-42, D-44).
- Siete perfiles definitivos de demostración y catálogo de cinco materias sembrado en Memoria y LocalDB (D-44).
- Persistencia LocalDB (`CDC_Demo_Local`) con siembra automática y persistencia en memoria como respaldo.
- Azure SQL preparado en código, sin conectar ni probar.
- Resultado de la suite en la fase de cierre: 69 correctas y 0 fallidas en dos ejecuciones consecutivas desde Windows PowerShell con LocalDB y .NET 10; acceso con las cuentas nuevas confirmado por el usuario.

---

## 2. Documento visión

### 2.1 Organización y contexto académico

CDC es el producto semestral de Ingeniería de Software II, UTP, Grupo 2. Los prototipos originales de los casos de uso CU-01 a CU-05 estaban dispersos en aplicaciones separadas; CDC los reúne en una solución unificada que mantiene MVC, orientación a objetos y programación en capas.

### 2.2 Problema y justificación

La dispersión de los prototipos dificultaba presentar un sistema coherente y obligaba a mantener criterios distintos de permisos, datos e interfaz. CDC responde a esta problemática mediante:

- Mantener responsabilidades diferenciadas por rol.
- Conservar los datos de cada usuario acotados a su ámbito académico.
- Facilitar el seguimiento de actividades, avisos, respuestas evaluadas y hábitos de estudio.

### 2.3 Objetivo general

Reunir los flujos complementarios de organización y seguimiento académico en una aplicación de escritorio con acceso según rol, ámbito y propiedad, usando C#, Windows Forms, MVC y persistencia configurable.

### 2.4 Objetivos específicos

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

### 2.5 Alcance

#### 2.5.1 Incluido en la entrega

- **CU-01** · Gestionar actividades académicas (publicar, actualizar, consultar y seguimiento individual).
- **CU-02** · Gestionar notificaciones académicas (enviar, bandeja y lectura).
- **CU-03** · Revisar y validar respuestas de evaluaciones (calificación manual, sin IA).
- **CU-04** · Registrar hábitos de estudio (registro e historial propio).
- **CU-05** · Consultar historial académico (actividades, hábitos y evaluaciones calificadas por período).
- Inicio de sesión, cierre de sesión y registro de estudiante en Memoria y LocalDB (D-41, D-42, D-44).
- Siete perfiles definitivos de demostración y catálogo de cinco materias (D-44).
- Persistencia LocalDB (`CDC_Demo_Local`) con siembra automática y persistencia en memoria como respaldo.
- Menú lateral por rol, encabezado institucional y paleta verde FISC.
- Pruebas automatizadas (verificación definitiva del 29 de noviembre de 2026: 69 correctas, 0 fallidas, en dos ejecuciones consecutivas; acceso con las cuentas nuevas confirmado por el usuario).

#### 2.5.2 Ampliaciones propuestas (implementadas, pendientes de aprobación académica)

- **CU-06** · Consultar materias académicas.
- **CU-07** · Consultar calendario académico.
- **CU-08** · Consultar estadísticas de estudio.

#### 2.5.3 Exclusiones

- Integración directa con Moodle, Microsoft Forms o sustitución de estos sistemas.
- Inteligencia artificial, análisis automático de similitud o sugerencias generadas por IA (D-04, D-18).
- Gestión de perfiles, altas/bajas de cuentas y administración de catálogos por un rol administrativo.
- El actor Administrativo fue retirado del alcance activo por indicación docente (D-39).
- Azure SQL queda pendiente de integración y validación.

### 2.6 Restricciones principales

| ID | Restricción |
|---|---|
| R-01 | Mantener MVC y programación orientada a objetos. |
| R-02 | Mantener el diseño verde FISC y la edición de pantallas en el Diseñador de Windows Forms. |
| R-03 | No incorporar inteligencia artificial en el producto. |
| R-04 | No exponer credenciales ni cadenas de conexión en documentación ni código. |
| R-05 | Conservar dos perfiles activos: Estudiante y Docente. |
| R-06 | No modificar Azure SQL ni conectar sin principal de solo lectura autorizado (D-14). |
| R-07 | No eliminar registros históricos, respaldos ni soluciones antiguas. |
| R-08 | Documentar en español, en Markdown y con rutas relativas. |
| R-09 | Diferenciar claramente las funcionalidades implementadas de las propuestas. |
| R-10 | Las decisiones del código que afecten documentación se sincronizan tras la firma definitiva del inventario técnico. |

### 2.7 Supuestos

- La consigna y rúbrica oficiales del semestral no han sido recibidas en `01_Material_Profesora`.
- Los proyectos originales de CU-01 y CU-05 no han sido entregados; las funcionalidades correspondientes son implementaciones nuevas basadas en sus especificaciones (D-24).
- Azure SQL está preparado en código pero no conectado ni probado.
- El acceso con credenciales está autorizado e implementado para Memoria y LocalDB; Azure SQL requiere una fase posterior.
- La suite de 69 pruebas quedó verificada sin fallos en dos ejecuciones consecutivas; StarUML y la apertura visual del Diseñador de Visual Studio siguen sin verificarse.

---

## 3. Objetivos y alcance

### 3.1 Clasificación de funcionalidades

| Funcionalidad | Clasificación | Prioridad y límite |
|---|---|---|
| CU-01 · Actividades | Implementada | Alta. Publicar, actualizar, consultar y seguimiento individual en grupos asignados/matriculados. |
| CU-02 · Notificaciones | Implementada | Alta. Envío, bandeja y lectura con emisor y ámbito verificados. Caso central de la defensa. |
| CU-03 · Validación de respuestas | Implementada | Alta. Revisión y calificación manual; exclusión de IA. |
| CU-04 · Hábitos de estudio | Implementada | Alta. Registro e historial propio; validación de duplicados y solapamientos. |
| CU-05 · Historial de actividades | Implementada | Alta. Consulta por período con actividades, hábitos y evaluaciones calificadas. |
| Inicio/cierre de sesión local | Implementado | Alta. Autenticación con alias o correo y contraseña en Memoria y LocalDB (D-41). |
| Registro de estudiante | Implementado | Alta. Activación por invitación individual de un solo uso en Memoria y LocalDB (D-42). |
| CU-06 · Materias | Ampliación propuesta implementada | Media. Consulta de materias matriculadas/asignadas. Pendiente de aprobación académica. |
| CU-07 · Calendario | Ampliación propuesta implementada | Media. Vista de actividades con fecha. Pendiente de aprobación académica. |
| CU-08 · Estadísticas | Ampliación propuesta implementada | Media. Métricas de hábitos. Pendiente de aprobación académica. |
| Azure SQL | Preparado, no probado | Media. Integración pendiente de autorización y validación. |

### 3.2 Fuentes y faltantes

- Proyectos originales de CU-02, CU-03 y CU-04 revisados y reutilizados desde `03_Proyectos_Originales/`.
- Proyectos originales de CU-01 y CU-05 no recibidos; sus funcionalidades son implementaciones nuevas (véase el supuesto correspondiente en la sección 2.7).
- No se localizaron la rúbrica original del Parcial 3, una especificación consolidada previa de los cinco casos ni un informe independiente de CU-03.
- La disponibilidad de la consigna y del material docente se recoge en la sección 2.7 y en el Apéndice A.

### 3.3 Caso central recomendado para la defensa

**CU-02.1 · Enviar un aviso académico.** Es el caso con flujo completo y objetivo claro: el docente abre `FrmNuevoAviso`, selecciona estudiantes de sus grupos, completa título/mensaje/tipo y confirma. Permite ilustrar validación de ámbito, guardado atómico, registro del emisor y manejo de errores.

---

## 4. Actores y permisos

### 4.1 Actores activos

| Actor | Descripción | Alcance en la entrega |
|---|---|---|
| **Estudiante** | Usuario matriculado en grupos de la UTP. | Activo. Consulta actividades, avisos, historial, hábitos, calendario y estadísticas. Actualiza su seguimiento individual. |
| **Docente** | Usuario con grupos asignados. | Activo. Publica y actualiza actividades, envía avisos a estudiantes de sus grupos, valida respuestas de evaluaciones propias y consulta sus grupos. |

### 4.2 Actor retirado del alcance activo

| Actor | Descripción | Estado |
|---|---|---|
| Administrativo | Emisor institucional y gestor de catálogo. | **Retirado del alcance activo** por indicación docente (D-39). El valor `Rol.Administrativo` se conserva en el enumerador `Rol` y en la restricción `CK_Usuario_Rol` solo para compatibilidad con datos históricos. Ni la interfaz ni los controladores lo usan. |

### 4.3 Descripción de actores

**Estudiante**

- Pertenece a uno o más grupos mediante matrícula.
- Consulta actividades académicas de sus grupos y cambia su estado de seguimiento (Pendiente, En progreso, Completada).
- Recibe avisos académicos en su bandeja y puede marcarlos como leídos.
- Registra sesiones de estudio asociadas a materias y actividades opcionales.
- Consulta su historial académico combinando actividades, hábitos y evaluaciones calificadas.
- Puede consultar materias matriculadas, calendario académico y estadísticas de estudio (ampliaciones CU-06 a CU-08).
- Accede con alias o correo y contraseña local; el registro requiere invitación individual (D-42).

**Docente**

- Tiene grupos asignados para una o más materias.
- Publica y actualiza actividades académicas en sus grupos.
- Visualiza el avance individual de cada estudiante en sus actividades.
- Envía avisos académicos únicamente a estudiantes matriculados en sus grupos.
- Consulta los avisos que ha enviado.
- Revisa y califica manualmente las respuestas de evaluaciones asignadas a él.
- Puede consultar materias asignadas y calendario académico (ampliaciones CU-06 y CU-07).
- Accede con alias o correo y contraseña local; el aprovisionamiento es previo (D-42).

### 4.4 Matriz de permisos

| Operación | Estudiante | Docente | Administrativo |
|---|---|---|---|
| Iniciar sesión con credenciales (CU-T01) | Implementado en Memoria y LocalDB (D-41, D-44) | Implementado en Memoria y LocalDB (D-41, D-44) | Retirado |
| Cerrar sesión (CU-T02) | Implementado en Memoria y LocalDB (D-41) | Implementado en Memoria y LocalDB (D-41) | Retirado |
| Registrar estudiante por invitación (CU-T03) | Implementado en Memoria y LocalDB (D-42) | — | Retirado |
| Selección directa de usuario (D-26) | Solo para pruebas internas | Solo para pruebas internas | Retirado |
| Publicar o actualizar actividad (CU-01.1) | — | Actividad propia en grupo asignado | — |
| Consultar actividades (CU-01.2) | Grupos matriculados | Grupos asignados | — |
| Cambiar avance de actividad (CU-01.2) | Propio | — | — |
| Enviar aviso (CU-02.1) | — | Estudiantes de grupos asignados | — |
| Consultar bandeja y marcar lectura (CU-02.2 / CU-02.3) | Destinatario autenticado | — | — |
| Consultar avisos enviados | — | Emisor autenticado | — |
| Validar respuesta (CU-03.1) | — | Evaluación asignada y respuesta vinculada | — |
| Registrar y consultar hábitos (CU-04.1 / CU-04.2) | Titular | — | — |
| Consultar historial académico (CU-05.1) | Titular | — | — |
| Consultar materias (CU-06*) | Matriculadas | Asignadas | — |
| Consultar calendario (CU-07*) | Sí | Sí | — |
| Consultar estadísticas (CU-08*) | Titular | — | — |

**Notas:**
- «—» indica denegación por defecto.
- Los casos marcados con * son ampliaciones propuestas implementadas, pendientes de aprobación académica (D-21).
- El acceso normal es por credenciales (`ControladorSesion.IniciarAsync`); la selección directa de usuario (D-26) quedó limitada a pruebas internas.

### 4.5 Reglas de control de acceso

1. **Rol activo:** solo `Rol.Estudiante` y `Rol.Docente` pueden iniciar sesión en la demostración. `Rol.Administrativo` se rechaza.
2. **Ámbito académico:** el estudiante solo accede a grupos donde está matriculado; el docente solo accede a grupos que tiene asignados.
3. **Propiedad:** un docente solo modifica actividades y evaluaciones propias; un estudiante solo lee avisos dirigidos a él y solo registra hábitos propios.
4. **Emisor registrado:** cada aviso nuevo se asocia al `IdUsuario` del docente que lo envía.
5. **Verificación doble:** la vista filtra el menú por rol y el controlador vuelve a verificar rol y ámbito en cada operación.
6. **Bloqueo por intentos fallidos:** tras cinco intentos fallidos consecutivos, la cuenta se bloquea durante 15 minutos (D-41).
7. **Registro por invitación:** un estudiante solo puede activar su cuenta si posee una invitación individual de un solo uso vinculada a un perfil previamente autorizado (D-42).

---

## 5. Requisitos funcionales y no funcionales

### 5.1 Requisitos funcionales

| ID | Requisito | Criterio de aceptación | Caso de uso | Estado |
|---|---|---|---|---|
| RF-01 | Publicar y actualizar actividades académicas en un grupo asignado. | El docente publica una actividad con título, descripción, tipo y fecha de entrega; solo puede actualizar actividades propias; un grupo ajeno se rechaza. | CU-01.1 | Implementado |
| RF-02 | Consultar actividades vigentes de los grupos autorizados y permitir que el estudiante cambie el estado de su seguimiento individual. | El estudiante ve actividades de sus grupos matriculados y cambia el estado de su propio seguimiento. El docente ve actividades de sus grupos asignados. El acceso desde un grupo ajeno se rechaza. | CU-01.2 | Implementado |
| RF-03 | Crear y distribuir un aviso con título, mensaje, tipo y destinatarios. | El docente envía un aviso a estudiantes de sus grupos; la operación guarda el aviso y sus destinatarios sin envíos parciales; se registra el emisor. | CU-02.1 | Implementado |
| RF-04 | Consultar y filtrar los avisos propios y marcar como leído un aviso disponible. | El estudiante consulta su bandeja, filtra por estado y marca lectura; el cambio persiste para ese destinatario sin afectar a otros. | CU-02.2, CU-02.3 | Implementado |
| RF-05 | Revisar una respuesta y confirmar o corregir manualmente su estado y calificación entre 0 y 100. | El docente ve evaluaciones asignadas, selecciona una respuesta, indica estado final, nota y observación; la calificación se guarda y puede modificarse con intención explícita. | CU-03.1 | Implementado |
| RF-06 | Registrar un hábito propio con materia, tema, modalidad, fecha e intervalo y actividad opcional. | El estudiante selecciona materia de sus grupos, ingresa tema, modalidad, fecha e intervalo; el sistema calcula duración, rechaza intervalos inválidos, actividad de otra materia, duplicados y solapamientos. | CU-04.1 | Implementado |
| RF-07 | Consultar el historial propio de hábitos en orden cronológico descendente. | El estudiante ve sus sesiones registradas ordenadas del más reciente al más antiguo; una cuenta ajena queda sin acceso. | CU-04.2 | Implementado |
| RF-08 | Consultar el historial de actividades propias por período. | El estudiante selecciona período y filtros opcionales; el sistema muestra actividades, sesiones de estudio y evaluaciones calificadas; muestra colección vacía cuando no hay registros. | CU-05.1 | Implementado |
| RF-09 | Iniciar sesión con una cuenta habilitada y establecer su identidad y permisos. | Rechazar credenciales inválidas sin conceder acceso; bloquear tras cinco fallos durante 15 minutos. | CU-T01 | Implementado en Memoria y LocalDB (D-41). Azure SQL pendiente. |
| RF-10 | Cerrar sesión y bloquear el acceso posterior a pantallas y datos protegidos hasta una nueva autenticación. | La sesión se invalida y se requiere autenticación para continuar. | CU-T02 | Implementado en Memoria y LocalDB (D-41). Azure SQL pendiente. |
| RF-11 | Autorizar lecturas y escrituras según el rol, la propiedad y el ámbito del usuario autenticado en la sesión y asociar el docente al aviso como emisor. | Una solicitud con ID ajeno o rol no autorizado se rechaza aunque se invoque fuera de la pantalla habitual. | Todos los CU protegidos | Implementado |
| RF-12 | Consultar materias de referencia y actividades de estudio compatibles para CU-04. Consultar materias académicas del ámbito propio en la ampliación CU-06. | CU-04: el estudiante selecciona una materia de sus grupos matriculados. CU-06: el estudiante consulta materias de grupos matriculados y el docente consulta materias de grupos asignados. | CU-04, CU-06 | CU-04: implementado. CU-06: ampliación implementada, pendiente de aprobación académica. |
| RF-13 | Consultar calendario académico con fechas de entrega de actividades. | El estudiante o docente consulta eventos de un mes/año filtrados por sus grupos. | CU-07 | Ampliación implementada, pendiente de aprobación académica. |
| RF-14 | Consultar estadísticas de estudio a partir de los hábitos registrados. | El estudiante consulta totales, promedios, materia principal y modalidad frecuente en un período. | CU-08 | Ampliación implementada, pendiente de aprobación académica. |
| RF-15 | Rechazar el acceso de usuarios administrativos históricos. | Los usuarios con `Rol.Administrativo` no aparecen en la selección y su inicio de sesión lanza excepción. | Sesión | Implementado (D-39). |
| RF-16 | Registrar un estudiante mediante invitación individual de un solo uso. | El estudiante introduce correo autorizado, código de invitación y contraseña; la invitación se invalida tras el registro. | CU-T03 | Implementado en Memoria y LocalDB (D-42). Azure SQL pendiente. |

### 5.2 Requisitos no funcionales

| ID | Requisito | Verificación | Estado |
|---|---|---|---|
| RNF-01 | Mantener persistencia en memoria y LocalDB, con integración prevista para Azure SQL, y conservar la consistencia de envíos, calificaciones y hábitos ante fallos durante el guardado. | Memoria y LocalDB verificados. Azure SQL: integración y validación con conexión autorizada pendientes. | Memoria y LocalDB verificados. Azure SQL pendiente. |
| RNF-02 | Proteger credenciales, aplicar mínimo privilegio y no exponer secretos en pantallas ni registros. | `ConexionSql` lee la cadena de Azure de la variable de entorno `CDC_SQL_CONEXION`; `cdc.config.json` no contiene credenciales; contraseñas se almacenan como hash PBKDF2-SHA256 con salt individual. | Implementado |
| RNF-03 | Mantener C#, WinForms, MVC y orientación a objetos. La documentación 4+1 y UML debe corresponder a las responsabilidades y multiplicidades comprobadas. | MVC: pruebas de separación de responsabilidades y dependencias entre capas. UML: consistencia documental revisada. Renderizado directo con PlantUML y revisión a escala de Word pendientes. | MVC verificado. UML: revisión documental pendiente de escala Word. |
| RNF-04 | Mantener la revisión de evaluaciones manual y el producto libre de servicios y agentes de IA. | Verificación de dependencias y de ausencia de columnas `similitud` / `sugerenciaIA`; pruebas de calidad. | Implementado |
| RNF-05 | Mostrar estados vacíos y mensajes de error comprensibles en los flujos principales sin revelar detalles técnicos. | Controles `EstadoVacio` y `Mensajes`; errores técnicos se registran en `%LOCALAPPDATA%\CDC\registro.log` (D-29). | Implementado |
| RNF-06 | Conservar compatibilidad con el Diseñador de Windows Forms. | Todas las pantallas tienen `.Designer.cs` y `.resx`; clase base `ModuloBase` es instanciable; controles propios son públicos y sin parámetros. Comprobación estática y por reflexión. | Apertura y revisión visual de las 14 pantallas en el Diseñador de Visual Studio pendientes. |
| RNF-07 | Permitir la ejecución de pruebas automatizadas sin dependencias externas. | `CDC.Pruebas` es un proyecto de consola que ejecuta 69 pruebas sin paquetes NuGet adicionales. | Implementado |
| RNF-08 | Soportar persistencia intercambiable (memoria, LocalDB, Azure SQL) sin cambiar controladores ni vistas. | `FabricaPersistencia`, `IRepositorio*` y `ContenedorAplicacion` permiten cambiar el modo de persistencia. | Configuración implementada. Memoria y LocalDB verificados. Azure SQL pendiente. |

---

## 6. Reglas de negocio

| ID | Regla | Casos afectados | Evidencia en código |
|---|---|---|---|
| RN-01 | Un docente solo publica o actualiza actividades en grupos que tiene asignados. | CU-01.1 | `ControladorActividades.PublicarAsync`, `AmbitoAcademico.ExigirGrupoAsync` |
| RN-02 | Un estudiante solo cambia su propio seguimiento y solo en actividades de grupos donde está matriculado. | CU-01.2 | `ControladorActividades.CambiarMiEstadoAsync` |
| RN-03 | El avance de un estudiante no afecta el avance de los demás. | CU-01.2 | `SeguimientoActividad` identificado por `(idActividad, idEstudiante)` |
| RN-04 | Un docente solo envía avisos a estudiantes matriculados en sus grupos asignados. | CU-02.1 | `ControladorNotificaciones.EnviarAsync`, `ObtenerDestinatariosAsync` |
| RN-05 | Un aviso se registra con el docente autenticado en la sesión como emisor. | CU-02.1 | `Notificacion.IdEmisor` recibe `Sesion.Usuario.IdUsuario` |
| RN-06 | Un estudiante solo marca como leídos avisos cuyo destinatario sea él. | CU-02.3 | `ControladorNotificaciones.MarcarComoLeidaAsync` verifica `IdEstudiante` |
| RN-07 | Una respuesta solo puede ser validada por el docente asignado a la evaluación correspondiente. | CU-03.1 | `ControladorEvaluaciones.ValidarAsync`, `ExigirEvaluacionPropiaAsync` |
| RN-08 | La nota de una validación está en el rango 0 a 100. | CU-03.1 | `Calificacion` valida rango en `Respuesta.RegistrarValidacion` |
| RN-09 | Una respuesta calificada solo se modifica cuando el docente marca explícitamente la opción de modificar. | CU-03.1 | Parámetro `modificar` en `ControladorEvaluaciones.ValidarAsync` |
| RN-10 | Un estudiante solo registra hábitos de estudio en materias de sus grupos matriculados. | CU-04.1 | `ControladorHabitos.RegistrarAsync` |
| RN-11 | No se permiten sesiones de estudio duplicadas ni solapadas para el mismo estudiante el mismo día. | CU-04.1 | `HabitoEstudio.EsMismaSesion`, `SeSolapaCon` |
| RN-12 | El período de consulta del historial académico no puede superar 366 días. | CU-05.1 | `ControladorHistorial.DiasMaximosPeriodo = 366` |
| RN-13 | El estudiante solo consulta su propio historial académico y sus propios hábitos. | CU-04.2, CU-05.1 | `Sesion.IdEstudianteActual`, `ExigirRol(Rol.Estudiante)` |
| RN-14 | Los errores técnicos no se muestran al usuario; se registran sin datos personales. | Todos | `Mensajes`, `SesionDemostracion`, `D-29` |
| RN-15 | Los usuarios administrativos históricos no pueden acceder a las funciones activas ni aparecer en la selección. | Sesión | `ControladorSesion` (D-39) |
| RN-16 | La contraseña se almacena como hash PBKDF2-SHA256 con sal individual; no se conserva en texto plano. | Acceso, registro | `ProteccionClaves`, `CredencialAcceso`, `dbo.AccesoCuenta` (D-41) |
| RN-17 | Una invitación de registro es de un solo uso y se invalida tras activarse. | Registro | `ProteccionClaves.HuellaInvitacion`, `CredencialAcceso.Invitacion` (D-42) |
| RN-18 | El bloqueo por intentos fallidos se aplica por cuenta durante 15 minutos tras cinco fallos consecutivos. | Acceso | `ControladorSesion.IniciarAsync` (D-41) |

---

## 7. Catálogo y especificaciones de casos de uso

### 7.1 Catálogo de casos de uso

#### 7.1.1 Casos de uso originales implementados

| ID | Nombre | Casos específicos | Actor principal | Estado |
|---|---|---|---|---|
| CU-01 | Gestionar actividades académicas | CU-01.1 Publicar o actualizar una actividad<br>CU-01.2 Consultar actividades y actualizar avance | Estudiante / Docente | Implementado |
| CU-02 | Gestionar notificaciones académicas | CU-02.1 Enviar un aviso académico<br>CU-02.2 Consultar la bandeja académica<br>CU-02.3 Marcar un aviso como leído | Estudiante / Docente | Implementado |
| CU-03 | Revisar y validar respuestas de evaluaciones, sin IA | CU-03.1 Validar una respuesta de evaluación | Docente | Implementado |
| CU-04 | Registrar hábitos de estudio | CU-04.1 Registrar una sesión de estudio<br>CU-04.2 Consultar el historial de hábitos | Estudiante | Implementado |
| CU-05 | Consultar historial de actividades | CU-05.1 Consultar el historial de actividades | Estudiante | Implementado |

#### 7.1.2 Ampliaciones propuestas implementadas

| ID | Nombre | Casos específicos | Actor principal | Estado |
|---|---|---|---|---|
| CU-06 | Consultar materias académicas | CU-06.1 Consultar materias del ámbito | Estudiante / Docente | Implementado como ampliación propuesta (D-21) |
| CU-07 | Consultar calendario académico | CU-07.1 Consultar eventos de un mes/año | Estudiante / Docente | Implementado como ampliación propuesta (D-21) |
| CU-08 | Consultar estadísticas de estudio | CU-08.1 Consultar resumen de hábitos | Estudiante | Implementado como ampliación propuesta (D-21) |

#### 7.1.3 Casos transversales implementados

| ID | Nombre | Actor | Estado |
|---|---|---|---|
| CU-T01 | Iniciar sesión | Estudiante / Docente | Implementado en Memoria y LocalDB (D-41). Azure SQL pendiente. |
| CU-T02 | Cerrar sesión | Estudiante / Docente | Implementado en Memoria y LocalDB (D-41). |
| CU-T03 | Registrar estudiante | Estudiante | Implementado en Memoria y LocalDB mediante invitación individual (D-42). Azure SQL pendiente. |

#### 7.1.4 Relaciones UML

- **«extend».** CU-02.3 extiende CU-02.2 en el punto «detalle de aviso disponible». La consulta termina tras mostrar el detalle; la extensión ocurre cuando el destinatario decide marcarlo explícitamente como leído.
- **«include».** No se propone `include` transversal. La sesión se expresa como precondición de los casos protegidos y las comprobaciones de permisos forman parte de cada flujo.
- **Generalización.** No se aplica generalización entre actores. Estudiante y Docente comparten casos de consulta mediante asociaciones directas.

### 7.2 Especificaciones de casos de uso

> Los códigos CU-01 a CU-05 se conservan como casos originales. CU-06 a CU-08 son ampliaciones propuestas implementadas, pendientes de aprobación académica (D-21). Todos los casos académicos requieren sesión autenticada o selección de usuario de demostración y autorización por rol. En flujos con escritura, una alternativa que rechaza la operación deja los datos sin cambios.

#### CU-01.1 · Publicar o actualizar una actividad académica

- **Descripción:** Poner a disposición del grupo una actividad académica o modificar una actividad propia.
- **Actor:** Docente.
- **Precondiciones:** El docente ha iniciado sesión y tiene al menos un grupo asignado.

**Flujo normal**

1. El docente abre el módulo de actividades.
2. Pulsa *Nueva actividad* o selecciona una actividad propia y pulsa *Editar*.
3. En `FrmActividad`, elige grupo (solo los de su ámbito), indica título, descripción, tipo y fecha de entrega.
4. Confirma el guardado.
5. `ControladorActividades.PublicarAsync` o `ActualizarAsync` valida los datos, verifica el ámbito y persiste.
6. CDC muestra la actividad en la lista.

**Flujos alternativos**

- 3a. Si faltan datos obligatorios, exceden longitudes o la fecha de entrega es anterior a la publicación, CDC señala el error y vuelve al paso 3.
- 3b. Si el grupo o la actividad quedan fuera de su ámbito, CDC deniega la operación.
- 5a. Si falla la persistencia, CDC informa sin confirmar el cambio.

**Postcondiciones:** Actividad publicada o actualizada en el grupo; se crea un seguimiento individual Pendiente por estudiante al publicar.

**Requerimientos especiales:** RF-01, RF-11, RN-01, RN-02.

#### CU-01.2 · Consultar actividades académicas y actualizar avance

- **Descripción:** Conocer las actividades disponibles en los grupos autorizados y, para el estudiante, cambiar su seguimiento individual.
- **Actores:** Estudiante, Docente.
- **Precondiciones:** Matrícula o asignación de grupo vigente.

**Flujo normal**

1. El actor abre el módulo de actividades.
2. CDC presenta las actividades de sus grupos ordenadas por fecha de entrega.
3. El estudiante selecciona una actividad y un nuevo estado en `cmbMiEstado`, luego pulsa *Actualizar mi avance*.
4. `ControladorActividades.CambiarMiEstadoAsync` verifica propiedad y ámbito, cambia el estado y persiste.
5. El docente selecciona una actividad propia y consulta el avance individual de los estudiantes.

**Flujos alternativos**

- 2a. Si no existen actividades visibles, CDC muestra el estado vacío.
- 3a. Si el estudiante intenta cambiar al mismo estado, CDC indica que no hay cambio.
- 4a. Si la actividad no pertenece a un grupo del estudiante, CDC deniega la operación.

**Postcondiciones:** Se presenta el detalle autorizado; el avance del estudiante queda registrado sin afectar a otros.

**Requerimientos especiales:** RF-02, RF-11, RN-02, RN-03.

#### CU-02.1 · Enviar un aviso académico

- **Descripción:** Informar a uno o más estudiantes de los grupos asignados.
- **Actor:** Docente.
- **Precondiciones:** El docente tiene sesión activa y al menos un grupo asignado con estudiantes matriculados.

**Flujo normal**

1. El docente abre el módulo de notificaciones.
2. Pulsa *Nuevo aviso*.
3. `FrmNuevoAviso` muestra los estudiantes de los grupos del docente.
4. El docente escribe título y mensaje, elige tipo y selecciona destinatarios.
5. Confirma el envío.
6. `ControladorNotificaciones.EnviarAsync` verifica rol, valida campos, comprueba que todos los destinatarios estén en el ámbito y persiste el aviso con destinatarios.
7. CDC confirma el envío y muestra el aviso en la lista de enviados.

**Flujos alternativos**

- 3a. Si no hay destinatarios disponibles, se indica el estado vacío.
- 4a. Si faltan destinatarios o datos obligatorios, CDC señala qué corregir.
- 6a. Si un destinatario está fuera de ámbito, CDC lanza `UnauthorizedAccessException` y cancela el envío completo.
- 6b. Si falla la persistencia, CDC informa sin confirmar el envío.

**Postcondiciones:** Aviso disponible para los destinatarios y asociado al emisor autenticado.

**Requerimientos especiales:** RF-03, RF-11, RN-04, RN-05.

#### CU-02.2 · Consultar la bandeja académica

- **Descripción:** Leer el contenido de avisos recibidos.
- **Actor:** Estudiante.
- **Precondiciones:** Cuenta habilitada.

**Flujo normal**

1. El estudiante abre el módulo de notificaciones.
2. CDC lista solo los avisos cuyo destinatario es el estudiante actual y permite filtrar por leídos/no leídos/todos.
3. El estudiante elige un aviso y CDC muestra su detalle.

**Flujos alternativos**

- 2a. Si el filtro queda vacío, CDC lo indica y permite cambiarlo.
- 3a. Si el identificador no pertenece a su bandeja, CDC deniega el acceso.

**Postcondiciones:** Detalle visible para el destinatario. La consulta por sí sola no marca lectura.

**Requerimientos especiales:** RF-04, RF-11.

#### CU-02.3 · Marcar un aviso como leído

- **Descripción:** Registrar que se leyó un aviso.
- **Actor:** Estudiante.
- **Precondiciones:** Aviso propio seleccionado y disponible en la bandeja.

**Flujo normal**

1. El estudiante solicita marcar el aviso como leído.
2. `ControladorNotificaciones.MarcarComoLeidaAsync` verifica que la asignación pertenezca al estudiante y que no esté ya leída.
3. CDC guarda la fecha de lectura.
4. CDC actualiza el estado en la bandeja.

**Flujos alternativos**

- 2a. Si el aviso ya figura como leído, CDC conserva el estado y refresca.
- 2b. Si el aviso es ajeno o indisponible, CDC rechaza la modificación.
- 3a. Si falla el guardado, CDC informa sin confirmar el cambio.

**Postcondiciones:** La asignación del estudiante queda leída con su fecha registrada.

**Requerimientos especiales:** RF-04, RF-11, RN-06.

#### CU-03.1 · Validar una respuesta de evaluación

- **Descripción:** Revisar y calificar manualmente una respuesta, incluida su corrección cuando corresponda.
- **Actor:** Docente.
- **Precondiciones:** Evaluación asignada al docente y respuestas disponibles para revisión.

**Flujo normal**

1. El docente abre el módulo de validación.
2. CDC muestra las evaluaciones asignadas al docente.
3. El docente elige una evaluación y CDC muestra sus respuestas.
4. El docente selecciona una respuesta, indica estado final, nota y observación.
5. El docente confirma. `ControladorEvaluaciones.ValidarAsync` guarda el estado y la nota de forma atómica.
6. CDC muestra el resultado.

**Flujos alternativos**

- 2a. Sin evaluaciones asignadas, CDC muestra el estado vacío.
- 3a. Sin respuestas, CDC muestra el estado vacío.
- 4a. Con estado inválido o nota fuera de 0 a 100, solicita corrección.
- 5a. Si la respuesta ya fue calificada, exige la acción explícita de *Modificar* antes de guardar.
- 5b. Si la respuesta es ajena o falla la escritura, no confirma el cambio.

**Postcondiciones:** Quedan guardados estado, nota y observación de la respuesta autorizada.

**Requerimientos especiales:** RF-05, RF-11, RNF-04, RN-07, RN-08, RN-09.

#### CU-04.1 · Registrar una sesión de estudio

- **Descripción:** Guardar un hábito propio y conocer su duración.
- **Actor:** Estudiante.
- **Precondiciones:** Cuenta identificada y materias disponibles en sus grupos.

**Flujo normal**

1. El estudiante abre el módulo de hábitos.
2. Selecciona materia de sus grupos y, cuando corresponde, una actividad de estudio.
3. Ingresa tema, modalidad, fecha e intervalo horario.
4. CDC valida los datos, calcula la duración, guarda el hábito y confirma.

**Flujos alternativos**

- 3a. Si el intervalo es inválido o faltan datos, se informa el motivo.
- 4a. Si la sesión está duplicada, se solapa con otra del mismo día, la actividad es de otra materia o la fecha es futura, CDC rechaza el guardado.
- 4b. Si falla la persistencia, informa sin confirmar el registro.

**Postcondiciones:** El hábito queda disponible en el historial propio; el perfil académico permanece intacto.

**Requerimientos especiales:** RF-06, RF-11, RF-12, RN-10, RN-11.

#### CU-04.2 · Consultar el historial de hábitos

- **Descripción:** Revisar las sesiones de estudio registradas.
- **Actor:** Estudiante.
- **Precondiciones:** Cuenta habilitada.

**Flujo normal**

1. El estudiante abre el módulo de hábitos.
2. CDC recupera solo las sesiones del estudiante actual.
3. El estudiante revisa los registros ordenados del más reciente al más antiguo.

**Flujos alternativos**

- 2a. Si no existen hábitos, se informa el estado vacío.
- 2b. Si falla la consulta, CDC informa y permite reintentar.

**Postcondiciones:** El estudiante ve sus hábitos sin modificar los registros.

**Requerimientos especiales:** RF-07, RF-11, RN-13.

#### CU-05.1 · Consultar el historial de actividades

- **Descripción:** Recuperar el recorrido académico propio registrado en CDC.
- **Actor:** Estudiante.
- **Precondiciones:** Cuenta habilitada.

**Flujo normal**

1. El estudiante abre el módulo de historial.
2. Selecciona el período de consulta (máximo 366 días) y filtros opcionales por materia y estado.
3. CDC recupera actividades académicas, sesiones de estudio y evaluaciones calificadas vinculadas a su identidad.
4. CDC presenta los registros ordenados descendentemente.

**Flujos alternativos**

- 2a. Si el período es inválido, solicita corregirlo.
- 3a. Si no hay registros, muestra el estado vacío.
- 3b. Si la consulta falla, informa y permite reintentar.

**Postcondiciones:** Se muestra el historial propio para el período, sin escribir datos.

**Requerimientos especiales:** RF-08, RF-11, RN-12, RN-13.

#### CU-06.1 · Consultar materias académicas

- **Descripción:** Consultar las materias asociadas al ámbito del usuario.
- **Actor:** Estudiante, Docente.
- **Precondiciones:** Sesión activa.

**Flujo normal**

1. El actor abre el módulo de materias.
2. CDC recupera los grupos del actor: matriculados para el estudiante, asignados para el docente.
3. CDC presenta las materias con código, nombre, créditos, grupo, período, docente, horario y cantidad de estudiantes.

**Flujos alternativos**

- 2a. Si no tiene grupos, muestra estado vacío.

**Postcondiciones:** Consulta de solo lectura.

**Requerimientos especiales:** RF-12. Ampliación propuesta (D-21).

#### CU-07.1 · Consultar calendario académico

- **Descripción:** Consultar fechas de entrega de actividades en un mes/año.
- **Actor:** Estudiante, Docente.
- **Precondiciones:** Sesión activa.

**Flujo normal**

1. El actor abre el módulo de calendario.
2. Selecciona año y mes.
3. CDC recupera actividades de sus grupos cuya fecha de entrega caiga en el período seleccionado.
4. CDC presenta los eventos ordenados por fecha.

**Flujos alternativos**

- 3a. Si no hay actividades, muestra estado vacío.
- 3b. Si el mes/año es inválido, informa el error.

**Postcondiciones:** Consulta de solo lectura.

**Requerimientos especiales:** RF-13. Ampliación propuesta (D-21).

#### CU-08.1 · Consultar estadísticas de estudio

- **Descripción:** Consultar métricas de estudio a partir de los hábitos registrados.
- **Actor:** Estudiante.
- **Precondiciones:** Cuenta habilitada.

**Flujo normal**

1. El estudiante abre el módulo de estadísticas.
2. Selecciona período de consulta.
3. CDC recupera los hábitos del estudiante en el período.
4. CDC calcula y presenta sesiones, minutos totales, promedio, materia principal, modalidad frecuente y desglose por materia.

**Flujos alternativos**

- 3a. Si no hay hábitos en el período, muestra resumen vacío.

**Postcondiciones:** Consulta de solo lectura.

**Requerimientos especiales:** RF-14. Ampliación propuesta (D-21).

#### CU-T01 · Iniciar sesión

- **Descripción:** Acceder con la identidad y permisos de la cuenta.
- **Actor:** Estudiante, Docente.
- **Precondiciones:** Cuenta habilitada.

**Flujo normal**

1. El actor solicita acceso en `FrmInicioSesion` y proporciona su alias o correo y contraseña.
2. `ControladorSesion.IniciarAsync` valida el hash PBKDF2-SHA256 con salt individual y resuelve rol y ámbito desde la cuenta almacenada.
3. CDC abre la navegación autorizada.

**Flujos alternativos**

- 2a. Si la autenticación falla, la cuenta está deshabilitada o el bloqueo por intentos fallidos está activo, CDC muestra un mensaje genérico y permite reintentar sin abrir la sesión.

**Postcondiciones:** Sesión activa asociada a una identidad autenticada.

**Requerimientos especiales:** RF-09, RF-11, RNF-02, RN-16, RN-18.

**Estado:** Implementado en Memoria y LocalDB (D-41, D-44). Azure SQL pendiente. La selección directa (D-26) queda limitada a pruebas internas.

#### CU-T02 · Cerrar sesión

- **Descripción:** Finalizar el acceso de la cuenta.
- **Actor:** Estudiante, Docente.
- **Precondiciones:** Sesión activa.

**Flujo normal**

1. El actor elige cerrar sesión.
2. CDC invalida la sesión y elimina el contexto activo de las pantallas protegidas.
3. CDC vuelve al formulario de acceso.

**Flujos alternativos**

- 2a. Si la sesión ya expiró, CDC limpia el contexto y continúa al paso 3.

**Postcondiciones:** Los datos y operaciones protegidos requieren una nueva autenticación.

**Requerimientos especiales:** RF-10, RNF-02.

**Estado:** Implementado en Memoria y LocalDB (D-41).

#### CU-T03 · Registrar estudiante

- **Descripción:** Activar una cuenta de estudiante mediante invitación individual.
- **Actor:** Estudiante.
- **Precondiciones:** El estudiante posee una invitación individual de un solo uso vinculada a un perfil previamente autorizado.

**Flujo normal**

1. El estudiante abre `FrmRegistroEstudiante`.
2. Ingresa el correo autorizado (`alias@demo.cdc.local`), el código de invitación de 32 dígitos hexadecimales y su contraseña.
3. `ControladorSesion` valida la invitación, el correo y la política de contraseña.
4. CDC activa la cuenta y asocia el rol Estudiante con las matrículas asignadas de origen.
5. CDC abre la navegación autorizada.

**Flujos alternativos**

- 3a. Si la invitación ya fue usada, el correo no coincide o la contraseña no cumple la longitud, CDC informa el error sin activar la cuenta.

**Postcondiciones:** Cuenta de estudiante activa; la invitación queda invalidada.

**Requerimientos especiales:** RF-16, RNF-02, RN-17.

**Estado:** Implementado en Memoria y LocalDB (D-42). Azure SQL pendiente.

---

## 8. Inicio de sesión, cierre de sesión y registro autorizado

### 8.1 Fundamento

Hasta la fase previa a la autenticación, el acceso se realizaba mediante una selección de usuario ficticia (D-26). La fase de autenticación y datos académicos del 28 de noviembre de 2026 autorizó la implementación de inicio de sesión, cierre de sesión y registro de estudiante para Memoria y LocalDB (D-41, D-42), y la fase de cierre del 29 de noviembre de 2026 definió los perfiles y el catálogo definitivos de demostración (D-44). Azure SQL permanece pendiente.

### 8.2 Inicio de sesión

El usuario accede desde `FrmInicioSesion` con alias o correo y contraseña. El correo completo es el alias seguido de `@demo.cdc.local`. El sistema:

1. Valida que la cuenta exista y esté habilitada mediante `ControladorSesion.IniciarAsync(identificador, clave)`.
2. Verifica el hash PBKDF2-SHA256 con sal aleatoria individual (600 000 iteraciones).
3. Rechaza credenciales inválidas con un mensaje genérico.
4. Bloquea la cuenta durante 15 minutos tras cinco intentos fallidos consecutivos.
5. Establece la sesión activa con rol, identidad y ámbito provenientes del perfil almacenado.

### 8.3 Cierre de sesión

El usuario puede cerrar sesión desde la interfaz principal. El sistema:

1. Invalida el contexto de sesión.
2. Cierra o limpia las pantallas protegidas.
3. Regresa al formulario de acceso.

### 8.4 Registro de estudiante

El registro requiere una invitación individual de un solo uso vinculada a un perfil de estudiante previamente autorizado (D-42):

1. El estudiante recibe el código de invitación (32 dígitos hexadecimales) por un canal autorizado.
2. En `FrmRegistroEstudiante` introduce el correo autorizado, el código y su contraseña.
3. El sistema valida la invitación, el correo y la política de contraseña (6 a 128 caracteres en demostración; D-43).
4. Al activarse, la invitación se invalida y no puede reutilizarse.
5. Las matrículas permanecen asignadas de origen; el registro solo activa la cuenta.

### 8.5 Perfiles y catálogo definitivos de demostración

La fase de cierre (D-44) definió siete perfiles definitivos. La contraseña común de demostración se captura una vez en un cuadro enmascarado (`FrmInicioSesion.CapturarClaveDemostracion`) y cada cuenta recibe una sal independiente.

| Persona | Alias | Rol |
|---|---|---|
| Giovanny Arpaia | `giovanny` | Estudiante |
| David Delgado | `david` | Estudiante |
| Vicente Cen | `vicente` | Estudiante |
| Luis Chung | `luis` | Estudiante |
| Frida Leis | `frida` | Estudiante |
| Gloria Bennett | `gloria` | Docente |
| Misael Reyes | `misael` | Docente |

El catálogo definitivo de cinco materias, con sus grupos, matrículas, tareas, evaluaciones, avisos y hábitos, se siembra en Memoria y LocalDB:

| Materia | Grupo asignado |
|---|---|
| Ingeniería de Software II | Gloria Bennett |
| Lenguaje de Programación II | Misael Reyes (simulado) |
| Herramientas de Programación Aplicada III | Misael Reyes (simulado) |
| Estructuras de Datos I | Misael Reyes (simulado) |
| Circuitos Lógicos | Misael Reyes (simulado) |

Las matrículas y los registros académicos son simulados. La migración de LocalDB asigna claves locales nuevas, conserva las filas y claves históricas y registra su versión en `dbo.CdcMigracionDemo`.

### 8.6 Aprovisionamiento docente

Las cuentas docentes se aprovisionan previamente. No hay registro público de docentes. El lote de aprovisionamiento se ejecuta con `--provisionar-demo` según `07_Aplicacion_CDC/ACCESO_DEMOSTRACION.md`; repetir el lote conserva credenciales e invitaciones existentes.

### 8.7 Selección directa histórica

La selección directa de usuario (D-26) se conserva exclusivamente para pruebas internas mediante `FrmSeleccionUsuario`, separada del flujo normal. No es el mecanismo de acceso de la aplicación.

### 8.8 Consideraciones de seguridad

- Las contraseñas nunca se almacenan en texto plano; cada alta guarda una sal independiente.
- La cadena de conexión de Azure SQL se lee de la variable de entorno `CDC_SQL_CONEXION`.
- Los errores técnicos se registran sin datos personales; al usuario se le muestra un mensaje genérico.

---

## 9. Matriz de trazabilidad académica y técnica

> **Nota:** Las dos matrices provienen de `04_Documentacion_Final/06_MATRIZ_TRAZABILIDAD.md` (sincronizada el 29 de noviembre de 2026) y se incorporan aquí de forma íntegra, con el resultado definitivo de la suite. Las referencias a diagramas de las filas de acceso y registro quedan sujetas a la entrega definitiva de Copilot.

### 9.1 Matriz de trazabilidad académica

| Requisito | Nombre | Tipo | Fuente | Objetivo | Caso de uso | Criterio de aceptación |
| --- | --- | --- | --- | --- | --- | --- |
| RF-01 | Publicar y actualizar actividades | Funcional | CU-01.1, D-24 | OBJ-01 | CU-01.1 | El docente publica/actualiza actividades propias en grupos asignados; rechaza grupo ajeno. |
| RF-02 | Consultar actividades y cambiar estado de seguimiento | Funcional | CU-01.2, D-24 | OBJ-02 | CU-01.2 | El estudiante consulta actividades de sus grupos y cambia su propio seguimiento sin afectar a otros. El docente consulta las de sus grupos asignados. |
| RF-03 | Enviar aviso académico | Funcional | CU-02.1 | OBJ-03 | CU-02.1 | Docente envía aviso con título, mensaje, tipo y destinatarios; guardado atómico; emisor registrado. |
| RF-04 | Consultar bandeja y marcar lectura | Funcional | CU-02.2 / CU-02.3 | OBJ-04 | CU-02.2, CU-02.3 | Estudiante consulta bandeja propia, filtra y marca lectura; cambio persiste solo para él. |
| RF-05 | Validar respuesta de evaluación | Funcional | CU-03.1, D-04 | OBJ-05 | CU-03.1 | Docente califica manualmente respuesta con estado final, nota 0–100 y observación; permite corregir. |
| RF-06 | Registrar sesión de estudio | Funcional | CU-04.1 | OBJ-06 | CU-04.1 | Estudiante registra hábito con materia, tema, modalidad, fecha, intervalo y actividad opcional; valida duplicados y solapamientos. |
| RF-07 | Consultar historial de hábitos | Funcional | CU-04.2 | OBJ-06 | CU-04.2 | Estudiante ve sus sesiones ordenadas cronológicamente; cuenta ajena sin acceso. |
| RF-08 | Consultar historial académico | Funcional | CU-05.1, D-24 | OBJ-07 | CU-05.1 | Estudiante consulta historial por período (máx. 366 días) con actividades, hábitos y evaluaciones; filtros opcionales. |
| RF-09 | Iniciar sesión | Funcional | CU-T01, D-41 | OBJ-10 | CU-T01 | Autenticar con credenciales, establecer identidad y permisos, bloquear tras cinco fallos. |
| RF-10 | Cerrar sesión | Funcional | CU-T02, D-41 | OBJ-10 | CU-T02 | Invalidar sesión y bloquear acceso posterior. |
| RF-11 | Autorizar por rol, propiedad y ámbito | Funcional | Especificaciones, REGLAS_PROYECTO | OBJ-08 | Todos los CU protegidos | Rol, propiedad y ámbito se comprueban para el usuario autenticado. Se rechazan el rol no autorizado, el ID ajeno y el ámbito fuera de alcance. |
| RF-12 | Consultar materias | Funcional | CU-04, CU-06 | OBJ-08 | CU-04, CU-06 | CU-04: materias de grupos matriculados. CU-06: materias de grupos matriculados/asignados. |
| RF-13 | Consultar calendario académico | Funcional | CU-07.1, D-21 | OBJ-01 | CU-07.1 | Estudiante/docente consulta eventos de un mes/año filtrados por sus grupos. |
| RF-14 | Consultar estadísticas de estudio | Funcional | CU-08.1, D-21 | OBJ-06 | CU-08.1 | Estudiante consulta métricas de hábitos en un período. |
| RF-15 | Rechazar administrativos históricos | Funcional | D-39 | OBJ-08 | Sesión | Usuarios con rol Administrativo no aparecen ni pueden acceder. |
| RF-16 | Registrar estudiante por invitación | Funcional | D-42 | OBJ-10 | CU-T03 | Activar cuenta con invitación individual de un solo uso. |
| RNF-01 | Persistencia centralizada y consistente | No funcional | REGLAS_PROYECTO, D-31 | OBJ-09 | Todos | LocalDB funciona con siembra automática y conserva datos al reiniciar. Memoria opera durante la ejecución. Azure SQL está preparado para integración. |
| RNF-02 | Protección de credenciales | No funcional | REGLAS_PROYECTO, D-14 | OBJ-09 | Todos | Sin credenciales en código, scripts ni configuración; Azure usa variable de entorno; contraseñas como hash. |
| RNF-03 | MVC y documentación 4+1/UML | No funcional | REGLAS_PROYECTO, D-30 | OBJ-08 | Todos | MVC: separación de Modelo, Vista, Controlador y Datos. Documentación 4+1 y UML: correspondencia con código e inventario técnico. |
| RNF-04 | Revisión manual y sin IA | No funcional | D-04, D-18 | OBJ-05 | CU-03 | Sin componentes de IA; validación manual de respuestas. |
| RNF-05 | Estados vacíos y mensajes comprensibles | No funcional | D-29 | OBJ-08 | Todos | Mensajes sin detalles técnicos; controles de estado vacío. |
| RNF-06 | Compatibilidad con Diseñador de Windows Forms | No funcional | D-37, D-38 | OBJ-08 | Todos | Pantallas editables en el diseñador; `.Designer.cs` y `.resx` completos. |
| RNF-07 | Pruebas automatizadas sin dependencias externas | No funcional | D-30 | OBJ-08 | Todos | 67 pruebas ejecutables con `dotnet run --project CDC.Pruebas`. |
| RNF-08 | Persistencia intercambiable | No funcional | D-23, D-31 | OBJ-09 | Todos | Cambiar entre Memoria, LocalDB y Azure SQL sin modificar controladores ni vistas. |
| RN-01 | Docente solo publica en grupos asignados | Regla de negocio | CU-01.1 | OBJ-01 | CU-01.1 | Publicación/actualización requiere grupo en ámbito del docente. |
| RN-02 | Estudiante solo cambia su propio avance | Regla de negocio | CU-01.2 | OBJ-02 | CU-01.2 | Cambio de estado requiere actividad en grupo matriculado. |
| RN-03 | Avance individual no compartido | Regla de negocio | Diseño CU-01 | OBJ-02 | CU-01.2 | Cada estudiante tiene seguimiento independiente por actividad. |
| RN-04 | Envío limitado a grupos del docente | Regla de negocio | CU-02.1 | OBJ-03 | CU-02.1 | Destinatarios deben estar matriculados en grupos asignados al docente. |
| RN-05 | Emisor registrado en aviso | Regla de negocio | CU-02.1 | OBJ-03 | CU-02.1 | `Notificacion.IdEmisor` recibe `Sesion.Usuario.IdUsuario`. |
| RN-06 | Solo destinatario marca lectura | Regla de negocio | CU-02.3 | OBJ-04 | CU-02.3 | `MarcarComoLeidaAsync` verifica `IdEstudiante`. |
| RN-07 | Validación solo por docente asignado | Regla de negocio | CU-03.1 | OBJ-05 | CU-03.1 | `ValidarAsync` exige evaluación asignada al docente. |
| RN-08 | Nota en rango 0–100 | Regla de negocio | CU-03.1 | OBJ-05 | CU-03.1 | `Calificacion` valida el rango. |
| RN-09 | Modificación explícita de calificación | Regla de negocio | CU-03.1 | OBJ-05 | CU-03.1 | Parámetro `modificar` requerido para recalificar. |
| RN-10 | Hábitos solo en materias matriculadas | Regla de negocio | CU-04.1 | OBJ-06 | CU-04.1 | `RegistrarAsync` filtra materias del estudiante. |
| RN-11 | Sin duplicados ni solapamientos | Regla de negocio | CU-04.1 | OBJ-06 | CU-04.1 | Rechazo de sesión duplicada o solapada el mismo día. |
| RN-12 | Período máximo de historial | Regla de negocio | CU-05.1 | OBJ-07 | CU-05.1 | El período de consulta no supera 366 días. |
| RN-13 | Historial y hábitos solo propios | Regla de negocio | CU-04.2, CU-05.1 | OBJ-06, OBJ-07 | CU-04.2, CU-05.1 | Uso de `Sesion.IdEstudianteActual` y `ExigirRol(Estudiante)`. |
| RN-14 | Errores técnicos no visibles | Regla de negocio | D-29 | OBJ-08 | Todos | Errores técnicos se registran sin datos personales; al usuario se le muestra mensaje genérico. |
| RN-15 | Administrativos retirados | Regla de negocio | D-39 | OBJ-08 | Sesión | `Rol.Administrativo` se rechaza en inicio de sesión. |
| RN-16 | Contraseñas como hash PBKDF2-SHA256 | Regla de negocio | D-41 | OBJ-10 | CU-T01 | No se almacena texto plano; salt individual. |
| RN-17 | Invitación de un solo uso | Regla de negocio | D-42 | OBJ-10 | CU-T03 | La invitación se invalida tras el registro. |
| RN-18 | Bloqueo por intentos fallidos | Regla de negocio | D-41 | OBJ-10 | CU-T01 | Cinco fallos consecutivos bloquean 15 minutos. |

### 9.2 Matriz de trazabilidad técnica

Cada fila se relaciona con la matriz académica mediante el mismo identificador. Las referencias de la última columna enlazan a las fuentes PlantUML de `05_Diagramas_UML/fuentes/`, cada una con su PNG homónimo.

[Sincronizar con el inventario definitivo de diagramas] Los elementos técnicos provienen de la matriz sincronizada el 29 de noviembre de 2026 (`04_Documentacion_Final/06_MATRIZ_TRAZABILIDAD.md`). El resultado definitivo de la suite es de 69 correctas y 0 fallidas en dos ejecuciones consecutivas desde Windows PowerShell con LocalDB y .NET 10, con el acceso confirmado por el usuario. Las referencias a diagramas de las filas de acceso y registro quedan pendientes de la entrega definitiva de Copilot.

| Requisito | Prueba de verificación | Estado de verificación | Vista | Controlador | Modelo / Métodos | Persistencia / Tablas | Diagramas relacionados |
| --- | --- | --- | --- | --- | --- | --- | --- |
| RF-01 | Docente publica en su grupo y se crea un seguimiento por estudiante; Validaciones; Ámbito; Docente actualiza; persistencia SQL | Aprobada | `ModuloActividades`, `FrmActividad` | `ControladorActividades.PublicarAsync` / `ActualizarAsync` | `ActividadAcademica`, `SeguimientoActividad` | `IRepositorioActividades` · `ActividadAcademica`, `SeguimientoActividad` | [CU01_Participantes](../05_Diagramas_UML/fuentes/CU01_Participantes.puml), [CU01_Diseno_A](../05_Diagramas_UML/fuentes/CU01_Diseno_A.puml), [CU01_Diseno_B](../05_Diagramas_UML/fuentes/CU01_Diseno_B.puml), [CU01_Secuencia_Publicar](../05_Diagramas_UML/fuentes/CU01_Secuencia_Publicar.puml), [CU01_Secuencia_Actualizar](../05_Diagramas_UML/fuentes/CU01_Secuencia_Actualizar.puml), [CU01_Comunicacion_Publicar](../05_Diagramas_UML/fuentes/CU01_Comunicacion_Publicar.puml), [CU01_Comunicacion_Actualizar](../05_Diagramas_UML/fuentes/CU01_Comunicacion_Actualizar.puml) |
| RF-02 | Estudiante solo ve actividades de sus grupos; El avance de un estudiante no modifica el de los demás | Aprobada | `ModuloActividades` | `ControladorActividades.ObtenerActividadesAsync`, `CambiarMiEstadoAsync` | `SeguimientoActividad`, `Grupo` | `IRepositorioActividades` · `Grupo`, `Matricula` | [CU01_Participantes](../05_Diagramas_UML/fuentes/CU01_Participantes.puml), [CU01_Secuencia_Avance](../05_Diagramas_UML/fuentes/CU01_Secuencia_Avance.puml), [CU01_Secuencia_ConsultaDocente](../05_Diagramas_UML/fuentes/CU01_Secuencia_ConsultaDocente.puml), [CU01_Comunicacion_Avance](../05_Diagramas_UML/fuentes/CU01_Comunicacion_Avance.puml), [CU01_Comunicacion_ConsultaDocente](../05_Diagramas_UML/fuentes/CU01_Comunicacion_ConsultaDocente.puml), [CU01_Diseno_A](../05_Diagramas_UML/fuentes/CU01_Diseno_A.puml), [CU01_Diseno_B](../05_Diagramas_UML/fuentes/CU01_Diseno_B.puml) |
| RF-03 | Envío con emisor registrado y recepción en bandeja; Validaciones; Estudiante no emite; Aviso histórico reasignado; Docente no envía fuera de sus grupos | Aprobada | `ModuloNotificaciones`, `FrmNuevoAviso` | `ControladorNotificaciones.EnviarAsync` | `Notificacion`, `NotificacionDestinatario` | `IRepositorioNotificaciones` · `Notificacion`, `NotificacionDestinatario` | [CU02_Participantes](../05_Diagramas_UML/fuentes/CU02_Participantes.puml), [CU02_Diseno_A](../05_Diagramas_UML/fuentes/CU02_Diseno_A.puml), [CU02_Diseno_B](../05_Diagramas_UML/fuentes/CU02_Diseno_B.puml), [CU02_Secuencia_Enviar](../05_Diagramas_UML/fuentes/CU02_Secuencia_Enviar.puml), [Procesos_Comunicacion_CU02](../05_Diagramas_UML/fuentes/Procesos_Comunicacion_CU02.puml) |
| RF-04 | Marcar como leída, repetir y propiedad del aviso | Aprobada | `ModuloNotificaciones` | `ControladorNotificaciones.ObtenerBandejaAsync`, `MarcarComoLeidaAsync` | `NotificacionDestinatario` | `IRepositorioNotificaciones` · `NotificacionDestinatario` | [CU02_Participantes](../05_Diagramas_UML/fuentes/CU02_Participantes.puml), [CU02_Secuencia_Bandeja](../05_Diagramas_UML/fuentes/CU02_Secuencia_Bandeja.puml), [CU02_Comunicacion_Bandeja](../05_Diagramas_UML/fuentes/CU02_Comunicacion_Bandeja.puml), [CU02_Diseno_A](../05_Diagramas_UML/fuentes/CU02_Diseno_A.puml), [CU02_Diseno_B](../05_Diagramas_UML/fuentes/CU02_Diseno_B.puml) |
| RF-05 | Docente ve solo sus evaluaciones y confirma una validación; Confirmar dos veces exige «Modificar»; Rango de nota; Evaluación ajena | Aprobada | `ModuloValidacion` | `ControladorEvaluaciones.ValidarAsync` | `Evaluacion`, `Respuesta`, `Calificacion` | `IRepositorioEvaluaciones` · `Evaluacion`, `Respuesta`, `Calificacion` | [CU03_Participantes](../05_Diagramas_UML/fuentes/CU03_Participantes.puml), [CU03_Diseno_A](../05_Diagramas_UML/fuentes/CU03_Diseno_A.puml), [CU03_Diseno_B](../05_Diagramas_UML/fuentes/CU03_Diseno_B.puml), [CU03_Secuencia_Validar](../05_Diagramas_UML/fuentes/CU03_Secuencia_Validar.puml), [CU03_Comunicacion_Validar](../05_Diagramas_UML/fuentes/CU03_Comunicacion_Validar.puml) |
| RF-06 | Cálculo de duración; Registro válido; Duplicado, solapamiento y actividad de otra materia; Validaciones | Aprobada | `ModuloHabitos` | `ControladorHabitos.RegistrarAsync`, `CalcularDuracion` | `HabitoEstudio`, `ActividadEstudio` | `IRepositorioHabitos` · `HabitoEstudio` | [CU04_Participantes](../05_Diagramas_UML/fuentes/CU04_Participantes.puml), [CU04_Diseno_A](../05_Diagramas_UML/fuentes/CU04_Diseno_A.puml), [CU04_Diseno_B](../05_Diagramas_UML/fuentes/CU04_Diseno_B.puml), [CU04_Secuencia_Registrar](../05_Diagramas_UML/fuentes/CU04_Secuencia_Registrar.puml), [CU04_Comunicacion_Registrar](../05_Diagramas_UML/fuentes/CU04_Comunicacion_Registrar.puml) |
| RF-07 | El historial es solo del estudiante actual | Aprobada | `ModuloHabitos` | `ControladorHabitos.ObtenerHistorialAsync` | `HabitoEstudio` | `IRepositorioHabitos` · `HabitoEstudio` | [CU04_Participantes](../05_Diagramas_UML/fuentes/CU04_Participantes.puml), [CU04_Diseno_A](../05_Diagramas_UML/fuentes/CU04_Diseno_A.puml), [CU04_Diseno_B](../05_Diagramas_UML/fuentes/CU04_Diseno_B.puml), [CU04_Secuencia_Historial](../05_Diagramas_UML/fuentes/CU04_Secuencia_Historial.puml), [CU04_Comunicacion_Historial](../05_Diagramas_UML/fuentes/CU04_Comunicacion_Historial.puml) |
| RF-08 | Historial del período reúne actividades, sesiones y evaluaciones; Filtros por materia y por estado; Período inválido | Aprobada | `ModuloHistorial` | `ControladorHistorial.ConsultarAsync` | `RegistroHistorial` | `IRepositorioActividades`, `IRepositorioHabitos`, `IRepositorioEvaluaciones` · lectura de CU-01, CU-03, CU-04 | [CU05_Participantes](../05_Diagramas_UML/fuentes/CU05_Participantes.puml), [CU05_Diseno](../05_Diagramas_UML/fuentes/CU05_Diseno.puml), [CU05_Secuencia_Consultar](../05_Diagramas_UML/fuentes/CU05_Secuencia_Consultar.puml), [CU05_Comunicacion_Consultar](../05_Diagramas_UML/fuentes/CU05_Comunicacion_Consultar.puml) |
| RF-09 | Acceso con credenciales válidas; Rechazo de credenciales inválidas; Bloqueo por intentos fallidos | Aprobada (verificación definitiva del 29 de noviembre de 2026; acceso confirmado por el usuario) | `FrmInicioSesion` | `ControladorSesion.IniciarAsync` | `Usuario`, `Rol`, `ProteccionClaves` | `IRepositorioCatalogo`, `IRepositorioAcceso` · `Usuario`, `AccesoCuenta` | Pendiente de entrega definitiva de Copilot |
| RF-10 | Cierre de sesión invalida el contexto y regresa al acceso | Aprobada (verificación definitiva del 29 de noviembre de 2026) | `FrmInicioSesion`, `FrmPrincipal` | `ControladorSesion` | `SesionDemostracion` | — | Pendiente de entrega definitiva de Copilot |
| RF-11 | Ámbito en CU-01; Estudiante no emite; Docente no envía fuera de grupos; Permisos negativos (estudiante/docente); Módulo no autorizado no se abre | Aprobada | `FrmPrincipal` (menú por rol) | `AmbitoAcademico`, `SesionDemostracion.ExigirRol` | `SesionDemostracion`, `Grupo` | — | [CU_General](../05_Diagramas_UML/fuentes/CU_General.puml), [CU01_Secuencia_Actualizar](../05_Diagramas_UML/fuentes/CU01_Secuencia_Actualizar.puml), [CU02_Secuencia_Enviar](../05_Diagramas_UML/fuentes/CU02_Secuencia_Enviar.puml), [CU02_Secuencia_Bandeja](../05_Diagramas_UML/fuentes/CU02_Secuencia_Bandeja.puml), [CU03_Secuencia_Validar](../05_Diagramas_UML/fuentes/CU03_Secuencia_Validar.puml), [CU04_Secuencia_Historial](../05_Diagramas_UML/fuentes/CU04_Secuencia_Historial.puml), [CU01_Comunicacion_Actualizar](../05_Diagramas_UML/fuentes/CU01_Comunicacion_Actualizar.puml), [Procesos_Comunicacion_CU02](../05_Diagramas_UML/fuentes/Procesos_Comunicacion_CU02.puml), [CU02_Comunicacion_Bandeja](../05_Diagramas_UML/fuentes/CU02_Comunicacion_Bandeja.puml), [CU03_Comunicacion_Validar](../05_Diagramas_UML/fuentes/CU03_Comunicacion_Validar.puml), [CU04_Comunicacion_Historial](../05_Diagramas_UML/fuentes/CU04_Comunicacion_Historial.puml) |
| RF-12 | Materias, calendario y estadísticas del estudiante; El docente ve solo los grupos que tiene asignados | Aprobada (verificación técnica de la suite). CU-06: Ampliación implementada, pendiente de aprobación académica (D-21). | CU-04: `ModuloHabitos`. CU-06: `ModuloMaterias`. | CU-04: `ControladorHabitos.ObtenerMateriasAsync`. CU-06: `ControladorMaterias.ObtenerMateriasAsync`. | `Materia`, `Grupo`, `ActividadEstudio` | `IRepositorioCatalogo` · `Materia`, `Grupo`, `ActividadEstudio` | [CU06_Participantes](../05_Diagramas_UML/fuentes/CU06_Participantes.puml), [CU06_Diseno](../05_Diagramas_UML/fuentes/CU06_Diseno.puml), [CU06_Secuencia_Consultar](../05_Diagramas_UML/fuentes/CU06_Secuencia_Consultar.puml), [CU04_Participantes](../05_Diagramas_UML/fuentes/CU04_Participantes.puml), [CU06_Secuencia_ConsultarDocente](../05_Diagramas_UML/fuentes/CU06_Secuencia_ConsultarDocente.puml) |
| RF-13 | Las entregas provienen de CU-01 y reflejan actividades nuevas | Aprobada (verificación técnica de la suite). Ampliación implementada, pendiente de aprobación académica (D-21). | `ModuloCalendario` | `ControladorCalendario.ObtenerEventosAsync` | `EventoCalendario` | `IRepositorioActividades` · `ActividadAcademica` | [CU07_Participantes](../05_Diagramas_UML/fuentes/CU07_Participantes.puml), [CU07_Diseno](../05_Diagramas_UML/fuentes/CU07_Diseno.puml), [CU07_Secuencia_Consultar](../05_Diagramas_UML/fuentes/CU07_Secuencia_Consultar.puml), [CU07_Secuencia_ConsultarDocente](../05_Diagramas_UML/fuentes/CU07_Secuencia_ConsultarDocente.puml) |
| RF-14 | Se recalculan a partir de los registros de CU-04 | Aprobada (verificación técnica de la suite). Ampliación implementada, pendiente de aprobación académica (D-21). | `ModuloEstadisticas` | `ControladorEstadisticas.ObtenerResumenAsync` | `ResumenEstadisticas`, `HabitoEstudio` | `IRepositorioHabitos` · `HabitoEstudio` | [CU08_Participantes](../05_Diagramas_UML/fuentes/CU08_Participantes.puml), [CU08_Diseno](../05_Diagramas_UML/fuentes/CU08_Diseno.puml), [CU08_Secuencia_Consultar](../05_Diagramas_UML/fuentes/CU08_Secuencia_Consultar.puml) |
| RF-15 | Usuario administrativo no aparece en la selección; Selección de administrativo rechazada | Aprobada | `FrmSeleccionUsuario` | `ControladorSesion.ObtenerUsuariosDemoAsync`, `SeleccionarAsync` | `Usuario`, `Rol` | `IRepositorioCatalogo` · `Usuario` | [CU_General](../05_Diagramas_UML/fuentes/CU_General.puml) |
| RF-16 | Registro con invitación válida; Rechazo de invitación ya usada; Validación de contraseña | Aprobada (verificación definitiva del 29 de noviembre de 2026, incluida la persistencia de cuentas en LocalDB y la confirmación de acceso del usuario) | `FrmRegistroEstudiante` | `ControladorSesion` | `Usuario`, `ProteccionClaves`, `CredencialAcceso` | `IRepositorioAcceso` · `AccesoCuenta` | Pendiente de entrega definitiva de Copilot |
| RNF-01 | Crea base; Scripts idempotentes; Operaciones en SQL; Registros se conservan; Integridad; Reversión | Parcial. Memoria y LocalDB verificados. Integración y validación con Azure SQL pendientes. | — | — | — | `FabricaPersistencia`, `ConexionSql`, scripts SQL | [Logica_Persistencia](../05_Diagramas_UML/fuentes/Logica_Persistencia.puml), [Fisica_Despliegue_Demostracion](../05_Diagramas_UML/fuentes/Fisica_Despliegue_Demostracion.puml), [Fisica_Despliegue_Objetivo](../05_Diagramas_UML/fuentes/Fisica_Despliegue_Objetivo.puml) |
| RNF-02 | Sin credenciales en código, scripts ni configuración | Aprobada | — | — | — | `ConexionSql` · `CDC_SQL_CONEXION` | [Fisica_Despliegue_Objetivo](../05_Diagramas_UML/fuentes/Fisica_Despliegue_Objetivo.puml) |
| RNF-03 | Modelo independiente; Controladores sin vistas/SQL; Vistas sin repositorios/SQL | MVC: pruebas de separación aprobadas. UML: revisión documental de la colección actualizada. Renderizado directo con PlantUML y revisión a escala de Word pendientes. | `CDC.Vista.*` | `CDC.Controlador.*` | `CDC.Modelo.*` | `CDC.Datos.*` | [Logica_Paquetes](../05_Diagramas_UML/fuentes/Logica_Paquetes.puml), [Logica_Modelo](../05_Diagramas_UML/fuentes/Logica_Modelo.puml), [Desarrollo_Componentes](../05_Diagramas_UML/fuentes/Desarrollo_Componentes.puml) |
| RNF-04 | Sin componentes de inteligencia artificial | Aprobada | `ModuloValidacion` | `ControladorEvaluaciones` | `Respuesta` (sin `similitud` ni `sugerenciaIA`) | `IRepositorioEvaluaciones` | [CU03_Participantes](../05_Diagramas_UML/fuentes/CU03_Participantes.puml), [CU03_Diseno_A](../05_Diagramas_UML/fuentes/CU03_Diseno_A.puml), [CU03_Diseno_B](../05_Diagramas_UML/fuentes/CU03_Diseno_B.puml) |
| RNF-05 | Error inesperado se muestra sin detalles técnicos; estados vacíos en interfaz | Aprobada | `EstadoVacio`, `Mensajes` | — | — | — | — |
| RNF-06 | .Designer.cs y .resx; Clase base instanciable; InitializeComponent serializable; Controles propios públicos | Comprobación estática y por reflexión aprobada. Apertura y revisión visual de las pantallas en Visual Studio pendientes. | Todos los `Form` y `UserControl` | — | `ModuloBase` | — | — |
| RNF-07 | Ejecución completa de la suite | Aprobada | — | — | — | — | [Desarrollo_Componentes](../05_Diagramas_UML/fuentes/Desarrollo_Componentes.puml), [Logica_Paquetes](../05_Diagramas_UML/fuentes/Logica_Paquetes.puml) |
| RNF-08 | Cambio de modo en `cdc.config.json` o variable `CDC_PERSISTENCIA` | Configuración intercambiable verificada en la suite. Memoria y LocalDB verificados. Integración y validación con Azure SQL pendientes. | — | — | — | `FabricaPersistencia`, `IRepositorio*` | [Logica_Persistencia](../05_Diagramas_UML/fuentes/Logica_Persistencia.puml) |
| RN-01 | Ámbito: grupo ajeno denegado | Aprobada | `FrmActividad` | `ControladorActividades.PublicarAsync` | `ActividadAcademica` | `IRepositorioActividades` | [CU01_Secuencia_Publicar](../05_Diagramas_UML/fuentes/CU01_Secuencia_Publicar.puml), [CU01_Secuencia_Actualizar](../05_Diagramas_UML/fuentes/CU01_Secuencia_Actualizar.puml), [CU01_Comunicacion_Publicar](../05_Diagramas_UML/fuentes/CU01_Comunicacion_Publicar.puml), [CU01_Comunicacion_Actualizar](../05_Diagramas_UML/fuentes/CU01_Comunicacion_Actualizar.puml) |
| RN-02 | El avance de un estudiante no modifica el de los demás | Aprobada | `ModuloActividades` | `ControladorActividades.CambiarMiEstadoAsync` | `SeguimientoActividad` | `IRepositorioActividades` | [CU01_Secuencia_Avance](../05_Diagramas_UML/fuentes/CU01_Secuencia_Avance.puml), [CU01_Comunicacion_Avance](../05_Diagramas_UML/fuentes/CU01_Comunicacion_Avance.puml) |
| RN-03 | El avance de un estudiante no modifica el de los demás | Aprobada | `ModuloActividades` | `ControladorActividades` | `SeguimientoActividad` | `IRepositorioActividades` · `SeguimientoActividad` | [CU01_Diseno_A](../05_Diagramas_UML/fuentes/CU01_Diseno_A.puml), [CU01_Diseno_B](../05_Diagramas_UML/fuentes/CU01_Diseno_B.puml) |
| RN-04 | Docente no envía fuera de sus grupos | Aprobada | `FrmNuevoAviso` | `ControladorNotificaciones.EnviarAsync` | `Notificacion` | `IRepositorioNotificaciones` | [CU02_Secuencia_Enviar](../05_Diagramas_UML/fuentes/CU02_Secuencia_Enviar.puml), [Procesos_Comunicacion_CU02](../05_Diagramas_UML/fuentes/Procesos_Comunicacion_CU02.puml) |
| RN-05 | Envío con emisor registrado | Aprobada | `FrmNuevoAviso` | `ControladorNotificaciones.EnviarAsync` | `Notificacion` | `IRepositorioNotificaciones` · `Notificacion` | [CU02_Diseno_A](../05_Diagramas_UML/fuentes/CU02_Diseno_A.puml), [CU02_Diseno_B](../05_Diagramas_UML/fuentes/CU02_Diseno_B.puml), [CU02_Secuencia_Enviar](../05_Diagramas_UML/fuentes/CU02_Secuencia_Enviar.puml), [Procesos_Comunicacion_CU02](../05_Diagramas_UML/fuentes/Procesos_Comunicacion_CU02.puml) |
| RN-06 | Marcar como leída, repetir y propiedad del aviso | Aprobada | `ModuloNotificaciones` | `ControladorNotificaciones.MarcarComoLeidaAsync` | `NotificacionDestinatario` | `IRepositorioNotificaciones` | [CU02_Secuencia_Bandeja](../05_Diagramas_UML/fuentes/CU02_Secuencia_Bandeja.puml), [CU02_Comunicacion_Bandeja](../05_Diagramas_UML/fuentes/CU02_Comunicacion_Bandeja.puml) |
| RN-07 | Evaluación ajena denegada | Aprobada | `ModuloValidacion` | `ControladorEvaluaciones.ValidarAsync` | `Evaluacion` | `IRepositorioEvaluaciones` | [CU03_Secuencia_Validar](../05_Diagramas_UML/fuentes/CU03_Secuencia_Validar.puml), [CU03_Comunicacion_Validar](../05_Diagramas_UML/fuentes/CU03_Comunicacion_Validar.puml) |
| RN-08 | Rango de nota | Aprobada | `ModuloValidacion` | `ControladorEvaluaciones.ValidarAsync` | `Calificacion`, `Respuesta` | `IRepositorioEvaluaciones` | [CU03_Diseno_A](../05_Diagramas_UML/fuentes/CU03_Diseno_A.puml), [CU03_Diseno_B](../05_Diagramas_UML/fuentes/CU03_Diseno_B.puml) |
| RN-09 | Confirmar dos veces exige «Modificar» | Aprobada | `ModuloValidacion` | `ControladorEvaluaciones.ValidarAsync` | `Respuesta` | `IRepositorioEvaluaciones` | [CU03_Secuencia_Validar](../05_Diagramas_UML/fuentes/CU03_Secuencia_Validar.puml), [CU03_Comunicacion_Validar](../05_Diagramas_UML/fuentes/CU03_Comunicacion_Validar.puml) |
| RN-10 | Validaciones de formulario y ámbito | Aprobada | `ModuloHabitos` | `ControladorHabitos.RegistrarAsync` | `HabitoEstudio` | `IRepositorioHabitos` | [CU04_Secuencia_Registrar](../05_Diagramas_UML/fuentes/CU04_Secuencia_Registrar.puml), [CU04_Comunicacion_Registrar](../05_Diagramas_UML/fuentes/CU04_Comunicacion_Registrar.puml) |
| RN-11 | Duplicado, solapamiento | Aprobada | `ModuloHabitos` | `ControladorHabitos.RegistrarAsync` | `HabitoEstudio` | `IRepositorioHabitos` | [CU04_Diseno_A](../05_Diagramas_UML/fuentes/CU04_Diseno_A.puml), [CU04_Diseno_B](../05_Diagramas_UML/fuentes/CU04_Diseno_B.puml) |
| RN-12 | Período inválido | Aprobada | `ModuloHistorial` | `ControladorHistorial.ConsultarAsync` | `RegistroHistorial` | `IRepositorioActividades`, `IRepositorioHabitos`, `IRepositorioEvaluaciones` | [CU05_Secuencia_Consultar](../05_Diagramas_UML/fuentes/CU05_Secuencia_Consultar.puml), [CU05_Comunicacion_Consultar](../05_Diagramas_UML/fuentes/CU05_Comunicacion_Consultar.puml) |
| RN-13 | Historial solo del estudiante; Docente no accede a funciones exclusivas del estudiante | Aprobada | `ModuloHabitos`, `ModuloHistorial` | `ControladorHabitos`, `ControladorHistorial` | `HabitoEstudio`, `RegistroHistorial` | `IRepositorioHabitos` | [CU04_Participantes](../05_Diagramas_UML/fuentes/CU04_Participantes.puml), [CU05_Participantes](../05_Diagramas_UML/fuentes/CU05_Participantes.puml), [CU04_Secuencia_Historial](../05_Diagramas_UML/fuentes/CU04_Secuencia_Historial.puml), [CU05_Secuencia_Consultar](../05_Diagramas_UML/fuentes/CU05_Secuencia_Consultar.puml), [CU04_Comunicacion_Historial](../05_Diagramas_UML/fuentes/CU04_Comunicacion_Historial.puml), [CU05_Comunicacion_Consultar](../05_Diagramas_UML/fuentes/CU05_Comunicacion_Consultar.puml) |
| RN-14 | Error inesperado se muestra sin detalles técnicos | Aprobada | `Mensajes` | — | `SesionDemostracion` | — | — |
| RN-15 | Usuario administrativo no aparece; Selección rechazada | Aprobada | `FrmSeleccionUsuario` | `ControladorSesion` | `Usuario`, `Rol` | `IRepositorioCatalogo` · `Usuario` | [CU_General](../05_Diagramas_UML/fuentes/CU_General.puml) |
| RN-16 | Hash PBKDF2-SHA256 con sal; sin texto plano | Aprobada (verificación definitiva) | `FrmInicioSesion` | `ControladorSesion` | `ProteccionClaves`, `CredencialAcceso` | `AccesoCuenta` | Pendiente de entrega definitiva de Copilot |
| RN-17 | Invitación usada no reactiva cuenta | Aprobada (verificación definitiva) | `FrmRegistroEstudiante` | `ControladorSesion` | `ProteccionClaves.HuellaInvitacion`, `CredencialAcceso` | `AccesoCuenta` | Pendiente de entrega definitiva de Copilot |
| RN-18 | Bloqueo temporal tras cinco fallos | Aprobada (verificación definitiva) | `FrmInicioSesion` | `ControladorSesion.IniciarAsync` | `CredencialAcceso` (fallos y bloqueo) | `AccesoCuenta` | Pendiente de entrega definitiva de Copilot |

**Nota de verificación de correspondencia.** Cada requisito conserva, sin alteraciones, el objetivo (OBJ-*) y el caso de uso (CU-*) asignados en la matriz fuente del 28 de noviembre de 2026. Los identificadores nuevos de la fase de autenticación (OBJ-10, RF-16, RN-16 a RN-18, CU-T03) se incorporan alineados entre sí y quedan sujetos a la sincronización indicada.

---

## 10. Arquitectura 4+1

### 10.1 Vistas del modelo 4+1

La arquitectura se documenta con el modelo 4+1 de Kruchten. La solución real está compuesta por los proyectos **CDC** (aplicación) y **CDC.Pruebas** (pruebas), según D-30. Los documentos de la Fase 2 describían una arquitectura de cuatro proyectos (`CDC.WinForms`, `CDC.Nucleo`, `CDC.Sql`, `CDC.Tests`) que no se implementó; la presente sección refleja la estructura real de dos proyectos.

| Vista | Pregunta que responde | Diagramas previstos | Cobertura |
|---|---|---|---|
| +1 · Escenarios | Qué objetivos sirven a los actores y qué acceso requieren | Casos de uso | Todo CDC. CU-01 a CU-05, CU-T01 a CU-T03, CU-06 a CU-08. |
| Procesos | Cómo interactúan los objetos al enviar un aviso y cómo se protege el resultado | Secuencia y comunicación | CU-02.1 como caso central; secuencias para cada CU. |
| Lógica | Qué responsabilidades y relaciones sostienen el comportamiento | Paquetes y clases | Paquetes de `CDC`: Modelo, Vista, Controlador, Datos. Clases de cada CU. |
| Desarrollo | Qué componentes se ensamblan y de qué contratos dependen | Componentes | `CDC.exe`, `CDC.Pruebas.exe`, ensamblados del proyecto. |
| Física | Dónde se ejecutan el cliente y el motor de datos y cómo se conectan | Despliegue | Estación Windows con .NET 10; LocalDB para demostración; Azure SQL Database como objetivo pendiente. |

### 10.2 Componentes de la solución

| Proyecto | Responsabilidad |
|---|---|
| `CDC` | Punto de inicio, modelos, vistas, controladores, datos, estilos y recursos. |
| `CDC.Pruebas` | Pruebas automatizadas sin dependencias externas. |

Dentro de `CDC`:

| Carpeta | Responsabilidad |
|---|---|
| `Modelo/` | Entidades con atributos privados y operaciones públicas. |
| `Vista/` | Formularios, `UserControl` y controles propios. |
| `Vista/Modulos/` | Módulos del menú lateral derivados de `ModuloBase`. |
| `Controlador/` | Un controlador por caso de uso más `AmbitoAcademico`. |
| `Datos/Contratos/` | Interfaces `IRepositorio*`. |
| `Datos/Sql/` | `ConexionSql`, repositorios SQL, inicializador y verificador de esquema. |
| `Datos/Demo/` | Almacén y repositorios en memoria para demostración. |
| `Estilos/` | Tema, diseño, mensajes y controles propios. |

### 10.3 Despliegue

| Entorno | Motor de datos | Estado |
|---|---|---|
| Demostración local | `(localdb)\MSSQLLocalDB` · base `CDC_Demo_Local` | Implementado y probado |
| Respaldo | Memoria (`AlmacenDemostracion`) | Implementado y probado |
| Objetivo | Azure SQL Database · base `CDC_DB` | Preparado en código, no conectado ni probado |

### 10.4 Notas de sincronización

[Sincronizar con el inventario definitivo de diagramas]
- Confirmar que los diagramas de paquetes y componentes de la entrega de Copilot reflejan los dos proyectos reales (`CDC` y `CDC.Pruebas`), no la propuesta de cuatro proyectos de la Fase 2.
- Validar que los diagramas de despliegue incluyan LocalDB como motor de demostración y Azure SQL como objetivo pendiente.

---

## 11. Fundamentos del patrón MVC

CDC organiza su código siguiendo el patrón Modelo-Vista-Controlador con una capa de Datos separada.

### 11.1 Responsabilidades

- **Modelo:** contiene las entidades del dominio (`ActividadAcademica`, `Notificacion`, `Respuesta`, `HabitoEstudio`, etc.), enumeraciones, reglas de negocio e invariantes. Los atributos de dominio son privados; las operaciones funcionales son públicas según el diseño.
- **Vista:** formularios y controles de Windows Forms que recogen la entrada del usuario, muestran resultados y delegan las operaciones en controladores. No accede directamente a SQL ni a repositorios.
- **Controlador:** orquesta cada caso de uso, obtiene la identidad de la sesión, valida datos, coordina el modelo y transforma errores en resultados de presentación.
- **Datos:** implementa los contratos de persistencia (`IRepositorio*`) en memoria y SQL, encapsulando el acceso a bases de datos.

### 11.2 Separación de dependencias

- `CDC.Modelo` no referencia `System.Windows.Forms` ni `Microsoft.Data.SqlClient`.
- `CDC.Controlador` no referencia `System.Windows.Forms`.
- `CDC.Vista` recibe controladores desde `ContenedorAplicacion` y no depende directamente de `CDC.Datos` ni de `Microsoft.Data.SqlClient`.
- `CDC.Datos.Sql` implementa los contratos del modelo usando `Microsoft.Data.SqlClient`.

### 11.3 Flujo general

1. La Vista captura una acción del usuario.
2. La Vista invoca al Controlador correspondiente.
3. El Controlador consulta la sesión activa, valida el rol y el ámbito, y coordina al Modelo.
4. El Controlador delega la persistencia en un repositorio a través de su interfaz.
5. El repositorio concreto (`Demo` o `Sql`) ejecuta la operación.
6. El Controlador devuelve un resultado a la Vista, que lo presenta.

### 11.4 Notas de sincronización

[Sincronizar con el inventario definitivo de diagramas]
- La separación de referencias entre `CDC.Modelo`, `CDC.Controlador`, `CDC.Vista` y `CDC.Datos` quedó verificada por pruebas tras la fase de autenticación; confirmar su representación en los diagramas de Copilot.
- Confirmar que los diagramas de clases incluyen las nuevas entidades de acceso (`ProteccionClaves`, `CredencialAcceso`, `AccesoCuenta`).

---

## 12. Patrones de diseño

### 12.1 Patrones efectivamente implementados

Los siguientes patrones cuentan con evidencia directa en el código, conforme a la sección 11 del inventario técnico (`04_Documentacion_Final/14_INVENTARIO_TECNICO.md`):

| Patrón | Aplicación en CDC | Evidencia |
|---|---|---|
| **MVC (Modelo-Vista-Controlador)** | Espacios de nombres separados; modelo sin referencias a vista ni SQL; controlador sin referencias a WinForms. | Carpetas `Modelo/`, `Vista/`, `Controlador/`, `Datos/`; pruebas de separación en `CDC.Pruebas`. |
| **Repositorio** | Interfaces `IRepositorio*` en `Datos/Contratos/` con implementaciones `Demo` y `Sql`. | `IRepositorioActividades`, `IRepositorioNotificaciones`, `IRepositorioEvaluaciones`, `IRepositorioHabitos`, `IRepositorioCatalogo`, `IRepositorioAcceso`. |
| **Fábrica** | `FabricaPersistencia` decide qué implementación crear según `ModoPersistencia`. | `FabricaPersistencia`. |
| **Inyección de dependencias manual** | `ContenedorAplicacion` recibe `FuentesDatos` e inyecta repositorios en los controladores. | `ContenedorAplicacion`. |
| **Estrategia** | Persistencia intercambiable (`Memoria`, `LocalDb`, `AzureSql`) sin cambiar controladores ni vistas. | `FabricaPersistencia`, implementaciones `Demo` y `Sql` de los repositorios. |
| **Template Method / base común** | `ModuloBase` define la estructura común de los módulos del menú. | `ModuloBase` (`CargarAsync` virtual; D-38). |
| **DTO / proyección de lectura** | Registros `Fila*` transportan datos del controlador a la vista sin exponer el modelo completo. | `FilaMateria`, `FilaActividad`, `FilaHabito`, entre otros. |
| **Singleton de configuración** | `ConfiguracionPersistencia.Cargar` lee un único archivo `cdc.config.json`. | `ConfiguracionPersistencia`. |

### 12.2 Patrones investigados o propuestos sin evidencia plena

Los siguientes patrones se plantearon durante el diseño de la Fase 2 o describen conductas observables, pero no cuentan con respaldo pleno en el inventario técnico. Se mantienen como referencia académica y quedan sujetos a verificación con el inventario definitivo de Copilot:

| Patrón | Propuesta original | Situación |
|---|---|---|
| **Resultado tipado** (`Resultado<T>`) | Encapsular éxito o fallo sin excepciones como mecanismo de control. | Propuesto en la Fase 2 (`09_MODELO_DE_CLASES.md`); sin confirmación en el inventario del código real. |
| **Singleton de sesión de aplicación** (`ContextoSesion`) | Contexto de sesión activo compartido por los controladores. | La implementación real usa `SesionDemostracion` gestionada por `ContenedorAplicacion`; el diseño propuesto contemplaba `ContextoSesion`. |
| **Máquina de estados** | Enumeraciones para estados de avance, aviso y respuesta. | Las enumeraciones de estado existen en el dominio; su caracterización como patrón queda sujeta a la revisión de Copilot. |
| **Respaldo por objeto nulo / *fallback*** | Memoria como respaldo cuando LocalDB no está disponible. | Conducta documentada en `07_Aplicacion_CDC/LEEME.md`; no catalogada como patrón en el inventario técnico. |

---

## 13. Estructura de las secciones de diagramas UML

### 13.1 Inventario de diagramas

El proyecto cuenta con 54 diagramas lógicos, cada uno con fuente PlantUML e imagen PNG correspondiente. El inventario detallado se encuentra en `04_Documentacion_Final/15_INVENTARIO_DIAGRAMAS.md`.

| Tipo | Cantidad |
|---|---|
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

### 13.2 Distribución por caso de uso

- **CU-01:** 11 diagramas (participantes, diseño A/B, secuencias de publicar, actualizar, avance, consulta docente, y comunicaciones correspondientes).
- **CU-02:** 9 diagramas (participantes, diseño A/B, secuencias de enviar, bandeja, enviadas, y comunicaciones correspondientes).
- **CU-03:** 5 diagramas (participantes, diseño A/B, secuencia de validar, comunicación).
- **CU-04:** 7 diagramas (participantes, diseño A/B, secuencias de registrar e historial, comunicaciones).
- **CU-05:** 4 diagramas (participantes, diseño, secuencia, comunicación).
- **CU-06 a CU-08:** 11 diagramas combinados (diseño, participantes, secuencias; comunicaciones parcialmente pendientes).
- **Vistas generales 4+1:** 7 diagramas (casos de uso general, modelo, paquetes, persistencia, componentes, despliegue de demostración y despliegue objetivo).

### 13.3 Correspondencia entre secuencias y comunicaciones

Existen 11 comunicaciones para 16 secuencias. Las cinco comunicaciones pendientes corresponden a CU-06, CU-07 y CU-08 (ampliaciones propuestas).

### 13.4 Pendientes de diagramas

- Corregir los diagramas que aún reflejan tres actores incluyendo Administrativo (D-39).
- Actualizar diagramas de paquetes y componentes para reflejar la arquitectura real de dos proyectos.
- Completar comunicaciones de CU-06, CU-07 y CU-08 si se aprueban como parte de la entrega.
- Validar la revisión visual a tamaño de inserción en Word.

### 13.5 Incorporación de diagramas académicos por tipo

[Sincronizar con el inventario definitivo de diagramas de Copilot] La siguiente estructura organiza la incorporación de los diagramas académicos pertinentes. **No insertar versiones obsoletas**: los diagramas que aún reflejen el actor Administrativo, la arquitectura de cuatro proyectos o la selección ficticia sin credenciales deben reemplazarse por la entrega definitiva de Copilot antes de generar el Word.

| Tipo de diagrama | Cantidad vigente (28-nov) | Uso en el documento | Estado de incorporación |
|---|---|---|---|
| Casos de uso | 1 (CU_General) | Sección 7.1.4 y vista de escenarios 4+1 | Pendiente de regeneración (acceso por credenciales y CU-T03) |
| Clases participantes (análisis) | 8 | Junto a cada especificación de la sección 7.2 | Vigentes; verificar CU-T01 a CU-T03 |
| Secuencia | 16 | Junto a cada especificación y en la vista de procesos 4+1 | Vigentes; pendientes secuencias de acceso y registro |
| Comunicación | 11 | Junto a cada especificación | Vigentes; pendientes de las ampliaciones CU-06 a CU-08 |
| Clases de diseño | 12 | Vista lógica por caso de uso | Vigentes; pendientes de las entidades de acceso (`ProteccionClaves`, `CredencialAcceso`) |
| Clases generales y persistencia | 2 | Vista lógica 4+1 | Vigentes; verificar contrato `IRepositorioAcceso` |
| Paquetes | 1 | Sección 11 (MVC) | Pendiente de regeneración (arquitectura de dos proyectos) |
| Componentes | 1 | Sección 10.2 | Pendiente de regeneración (dos proyectos y acceso) |
| Despliegue | 2 | Sección 10.3 | Vigentes (demostración LocalDB y objetivo Azure); verificar migración demostrativa |

### 13.6 Espacios reservados para inserción de diagramas

[Sincronizar con el inventario definitivo de diagramas de Copilot] Espacios identificados para insertar las imágenes definitivas al convertir a Word. La numeración final se ajusta con el índice de figuras.

| Espacio | Ubicación en el documento | Imagen fuente |
|---|---|---|
| Figura 1 · Casos de uso general | Sección 7.1.4 (Relaciones UML) | `05_Diagramas_UML/png/CU_General.png` |
| Figura 2 · Secuencia CU-02.1 | Sección CU-02.1 (especificación) | `05_Diagramas_UML/png/CU02_Secuencia_Enviar.png` |
| Figura 3 · Comunicación CU-02.1 | Sección CU-02.1 (especificación) | `05_Diagramas_UML/png/Procesos_Comunicacion_CU02.png` |
| Figura 4 · Paquetes (vista lógica) | Sección 11 (MVC) | `05_Diagramas_UML/png/Logica_Paquetes.png` |
| Figura 5 · Clases (vista lógica) | Sección 11 (MVC) | `05_Diagramas_UML/png/Logica_Modelo.png` |
| Figura 6 · Componentes | Sección 10.2 | `05_Diagramas_UML/png/Desarrollo_Componentes.png` |
| Figura 7 · Despliegue demostración | Sección 10.3 | `05_Diagramas_UML/png/Fisica_Despliegue_Demostracion.png` |
| Figura 8 · Despliegue objetivo Azure | Sección 10.3 | `05_Diagramas_UML/png/Fisica_Despliegue_Objetivo.png` |
| Figuras por caso de uso | Junto a cada especificación de la sección 7.2 | `05_Diagramas_UML/png/` (54 disponibles; incorporar solo versiones definitivas) |

---

## 14. Diseño de interfaces

### 14.1 Identidad visual

CDC utiliza una paleta verde FISC centralizada en `Estilos/Tema.cs`:

| Uso | Color |
|---|---|
| Primario oscuro | `#123D2B` |
| Primario medio | `#247A48` |
| Acento claro | `#4CAF70` |
| Fondo | `#F2F6F3` |
| Paneles | `#FFFFFF` |

La interfaz sigue el formato regional `es-PA`.

### 14.2 Estructura de pantallas

La aplicación cuenta con 14 componentes visuales, todos editables en el Diseñador de Windows Forms:

| # | Componente | Tipo |
|---|---|---|
| 1 | `FrmPrincipal` | `Form` |
| 2 | `FrmInicioSesion` | `Form` |
| 3 | `FrmRegistroEstudiante` | `Form` |
| 4 | `FrmSeleccionUsuario` | `Form` (pruebas internas) |
| 5 | `FrmActividad` | `Form` |
| 6 | `FrmNuevoAviso` | `Form` |
| 7 | `ModuloBase` | `UserControl` (base) |
| 8 | `ModuloInicio` | `UserControl` |
| 9 | `ModuloActividades` | `UserControl` |
| 10 | `ModuloNotificaciones` | `UserControl` |
| 11 | `ModuloValidacion` | `UserControl` |
| 12 | `ModuloHabitos` | `UserControl` |
| 13 | `ModuloHistorial` | `UserControl` |
| 14 | `ModuloMaterias` | `UserControl` |
| 15 | `ModuloCalendario` | `UserControl` |
| 16 | `ModuloEstadisticas` | `UserControl` |

**Nota:** Los documentos previos listaban 14 componentes antes de la fase de autenticación. Con `FrmInicioSesion` y `FrmRegistroEstudiante` (D-41, D-42) el conjunto asciende a 16; `FrmSeleccionUsuario` se conserva separado del flujo normal, para pruebas internas (D-26). Conteo verificado contra el inventario técnico congelado.

### 14.3 Controles propios

Los controles propios se ubican en `Estilos/Controles/` y son públicos con constructor sin parámetros para que aparezcan en el Toolbox tras compilar:

- `Tarjeta`
- `TarjetaIndicador`
- `Insignia`
- `EstadoVacio`
- `BotonMenu`
- `EncabezadoInstitucional`
- `GraficoBarras`

### 14.4 Menú lateral por rol

El menú lateral se construye en ejecución según el rol autenticado. Las variantes por rol se diseñan juntas y se muestran u ocultan en ejecución (D-38). El módulo base expone `Titulo`, `Descripcion` y `EsAmpliacion` como propiedades en la categoría **CDC** del diseñador.

### 14.5 Formularios de acceso y registro

- `FrmInicioSesion`: entrada normal; captura alias/correo y contraseña, y aloja el cuadro enmascarado de la contraseña común de aprovisionamiento; no expone detalles técnicos de errores.
- `FrmRegistroEstudiante`: captura el correo autorizado, el código de invitación y la contraseña.
- `FrmSeleccionUsuario`: interfaz histórica retenida para pruebas internas, separada del flujo normal.

### 14.6 Espacios reservados para capturas de pantalla

[Pendiente de capturas definitivas] Espacios identificados para insertar las capturas definitivas al convertir a Word. Las capturas históricas provienen de `08_Sustentacion/capturas/`; deben regenerarse para reflejar el acceso por credenciales y los formularios `FrmInicioSesion` y `FrmRegistroEstudiante`, y revisarse tras la apertura visual en el Diseñador.

| Espacio | Ubicación en el documento | Captura |
|---|---|---|
| Captura 1 · Formulario de acceso (`FrmInicioSesion`) | Sección 8.2 (inicio de sesión) | — por regenerar |
| Captura 2 · Formulario de registro de estudiante (`FrmRegistroEstudiante`) | Sección 8.4 (registro autorizado) | — por regenerar |
| Captura 3 · Menú principal del estudiante | Sección 14.4 (menú lateral por rol) | `08_Sustentacion/capturas/` |
| Captura 4 · Menú principal del docente | Sección 14.4 (menú lateral por rol) | `08_Sustentacion/capturas/` |
| Captura 5 · Envío de aviso (`FrmNuevoAviso`) | Sección CU-02.1 (especificación) | `08_Sustentacion/capturas/` |
| Captura 6 · Bandeja de notificaciones | Sección CU-02.2 (especificación) | `08_Sustentacion/capturas/` |
| Captura 7 · Validación de respuestas | Sección CU-03.1 (especificación) | `08_Sustentacion/capturas/` |
| Captura 8 · Registro de hábitos | Sección CU-04.1 (especificación) | `08_Sustentacion/capturas/` |

### 14.7 Pendientes de interfaz

- Abrir y revisar visualmente todas las pantallas en el Diseñador de Visual Studio, incluidos los dos formularios nuevos de la fase de autenticación.
- Confirmar la apertura visual de `FrmInicioSesion` y `FrmRegistroEstudiante` en el Diseñador.
- Regenerar las capturas de pantalla para los espacios reservados de la sección 14.6.

---

## 15. Pruebas y criterios de aceptación

### 15.1 Suite de pruebas

El proyecto `CDC.Pruebas` es un ejecutable de consola sin dependencias externas. Se ejecuta con:

```powershell
dotnet run --project 07_Aplicacion_CDC\CDC.Pruebas
```

### 15.2 Resultados documentados

| Fecha | Resultado | Observación |
|---|---|---|
| 27 de noviembre de 2026 | 48/48 correctas | Incluye persistencia LocalDB, integridad, reversión, MVC, ausencia de IA y credenciales. |
| 27 de noviembre de 2026 | 53/53 correctas | Se añadieron pruebas de compatibilidad con el diseñador. |
| 28 de noviembre de 2026 | 58/58 correctas | Pruebas negativas de permisos y correcciones académicas finales. |
| 28 de noviembre de 2026 | 60/67 correctas, 7 fallidas | Fase de autenticación; las 7 fallidas dependen del arranque de la instancia LocalDB (`MSSQLLocalDB` error 50). |
| 28 de noviembre de 2026 | 61/68 correctas, 7 fallidas | Tras simplificación de credenciales de demostración (D-43); mismo bloqueo de LocalDB. |
| 29 de noviembre de 2026 | 62/69 correctas, 7 fallidas | Fase de cierre (D-44): siete perfiles definitivos y catálogo de cinco materias. Pasaron CU-01 a CU-05, acceso, registro, cierre, roles, permisos y la prueba de las siete cuentas en memoria. Las 7 fallidas dependieron del error 50 de LocalDB. |
| 29 de noviembre de 2026 | **69/69 correctas, 0 fallidas (1.ª ejecución)** | Verificación definitiva desde Windows PowerShell con .NET 10 y LocalDB operativo. Pasaron CU-01 a CU-05, acceso, registro, cierre, roles, permisos, persistencia LocalDB y compatibilidad estructural con el diseñador. |
| 29 de noviembre de 2026 | **69/69 correctas, 0 fallidas (2.ª ejecución consecutiva)** | Repetición de la suite con resultado idéntico. El usuario confirmó el acceso con las cuentas nuevas. |

El historial precedente se conserva con fines de trazabilidad: 48/48 y 53/53 (27 de noviembre), 58/58 y los resultados intermedios del 28 de noviembre (60/67 y 61/68 en el entorno con el error 50 de LocalDB, 62/69 en la fase de cierre). El resultado definitivo de la entrega es 69 correctas y 0 fallidas, verificado en dos ejecuciones consecutivas.

### 15.3 Categorías de pruebas

| Categoría | Descripción |
|---|---|
| Reglas de negocio | Validaciones de ámbito, propiedad, duplicados, solapamientos, rangos. |
| Permisos | Rechazo de roles no autorizados, IDs ajenos y ámbitos fuera de alcance. |
| Persistencia LocalDB | Creación, idempotencia, conservación de datos, integridad, reversión. |
| Persistencia Memoria | Funcionalidad con datos ficticios en memoria. |
| MVC | Separación de dependencias entre capas. |
| Seguridad | Ausencia de IA, ausencia de credenciales en código, protección de hashes. |
| Acceso y autenticación | Inicio de sesión, bloqueo, registro por invitación, aprovisionamiento. |
| Diseñador | Estructura de `.Designer.cs`, `.resx`, constructores sin parámetros. |
| Navegación | Recorrido por rol y apertura de módulos. |

### 15.4 Criterios de aceptación generales

1. La solución compila en Debug y Release sin advertencias ni errores.
2. Las pruebas automatizadas ejecutan sin dependencias externas.
3. La aplicación inicia con LocalDB y, si falla, con memoria.
4. Las operaciones de escritura verifican rol, ámbito y propiedad.
5. Los errores técnicos no se muestran al usuario; se registran sin datos personales.
6. Las credenciales y cadenas de conexión no aparecen en el código ni en la documentación.
7. El producto no contiene componentes ni referencias a inteligencia artificial.

---

## 16. Tres conclusiones

1. **Unificación funcional alcanzada.** CDC logró reunir cinco casos de uso originales dispersos en una solución coherente con MVC, roles diferenciados y persistencia configurable. La autenticación local implementada en la fase final permite presentar un sistema con inicio de sesión, cierre de sesión y registro por invitación, cerrando la brecha entre la demostración ficticia y un acceso controlado.

2. **La separación de responsabilidades facilita la extensión.** El uso de interfaces de repositorio, inyección de dependencias y una fábrica de persistencia permitió agregar LocalDB y mantener la posibilidad de Azure SQL sin modificar controladores ni vistas. Esta decisión resultó crítica para integrar autenticación y nuevas pantallas con impacto reducido.

3. **La gestión de alcance fue determinante.** El retiro del actor Administrativo (D-39), la exclusión de IA (D-04, D-18) y la clasificación de CU-06 a CU-08 como ampliaciones propuestas permitieron concentrar el esfuerzo en los cinco casos originales y en la autenticación, dejando pendientes controlados para una fase posterior.

---

## 17. Tres aprendizajes

1. **La trazabilidad debe mantenerse desde el inicio.** La consolidación final exigió reconciliar requisitos, casos de uso, reglas de negocio, pruebas y diagramas. Haber conservado identificadores estables (RF-*, RN-*, CU-*) facilitó la integración, pero la falta de consigna y rúbrica oficiales retrasó decisiones de formato y prioridad.

2. **La simulación no sustituye a la verificación real.** La persistencia en memoria y LocalDB permitieron avanzar sin Azure SQL, pero la integración final con Azure SQL permanece como deuda técnica. Lo mismo ocurre con la apertura visual del Diseñador de Visual Studio, que no pudo verificarse en las sesiones previas.

3. **La seguridad requiere decisiones explícitas desde el diseño.** La implementación de autenticación con PBKDF2-SHA256, salt individual y bloqueo por intentos fallidos mostró que aspectos como el almacenamiento de credenciales, la invalidación de sesiones y el registro por invitación deben diseñarse como parte del modelo, no como añadidos posteriores.

---

## 18. Dificultades y soluciones

| Dificultad | Impacto | Solución aplicada |
|---|---|---|
| Proyectos originales de CU-01 y CU-05 no entregados. | Incertidumbre sobre comportamiento esperado de actividades e historial. | Se implementaron como funcionalidades nuevas basadas en especificaciones (D-24), quedando pendiente la validación contra las fuentes originales. |
| Esquema de Azure SQL no verificado completamente. | No se pudo conectar ni probar la persistencia real. | Se priorizó LocalDB con siembra automática y memoria como respaldo; Azure SQL queda preparado para una fase posterior (D-14, D-31). |
| Actor Administrativo activo generaba inconsistencias con la indicación docente. | Menú, controladores y datos de demostración incluían funciones administrativas. | Se retiró del alcance activo (D-39), se conservó el valor en el enumerador por compatibilidad histórica y se ajustaron pruebas e interfaz. |
| Falta de autenticación real limitaba la demostración a selección ficticia. | Los casos transversales de acceso no eran funcionales. | Se autorizó e implementó inicio de sesión, cierre de sesión y registro por invitación en Memoria y LocalDB (D-41, D-42). |
| Dependencias directas entre vistas y repositorios en prototipos originales. | Riesgo de romper MVC al integrar. | Se introdujeron interfaces `IRepositorio*`, `FabricaPersistencia` y `ContenedorAplicacion` para desacoplar vistas de la persistencia. |
| LocalDB no arrancó en el entorno de prueba final. | 7 pruebas fallaron antes de ejecutar SQL. | Se documentó el error como dependiente del entorno; la misma suite ejecutó correctamente en Windows previamente. |
| Ausencia de consigna y rúbrica oficiales. | Formato y prioridades académicas no confirmadas. | Se documentaron supuestos, ampliaciones propuestas y pendientes de aprobación docente en cada fase. |

---

## 19. Bibliografía verificable

Se listan únicamente fuentes verificables y consultadas durante el proyecto, en formato APA (7.ª edición). No se incluyen referencias no utilizadas.

1. Gamma, E., Helm, R., Johnson, R., y Vlissides, J. (1994). *Design patterns: Elements of reusable object-oriented software*. Addison-Wesley Professional. — Patrones de diseño aplicados (fábrica, estrategia, plantilla de métodos, repositorio).

2. Kruchten, P. (2004). *The Rational Unified Process: An introduction* (3.ª ed.). Addison-Wesley Professional. — Modelo de arquitectura 4+1.

3. Microsoft. (2024). *Microsoft.Data.SqlClient documentation*. https://learn.microsoft.com/en-us/sql/connect/ado-net/microsoft-ado-net-sql-server — Acceso a SQL Server y Azure SQL.

4. Microsoft. (2024). *Create and manage logins in Azure SQL Database*. https://learn.microsoft.com/azure/azure-sql/database/logins-create-manage — Cuentas contenidas y principales de base de datos.

5. Microsoft. (2024). *.NET documentation*. https://learn.microsoft.com/en-us/dotnet/ — Plataforma de desarrollo .NET 10 y Windows Forms.

6. National Institute of Standards and Technology. (2017). *SP 800-63B: Digital identity guidelines — Authentication and lifecycle management*. https://pages.nist.gov/800-63-3/sp800-63b.html — Directrices para autenticación y almacenamiento de credenciales.

7. OWASP Foundation. (2024). *Password storage cheat sheet*. https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html — PBKDF2 y almacenamiento seguro de contraseñas.

8. PlantUML. (2024). *PlantUML language reference guide*. https://plantuml.com/guide — Generación de diagramas UML.

9. Universidad Tecnológica de Panamá. (s. f.). *Facultad de Ingeniería de Sistemas Computacionales*. https://fisc.utp.ac.pa/ — Identidad institucional y paleta de colores.

**Documentación interna del proyecto CDC** (fuente primaria de este documento):

- `AGENTS.md`
- `REGLAS_PROYECTO.md`
- `DECISIONES.md`
- `PROGRESO.md`
- `07_Aplicacion_CDC/LEEME.md`
- `07_Aplicacion_CDC/ACCESO_DEMOSTRACION.md`
- `04_Documentacion_Final/06_MATRIZ_TRAZABILIDAD.md`
- `04_Documentacion_Final/15_INVENTARIO_DIAGRAMAS.md`

---

## Apéndice A · Requisitos académicos no verificables

Los siguientes elementos dependen de información o entregas externas que siguen sin estar disponibles al 29 de noviembre de 2026:

1. **Consigna y rúbrica oficial del semestral.** La carpeta `01_Material_Profesora` está vacía. El formato, la extensión y la ponderación de las secciones pueden requerir ajustes.
2. **Proyectos originales de CU-01 y CU-05.** No se han recibido; las funcionalidades actuales son implementaciones nuevas basadas en especificaciones.
3. **Azure SQL.** No se cuenta con un principal de solo lectura autorizado; la integración y validación del esquema no se han ejecutado.
4. **Diseñador de Visual Studio.** No se abrió en las sesiones de trabajo; la compatibilidad se verificó de forma estática, por reflexión y con pruebas estructurales. Incluye la apertura visual de `FrmInicioSesion` y `FrmRegistroEstudiante`.
5. **Diagramas UML definitivos.** Copilot está generando la colección definitiva; hasta su entrega no deben insertarse versiones obsoletas en el Word. StarUML sigue sin verificarse.
6. **Aprobación académica de CU-06, CU-07 y CU-08.** Siguen clasificadas como ampliaciones propuestas implementadas.
7. **Sincronización con el inventario definitivo de Copilot.** Las marcas `[Sincronizar con el inventario definitivo de diagramas]` requieren validación final contra la colección de diagramas y el inventario técnico.

---

## Apéndice B · Estructura y procedimiento de generación del Word definitivo

### B.1 Estructura del documento Word

| Orden | Elemento | Origen |
|---|---|---|
| 1 | Portada institucional (página propia) | Encabezado del maestro |
| 2 | Índice general, índice de figuras, índice de tablas (campos automáticos de Word) | Índices del maestro |
| 3 | Secciones 1 a 19 | Maestro, con numeración de encabezados ya establecida |
| 4 | Apéndices A y B | Maestro |
| 5 | Anexo · Matrices de trazabilidad completas | Sección 9 y `06_MATRIZ_TRAZABILIDAD.md` |
| 6 | Anexo · Catálogo de diagramas definitivos | Sección 13 y entrega de Copilot |

### B.2 Procedimiento propuesto

1. **Esperar la entrega definitiva de Copilot:** recibir el inventario definitivo de diagramas y reemplazar las referencias de las secciones 13.5/13.6; no insertar versiones obsoletas.
2. **Validar correspondencia final:** contrastar títulos, identificadores y nombres de clases del maestro contra el inventario técnico congelado de Codex.
3. **Convertir a Word:** importar el Markdown a Word o generar el OOXML con la herramienta existente (`07_Aplicacion_CDC/herramientas/CDC.Documentacion`, sin formar parte de la entrega), aplicando la portada y los estilos de encabezado de la institución.
4. **Insertar imágenes:** colocar los PNG definitivos en los espacios reservados (secciones 7.2, 10, 11, 13 y 14) y las capturas regeneradas de `08_Sustentacion/capturas/`.
5. **Actualizar los índices automáticos** de contenido, figuras y tablas en Word.
6. **Verificación final:** abrir el documento en Word, revisar la escala de los diagramas y confirmar que no queden marcas `[Sincronizar…]`.
7. **Aprobación:** someter el documento a la revisión de la profesora antes de la entrega del 2 de diciembre de 2026.

---

*Documento preparado para consolidación semestral. No generar Word definitivo hasta completar las sincronizaciones indicadas.*
