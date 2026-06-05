namespace SeguridadCatalogo.Api.Dtos.Catalog;

public sealed class CatalogFiltersResponse
{
    public IReadOnlyCollection<CategoryFilterResponse> Categories { get; init; } = Array.Empty<CategoryFilterResponse>();

    public IReadOnlyCollection<BrandFilterResponse> Brands { get; init; } = Array.Empty<BrandFilterResponse>();

    public IReadOnlyCollection<TypeFilterResponse> Types { get; init; } = Array.Empty<TypeFilterResponse>();
}

public sealed class CategoryFilterResponse
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Slug { get; init; } = string.Empty;

    public string Icon { get; init; } = "package";

    public int ProductsCount { get; init; }
}

public sealed class BrandFilterResponse
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Slug { get; init; } = string.Empty;

    public string Logo { get; init; } = string.Empty;

    public int ProductsCount { get; init; }
}

public sealed class TypeFilterResponse
{
    public string Id { get; init; } = string.Empty;

    public string Label { get; init; } = string.Empty;

    public string Value { get; init; } = string.Empty;
}
