using SeguridadCatalogo.Api.Entities.Common;

namespace SeguridadCatalogo.Api.Entities.Projects;

public sealed class ProjectCategory : AuditableEntity
{
    public string Name { get; set; } = string.Empty;

    public string? DesktopLabel { get; set; }

    public string Slug { get; set; } = string.Empty;

    public string? Icon { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Project> Projects { get; set; } = [];
}
