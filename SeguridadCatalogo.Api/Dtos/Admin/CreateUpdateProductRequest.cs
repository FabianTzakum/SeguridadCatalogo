using System.ComponentModel.DataAnnotations;

namespace SeguridadCatalogo.Api.Dtos.Admin;

public sealed class CreateUpdateProductRequest
{
    public long? CatalogCategoryId { get; set; }

    public long? CatalogBrandId { get; set; }

    public long? CatalogProductTypeId { get; set; }

    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(255)]
    public string ShortName { get; set; } = string.Empty;

    [MaxLength(255)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(255)]
    public string Sku { get; set; } = string.Empty;

    [MaxLength(255)]
    public string Model { get; set; } = string.Empty;

    [MaxLength(255)]
    public string Badge { get; set; } = string.Empty;

    public string ShortDescription { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [MaxLength(500)]
    public string MainImageUrl { get; set; } = string.Empty;

    public int? WarrantyMonths { get; set; }

    public decimal? Price { get; set; }

    [MaxLength(8)]
    public string Currency { get; set; } = "MXN";

    public int StockQuantity { get; set; }

    [MaxLength(255)]
    public string StockStatus { get; set; } = "in_stock";

    public bool IsFeatured { get; set; }

    public bool IsActive { get; set; } = true;

    public int SortOrder { get; set; }

    public string FeaturesJson { get; set; } = "[]";

    public string ApplicationsJson { get; set; } = "[]";

    public string IncludesJson { get; set; } = "[]";

    public string QuickSpecsJson { get; set; } = "[]";

    public string TechnicalSpecsJson { get; set; } = "[]";
}
