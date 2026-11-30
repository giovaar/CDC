# Plan de corrección UML definitiva

**Fecha:** 29 de noviembre de 2026  
**Estado:** Plan preliminar para sincronizar UML con el código actual. No modifica diagramas ni código.  
**Base:** `INFORME_REVISION_ACADEMICA.md`, el inventario técnico actualizado y las firmas observadas en `07_Aplicacion_CDC/CDC.sln`.

## 1. Objetivo y reglas de la corrección

La regeneración debe representar el código definitivo sin mezclarlo con diseño histórico. Debe conservar:

- MVC: Vista, Controlador, Modelo y Datos separados.
- Dos actores activos: Estudiante y Docente.
- Administrativo retirado del alcance activo.
- Atributos privados y operaciones funcionales públicas.
- Operaciones auxiliares internas o privadas fuera de la interfaz funcional visible.
- Sin componentes de IA ni referencias a heurística de similitud o sugerencia automática.
- LocalDB y Memoria como demostración actual; Azure SQL como integración pendiente.
- `SesionDemostracion` solo como contexto histórico-compatible; no como autenticación real.

No se agregarán clases, métodos, firmas o relaciones que no estén respaldados por el código o por el inventario técnico.

## 2. Diagramas existentes que pueden conservarse

Los siguientes diagramas pueden conservarse si se regeneran contra el código final y se corrigen únicamente sus diferencias técnicas:

| Grupo | Diagramas conservables |
|---|---|
| CU-01 | Participantes, los cuatro diseños A/B no son todos necesarios, secuencias Actualizar, Avance, ConsultaDocente y Publicar, comunicaciones homólogas. |
| CU-02 | Participantes, Diseño A/B, secuencias Bandeja, Enviadas, Enviar y comunicaciones homólogas o `Procesos_Comunicacion_CU02`. |
| CU-03 | Participantes, Diseño A/B, secuencia Validar y comunicación Validar. |
| CU-04 | Participantes, Diseño A/B, secuencias Historial/Registrar y comunicaciones homólogas. |
| CU-05 | Participantes, Diseño, secuencia Consultar y comunicación Consultar. |
| CU-06 | Participantes, Diseño y secuencias Estudiante/Docente, conservables como ampliaciones propuestas. |
| CU-07 | Participantes, Diseño y secuencias Estudiante/Docente, conservables como ampliaciones propuestas. |
| CU-08 | Participantes, Diseño y secuencia, conservables como ampliación propuesta. |
| Arquitectura | `Logica_Modelo` puede conservarse después de incorporar las clases de sesión y acceso. `Logica_Persistencia` puede conservarse si representa Memoria, LocalDB y SQL reales. |

`CU_General`, `Logica_Paquetes`, `Desarrollo_Componentes`, `Fisica_Despliegue_Demostracion` y `Fisica_Despliegue_Objetivo` no deben conservarse sin modificación, porque incorporaron cambios de autenticación y permisos.

## 3. Diagramas que necesitan modificaciones

### 3.1 Casos de uso y actores

Modificar `CU_General.puml` para:

- mantener solo Estudiante y Docente como actores activos;
- añadir Inicio de sesión, Registro autorizado de estudiante y Cierre de sesión;
- representar Inicio de sesión como precondición o asociación común de los casos protegidos;
- marcar CU-06, CU-07 y CU-08 como ampliaciones propuestas;
- no mostrar Administrativo como actor activo.

### 3.2 Clases participantes

Revisar los participantes CU-01 a CU-05. Deben seguir teniendo `boundary`, `control` y `entity`. Incorporar o referenciar `ControladorSesion`, `FrmInicioSesion`, `FrmRegistroEstudiante`, `SesionDemostracion`, `Usuario`, `Estudiante`, `IRepositorioAcceso` e implementaciones solo en los nuevos diagramas de autenticación, no repetirlos innecesariamente en todos los módulos.

Reemplazar referencias heredadas a acceso directo por sesión activada. `SesionDemostracion.ExigirRol(...)` puede aparecer como operación interna de permisos; no debe presentarse como reemplazo de inicio de sesión real.

### 3.3 Clases de diseño

