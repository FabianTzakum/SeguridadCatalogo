using System.Text.Json;
using SeguridadCatalogo.Api.Dtos.Catalog;

namespace SeguridadCatalogo.Api.Support.Json;

public static class CatalogJsonReader
{
    public static IReadOnlyCollection<string> ReadStringArray(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return Array.Empty<string>();
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            if (root.ValueKind != JsonValueKind.Array)
            {
                return Array.Empty<string>();
            }

            return root
                .EnumerateArray()
                .Select(ReadStringValue)
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .ToList();
        }
        catch
        {
            return Array.Empty<string>();
        }
    }

    public static IReadOnlyCollection<ProductSpecResponse> ReadSpecs(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return Array.Empty<ProductSpecResponse>();
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            if (root.ValueKind == JsonValueKind.Object)
            {
                return root
                    .EnumerateObject()
                    .Select((property, index) => new ProductSpecResponse
                    {
                        Id = index + 1,
                        Label = property.Name,
                        Value = ReadStringValue(property.Value),
                        Group = "General"
                    })
                    .Where(item => !string.IsNullOrWhiteSpace(item.Label))
                    .ToList();
            }

            if (root.ValueKind != JsonValueKind.Array)
            {
                return Array.Empty<ProductSpecResponse>();
            }

            return root
                .EnumerateArray()
                .Select((item, index) => ReadSpec(item, index + 1))
                .Where(item => !string.IsNullOrWhiteSpace(item.Label))
                .ToList();
        }
        catch
        {
            return Array.Empty<ProductSpecResponse>();
        }
    }

    private static ProductSpecResponse ReadSpec(JsonElement element, int index)
    {
        if (element.ValueKind == JsonValueKind.String)
        {
            return new ProductSpecResponse
            {
                Id = index,
                Label = element.GetString() ?? "",
                Value = "",
                Group = "General"
            };
        }

        if (element.ValueKind != JsonValueKind.Object)
        {
            return new ProductSpecResponse
            {
                Id = index
            };
        }

        return new ProductSpecResponse
        {
            Id = index,
            Label =
                ReadProperty(element, "label") ??
                ReadProperty(element, "name") ??
                ReadProperty(element, "title") ??
                ReadProperty(element, "key") ??
                "",
            Value =
                ReadProperty(element, "value") ??
                ReadProperty(element, "text") ??
                ReadProperty(element, "description") ??
                "",
            Group =
                ReadProperty(element, "group") ??
                ReadProperty(element, "section") ??
                "General"
        };
    }

    private static string ReadStringValue(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.String => element.GetString() ?? "",
            JsonValueKind.Number => element.ToString(),
            JsonValueKind.True => "Sí",
            JsonValueKind.False => "No",
            JsonValueKind.Object =>
                ReadProperty(element, "text") ??
                ReadProperty(element, "label") ??
                ReadProperty(element, "title") ??
                ReadProperty(element, "name") ??
                "",
            _ => ""
        };
    }

    private static string? ReadProperty(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            return null;
        }

        return ReadStringValue(property);
    }
}
