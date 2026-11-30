# Inventario definitivo de diagramas UML de CDC

## Actualización definitiva · 29 de noviembre de 2026

### Proyecto nativo StarUML

Se creó `05_Diagramas_UML/staruml/CDC_FINAL.mdj` con StarUML 7.1.1.

El proyecto contiene 62 diagramas nativos distribuidos así:

| Categoría | Cantidad |
|---|---:|
| 01 — Casos de uso | 1 |
| 02 — Modelo de análisis | 5 |
| 03 — Diagramas de secuencia | 11 |
| 04 — Diagramas de comunicación | 11 |
| 05 — Clases de diseño | 9 |
| 06 — Modelo general de clases | 2 |
| 07 — Paquetes | 1 |
| 08 — Componentes | 1 |
| 09 — Despliegue | 2 |
| 10 — Autenticación y registro | 8 |
| 11 — Ampliaciones propuestas | 11 |
| **Total** | **62** |

Validación estructural: 62 diagramas con vistas, 1.378 identificadores únicos y 2.655 referencias sin faltantes.

Validación visual: pendiente. StarUML mostró el bloqueo conocido «StarUML.exe - Error de la aplicación» y la CLI oficial no produjo archivos. No se modificaron licencia ni instalación.

Se conserva el inventario previo de 54 pares y se incorporan ocho pares editables de acceso:

| Tipo | Diagramas existentes | Nuevos | Total |
| --- | ---:| ---:| ---:|
| Casos de uso | 1 | 0 | 1 |
| Clases participantes | 8 | 1 | 9 |
| Clases de diseño | 12 | 1 | 13 |
| Modelo, paquetes y persistencia | 3 | 0 | 3 |
| Secuencia | 16 | 3 | 19 |
| Comunicación | 11 | 3 | 14 |
| Componentes | 1 | 0 | 1 |
| Despliegue | 2 | 0 | 2 |
| **Total** | **54** | **8** | **62** |

La generación local actualizó los pares base disponibles para el motor interno. Los pares existentes conservados mantienen su respaldo en `05_Diagramas_UML/revision/`. Se añadió una representación UML separada para inicio de sesión, registro autorizado y cierre de sesión.

Los nuevos identificadores son:

- `Sesion_Participantes`
- `Sesion_Diseno`
- `Sesion_Secuencia_Iniciar`
- `Sesion_Comunicacion_Iniciar`
- `Sesion_Secuencia_Registrar`
- `Sesion_Comunicacion_Registrar`
- `Sesion_Secuencia_Cerrar`
- `Sesion_Comunicacion_Cerrar`

Estos pares siguen las operaciones verificadas en `ControladorSesion`, `SesionDemostracion`, `FrmInicioSesion`, `FrmRegistroEstudiante`, `IRepositorioAcceso` y `FrmPrincipal`.

**Fecha de la fase** · 28 de noviembre de 2026  
**Solución** · `07_Aplicacion_CDC/CDC.sln`

| Tipo | Diagramas lógicos | Imágenes PNG | Fuentes PlantUML |
| --- | --- | --- | --- |
| Casos de uso | 1 | 1 | 1 |
| Clases participantes (análisis) | 8 | 8 | 8 |
| Clases de diseño por CU | 12 | 12 | 12 |
| Clases generales y persistencia | 2 | 2 | 2 |
| Secuencia | 16 | 16 | 16 |
| Comunicación | 11 | 11 | 11 |
| Paquetes | 1 | 1 | 1 |
| Componentes | 1 | 1 | 1 |
| Despliegue | 2 | 2 | 2 |
| **Total** | **54** | **54** | **54** |

Se contabilizan 54 diagramas lógicos distintos. Cada uno tiene una imagen PNG y una fuente PlantUML, para un total de 108 archivos de entrega en esos formatos. Los diagramas de diseño A y B son vistas lógicas separadas. El respaldo se contabiliza por separado.

## Escenarios y archivos

### CU-01

Docente publica y actualiza actividades propias y consulta seguimiento. Estudiante consulta actividades y cambia su propio avance.

