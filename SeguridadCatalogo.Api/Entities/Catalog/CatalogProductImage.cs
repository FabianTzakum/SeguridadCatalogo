using SeguridadCatalogo.Api.Entities.Common;

namespace SeguridadCatalogo.Api.Entities.Catalog;

public sealed class CatalogProductImage : AuditableEntity
{
    public long CatalogProductId { get; set; }

    public CatalogProduct? Product { get; set; }

    public string Url { get; set; } = string.Empty;

    public string? Alt { get; set; }

    public string Role { get; set; } = "gallery";

    public int SortOrder { get; set; }
}
