# Plan de sustentación de CDC

**Asignatura:** Ingeniería de Software II  
**Integrantes:** Giovanny Arpaia, David Delgado, Vicente Cen, Luis Chung y Frida Leis  
**Profesora:** Gloria Bennett  
**Universidad:** Universidad Tecnológica de Panamá  
**Duración objetivo:** 13 minutos

## Objetivo

Presentar una solución académica construida con C#, Windows Forms, MVC y persistencia configurable, explicar su diseño UML y demostrar los cinco casos de uso originales. Las explicaciones técnicas marcadas como provisionales dependerán del código definitivo disponible al ensayar.

## Orden de exposición

| Minutos | Integrante | Contenido |
|---|---|---|
| 0:00-1:30 | Giovanny Arpaia | Propósito de CDC, problema académico abordado, dos actores activos y alcance de la entrega. Presentar el diagrama general de casos de uso. |
| 1:30-3:30 | David Delgado | Separación MVC y vista 4+1. Mostrar `Logica_Paquetes`, `Logica_Modelo` y `Desarrollo_Componentes`. Explicar vista, controlador, modelo y datos sin atribuir detalles pendientes al código definitivo. |
| 3:30-6:30 | Vicente Cen | Explicar el modelado de análisis y diseño. Priorizar participantes, clases de diseño, secuencia y comunicación de CU-02. Mostrar correspondencia entre mensajes y operaciones. |
| 6:30-9:30 | Luis Chung | Presentar persistencia, despliegues, autenticación y permisos provisionales. Explicar Memoria y LocalDB como modos demostrables y Azure SQL como integración pendiente. |
| 9:30-12:15 | Frida Leis | Conducir o comentar la demostración funcional de CU-01 a CU-05 y los escenarios válidos e inválidos. |
| 12:15-13:00 | Todos | Matriz de trazabilidad, pruebas verificadas únicamente con el estado disponible al momento y cierre. Cada integrante entrega una frase breve sobre su responsabilidad. |

## Distribución equilibrada

- **Giovanny Arpaia:** visión, alcance, actores y apertura.
- **David Delgado:** MVC, paquetes y organización técnica.
- **Vicente Cen:** UML de clases, participantes, secuencia y comunicación.
- **Luis Chung:** datos, persistencia, despliegue, autenticación y permisos.
- **Frida Leis:** demostración funcional, casos válidos e inválidos y cierre.

Cada exposición principal debe ocupar aproximadamente dos minutos antes de la demostración. Las transiciones deben nombrar al siguiente integrante y el diagrama que se mostrará.

## Regla para el video de 10 a 15 minutos

- Objetivo: 13 minutos.
- Mínimo aceptable: 11 minutos.
- Máximo: 14:30 minutos.
- Reservar 2:30 minutos como margen para conexiones, fallos o preguntas.
- No exceder 4 minutos de demostración de solo interfaz: la defensa debe priorizar explicación gráfica y trazabilidad.

## Prioridad visual

1. `CU_General.png`
2. `Logica_Paquetes.png`
3. `Logica_Modelo.png`
4. `CU02_Participantes.png`
5. `CU02_Diseno_A.png` y `CU02_Diseno_B.png`
6. `CU02_Secuencia_Enviar.png`
7. `Procesos_Comunicacion_CU02.png`
8. `Desarrollo_Componentes.png`
9. `Fisica_Despliegue_Demostracion.png`
10. `Fisica_Despliegue_Objetivo.png`

Las imágenes de CU-06 a CU-08 deben presentarse solo como ampliaciones propuestas, no como requisitos centrales. Las explicaciones sobre autenticación real deben marcarse como provisionales hasta cotejar los diagramas corregidos con el código definitivo.

## Guion de apertura

«Campus Digital Companion integra información académica para estudiantes y docentes mediante una aplicación Windows Forms. El sistema tiene dos actores activos y separa presentación, controladores, modelo y persistencia. La defensa mostrará primero la estructura lógica y el modelado de casos centrales, y después verificará los resultados en la aplicación.»

## Guion de cierre

«CDC mantiene reglas de rol y ámbito, ofrece persistencia configurable y no incorpora inteligencia artificial ni funciones administrativas activas. La matriz de trazabilidad relaciona requisitos, casos de uso, clases, pruebas y diagramas. Las funciones ampliadas y la integración Azure se presentan con su estado real de aprobación o verificación.»

## Preparación

- Ensayar en la secuencia de integrantes.
- Mantener un archivo de respaldo con 54 PNG para cambiar imágenes sin entrar al diseñador.
- Revisar nombres de archivos y rutas antes de grabar.
- Confirmar que no se muestran datos personales reales ni cadenas de conexión.
- Usar una cuenta ficticia o modo de demostración autorizado.
