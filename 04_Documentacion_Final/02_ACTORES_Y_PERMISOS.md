# Actores y permisos de CDC

**Versión:** Consolidación para entrega final · 29 de noviembre de 2026  
**Solución oficial:** `07_Aplicacion_CDC/CDC.sln`

---

## 1. Actores activos

| Actor | Descripción | Alcance en la entrega |
|---|---|---|
| **Estudiante** | Usuario matriculado en grupos de la UTP. | Activo. Consulta actividades, avisos, historial, hábitos, calendario y estadísticas. Actualiza su seguimiento individual. |
| **Docente** | Usuario con grupos asignados. | Activo. Publica y actualiza actividades, envía avisos a estudiantes de sus grupos, valida respuestas de evaluaciones propias y consulta sus grupos. |

## 2. Actor retirado del alcance activo

| Actor | Descripción | Estado |
|---|---|---|
| Administrativo | Emisor institucional y gestor de catálogo. | **Retirado del alcance activo** por indicación docente (D-39). El valor `Rol.Administrativo` se conserva en el enumerador `Rol` y en la restricción `CK_Usuario_Rol` solo para compatibilidad con datos históricos. Ni la interfaz ni los controladores lo usan. |

## 3. Descripción de actores

### 3.1 Estudiante

- Pertenece a uno o más grupos mediante matrícula.
- Consulta actividades académicas de sus grupos y cambia su estado de seguimiento (Pendiente, En progreso, Completada).
- Recibe avisos académicos en su bandeja y puede marcarlos como leídos.
- Registra sesiones de estudio asociadas a materias y actividades opcionales.
- Consulta su historial académico combinando actividades, hábitos y evaluaciones calificadas.
- Puede consultar materias matriculadas, calendario académico y estadísticas de estudio (ampliaciones CU-06 a CU-08).

### 3.2 Docente

- Tiene grupos asignados para una o más materias.
- Publica y actualiza actividades académicas en sus grupos.
- Visualiza el avance individual de cada estudiante en sus actividades.
- Envía avisos académicos únicamente a estudiantes matriculados en sus grupos.
- Consulta los avisos que ha enviado.
- Revisa y califica manualmente las respuestas de evaluaciones asignadas a él.
- Puede consultar materias asignadas y calendario académico (ampliaciones CU-06 y CU-07).

## 4. Matriz de permisos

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

## 5. Reglas de control de acceso

1. **Rol activo:** solo `Rol.Estudiante` y `Rol.Docente` pueden iniciar sesión. `Rol.Administrativo` se rechaza.
2. **Ámbito académico:** el estudiante solo accede a grupos donde está matriculado; el docente solo accede a grupos que tiene asignados.
3. **Propiedad:** un docente solo modifica actividades y evaluaciones propias; un estudiante solo lee avisos dirigidos a él y solo registra hábitos propios.
4. **Emisor registrado:** cada aviso nuevo se asocia al `IdUsuario` del docente que lo envía.
5. **Verificación doble:** la vista filtra el menú por rol y el controlador vuelve a verificar rol y ámbito en cada operación.

## 6. Referencias

- `DECISIONES.md` (D-21, D-26, D-39)
- `04_Documentacion_Final/01_DOCUMENTO_VISION.md`
- `04_Documentacion_Final/14_INVENTARIO_TECNICO.md`
