namespace SeguridadCatalogo.Api.Dtos.Catalog;

public sealed class ProductDetailResponse : ProductSummaryResponse
{
    public string Content { get; set; } = string.Empty;

    public string TechnicalDescription { get; set; } = string.Empty;

    public IReadOnlyCollection<ProductImageResponse> Gallery { get; set; } = Array.Empty<ProductImageResponse>();

    public IReadOnlyCollection<ProductImageResponse> Images { get; set; } = Array.Empty<ProductImageResponse>();

    public IReadOnlyCollection<ProductSpecResponse> Specs { get; set; } = Array.Empty<ProductSpecResponse>();

    public IReadOnlyCollection<ProductDocumentResponse> Documents { get; set; } = Array.Empty<ProductDocumentResponse>();

    public IReadOnlyCollection<ProductSummaryResponse> RelatedProducts { get; set; } = Array.Empty<ProductSummaryResponse>();

    public IReadOnlyCollection<string> IncludedItems { get; set; } = Array.Empty<string>();

    public IReadOnlyCollection<string> Highlights { get; set; } = Array.Empty<string>();
}

public sealed class ProductImageResponse
{
    public int Id { get; set; }

    public string Url { get; set; } = string.Empty;

    public string Image { get; set; } = string.Empty;

    public string Alt { get; set; } = string.Empty;

    public bool IsMain { get; set; }

    public int SortOrder { get; set; }
}

public sealed class ProductSpecResponse
{
    public int Id { get; set; }

    public string Label { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;

    public string Group { get; set; } = string.Empty;
}

public sealed class ProductDocumentResponse
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string Size { get; set; } = string.Empty;
}
