using SeguridadCatalogo.Api.Entities.Common;

namespace SeguridadCatalogo.Api.Entities.Projects;

public sealed class ProjectSpec : AuditableEntity
{
    public long ProjectId { get; set; }

    public Project? Project { get; set; }

    public string? Icon { get; set; }

    public string Label { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
