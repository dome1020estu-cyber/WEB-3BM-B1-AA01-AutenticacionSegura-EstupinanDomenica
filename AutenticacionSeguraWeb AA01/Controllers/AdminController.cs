using AutenticacionSeguraWeb_AA01.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutenticacionSeguraWeb_AA01.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminController(AdminUserService adminUserService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Users()
    {
        var users = await adminUserService.GetUsersAsync();
        return View(users);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string userId, string newRole)
    {
        var (ok, message) = await adminUserService.UpdateRoleAsync(userId, newRole);
        TempData[ok ? "StatusMessage" : "ErrorMessage"] = message;
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(string userId, bool activo)
    {
        var (ok, message) = await adminUserService.SetActiveAsync(userId, activo);
        TempData[ok ? "StatusMessage" : "ErrorMessage"] = message;
        return RedirectToAction(nameof(Users));
    }
}