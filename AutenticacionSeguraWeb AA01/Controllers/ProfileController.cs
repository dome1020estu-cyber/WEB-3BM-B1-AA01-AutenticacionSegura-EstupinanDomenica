using System.Security.Claims;
using AutenticacionSeguraWeb_AA01.Services;
using AutenticacionSeguraWeb_AA01.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutenticacionSeguraWeb_AA01.Controllers;

[Authorize]
public class ProfileController(AccountService accountService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var user = await accountService.GetUserAsync(userId);
        if (user is null)
        {
            return NotFound();
        }

        return View(user);
    }

    [HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var result = await accountService.ChangePasswordAsync(userId, model);
        if (result.Succeeded)
        {
            TempData["StatusMessage"] = "Tu contraseña se cambió correctamente.";
            return RedirectToAction(nameof(Index));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }
}