Revisar las clases vistas y controladores contra las firmas vigentes. Los campos privados de WinForms pueden omitirse visualmente si son puramente de presentación, como ya permite la práctica; deben resumirse de forma explícita y no inventar miembros funcionales.

Actualizar especialmente:

- `ControladorSesion`;
- `SesionDemostracion`;
- `Usuario`;
- `Estudiante`;
- `IRepositorioAcceso`;
- `CredencialAcceso`;
- `FrmInicioSesion`;
- `FrmRegistroEstudiante`;
- `FrmPrincipal` para cierre de sesión.

Las implementaciones `RepositorioAccesoDemo` y `RepositorioAccesoSql` deben aparecer solo si el diagrama de datos tiene suficiente detalle. `ProteccionClaves` puede mostrarse como clase interna de Modelo si la documentación exige explicar PBKDF2-SHA256 y huella de invitación; no se debe incluir el código criptográfico completo.

### 3.4 Secuencias y comunicaciones

Las secuencias CU-01 a CU-05 deben cotejarse con el estado final de controladores y vistas. Los nuevos enlaces deben usar operaciones reales.

Las comunicaciones existentes deben actualizarse solo cuando cambie un participante o una operación de su secuencia. Las cinco comunicaciones pendientes de CU-06 a CU-08 deben decidirse según el estado académico: crear solo las aprobadas o mantener una nota documental de pendiente.

## 4. Diagramas nuevos necesarios

Se recomienda agregar un grupo mínimo de diagramas de autenticación:

| Tipo propuesto | Nombre sugerido | Contenido obligatorio |
|---|---|---|
| Participantes | `Sesion_Participantes` | Estudiante/Docente, `FrmInicioSesion`, `FrmRegistroEstudiante`, `ControladorSesion`, `SesionDemostracion`, `IRepositorioAcceso`, `IRepositorioCatalogo`, perfiles y cuentas. |
| Diseño | `Sesion_Diseno` | Firmas públicas e internas reales, atributos privados relevantes y relaciones justificadas. |
| Secuencia | `Sesion_Secuencia_Iniciar` | Identificador, clave, `IniciarAsync`, bloqueo, cuenta, perfil, sesión y retorno `bool`. |
| Comunicación | `Sesion_Comunicacion_Iniciar` | Los mismos objetos y mensajes de inicio, con numeración coincidente. |
| Secuencia | `Sesion_Secuencia_Registrar` | Invitación, correo, clave, `RegistrarEstudianteAsync`, validación de perfil y activación. |
| Comunicación | `Sesion_Comunicacion_Registrar` | Los mismos objetos y mensajes de registro. |
| Secuencia | `Sesion_Secuencia_Cerrar` | `CerrarAsync`, `SesionDemostracion.Cerrar`, evento `Cambio`, cierre de `FrmPrincipal` y vuelta a acceso. |
| Comunicación | `Sesion_Comunicacion_Cerrar` | Los mismos objetos y mensajes de cierre. |

Los nombres finales pueden ajustarse al patrón histórico, pero no deben inventarse operaciones adicionales.

No crear una comunicación nueva si no puede mantenerse una correspondencia uno a uno con su secuencia. El diagrama de inicio puede integrar registro como alternativa solo si la secuencia lo permite; el registro autorizado tiene mejor legibilidad como flujo separado.

## 5. Correspondencia exacta con código actual

### 5.1 `ControladorSesion`

Representar solo estas operaciones verificadas:

- constructores internos con `IRepositorioCatalogo`, `SesionDemostracion`, `IRepositorioAcceso?`, `TimeProvider`, `permitirSeleccionDemo` y `demostracionLocal`;
- propiedades `Sesion`, `LongitudMinimaClave`, `LongitudMaximaClave`;
- `EsClaveValida(string clave): bool`;
- `IniciarAsync(string identificador, string clave): Task<bool>`;
- `RegistrarEstudianteAsync(string correo, string invitacion, string clave): Task<bool>`;
- `CerrarAsync(): Task`;
- `ProvisionarAsync(...)` solo si el diagrama incluye aprovisionamiento interno;
- `ObtenerUsuariosDemoAsync()` y `SeleccionarAsync(int idUsuario)` solo como funciones históricas de prueba.

