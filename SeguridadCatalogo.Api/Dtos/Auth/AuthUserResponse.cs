namespace SeguridadCatalogo.Api.Dtos.Auth;

public sealed class AuthUserResponse
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public bool IsAdmin { get; set; }
}
