using SeguridadCatalogo.Api.Entities.Common;

namespace SeguridadCatalogo.Api.Entities.Users;

public sealed class AppUser : AuditableEntity
{
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTime? EmailVerifiedAt { get; set; }

    public string Password { get; set; } = string.Empty;

    public bool IsAdmin { get; set; }

    public string? RememberToken { get; set; }
}
