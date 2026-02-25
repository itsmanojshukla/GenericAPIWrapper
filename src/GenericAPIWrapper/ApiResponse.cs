namespace GenericAPIWrapper;

/// <summary>
/// Represents the result of an HTTP API call, including status, data, and error information.
/// </summary>
/// <typeparam name="T">The type of the deserialized response body.</typeparam>
public class ApiResponse<T>
{
    /// <summary>Gets the HTTP status code of the response.</summary>
    public int StatusCode { get; init; }

    /// <summary>Gets a value indicating whether the request succeeded (2xx status code).</summary>
    public bool IsSuccess { get; init; }

    /// <summary>Gets the deserialized response body, or <c>default</c> if the request failed.</summary>
    public T? Data { get; init; }

    /// <summary>Gets the raw response body as a string.</summary>
    public string? RawContent { get; init; }

    /// <summary>Gets an error message when <see cref="IsSuccess"/> is <c>false</c>.</summary>
    public string? ErrorMessage { get; init; }
}