No mostrar `IniciarAsync`, registro o cierre como métodos de `SesionDemostracion`; esas operaciones corresponden a `ControladorSesion`.

### 5.2 `SesionDemostracion`

Representar atributos privados `usuario` y `perfilEstudiante`, evento `Cambio` y propiedades públicas relevantes:

- `HayUsuario`;
- `Usuario`;
- `Rol`;
- `PerfilEstudiante`;
- `IdEstudianteActual`;
- `Cerrar()`;
- `ExigirRol(params Rol[] permitidos)`.

`Establecer(...)` es interno y debe aparecer como operación interna solo en clases de diseño o secuencia técnica, no como servicio funcional visible de la Vista.

### 5.3 Vistas de autenticación

- `FrmInicioSesion(ControladorSesion controlador, string persistencia)`;
- `Registrar_Click` abre `FrmRegistroEstudiante(controlador)`;
- `Iniciar_Click` usa `ControladorSesion.IniciarAsync(...)`;
- `FrmRegistroEstudiante(ControladorSesion controlador)`;
- `Registrar_Click` usa `RegistrarEstudianteAsync(...)`;
- `FrmPrincipal.btnCambiarUsuario_Click` usa `ControladorSesion.CerrarAsync()`.

Los nombres de manejadores visuales pueden aparecer como eventos de interfaz, pero no como operaciones de dominio principales.

### 5.4 Contratos y transporte

`IRepositorioAcceso` contiene exactamente:

- `ObtenerAsync(string identificador): Task<CredencialAcceso?>`;
- `CrearAsync(CredencialAcceso entrada): Task<bool>`;
- `ActualizarIntentosAsync(CredencialAcceso anterior, int fallos, DateTimeOffset? bloqueoHasta): Task<bool>`;
- `ActivarAsync(CredencialAcceso anterior, byte[] salt, byte[] hash, int iteraciones): Task<bool>`.

`CredencialAcceso` contiene los parámetros documentados por el inventario:

`int IdUsuario, string Alias, string Correo, byte[]? Salt, byte[]? Hash, int Iteraciones, byte[]? Invitacion, int Fallos, DateTimeOffset? BloqueoHasta, long Version`.

`RepositorioAccesoDemo` y `RepositorioAccesoSql` deben mostrar realización de `IRepositorioAcceso`. El diagrama puede omitir detalles internos de SQL si su objetivo es componentes, pero no puede omitir el contrato.

### 5.5 Usuario y Estudiante

Representar `Usuario` con atributos privados exactos: `idUsuario`, `nombre`, `correo`, `rol` y `activo`.

Representar `Estudiante` con atributos privados exactos: `idEstudiante`, `usuario`, `codigoEstudiante` y `carrera`.

No crear una clase `Docente` adicional: el docente es `Usuario` con `Rol.Docente` y vínculo por `Grupo.IdDocente`.

## 6. Relaciones UML, asociaciones y multiplicidades

Aplicar las multiplicidades verificadas:

| Asociación | Multiplicidad | Asociación o relación |
|---|---|---|
| Usuario — Estudiante | `1 Usuario` ↔ `0..1 Estudiante` | `tiene perfil académico` |
| Usuario — Grupo | `1 Docente` ↔ `0..* Grupos` | `tiene asignado` por `IdDocente` |
| Grupo — Estudiante | `0..*` ↔ `0..*` | `matriculado en` |
| Grupo — Materia | `* Grupo` → `1 Materia` | `pertenece a` |
| ActividadAcademica — Grupo | `*` → `1` | `se publica en` |
| SeguimientoActividad — ActividadAcademica | `*` → `1` | `registra avance de` |
| SeguimientoActividad — Estudiante | `*` → `1` | `pertenece a` |
| Notificacion — Usuario emisor | `0..*` → `0..1` | `es emitida por` |
| NotificacionDestinatario — Notificacion | `*` → `1` | `asigna` |
| NotificacionDestinatario — Estudiante | `*` → `1` | `recibe` |
| Evaluacion — Usuario docente | `*` → `1` | `está asignada a` |
| Respuesta — Evaluacion | `*` → `1` | `responde a` |
| Respuesta — Estudiante | `*` → `1` | `fue enviada por` |
| Respuesta — Calificacion | `1` → `0..1` | `se califica con` |
| HabitoEstudio — Estudiante | `*` → `1` | `registra` |
| HabitoEstudio — Materia | `*` → `1` | `estudia` |
| HabitoEstudio — ActividadEstudio | `*` → `0..1` | `refiere` |
| ActividadEstudio — Materia | `*` → `1` | `pertenece a` |

