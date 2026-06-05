using SeguridadCatalogo.Api.Entities.Common;

namespace SeguridadCatalogo.Api.Entities.Catalog;

public sealed class CatalogProductSection : AuditableEntity
{
    public long CatalogProductId { get; set; }

    public CatalogProduct? Product { get; set; }

    public string Key { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Type { get; set; } = "rich_text";

    public string? PayloadJson { get; set; }

    public int SortOrder { get; set; }
}
