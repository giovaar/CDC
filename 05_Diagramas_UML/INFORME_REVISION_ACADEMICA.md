# Informe de revisión académica independiente de UML

**Fecha de revisión:** 29 de noviembre de 2026  
**Alcance:** 54 diagramas UML existentes en `05_Diagramas_UML/fuentes` y sus 54 PNG homónimos.  
**Base documental:** `AGENTS.md`, `DECISIONES.md`, `04_Documentacion_Final/14_INVENTARIO_TECNICO.md`, `04_Documentacion_Final/15_INVENTARIO_DIAGRAMAS.md` y materiales académicos consolidados en `04_Documentacion_Final`.

## 1. Resultado ejecutivo

La colección contiene el conjunto completo declarado de 54 pares fuente/PNG y cubre los ocho tipos previstos. La revisión independiente encuentra tres problemas críticos: la autenticación real, el registro de estudiante y el cierre de sesión no aparecen en los diagramas vigentes; el caso de uso general no representa la sesión; y la arquitectura por componentes no incluye los contratos ni objetos de autenticación previstos por D-41/D-42.

Los criterios activos de actores, ausencia de IA y exclusión del actor Administrativo se cumplen en los diagramas revisados. Persistencia, MVC y los permisos por rol y ámbito están presentes en distintas vistas, aunque con algunas omisiones de multiplicidad, nomenclatura y correspondencia histórica.

## 2. Hallazgos críticos

| Hallazgo | Evidencia | Corrección definitiva requerida |
|---|---|---|
| **No existe representación UML de autenticación, registro ni cierre de sesión.** | No hay elementos con `Usuario`, `ControladorSesion`, `ISesionControlador`, `IAccesoSesion`, inicio, registro o cierre en las 54 fuentes. Solo existe `SesionDemostracion`, correspondiente a la selección histórica de usuario sustituida por D-41/D-42 para el acceso normal. | Incorporar como casos de uso transversales protegidos: iniciar sesión, registrar estudiante y cerrar sesión. Crear los diagramas de participantes, diseño, secuencia y comunicación necesarios. Mantener la selección directa únicamente como escenario histórico o de pruebas. |
| **El caso de uso general omite la frontera de sesión actual.** | `CU_General.puml` contiene solo CU-01 a CU-08 y no incluye inicio de sesión, registro ni cierre de sesión. | Añadir actores Estudiante y Docente como actores autenticados y establecer la sesión válida como precondición o inclusión de los casos protegidos. Vincular registro únicamente con Estudiante, según D-42; el docente se aprovisiona previamente. |
| **El diagrama de componentes no contiene la sesión ni sus interfaces.** | `Desarrollo_Componentes.puml` presenta repositorios y TDS/T-SQL, pero no `ISesionControlador`, `IAccesoSesion`, `ControladorSesion`, vistas de acceso ni registro. | Mostrar los componentes de Vista, Controlador, Seguridad/Acceso y persistencia con interfaces proporcionadas/requeridas. Añadir el contrato de sesión y distinguirlo de los repositorios académicos. |
| **Los despliegues no representan el canal de autenticación real.** | `Fisica_Despliegue_Demostracion.puml` usa autenticación de Windows en LocalDB. `Fisica_Despliegue_Objetivo.puml` contiene SqlClient/TLS previsto, sin cuenta individual ni cierre/revocación. | Distinguir demostración local por credenciales Memoria/LocalDB y objetivo Azure por identidad autenticada. Anotar principal o cuenta contenida solo como integración futura, sin publicar credenciales ni cadenas de conexión. |
| **Los actores históricos pueden mezclarse con el alcance vigente.** | `SesionDemostracion` y su selección directa aparecen en participantes y secuencias. Este mecanismo es válido solo para pruebas internas y no sustituye autenticación real. | Etiquetar explícitamente el flujo histórico/demo; no reutilizarlo como precondición de los casos protegidos finales. Conservar la selección únicamente en diagramas de demostración o pruebas, nunca como inicio normal. |

## 3. Hallazgos importantes

### 3.1 Completitud de comunicación

Las 11 comunicaciones existentes corresponden a CU-01, CU-02, CU-03, CU-04 y CU-05. No existen comunicaciones para las cinco secuencias de CU-06, CU-07 y CU-08:

- `CU06_Secuencia_Consultar`
- `CU06_Secuencia_ConsultarDocente`
- `CU07_Secuencia_Consultar`
- `CU07_Secuencia_ConsultarDocente`
- `CU08_Secuencia_Consultar`

Son ampliaciones propuestas según D-21. Deben mantenerse marcadas como pendientes de aprobación y no presentarse como casos obligatorios.

### 3.2 Correspondencia secuencia/comunicación

Las comunicaciones de CU-01 a CU-05 usan los objetos y nombres de operación existentes en las secuencias correspondientes. Los ejemplos densos de `CU02_Secuencia_Enviar`, `CU03_Secuencia_Validar` y `Procesos_Comunicacion_CU02` mantienen el orden global y muestran alternativas.

