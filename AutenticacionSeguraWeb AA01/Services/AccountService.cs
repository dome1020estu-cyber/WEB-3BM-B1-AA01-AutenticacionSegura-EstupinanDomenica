using AutenticacionSeguraWeb_AA01.Data;
using AutenticacionSeguraWeb_AA01.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace AutenticacionSeguraWeb_AA01.Services;

public class AccountService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager)
{
    public Task<ApplicationUser?> GetUserAsync(string userId) =>
        userManager.FindByIdAsync(userId);

    public async Task<IdentityResult> ChangePasswordAsync(string userId, ChangePasswordViewModel model)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return IdentityResult.Failed(new IdentityError { Description = "Usuario no encontrado." });
        }

        var result = await userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (result.Succeeded)
        {
            await signInManager.RefreshSignInAsync(user);
        }

        return result;
    }
}