using SeguridadCatalogo.Api.Entities.Common;

namespace SeguridadCatalogo.Api.Entities.Catalog;

public sealed class CatalogProductType : AuditableEntity
{
    public long CatalogCategoryId { get; set; }

    public CatalogCategory? Category { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<CatalogProduct> Products { get; set; } = [];
}