Las asociaciones entre controladores y repositorios son dependencias de tipo `requiere` o `persiste mediante`, no agregaciones.

Las relaciones `<<create>>` deben reservarse para constructores y fábricas realmente invocados. No representar herencia ni composición sin evidencia en el código.

## 7. Correspondencia secuencia-comunicación

Cada par secuencia/comunicación debe cumplir:

1. mismo nombre de participante;
2. mismos emisores y receptores;
3. mismas operaciones;
4. mismos parámetros y retornos;
5. mismo orden de lectura;
6. misma guardia o fragmento alternativo;
7. una numeración estable y única.

Plan específico:

- conservar la correspondencia existente de CU-01 a CU-05;
- crear comunicaciones para CU-06, CU-07 y CU-08 solo si se aprueban o se mantiene su estado como ampliación;
- crear los tres pares de sesión solicitados;
- revisar `CU02_Secuencia_Enviar` contra `Procesos_Comunicacion_CU02`;
- sustituir `SesionDemostracion.ExigirRol` en secuencias históricas solo cuando la operación corresponda a sesión real.

Las comunicaciones no deben incluir acciones internas de interfaz como llamadas a objetos inventados. Solo deben mostrar mensajes que tengan receptor y operación verificables.

## 8. Correcciones de paquetes, componentes y despliegue

### 8.1 Paquetes

Modificar `Logica_Paquetes.puml` para mostrar:

- `CDC.Vista`;
- `CDC.Controlador`;
- `CDC.Modelo`;
- `CDC.Datos.Contratos`;
- `CDC.Datos.Demo`;
- `CDC.Datos.Sql`;
- `CDC.Estilos`;
- `CDC.Pruebas`;
- `ContenedorAplicacion` como único punto de composición.

Añadir `ControladorSesion`, `IRepositorioAcceso` y `SesionDemostracion` en sus paquetes correctos. Mantener la dependencia del Controlador hacia Modelo y Contratos, y evitar `Vista -> Datos`.

### 8.2 Componentes

Modificar `Desarrollo_Componentes.puml` para:

- Vista, incluyendo formularios de inicio y registro;
- ControladorSesion como componente o parte del componente Controlador;
- adaptadores Memoria y SQL;
- `IRepositorioAcceso` como interfaz proporcionada por cada adaptador y requerida por `ControladorSesion`;
- mantener `IRepositorio*` académicos;
- mostrar realización de contratos por los proveedores Demo y SQL;
- representar `CDC.Pruebas` como consumidor de aplicación y datos.

No representar un interfaz `IAccesoSesion` si el código no la declara. El contrato actual es `IRepositorioAcceso`.

### 8.3 Despliegue

`Fisica_Despliegue_Demostracion.puml` debe mostrar:

- equipo Windows;
- .NET 10 y Windows Forms;
- `CDC.exe` y ensamblado;
- `CDC_Demo_Local` y/o proceso en Memoria;
- credenciales locales como implementación de demostración, sin valores ni secretos.

`Fisica_Despliegue_Objetivo.puml` debe mostrar Azure SQL solo como objetivo pendiente, no como integrado. La integración con acceso en Azure debe esperar validación manual LocalDB y Azure autorizada.

El diagrama no debe mostrar cadenas de conexión, cuentas reales, contraseñas ni hashes.

## 9. Correcciones visuales

Aplicar en toda la colección:

