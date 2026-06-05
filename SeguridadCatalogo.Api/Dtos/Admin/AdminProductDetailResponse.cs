namespace SeguridadCatalogo.Api.Dtos.Admin;

public sealed class AdminProductDetailResponse : AdminProductListItemResponse
{
    public long? CatalogCategoryId { get; set; }

    public long? CatalogBrandId { get; set; }

    public long? CatalogProductTypeId { get; set; }

    public string ShortName { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string Badge { get; set; } = string.Empty;

    public string ShortDescription { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string MainImageUrl { get; set; } = string.Empty;

    public int? WarrantyMonths { get; set; }

    public decimal? Price { get; set; }

    public string Currency { get; set; } = "MXN";

    public string FeaturesJson { get; set; } = "[]";

    public string ApplicationsJson { get; set; } = "[]";

    public string IncludesJson { get; set; } = "[]";

    public string QuickSpecsJson { get; set; } = "[]";

    public string TechnicalSpecsJson { get; set; } = "[]";

    public int SortOrder { get; set; }
}
