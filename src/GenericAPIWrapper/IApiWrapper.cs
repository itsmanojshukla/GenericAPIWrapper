namespace GenericAPIWrapper;

/// <summary>
/// Defines a generic HTTP API wrapper that supports common HTTP verbs.
/// </summary>
public interface IApiWrapper
{
    /// <summary>Sends an HTTP GET request and deserializes the response.</summary>
    /// <typeparam name="TResponse">Expected response body type.</typeparam>
    /// <param name="path">Relative or absolute URI path.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    Task<ApiResponse<TResponse>> GetAsync<TResponse>(string path, CancellationToken cancellationToken = default);

    /// <summary>Sends an HTTP POST request with a JSON body and deserializes the response.</summary>
    /// <typeparam name="TRequest">Request body type.</typeparam>
    /// <typeparam name="TResponse">Expected response body type.</typeparam>
    /// <param name="path">Relative or absolute URI path.</param>
    /// <param name="body">The object to serialize as the request body.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken cancellationToken = default);

    /// <summary>Sends an HTTP PUT request with a JSON body and deserializes the response.</summary>
    /// <typeparam name="TRequest">Request body type.</typeparam>
    /// <typeparam name="TResponse">Expected response body type.</typeparam>
    /// <param name="path">Relative or absolute URI path.</param>
    /// <param name="body">The object to serialize as the request body.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    Task<ApiResponse<TResponse>> PutAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken cancellationToken = default);

    /// <summary>Sends an HTTP PATCH request with a JSON body and deserializes the response.</summary>
    /// <typeparam name="TRequest">Request body type.</typeparam>
    /// <typeparam name="TResponse">Expected response body type.</typeparam>
    /// <param name="path">Relative or absolute URI path.</param>
    /// <param name="body">The object to serialize as the request body.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    Task<ApiResponse<TResponse>> PatchAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken cancellationToken = default);

    /// <summary>Sends an HTTP DELETE request and deserializes the response.</summary>
    /// <typeparam name="TResponse">Expected response body type.</typeparam>
    /// <param name="path">Relative or absolute URI path.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    Task<ApiResponse<TResponse>> DeleteAsync<TResponse>(string path, CancellationToken cancellationToken = default);

    /// <summary>Adds a persistent header sent with every subsequent request.</summary>
    /// <param name="name">Header name.</param>
    /// <param name="value">Header value.</param>
    void AddDefaultHeader(string name, string value);

    /// <summary>Sets the Authorization header to <c>Bearer &lt;token&gt;</c>.</summary>
    /// <param name="token">The bearer token.</param>
    void SetBearerToken(string token);
}
