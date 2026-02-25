namespace GenericAPIWrapper;

/// <summary>
/// Exception thrown when an HTTP API request fails with a non-success status code.
/// </summary>
public class ApiException : Exception
{
    /// <summary>Gets the HTTP status code returned by the server.</summary>
    public int StatusCode { get; }

    /// <summary>Gets the raw response body, if available.</summary>
    public string? ResponseContent { get; }

    /// <summary>
    /// Initializes a new instance of <see cref="ApiException"/>.
    /// </summary>
    /// <param name="statusCode">The HTTP status code.</param>
    /// <param name="message">A human-readable error message.</param>
    /// <param name="responseContent">The raw response body.</param>
    public ApiException(int statusCode, string message, string? responseContent = null)
        : base(message)
    {
        StatusCode = statusCode;
        ResponseContent = responseContent;
    }
}
