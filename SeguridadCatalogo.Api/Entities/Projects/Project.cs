using SeguridadCatalogo.Api.Entities.Common;

namespace SeguridadCatalogo.Api.Entities.Projects;

public sealed class Project : SoftDeleteEntity
{
    public long? ProjectCategoryId { get; set; }

    public ProjectCategory? Category { get; set; }

    public long? ClientId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? DesktopTitle { get; set; }

    public string Slug { get; set; } = string.Empty;

    public string? Badge { get; set; }

    public string? ImageUrl { get; set; }

    public string? Text { get; set; }

    public string? DesktopText { get; set; }

    public string? ClientName { get; set; }

    public string? Location { get; set; }

    public string? ServiceType { get; set; }

    public string? MetadataJson { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsActive { get; set; } = true;

    public int SortOrder { get; set; }

    public ICollection<ProjectResult> Results { get; set; } = [];

    public ICollection<ProjectSpec> Specs { get; set; } = [];
}