- [CU01_Comunicacion_Actualizar](../05_Diagramas_UML/fuentes/CU01_Comunicacion_Actualizar.puml) · [PNG](../05_Diagramas_UML/png/CU01_Comunicacion_Actualizar.png) · Nuevo
- [CU01_Comunicacion_Avance](../05_Diagramas_UML/fuentes/CU01_Comunicacion_Avance.puml) · [PNG](../05_Diagramas_UML/png/CU01_Comunicacion_Avance.png) · Nuevo
- [CU01_Comunicacion_ConsultaDocente](../05_Diagramas_UML/fuentes/CU01_Comunicacion_ConsultaDocente.puml) · [PNG](../05_Diagramas_UML/png/CU01_Comunicacion_ConsultaDocente.png) · Nuevo
- [CU01_Comunicacion_Publicar](../05_Diagramas_UML/fuentes/CU01_Comunicacion_Publicar.puml) · [PNG](../05_Diagramas_UML/png/CU01_Comunicacion_Publicar.png) · Nuevo
- [CU01_Diseno_A](../05_Diagramas_UML/fuentes/CU01_Diseno_A.puml) · [PNG](../05_Diagramas_UML/png/CU01_Diseno_A.png) · PNG de la colección previa
- [CU01_Diseno_B](../05_Diagramas_UML/fuentes/CU01_Diseno_B.puml) · [PNG](../05_Diagramas_UML/png/CU01_Diseno_B.png) · PNG de la colección previa
- [CU01_Participantes](../05_Diagramas_UML/fuentes/CU01_Participantes.puml) · [PNG](../05_Diagramas_UML/png/CU01_Participantes.png) · PNG de la colección previa
- [CU01_Secuencia_Actualizar](../05_Diagramas_UML/fuentes/CU01_Secuencia_Actualizar.puml) · [PNG](../05_Diagramas_UML/png/CU01_Secuencia_Actualizar.png) · Nuevo
- [CU01_Secuencia_Avance](../05_Diagramas_UML/fuentes/CU01_Secuencia_Avance.puml) · [PNG](../05_Diagramas_UML/png/CU01_Secuencia_Avance.png) · PNG regenerado
- [CU01_Secuencia_ConsultaDocente](../05_Diagramas_UML/fuentes/CU01_Secuencia_ConsultaDocente.puml) · [PNG](../05_Diagramas_UML/png/CU01_Secuencia_ConsultaDocente.png) · Nuevo
- [CU01_Secuencia_Publicar](../05_Diagramas_UML/fuentes/CU01_Secuencia_Publicar.puml) · [PNG](../05_Diagramas_UML/png/CU01_Secuencia_Publicar.png) · PNG regenerado

### CU-02

Docente envía avisos a estudiantes activos de sus grupos y consulta envíos propios. Estudiante consulta bandeja y marca lectura explícita.

- [CU02_Comunicacion_Bandeja](../05_Diagramas_UML/fuentes/CU02_Comunicacion_Bandeja.puml) · [PNG](../05_Diagramas_UML/png/CU02_Comunicacion_Bandeja.png) · Nuevo
- [CU02_Comunicacion_Enviadas](../05_Diagramas_UML/fuentes/CU02_Comunicacion_Enviadas.puml) · [PNG](../05_Diagramas_UML/png/CU02_Comunicacion_Enviadas.png) · Nuevo
- [CU02_Diseno_A](../05_Diagramas_UML/fuentes/CU02_Diseno_A.puml) · [PNG](../05_Diagramas_UML/png/CU02_Diseno_A.png) · PNG de la colección previa
- [CU02_Diseno_B](../05_Diagramas_UML/fuentes/CU02_Diseno_B.puml) · [PNG](../05_Diagramas_UML/png/CU02_Diseno_B.png) · PNG de la colección previa
- [CU02_Participantes](../05_Diagramas_UML/fuentes/CU02_Participantes.puml) · [PNG](../05_Diagramas_UML/png/CU02_Participantes.png) · PNG regenerado
- [CU02_Secuencia_Bandeja](../05_Diagramas_UML/fuentes/CU02_Secuencia_Bandeja.puml) · [PNG](../05_Diagramas_UML/png/CU02_Secuencia_Bandeja.png) · PNG regenerado
- [CU02_Secuencia_Enviadas](../05_Diagramas_UML/fuentes/CU02_Secuencia_Enviadas.puml) · [PNG](../05_Diagramas_UML/png/CU02_Secuencia_Enviadas.png) · Nuevo
- [CU02_Secuencia_Enviar](../05_Diagramas_UML/fuentes/CU02_Secuencia_Enviar.puml) · [PNG](../05_Diagramas_UML/png/CU02_Secuencia_Enviar.png) · PNG regenerado
- [Procesos_Comunicacion_CU02](../05_Diagramas_UML/fuentes/Procesos_Comunicacion_CU02.puml) · [PNG](../05_Diagramas_UML/png/Procesos_Comunicacion_CU02.png) · PNG regenerado

