namespace SeguridadCatalogo.Api.Support.Responses;

public sealed class ApiResponse<T>
{
    public bool Success { get; init; }

    public string Message { get; init; } = string.Empty;

    public T? Data { get; init; }

    public object? Meta { get; init; }

    public static ApiResponse<T> Ok(T data, string message = "Operación realizada correctamente.", object? meta = null)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data,
            Meta = meta
        };
    }

    public static ApiResponse<T> Fail(string message, T? data = default, object? meta = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Data = data,
            Meta = meta
        };
    }
}
