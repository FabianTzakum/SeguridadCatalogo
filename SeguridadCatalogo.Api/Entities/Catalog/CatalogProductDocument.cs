using SeguridadCatalogo.Api.Entities.Common;

namespace SeguridadCatalogo.Api.Entities.Catalog;

public sealed class CatalogProductDocument : AuditableEntity
{
    public long CatalogProductId { get; set; }

    public CatalogProduct? Product { get; set; }

    public string Type { get; set; } = "document";

    public string Title { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