### CU-03

Docente valida manualmente una respuesta y modifica su calificación cuando corresponde.

- [CU03_Comunicacion_Validar](../05_Diagramas_UML/fuentes/CU03_Comunicacion_Validar.puml) · [PNG](../05_Diagramas_UML/png/CU03_Comunicacion_Validar.png) · Nuevo
- [CU03_Diseno_A](../05_Diagramas_UML/fuentes/CU03_Diseno_A.puml) · [PNG](../05_Diagramas_UML/png/CU03_Diseno_A.png) · PNG de la colección previa
- [CU03_Diseno_B](../05_Diagramas_UML/fuentes/CU03_Diseno_B.puml) · [PNG](../05_Diagramas_UML/png/CU03_Diseno_B.png) · PNG de la colección previa
- [CU03_Participantes](../05_Diagramas_UML/fuentes/CU03_Participantes.puml) · [PNG](../05_Diagramas_UML/png/CU03_Participantes.png) · PNG de la colección previa
- [CU03_Secuencia_Validar](../05_Diagramas_UML/fuentes/CU03_Secuencia_Validar.puml) · [PNG](../05_Diagramas_UML/png/CU03_Secuencia_Validar.png) · PNG regenerado

### CU-04

Estudiante registra sesiones de estudio y consulta su historial.

- [CU04_Comunicacion_Historial](../05_Diagramas_UML/fuentes/CU04_Comunicacion_Historial.puml) · [PNG](../05_Diagramas_UML/png/CU04_Comunicacion_Historial.png) · Nuevo
- [CU04_Comunicacion_Registrar](../05_Diagramas_UML/fuentes/CU04_Comunicacion_Registrar.puml) · [PNG](../05_Diagramas_UML/png/CU04_Comunicacion_Registrar.png) · Nuevo
- [CU04_Diseno_A](../05_Diagramas_UML/fuentes/CU04_Diseno_A.puml) · [PNG](../05_Diagramas_UML/png/CU04_Diseno_A.png) · PNG de la colección previa
- [CU04_Diseno_B](../05_Diagramas_UML/fuentes/CU04_Diseno_B.puml) · [PNG](../05_Diagramas_UML/png/CU04_Diseno_B.png) · PNG de la colección previa
- [CU04_Participantes](../05_Diagramas_UML/fuentes/CU04_Participantes.puml) · [PNG](../05_Diagramas_UML/png/CU04_Participantes.png) · PNG de la colección previa
- [CU04_Secuencia_Historial](../05_Diagramas_UML/fuentes/CU04_Secuencia_Historial.puml) · [PNG](../05_Diagramas_UML/png/CU04_Secuencia_Historial.png) · Nuevo
- [CU04_Secuencia_Registrar](../05_Diagramas_UML/fuentes/CU04_Secuencia_Registrar.puml) · [PNG](../05_Diagramas_UML/png/CU04_Secuencia_Registrar.png) · PNG regenerado

### CU-05

Estudiante consulta su historial académico por período con filtros opcionales.

- [CU05_Comunicacion_Consultar](../05_Diagramas_UML/fuentes/CU05_Comunicacion_Consultar.puml) · [PNG](../05_Diagramas_UML/png/CU05_Comunicacion_Consultar.png) · Nuevo
- [CU05_Diseno](../05_Diagramas_UML/fuentes/CU05_Diseno.puml) · [PNG](../05_Diagramas_UML/png/CU05_Diseno.png) · PNG de la colección previa
- [CU05_Participantes](../05_Diagramas_UML/fuentes/CU05_Participantes.puml) · [PNG](../05_Diagramas_UML/png/CU05_Participantes.png) · PNG de la colección previa
- [CU05_Secuencia_Consultar](../05_Diagramas_UML/fuentes/CU05_Secuencia_Consultar.puml) · [PNG](../05_Diagramas_UML/png/CU05_Secuencia_Consultar.png) · PNG regenerado

### CU-06

Estudiante consulta materias de grupos matriculados. Docente consulta materias de grupos asignados. Ampliación implementada, pendiente de aprobación académica (D-21).

