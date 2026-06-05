using SeguridadCatalogo.Api.Entities.Common;

namespace SeguridadCatalogo.Api.Entities.Catalog;

public sealed class CatalogProduct : SoftDeleteEntity
{
    public long? CatalogCategoryId { get; set; }

    public CatalogCategory? Category { get; set; }

    public long? CatalogProductTypeId { get; set; }

    public CatalogProductType? ProductType { get; set; }

    public long? CatalogBrandId { get; set; }

    public CatalogBrand? Brand { get; set; }

    public string? ExternalId { get; set; }

    public string? Sku { get; set; }

    public string? SatKey { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? ShortName { get; set; }

    public string Slug { get; set; } = string.Empty;

    public string? Model { get; set; }

    public string? Badge { get; set; }

    public string? Status { get; set; }

    public string? ShortDescription { get; set; }

    public string? Description { get; set; }

    public string? MainImageUrl { get; set; }

    public int? WarrantyMonths { get; set; }

    public decimal? Price { get; set; }

    public string Currency { get; set; } = "MXN";

    public int StockQuantity { get; set; }

    public string StockStatus { get; set; } = "not_tracked";

    public string? SpecsJson { get; set; }

    public string? DescriptionBlocksJson { get; set; }

    public string? FeaturesJson { get; set; }

    public string? IncludesJson { get; set; }

    public string? TechnicalSpecsJson { get; set; }

    public string? QuickSpecsJson { get; set; }

    public string? ApplicationsJson { get; set; }

    public string? SupportJson { get; set; }

    public string? SourceUrl { get; set; }

    public string? MetadataJson { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsActive { get; set; } = true;

    public int SortOrder { get; set; }

    public ICollection<CatalogProductImage> Images { get; set; } = [];

    public ICollection<CatalogProductDocument> Documents { get; set; } = [];

    public ICollection<CatalogProductSection> Sections { get; set; } = [];
}
