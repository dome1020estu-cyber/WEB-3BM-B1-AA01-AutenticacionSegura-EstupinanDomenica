using AutenticacionSeguraWeb_AA01.Data;
using AutenticacionSeguraWeb_AA01.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace AutenticacionSeguraWeb_AA01.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IEmailService emailService)
{
    public async Task<IdentityResult> RegisterClienteAsync(RegisterViewModel model)
    {
        var email = model.Email.Trim();
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            NombreCompleto = model.NombreCompleto.Trim(),
            Activo = true
        };

        var created = await userManager.CreateAsync(user, model.Password);
        if (!created.Succeeded)
        {
            return created;
        }

        var roleAdded = await userManager.AddToRoleAsync(user, "Cliente");
        if (!roleAdded.Succeeded)
        {
            await userManager.DeleteAsync(user);
        }

        return roleAdded;
    }

    public async Task<(bool Succeeded, string ErrorMessage)> LoginAsync(LoginViewModel model)
    {
        const string genericError = "Credenciales no válidas o cuenta no disponible.";
        var user = await userManager.FindByEmailAsync(model.Email.Trim());

        if (user is null || !user.Activo)
        {
            return (false, genericError);
        }

        var result = await signInManager.PasswordSignInAsync(
            user.UserName!,
            model.Password,
            isPersistent: model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return (true, string.Empty);
        }

        if (result.IsLockedOut)
        {
            return (false, "Cuenta bloqueada temporalmente por múltiples intentos fallidos.");
        }

        return (false, genericError);
    }

    public Task LogoutAsync() => signInManager.SignOutAsync();

    public async Task SendPasswordResetAsync(string email, Func<string, string, string> linkFactory)
    {
        var user = await userManager.FindByEmailAsync(email.Trim());
        if (user is null || !user.Activo)
        {
            return;
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var resetUrl = linkFactory(user.Email!, token);

        var body = $"""
            <p>Hola {user.NombreCompleto},</p>
            <p>Solicitaste restablecer tu contraseña. Usa el siguiente enlace:</p>
            <p><a href="{resetUrl}">Restablecer contraseña</a></p>
            <p>Si no solicitaste esto, ignora este correo.</p>
            """;

        await emailService.SendEmailAsync(user.Email!, "Recuperación de contraseña", body);
    }

    public async Task<IdentityResult> ResetPasswordAsync(ResetPasswordViewModel model)
    {
        var user = await userManager.FindByEmailAsync(model.Email.Trim());
        if (user is null)
        {
            return IdentityResult.Failed(new IdentityError { Description = "No se pudo restablecer la contraseña." });
        }

        return await userManager.ResetPasswordAsync(user, model.Token, model.Password);
    }
}