Se debe repetir la revisión tras incorporar autenticación, usando una misma operación, nombre de participante y numeración en los pares secuencia/comunicación. Los mensajes actuales de `SesionDemostracion.ExigirRol` deben diferenciarse de `IniciarSesion`, `CerrarSesion` y `RegistrarEstudiante`.

### 3.3 MVC y separación por capas

`Logica_Paquetes.puml` separa Vista, Controlador, Modelo, Datos/Contratos y pruebas con dependencias dirigidas. `Logica_Modelo.puml` presenta el dominio y `Desarrollo_Componentes.puml` muestra adaptadores alternativos de persistencia.

La separación es aceptable, pero falta representar explícitamente la sesión y la seguridad de acceso en el paquete de Controlador o Seguridad. `V ..> M` no debe interpretarse como acceso directo a SQL; es una dependencia válida solo para presentación del modelo y debe mantenerse separada de `V ..> C` para operaciones.

### 3.4 Interfaces proporcionadas y requeridas

Los repositorios académicos están modelados como interfaces requeridas por controladores y proporcionadas por `Datos.Sql` y `Datos.Demo`. Esta representación es coherente con MVC.

Faltan:

- `ISesionControlador`
- `IAccesoSesion`
- interfaz o contrato de registro de estudiante
- adaptación real de autenticación en `Datos.Sql` o `Datos.Demo`

La interfaz TDS/T-SQL de componentes es genérica. Debe describirse como implementación del adaptador SQL, no como sustituto de los contratos de sesión y repositorio.

### 3.5 Relaciones UML

Las asociaciones principales tienen nombre, pero la clasificación puede ser más precisa:

- Dependencias `<<create>>` y `<<call>>` están indicadas en participantes y diseño.
- Asociaciones de herencia no son necesarias para los modelos actuales: no se encontró evidencia que justifique herencia funcional.
- Composición/agregación no deben declararse sin evidencia de propiedad exclusiva y ciclo de vida. Las relaciones actuales deben mantenerse como asociaciones o dependencias justificadas.
- `Usuario 1` — `Estudiante 0..1` debe representar el perfil opcional o activo según la decisión vigente. En `Logica_Modelo.puml`, `Estudiante "0..1" --> "1" Usuario` expresa ambas lecturas de forma menos clara; conviene orientarla y documentarla como: `Usuario "1" --> "0..1" Estudiante : tiene perfil de`.
- `NotificacionDestinatario` tiene relación `0..*` o `*` con `Notificacion` y `Estudiante`, ambas consistentes con asignaciones individuales.
- `Respuesta "1" --> "0..1" Calificacion` requiere verificar que ninguna respuesta tenga más de una calificación vigente; el historial de modificaciones puede exigir un detalle adicional que no se confirma en el diagrama actual.
- La relación entre `HabitoEstudio` y `ActividadEstudio` está marcada `0..1`, coherente con actividad opcional.
- Varias clases de diseño usan identificadores en vez de objetos para no saturar el diagrama. Deben conservarse si representan claves reales y acompañarse de la multiplicidad adecuada.

### 3.6 Clases participantes

Los ocho diagramas participantes muestran correctamente `boundary`, `control` y `entity` como estereotipos. Deben añadirse los participantes de acceso y registro a los futuros diagramas de autenticación.

Las vistas actuales usan `SesionDemostracion` como entidad de control de identidad. No debe utilizarse como sustituto de credenciales ni como entidad persistente real.

### 3.7 Clases de diseño

Las clases de diseño muestran atributos privados con `-`, operaciones funcionales públicas con `+` y constructores públicos. Los atributos privados visuales de WinForms aparecen resumidos mediante comentarios; esta omisión es visual y no elimina el requisito académico.

Se debe corregir o completar, después de que el código esté definitivo:

- firmas y tipos exactos de `ControladorSesion`;
- operaciones públicas de inicio, registro y cierre;
- atributos privados de cuentas, invitaciones y perfil estudiantil;
- ayudas privadas auxiliares;
- relaciones de realización con repositorios e interfaces.

## 4. Hallazgos visuales

1. `CU02_Secuencia_Enviar` y `Procesos_Comunicacion_CU02` son densos: son legibles en el PNG muestreado, pero pueden perder texto al insertarse a escala menor en Word.
2. `CU03_Secuencia_Validar`, `CU05_Secuencia_Consultar` y `Logica_Modelo` requieren revisión a página completa después de cualquier regeneración.
3. `Desarrollo_Componentes.puml` usa una caja central y enlaces con interfaces; la orientación y las etiquetas son legibles, pero no incluyen la sesión ni sus contratos.
4. Los 54 PNG coinciden nominalmente con las fuentes; no se debe presumir validez visual de cada trazado sin renderizado PlantUML directo ni inspección a escala de Word.
5. Los diagramas de diseño separados A/B son útiles para legibilidad impresa, pero deben conservar una leyenda común de estereotipos, visibilidad y tipos.

## 5. Casos de uso y actores que deben incorporarse

### Autenticación