- fuente legible y tamaño uniforme;
- dividir clases densas A/B o clases por responsabilidad;
- mostrar leyenda común de visibilidad y estereotipos;
- mantener nombres completos sin abreviaturas ambiguas;
- separar actor, boundary, control y entity;
- conservar blancos alrededor de fragmentos `alt`, `opt` y `loop`;
- evitar cruces innecesarios en secuencias y comunicaciones;
- numerar comunicaciones en orden único;
- validar tamaño horizontal y vertical antes de insertar en Word o video;
- revisar a escala real las vistas densas: envío CU-02, validación CU-03, historial CU-05, modelo lógico y componentes.

Las correcciones visuales se harán sobre fuentes PlantUML. Los PNG se regenerarán después de la revisión estructural.

## 10. Estrategia de fuentes, PNG y StarUML

- Mantener una fuente PlantUML por diagrama lógico y conservar nombres homónimos `.puml`/`.png`.
- Crear un respaldo previo del directorio completo antes de iniciar modificaciones futuras.
- No renombrar ni eliminar los 54 pares existentes hasta haber generado sus sustitutos y validado referencias.
- Usar una convención estable: `Sesion_Secuencia_Iniciar`, `Sesion_Comunicacion_Iniciar`, `Sesion_Secuencia_Registrar`, `Sesion_Comunicacion_Registrar`, `Sesion_Secuencia_Cerrar`, `Sesion_Comunicacion_Cerrar`.
- Generar los PNG desde las fuentes validadas con el motor local existente.
- Revisar visualmente cada PNG antes de reemplazar uno previo.
- No crear ni editar `.mdj` hasta que StarUML esté disponible y su arranque pueda verificarse.
- No reinstalar StarUML ni modificar su licencia.
- Si se crea un proyecto `.mdj` posteriormente, mantenerlo como formato adicional y derivado de PlantUML, nunca como única fuente de verdad.
- Actualizar `15_INVENTARIO_DIAGRAMAS.md` solo después de que existan los pares fuente/PNG finales.

## 11. Orden de generación y validación

1. Congelar una lista de firmas desde el inventario actualizado y el código definitivo.
2. Respaldar `05_Diagramas_UML/fuentes`, `png`, `revision` y `staruml`.
3. Modificar primero `CU_General`.
4. Crear los participantes y diseños de sesión.
5. Crear las secuencias de inicio, registro y cierre.
6. Crear las comunicaciones homólogas y cotejar mensajes uno a uno.
7. Actualizar `Logica_Modelo`, `Logica_Paquetes` y `Desarrollo_Componentes`.
8. Actualizar los dos despliegues.
9. Regenerar las vistas existentes afectadas por nombres o firmas de sesión.
10. Actualizar comunicaciones y secuencias CU-01 a CU-05 solo por diferencias verificadas.
11. Resolver la correspondencia de CU-06 a CU-08 según aprobación docente.
12. Ejecutar el motor de generación para producir todos los PNG.
13. Ejecutar validación estructural: nombres, firmas, multiplicidades, actores, asociaciones y correspondencias.
14. Revisar miniaturas y luego los PNG densos a escala de Word.
15. Comparar el resultado contra el inventario actualizado y la matriz de trazabilidad.
16. Actualizar inventario e informe de revisión, sin borrar el historial previo.
17. Reabrir StarUML solo si el entorno ya lo permite; no modificar licencia ni instalación.

## 12. Criterios de aceptación del lote definitivo

- Los 54 diagramas vigentes siguen teniendo fuente y PNG homónimos, salvo que el inventario se amplíe explícitamente.
- Los nuevos pares de sesión tienen fuente, PNG e informe de correspondencia.
- No existen actores ni funciones administrativas activas.
- No aparecen agentes de IA, similitud o sugerencia.
- Todas las operaciones públicas de los nuevos diagramas existen en el código.
- Todos los atributos privados relevantes se representan o se justifican visualmente.
- Todas las asociaciones nombradas tienen multiplicidades justificadas.
- Secuencia y comunicación muestran exactamente los mismos mensajes.
- Paquetes y componentes respetan las dependencias MVC.
- El despliegue no muestra credenciales ni presenta Azure como integrado.
- Los PNG son legibles a tamaño de documento y presentación.