- [CU06_Diseno](../05_Diagramas_UML/fuentes/CU06_Diseno.puml) · [PNG](../05_Diagramas_UML/png/CU06_Diseno.png) · PNG regenerado
- [CU06_Participantes](../05_Diagramas_UML/fuentes/CU06_Participantes.puml) · [PNG](../05_Diagramas_UML/png/CU06_Participantes.png) · PNG regenerado
- [CU06_Secuencia_Consultar](../05_Diagramas_UML/fuentes/CU06_Secuencia_Consultar.puml) · [PNG](../05_Diagramas_UML/png/CU06_Secuencia_Consultar.png) · PNG regenerado
- [CU06_Secuencia_ConsultarDocente](../05_Diagramas_UML/fuentes/CU06_Secuencia_ConsultarDocente.puml) · [PNG](../05_Diagramas_UML/png/CU06_Secuencia_ConsultarDocente.png) · Nuevo

### CU-07

Estudiante y docente consultan el calendario de su ámbito en secuencias separadas. Ampliación implementada, pendiente de aprobación académica (D-21).

- [CU07_Diseno](../05_Diagramas_UML/fuentes/CU07_Diseno.puml) · [PNG](../05_Diagramas_UML/png/CU07_Diseno.png) · PNG regenerado
- [CU07_Participantes](../05_Diagramas_UML/fuentes/CU07_Participantes.puml) · [PNG](../05_Diagramas_UML/png/CU07_Participantes.png) · PNG regenerado
- [CU07_Secuencia_Consultar](../05_Diagramas_UML/fuentes/CU07_Secuencia_Consultar.puml) · [PNG](../05_Diagramas_UML/png/CU07_Secuencia_Consultar.png) · PNG regenerado
- [CU07_Secuencia_ConsultarDocente](../05_Diagramas_UML/fuentes/CU07_Secuencia_ConsultarDocente.puml) · [PNG](../05_Diagramas_UML/png/CU07_Secuencia_ConsultarDocente.png) · Nuevo

### CU-08

Estudiante consulta estadísticas de sus sesiones de estudio. Ampliación implementada, pendiente de aprobación académica (D-21).

- [CU08_Diseno](../05_Diagramas_UML/fuentes/CU08_Diseno.puml) · [PNG](../05_Diagramas_UML/png/CU08_Diseno.png) · PNG regenerado
- [CU08_Participantes](../05_Diagramas_UML/fuentes/CU08_Participantes.puml) · [PNG](../05_Diagramas_UML/png/CU08_Participantes.png) · PNG regenerado
- [CU08_Secuencia_Consultar](../05_Diagramas_UML/fuentes/CU08_Secuencia_Consultar.puml) · [PNG](../05_Diagramas_UML/png/CU08_Secuencia_Consultar.png) · PNG regenerado

## Vistas generales 4+1

- [CU_General](../05_Diagramas_UML/fuentes/CU_General.puml) · [PNG](../05_Diagramas_UML/png/CU_General.png) · PNG regenerado
- [Logica_Modelo](../05_Diagramas_UML/fuentes/Logica_Modelo.puml) · [PNG](../05_Diagramas_UML/png/Logica_Modelo.png) · PNG regenerado
- [Logica_Paquetes](../05_Diagramas_UML/fuentes/Logica_Paquetes.puml) · [PNG](../05_Diagramas_UML/png/Logica_Paquetes.png) · PNG regenerado
- [Logica_Persistencia](../05_Diagramas_UML/fuentes/Logica_Persistencia.puml) · [PNG](../05_Diagramas_UML/png/Logica_Persistencia.png) · PNG de la colección previa
- [Desarrollo_Componentes](../05_Diagramas_UML/fuentes/Desarrollo_Componentes.puml) · [PNG](../05_Diagramas_UML/png/Desarrollo_Componentes.png) · PNG regenerado
- [Fisica_Despliegue_Demostracion](../05_Diagramas_UML/fuentes/Fisica_Despliegue_Demostracion.puml) · [PNG](../05_Diagramas_UML/png/Fisica_Despliegue_Demostracion.png) · PNG regenerado
- [Fisica_Despliegue_Objetivo](../05_Diagramas_UML/fuentes/Fisica_Despliegue_Objetivo.puml) · [PNG](../05_Diagramas_UML/png/Fisica_Despliegue_Objetivo.png) · PNG regenerado

Los diagramas de participantes muestran las responsabilidades de análisis con estereotipos `boundary`, `control` y `entity`. Los diagramas de diseño mantienen firmas C# y omiten miembros puramente visuales en las clases que sirven de contexto. En CU-02.1, `Procesos_Comunicacion_CU02` cubre apertura, validación de destinatarios, persistencia y recarga. Los mensajes se numeran en el orden de aparición en la secuencia y las guardas determinan qué ramas se ejecutan.

## Correspondencia entre secuencias y comunicaciones

