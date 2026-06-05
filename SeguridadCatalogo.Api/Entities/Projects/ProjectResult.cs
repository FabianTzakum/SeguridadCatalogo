using SeguridadCatalogo.Api.Entities.Common;

namespace SeguridadCatalogo.Api.Entities.Projects;

public sealed class ProjectResult : AuditableEntity
{
    public long ProjectId { get; set; }

    public Project? Project { get; set; }

    public string Value { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
