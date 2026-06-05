using SeguridadCatalogo.Api.Entities.Common;

namespace SeguridadCatalogo.Api.Entities.Communication;

public sealed class Testimonial : SoftDeleteEntity
{
    public string CustomerName { get; set; } = string.Empty;

    public string? CustomerRole { get; set; }

    public string? Company { get; set; }

    public string? Location { get; set; }

    public string? Email { get; set; }

    public string? AvatarUrl { get; set; }

    public byte Rating { get; set; } = 5;

    public string Comment { get; set; } = string.Empty;

    public string? SourcePage { get; set; }

    public string Status { get; set; } = "new";

    public bool IsFeatured { get; set; }

    public bool IsPublic { get; set; }

    public int SortOrder { get; set; }

    public DateTime? PublishedAt { get; set; }
}
