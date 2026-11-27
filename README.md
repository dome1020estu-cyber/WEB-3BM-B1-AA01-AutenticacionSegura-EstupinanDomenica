# Portal de Autenticación y Gestión de Roles — Apex MotorWorks (AA01)

Aplicación web desarrollada en **ASP.NET Core MVC (.NET 10)** con **Entity Framework Core**, **ASP.NET Core Identity** y **SQL Server**, orientada a la gestión segura de acceso de clientes y administración de usuarios para el taller automotriz **Apex MotorWorks**.

## Funcionalidades principales
- **Registro e inicio de sesión:** Validación de credenciales, asignación automática del rol `Cliente` y bloqueo temporal ante múltiples intentos fallidos.
- **Control de acceso basado en roles (RBAC):** Rutas protegidas para `Cliente` y panel exclusivo para `Administrador`.
- **Gestión de usuarios (Administrador):** Cambio de roles (`Cliente` / `Administrador`), habilitación/deshabilitación de cuentas y protección para evitar desactivar o degradar al último administrador activo.
- **Perfil y recuperación de contraseña:** Cambio de contraseña autenticado manteniendo la sesión activa y recuperación por correo electrónico real vía SMTP mediante tokens de un solo uso.

## Requisitos previos
- .NET 10 SDK
- SQL Server / SQL Server Management Studio (SSMS)
- Visual Studio 2022 o superior

## Configuración y ejecución
1. **Base de datos:** Ejecuta el archivo `database_script.sql` incluido en la raíz del repositorio sobre tu instancia de SQL Server (por ejemplo, `.\MSSQLSERVER01` en la base `AutenticacionSeguraAA01`) o aplica las migraciones con `Update-Database`.
2. **Secretos de correo (SMTP):** Configura las credenciales localmente mediante User Secrets sin exponer contraseñas en el código:
   ```bash
   dotnet user-secrets set "EmailSettings:SmtpServer" "smtp.gmail.com"
   dotnet user-secrets set "EmailSettings:Port" "587"
   dotnet user-secrets set "EmailSettings:SenderEmail" "tu_correo@gmail.com"
   dotnet user-secrets set "EmailSettings:SenderName" "Apex MotorWorks"
   dotnet user-secrets set "EmailSettings:Password" "TU_APP_PASSWORD_AQUI"
