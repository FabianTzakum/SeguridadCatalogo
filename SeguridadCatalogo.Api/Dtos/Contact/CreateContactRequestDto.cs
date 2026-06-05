using System.ComponentModel.DataAnnotations;

namespace SeguridadCatalogo.Api.Dtos.Contact;

public sealed class CreateContactRequestDto
{
    [Required]
    [MaxLength(160)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(180)]
    public string Email { get; init; } = string.Empty;

    [MaxLength(40)]
    public string Phone { get; init; } = string.Empty;

    [MaxLength(180)]
    public string Company { get; init; } = string.Empty;

    [MaxLength(200)]
    public string Subject { get; init; } = string.Empty;

    [MaxLength(120)]
    public string ServiceType { get; init; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Message { get; init; } = string.Empty;

    [MaxLength(80)]
    public string Source { get; init; } = "website";
}
