using SeguridadCatalogo.Api.Entities.Common;

namespace SeguridadCatalogo.Api.Entities.Communication;

public sealed class ContactRequest : AuditableEntity
{
    public string Name { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Type { get; set; }

    public string? TypeLabel { get; set; }

    public string Message { get; set; } = string.Empty;

    public string Status { get; set; } = "new";

    public string Source { get; set; } = "contact_page";

    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public DateTime? ReadAt { get; set; }

    public DateTime? AnsweredAt { get; set; }

    public string? MetadataJson { get; set; }
}
