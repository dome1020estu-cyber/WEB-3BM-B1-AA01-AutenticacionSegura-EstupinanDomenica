using Microsoft.AspNetCore.Identity;

namespace AutenticacionSeguraWeb_AA01.Data;

public class ApplicationUser : IdentityUser
{
    public string NombreCompleto { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}