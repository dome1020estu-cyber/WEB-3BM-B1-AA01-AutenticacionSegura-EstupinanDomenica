using AutenticacionSeguraWeb_AA01.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AutenticacionSeguraWeb_AA01.Services;

public record UserAdminItem(
    string Id,
    string NombreCompleto,
    string Email,
    bool Activo,
    string RolActual);

public class AdminUserService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager)
{
    public async Task<List<UserAdminItem>> GetUsersAsync()
    {
        var users = await userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var list = new List<UserAdminItem>();

        foreach (var u in users)
        {
            var roles = await userManager.GetRolesAsync(u);
            list.Add(new UserAdminItem(
                u.Id,
                u.NombreCompleto,
                u.Email ?? string.Empty,
                u.Activo,
                roles.FirstOrDefault() ?? "Cliente"));
        }

        return list;
    }

    public async Task<(bool Ok, string Message)> UpdateRoleAsync(string userId, string newRole)
    {
        if (newRole is not ("Cliente" or "Administrador"))
        {
            return (false, "Rol no permitido.");
        }

        if (!await roleManager.RoleExistsAsync(newRole))
        {
            return (false, "El rol no existe.");
        }

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return (false, "Usuario no encontrado.");
        }

        var currentRoles = await userManager.GetRolesAsync(user);
        if (currentRoles.Contains("Administrador") && newRole != "Administrador" && user.Activo)
        {
            if (await IsLastActiveAdminAsync(user.Id))
            {
                return (false, "No se puede quitar el rol al último administrador activo.");
            }
        }

        if (currentRoles.Count > 0)
        {
            var removeResult = await userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
            {
                return (false, "No se pudieron actualizar los roles anteriores.");
            }
        }

        var addResult = await userManager.AddToRoleAsync(user, newRole);
        return addResult.Succeeded
            ? (true, "Rol actualizado correctamente.")
            : (false, "No se pudo asignar el nuevo rol.");
    }

    public async Task<(bool Ok, string Message)> SetActiveAsync(string userId, bool activo)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return (false, "Usuario no encontrado.");
        }

        if (!activo && user.Activo && await userManager.IsInRoleAsync(user, "Administrador"))
        {
            if (await IsLastActiveAdminAsync(user.Id))
            {
                return (false, "No se puede deshabilitar al último administrador activo.");
            }
        }

        user.Activo = activo;
        if (activo)
        {
            user.LockoutEnd = null;
            user.AccessFailedCount = 0;
        }

        var result = await userManager.UpdateAsync(user);
        return result.Succeeded
            ? (true, activo ? "Cuenta habilitada." : "Cuenta deshabilitada.")
            : (false, "No se pudo actualizar el estado de la cuenta.");
    }

    private async Task<bool> IsLastActiveAdminAsync(string candidateUserId)
    {
        var admins = await userManager.GetUsersInRoleAsync("Administrador");
        var activeOtherAdmins = admins.Count(a => a.Id != candidateUserId && a.Activo);
        return activeOtherAdmins == 0;
    }
}