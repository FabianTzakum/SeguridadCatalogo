using SeguridadCatalogo.Api.Entities.Common;

namespace SeguridadCatalogo.Api.Entities.Settings;

public sealed class SiteSetting : AuditableEntity
{
    public string Group { get; set; } = string.Empty;

    public string Key { get; set; } = string.Empty;

    public string Type { get; set; } = "string";

    public string? Value { get; set; }

    public string? Label { get; set; }

    public string? Description { get; set; }

    public bool IsPublic { get; set; } = true;

    public int SortOrder { get; set; }
}