Hay 11 comunicaciones disponibles para 16 secuencias. Las cinco comunicaciones pendientes corresponden a CU-06, CU-07 y CU-08 y no se incluyen en el conteo de entregables. Las tres ampliaciones siguen pendientes de aprobación académica.

| Secuencia existente | Comunicación correspondiente |
| --- | --- |
| [CU01_Secuencia_Actualizar](../05_Diagramas_UML/fuentes/CU01_Secuencia_Actualizar.puml) | [CU01_Comunicacion_Actualizar](../05_Diagramas_UML/fuentes/CU01_Comunicacion_Actualizar.puml) |
| [CU01_Secuencia_Avance](../05_Diagramas_UML/fuentes/CU01_Secuencia_Avance.puml) | [CU01_Comunicacion_Avance](../05_Diagramas_UML/fuentes/CU01_Comunicacion_Avance.puml) |
| [CU01_Secuencia_ConsultaDocente](../05_Diagramas_UML/fuentes/CU01_Secuencia_ConsultaDocente.puml) | [CU01_Comunicacion_ConsultaDocente](../05_Diagramas_UML/fuentes/CU01_Comunicacion_ConsultaDocente.puml) |
| [CU01_Secuencia_Publicar](../05_Diagramas_UML/fuentes/CU01_Secuencia_Publicar.puml) | [CU01_Comunicacion_Publicar](../05_Diagramas_UML/fuentes/CU01_Comunicacion_Publicar.puml) |
| [CU02_Secuencia_Bandeja](../05_Diagramas_UML/fuentes/CU02_Secuencia_Bandeja.puml) | [CU02_Comunicacion_Bandeja](../05_Diagramas_UML/fuentes/CU02_Comunicacion_Bandeja.puml) |
| [CU02_Secuencia_Enviadas](../05_Diagramas_UML/fuentes/CU02_Secuencia_Enviadas.puml) | [CU02_Comunicacion_Enviadas](../05_Diagramas_UML/fuentes/CU02_Comunicacion_Enviadas.puml) |
| [CU02_Secuencia_Enviar](../05_Diagramas_UML/fuentes/CU02_Secuencia_Enviar.puml) | [Procesos_Comunicacion_CU02](../05_Diagramas_UML/fuentes/Procesos_Comunicacion_CU02.puml) |
| [CU03_Secuencia_Validar](../05_Diagramas_UML/fuentes/CU03_Secuencia_Validar.puml) | [CU03_Comunicacion_Validar](../05_Diagramas_UML/fuentes/CU03_Comunicacion_Validar.puml) |
| [CU04_Secuencia_Historial](../05_Diagramas_UML/fuentes/CU04_Secuencia_Historial.puml) | [CU04_Comunicacion_Historial](../05_Diagramas_UML/fuentes/CU04_Comunicacion_Historial.puml) |
| [CU04_Secuencia_Registrar](../05_Diagramas_UML/fuentes/CU04_Secuencia_Registrar.puml) | [CU04_Comunicacion_Registrar](../05_Diagramas_UML/fuentes/CU04_Comunicacion_Registrar.puml) |
| [CU05_Secuencia_Consultar](../05_Diagramas_UML/fuentes/CU05_Secuencia_Consultar.puml) | [CU05_Comunicacion_Consultar](../05_Diagramas_UML/fuentes/CU05_Comunicacion_Consultar.puml) |
| [CU06_Secuencia_Consultar](../05_Diagramas_UML/fuentes/CU06_Secuencia_Consultar.puml) | Pendiente de elaboración |
| [CU06_Secuencia_ConsultarDocente](../05_Diagramas_UML/fuentes/CU06_Secuencia_ConsultarDocente.puml) | Pendiente de elaboración |
| [CU07_Secuencia_Consultar](../05_Diagramas_UML/fuentes/CU07_Secuencia_Consultar.puml) | Pendiente de elaboración |
| [CU07_Secuencia_ConsultarDocente](../05_Diagramas_UML/fuentes/CU07_Secuencia_ConsultarDocente.puml) | Pendiente de elaboración |
| [CU08_Secuencia_Consultar](../05_Diagramas_UML/fuentes/CU08_Secuencia_Consultar.puml) | Pendiente de elaboración |

## Control de la entrega

Consultar el [informe de revisión](../05_Diagramas_UML/revision/INFORME.md) para el respaldo, alcance de la verificación, revisión visual, limitaciones y StarUML. Los resultados de ejecución de la aplicación corresponden a la verificación histórica del 28 de noviembre. Azure SQL permanece pendiente de validación e integración.
