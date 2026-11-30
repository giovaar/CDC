# Diseño de autenticación y permisos

Fase 2 · Propuesta para RF-09, RF-10, RF-11 y RNF-02

## Identidad central y frontera de confianza

La propuesta usa una cuenta contenida individual de Azure SQL para la autenticación por contraseña y una fila `Usuario` vinculada a su identificador de principal autenticado. El motor central verifica la contraseña y custodia su material de verificación. CDC no almacena contraseñas ni hashes en sus tablas o en archivos de escritorio. Se exige que el entorno confirme la política institucional, la protección por hash seguro del mecanismo elegido y la administración de altas, bajas y restablecimientos antes de adoptarlo. La autenticación SQL podría estar deshabilitada por política. [Cuentas contenidas en Azure SQL](https://learn.microsoft.com/azure/azure-sql/database/logins-create-manage).

1. El formulario entrega las credenciales temporalmente a `ControladorSesion`. `AccesoSql` abre un canal TLS con validación de certificado usando la identidad individual. Evitar registros, persistencia y retención en memoria de la contraseña y limpiar el campo de entrada.
2. La operación de apertura de sesión resuelve el usuario desde el principal comprobado por el motor. Comprueba cuenta habilitada, rol y perfil exigido. El nombre de usuario recibido se usa para autenticar la conexión, nunca como prueba de propiedad.
3. El canal autenticado se conserva durante la sesión, con uso serializado y sin mezclar identidades. No se almacena la contraseña para reconectar. Si el canal se pierde, se limpia el contexto y se requiere autenticación. El diseño inicial usa conexión sin pooling para este canal y evita operaciones paralelas sobre él.
4. La vista habilita navegación por rol. Cada controlador toma una sesión activa. Las operaciones SQL expuestas resuelven el principal de la conexión y consultan rol, habilitación y ámbito vigentes. La cuenta final recibe ejecución solo sobre operaciones habilitadas, sin acceso directo a tablas ni privilegios de suplantación. El rol Administrativo de CDC carece de privilegios de administrador SQL.
5. Al cerrar o expirar la sesión, impedir nuevos comandos, cerrar vistas protegidas, eliminar el contexto y disponer el canal. Si existe una escritura en curso, esperar su conclusión o reconciliar su resultado antes de mostrar confirmación. El vencimiento de sesión local controla la interfaz. La revocación de acceso en base depende de deshabilitar la cuenta o retirar permisos y de verificar la habilitación en cada operación. Validar límites de inactividad, intentos fallidos y procedimiento de revocación antes de distribuir.

## Reglas de acceso

| Operación | Rol y vínculo exigido en SQL |
|---|---|
| Enviar un aviso | Docente asignado a un grupo activo que contiene al estudiante matriculado o Administrativo con permiso de emisión sobre un grupo donde está matriculado. Verificar cada destinatario dentro de la transacción. Derivar el emisor desde el principal. |
| Consultar y marcar aviso | Estudiante titular de la fila destinataria. Rechazar identificadores ajenos. Si ya está leído, conservar su fecha original. |
| Validar respuesta | Docente responsable de la evaluación a la que pertenece la respuesta. Confirmar o modificar con intención explícita. |
| Registrar y consultar hábitos | Estudiante titular. Resolver titular desde la sesión y comprobar la relación actividad–materia al registrar. |
| Gestionar materias | Administrativo con habilitación específica de catálogo. Proponer alta, cambio de nombre y desactivación lógica. Preservar referencias históricas y separar este permiso del permiso de emisión. |
| Publicar y consultar actividades o consultar historial de actividades | Usar autoría, grupo asignado o matriculado, y propiedad del historial, según el caso. Reglas y fuentes exactas sujetas a CU-01 y CU-05. |

Propuesta inicial de un rol por cuenta. El alcance administrativo de emisión por grupo, la procedencia de matrículas y asignaciones y las delegaciones quedan pendientes. Los mensajes de acceso fallido deben ser genéricos. Verificar autorización con conexiones directas de tres cuentas de prueba, IDs ajenos, cambios de ámbito durante el envío y cuentas deshabilitadas. Si la UTP requiere un proveedor distinto o un algoritmo específico de hash, revisar la decisión antes de implementar el mecanismo.
