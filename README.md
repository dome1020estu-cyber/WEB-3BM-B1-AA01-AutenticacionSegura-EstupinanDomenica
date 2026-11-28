# Módulo Integral de Autenticación y Seguridad — Apex MotorWorks (AA01)

**Asignatura:** Programación Web I (3BM Matutino)  
**Institución:** Instituto Superior Tecnológico Cordillera (ITSCO)  
**Estudiante:** Domenica Mishele Estupiñan Díaz  

## 1. Descripción del proyecto
Módulo independiente de identidad, autenticación y control de acceso desarrollado en **ASP.NET Core MVC (.NET 10)** con **SQL Server**, **Entity Framework Core** y **ASP.NET Core Identity** para el sistema web del taller automotriz **Apex MotorWorks**. Implementa registro de clientes, inicio y cierre de sesión con cookies seguras, recuperación de cuenta mediante correo electrónico real (SMTP), gestión de perfil y administración de roles.

## 2. Arquitectura de tres capas
El proyecto separa responsabilidades lógicas para que los controladores no concentren reglas de negocio ni consultas directas a datos:
- **Presentación (`Controllers/`, `Views/`):** Controladores MVC, vistas Razor, formularios con validación visible, protección `[Authorize]` / `[ValidateAntiForgeryToken]` y navegación según rol.
- **Negocio (`Services/`):** Servicios de autenticación y gestión de usuarios, validaciones, bloqueo por intentos fallidos, control de acceso, protección del último administrador activo y solicitud de envío de correo mediante `IEmailService`.
- **Datos (`Data/`, `DbContext`, migraciones):** Persistencia en SQL Server mediante Entity Framework Core y `IdentityDbContext`, migraciones y carga inicial (*seeding*) de roles y usuario administrador.
- **Infraestructura de correo (`IEmailService` / SMTP):** Envío real de correos de recuperación de contraseña con enlace funcional y token con vencimiento.

## 3. Requisitos e instrucciones de ejecución
1. Contar con **.NET 10 SDK**, **SQL Server** / **SQL Server Management Studio (SSMS)** y **Visual Studio 2022** o superior.
2. Clonar el repositorio y abrir la solución en Visual Studio.
3. **Base de datos:** Ejecutar el script `database_script.sql` en SQL Server (por ejemplo, sobre `.\MSSQLSERVER01` en la base `AutenticacionSeguraAA01`) o aplicar las migraciones con `Update-Database`.
4. **Configuración de correo real SMTP (User Secrets):** Por seguridad, las credenciales no se incluyen en el repositorio ni en `appsettings.json`. Configúralas localmente ejecutando:
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "EmailSettings:SmtpServer" "smtp.gmail.com"
   dotnet user-secrets set "EmailSettings:Port" "587"
   dotnet user-secrets set "EmailSettings:SenderEmail" "tu_correo@gmail.com"
   dotnet user-secrets set "EmailSettings:SenderName" "Apex MotorWorks"
   dotnet user-secrets set "EmailSettings:Password" "TU_CLAVE_DE_APLICACION"
Ejecutar la aplicación desde Visual Studio (https / localhost). Al iniciar, se aseguran los roles Cliente y Administrador junto con la cuenta administrativa inicial.

4. Usuarios ficticios de prueba
Administrador inicial (seeding):

Correo: admin@taller.local

Rol: Administrador (protegido para evitar deshabilitar o quitar privilegios al último administrador activo).

Cliente de prueba:

Registro público: Registrar desde /Auth/Register con cualquier correo real válido y contraseña que cumpla la política (se asigna automáticamente el rol Cliente).

5. Consideraciones técnicas y de seguridad
Gestión de contraseñas: Se utiliza el PasswordHasher nativo de ASP.NET Core Identity (PBKDF2 con sal e iteraciones), sin almacenamiento en texto plano, cifrado reversible ni hashes directos sin sal.

Cookies de sesión vs. Cookies persistentes ("Recordarme"):

Cuando el usuario no marca "Recordarme", se emite una cookie de sesión asociada al ciclo de vida del navegador (aunque el comportamiento al cerrarlo por completo puede variar según la restauración de sesiones de cada navegador).

Cuando el usuario sí marca "Recordarme", se genera una cookie persistente con la vigencia configurada, protegida con banderas HttpOnly, Secure y SameSite, e invalidándose de inmediato al cerrar sesión.

Las ventanas de incógnito mantienen un contenedor aislado de cookies y no heredan la sesión del navegador normal.

Desarrollo local (localhost) vs. Despliegue público: En entorno local, los enlaces de recuperación apuntan a localhost, por lo que únicamente funcionan en el equipo donde corre la aplicación. En producción debe configurarse un dominio público con certificado HTTPS válido y gestionar los secretos SMTP mediante variables de entorno en el servidor.
