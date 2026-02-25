using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace GenericAPIWrapper;

/// <summary>
/// A generic HTTP API request wrapper built on top of <see cref="HttpClient"/>.
/// Supports GET, POST, PUT, PATCH, DELETE with typed request/response bodies
/// serialized as JSON, default headers, and Bearer token authentication.
/// </summary>
public class ApiWrapper : IApiWrapper
{
    private readonly HttpClient _httpClient;

    private static readonly JsonSerializerOptions DefaultJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Initializes a new <see cref="ApiWrapper"/> using the provided <see cref="HttpClient"/>.
    /// The caller is responsible for setting <see cref="HttpClient.BaseAddress"/> when needed.
    /// </summary>
    /// <param name="httpClient">The underlying HTTP client.</param>
    public ApiWrapper(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    /// <inheritdoc/>
    public void AddDefaultHeader(string name, string value)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Header name must not be empty.", nameof(name));
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation(name, value);
    }

    /// <inheritdoc/>
    public void SetBearerToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token)) throw new ArgumentException("Token must not be empty.", nameof(token));
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    /// <inheritdoc/>
    public Task<ApiResponse<TResponse>> GetAsync<TResponse>(string path, CancellationToken cancellationToken = default)
        => SendAsync<TResponse>(HttpMethod.Get, path, content: null, cancellationToken);

    /// <inheritdoc/>
    public Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken cancellationToken = default)
        => SendAsync<TResponse>(HttpMethod.Post, path, JsonContent.Create(body), cancellationToken);

    /// <inheritdoc/>
    public Task<ApiResponse<TResponse>> PutAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken cancellationToken = default)
        => SendAsync<TResponse>(HttpMethod.Put, path, JsonContent.Create(body), cancellationToken);

    /// <inheritdoc/>
    public Task<ApiResponse<TResponse>> PatchAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken cancellationToken = default)
        => SendAsync<TResponse>(HttpMethod.Patch, path, JsonContent.Create(body), cancellationToken);

    /// <inheritdoc/>
    public Task<ApiResponse<TResponse>> DeleteAsync<TResponse>(string path, CancellationToken cancellationToken = default)
        => SendAsync<TResponse>(HttpMethod.Delete, path, content: null, cancellationToken);

    // ──────────────────────────────────────────────────────────────────────────
    // Private helpers
    // ──────────────────────────────────────────────────────────────────────────

    private async Task<ApiResponse<TResponse>> SendAsync<TResponse>(
        HttpMethod method,
        string path,
        HttpContent? content,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, path) { Content = content };
        using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);

        string rawContent = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        int statusCode = (int)response.StatusCode;
        bool isSuccess = response.IsSuccessStatusCode;

        TResponse? data = default;
        string? errorMessage = null;

        if (isSuccess)
        {
            if (!string.IsNullOrWhiteSpace(rawContent))
            {
                data = JsonSerializer.Deserialize<TResponse>(rawContent, DefaultJsonOptions);
            }
        }
        else
        {
            errorMessage = $"Request failed with status code {statusCode}.";
        }

        return new ApiResponse<TResponse>
        {
            StatusCode = statusCode,
            IsSuccess = isSuccess,
            Data = data,
            RawContent = rawContent,
            ErrorMessage = errorMessage
        };
    }
}
