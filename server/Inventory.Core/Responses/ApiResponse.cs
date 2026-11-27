namespace Inventory.Core.Responses;

public sealed class ApiResponse<T>
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }
    public IReadOnlyCollection<string> Errors { get; init; } = Array.Empty<string>();
    public int StatusCode { get; init; }

    public static ApiResponse<T> Ok(T data, string message = "Request completed successfully.", int statusCode = 200) =>
        new()
        {
            Success = true,
            Message = message,
            Data = data,
            StatusCode = statusCode
        };

    public static ApiResponse<T> Failure(string message, IReadOnlyCollection<string>? errors = null, int statusCode = 400) =>
        new()
        {
            Success = false,
            Message = message,
            Errors = errors ?? Array.Empty<string>(),
            StatusCode = statusCode
        };
}