- Incorporar al diagrama general el caso `Iniciar sesión` como precondición de todos los casos protegidos.
- Incluir credencial, resolución de perfil, comprobación de rol y establecimiento de identidad.
- Modelar sesiones de Estudiante y Docente; no activar Administrativo.
- Proponer un subflujo alternativo para cuenta desconocida, contraseña inválida, cuenta deshabilitada o bloqueo temporal.

### Registro

- Incorporar `Registrar estudiante` en la vista de casos de uso, asociado a Estudiante.
- La invitación debe ser de un solo uso y vincular a un perfil previamente autorizado.
- La matrícula persiste por origen y no se crea por el registro como nueva matrícula automática.
- Agregar una secuencia y una comunicación con `FrmRegistro`, `ControladorSesion` o el controlador autorizado, perfil invitado y persistencia.

### Cierre de sesión

- Incorporar `Cerrar sesión` como caso de uso disponible para Estudiante y Docente.
- Mostrar invalidación del contexto, bloqueo de operaciones posteriores y cierre de vistas protegidas.
- Agregar el diagrama de secuencia y la comunicación correspondiente.
- Registrar expiración o pérdida de canal como alternativa técnica futura, sin exponer credenciales.

### Otros diagramas afectados

La incorporación definitiva deberá propagarse a:

- `CU_General`
- participantes y diseño de los casos protegidos
- secuencias y comunicaciones de CU-01 a CU-08
- `Logica_Paquetes`
- `Logica_Modelo`
- `Desarrollo_Componentes`
- ambos despliegues

No corresponde añadir autenticación a todos los 54 como contenido repetido. Debe existir un conjunto transversal referenciado por los casos protegidos.

## 6. Estado académico por criterio

| Criterio | Estado | Observación |
|---|---|---|
| Dos actores activos | Cumple | Estudiante y Docente son los únicos actores activos en `CU_General` y las fuentes revisadas. |
| Administrativo retirado | Cumple | No aparece en las fuentes UML como actor activo ni como componente. El valor histórico en el modelo puede conservarse fuera del alcance activo. |
| Ausencia de IA | Cumple | No aparecen agentes, heurística de similitud ni sugerencias de IA en las 54 fuentes. |
| Atributos privados | Cumple con alcance | Los diseños muestran atributos privados relevantes. Otras clases de dominio o participantes son deliberadamente resumidas. |
| Métodos funcionales públicos | Cumple con alcance | Operaciones públicas visibles en controladores y modelos; auxiliares privados no sustituyen operaciones funcionales. |
| Relaciones clasificadas | En proceso | Asociaciones y dependencias están mayormente justificadas; conviene revisar herencia, orientación y cardinalidades finales. |
| Asociaciones nombradas | Cumple parcialmente | Muchas asociaciones tienen nombre o rótulo; faltan nombres semánticos en algunas relaciones técnicas de componentes y paquetes. |
| Cardinalidades | Cumple parcialmente | Existen multiplicidades en el modelo y diseño, pero no se justifica sistemáticamente cada relación ni todas las clases las muestran. |
| Secuencia vs operaciones | Cumple para CU-01 a CU-05 | Las comunicaciones existentes usan nombres coherentes; persisten pendientes CU-06 a CU-08. |
| Separación MVC | Cumple | Vista, Controlador, Modelo y Datos están separados en paquetes y participantes. |
| Interfaces componentes | Cumple parcialmente | Repositorios están completos; faltan contratos de autenticación y registro. |
| Legibilidad | Cumple parcialmente | Las vistas densas requieren comprobación a escala real de Word y PlantUML; se observaron buenos trazados en los PNG de muestra. |

## 7. StarUML y archivo editable

No existe archivo `.mdj` editable en `05_Diagramas_UML/staruml`. El registro indica que StarUML no pudo arrancar por un error de Windows y que no se validó ningún proyecto. Los 54 pares PlantUML/PNG son las únicas fuentes verificables disponibles.

No se intenta reinstalar, reactivar o modificar la licencia. Cuando StarUML vuelva a estar operativo, se podrá crear un proyecto de prueba a partir de las fuentes, pero no antes de cerrar la revisión académica y sin alterar la colección vigente mientras otros agentes trabajan.

## 8. Clasificación final

**Críticos**

- Incorporación de autenticación, registro y cierre de sesión.
- Caso general sin precondición ni casos de sesión.
- Componentes sin contratos de sesión y acceso.
- Despliegue de autenticación incompleto o histórico.

**Importantes**

- Comunicaciones pendientes de CU-06 a CU-08.
- Nomenclatura y orientación de asociaciones.
- Multiplicidades no justificadas en todas las relaciones.
- Diferenciación clara entre `SesionDemostracion` y sesión real.
- Propagación de autenticación a participantes, secuencias y comunicaciones.

**Visuales**

- Revisión final a tamaño de Word de secuencias densas.
- Renderizado directo de todas las fuentes PlantUML.
- Legibilidad de componentes y leyendas.
- Tamaño y saltos de línea en las 54 imágenes.

No se modificaron código, documentación académica, fuentes UML, PNG ni archivos de StarUML durante esta revisión.
