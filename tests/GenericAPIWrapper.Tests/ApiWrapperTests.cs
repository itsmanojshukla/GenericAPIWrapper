using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace GenericAPIWrapper.Tests;

public class ApiWrapperTests
{
    // ──────────────────────────────────────────────────────────────────────────
    // Helpers
    // ──────────────────────────────────────────────────────────────────────────

    private static ApiWrapper CreateWrapper(HttpMessageHandler handler)
    {
        var client = new HttpClient(handler) { BaseAddress = new Uri("https://api.example.com") };
        return new ApiWrapper(client);
    }

    private record Todo(int Id, string Title, bool Completed);
    private record CreateTodoRequest(string Title);

    // ──────────────────────────────────────────────────────────────────────────
    // Constructor
    // ──────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Constructor_NullHttpClient_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ApiWrapper(null!));
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Default headers / Bearer token
    // ──────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AddDefaultHeader_SetsHeader()
    {
        var client = new HttpClient();
        var wrapper = new ApiWrapper(client);

        wrapper.AddDefaultHeader("X-Custom", "value");

        Assert.True(client.DefaultRequestHeaders.Contains("X-Custom"));
    }

    [Fact]
    public void AddDefaultHeader_EmptyName_Throws()
    {
        var wrapper = CreateWrapper(new StubHandler(HttpStatusCode.OK, "{}"));
        Assert.Throws<ArgumentException>(() => wrapper.AddDefaultHeader(" ", "value"));
    }

    [Fact]
    public void SetBearerToken_SetsAuthorizationHeader()
    {
        var client = new HttpClient();
        var wrapper = new ApiWrapper(client);

        wrapper.SetBearerToken("my-token");

        Assert.Equal("Bearer", client.DefaultRequestHeaders.Authorization?.Scheme);
        Assert.Equal("my-token", client.DefaultRequestHeaders.Authorization?.Parameter);
    }

    [Fact]
    public void SetBearerToken_EmptyToken_Throws()
    {
        var wrapper = CreateWrapper(new StubHandler(HttpStatusCode.OK, "{}"));
        Assert.Throws<ArgumentException>(() => wrapper.SetBearerToken(""));
    }

    // ──────────────────────────────────────────────────────────────────────────
    // GET
    // ──────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAsync_SuccessResponse_ReturnsDeserializedData()
    {
        var json = """{"id":1,"title":"Buy milk","completed":false}""";
        var wrapper = CreateWrapper(new StubHandler(HttpStatusCode.OK, json));

        var result = await wrapper.GetAsync<Todo>("/todos/1");

        Assert.True(result.IsSuccess);
        Assert.Equal(200, result.StatusCode);
        Assert.NotNull(result.Data);
        Assert.Equal(1, result.Data!.Id);
        Assert.Equal("Buy milk", result.Data.Title);
        Assert.False(result.Data.Completed);
        Assert.Equal(json, result.RawContent);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public async Task GetAsync_NotFound_ReturnsFailureResponse()
    {
        var wrapper = CreateWrapper(new StubHandler(HttpStatusCode.NotFound, "Not Found"));

        var result = await wrapper.GetAsync<Todo>("/todos/999");

        Assert.False(result.IsSuccess);
        Assert.Equal(404, result.StatusCode);
        Assert.Null(result.Data);
        Assert.NotNull(result.ErrorMessage);
    }

    [Fact]
    public async Task GetAsync_EmptyBody_ReturnsNullData()
    {
        var wrapper = CreateWrapper(new StubHandler(HttpStatusCode.NoContent, string.Empty));

        var result = await wrapper.GetAsync<Todo>("/todos/2");

        Assert.True(result.IsSuccess);
        Assert.Null(result.Data);
    }

    // ──────────────────────────────────────────────────────────────────────────
    // POST
    // ──────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task PostAsync_SuccessResponse_ReturnsCreatedResource()
    {
        var json = """{"id":2,"title":"Read book","completed":false}""";
        var wrapper = CreateWrapper(new StubHandler(HttpStatusCode.Created, json));

        var result = await wrapper.PostAsync<CreateTodoRequest, Todo>("/todos", new CreateTodoRequest("Read book"));

        Assert.True(result.IsSuccess);
        Assert.Equal(201, result.StatusCode);
        Assert.NotNull(result.Data);
        Assert.Equal(2, result.Data!.Id);
    }

    [Fact]
    public async Task PostAsync_BadRequest_ReturnsFailure()
    {
        var wrapper = CreateWrapper(new StubHandler(HttpStatusCode.BadRequest, """{"error":"invalid"}"""));

        var result = await wrapper.PostAsync<CreateTodoRequest, Todo>("/todos", new CreateTodoRequest(""));

        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        Assert.NotNull(result.ErrorMessage);
    }

    // ──────────────────────────────────────────────────────────────────────────
    // PUT
    // ──────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task PutAsync_SuccessResponse_ReturnsUpdatedResource()
    {
        var json = """{"id":1,"title":"Updated","completed":true}""";
        var wrapper = CreateWrapper(new StubHandler(HttpStatusCode.OK, json));

        var result = await wrapper.PutAsync<CreateTodoRequest, Todo>("/todos/1", new CreateTodoRequest("Updated"));

        Assert.True(result.IsSuccess);
        Assert.Equal("Updated", result.Data?.Title);
        Assert.True(result.Data?.Completed);
    }

    // ──────────────────────────────────────────────────────────────────────────
    // PATCH
    // ──────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task PatchAsync_SuccessResponse_ReturnsPatchedResource()
    {
        var json = """{"id":1,"title":"Buy milk","completed":true}""";
        var wrapper = CreateWrapper(new StubHandler(HttpStatusCode.OK, json));

        var result = await wrapper.PatchAsync<object, Todo>("/todos/1", new { completed = true });

        Assert.True(result.IsSuccess);
        Assert.True(result.Data?.Completed);
    }

    // ──────────────────────────────────────────────────────────────────────────
    // DELETE
    // ──────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_SuccessResponse_ReturnsSuccess()
    {
        var wrapper = CreateWrapper(new StubHandler(HttpStatusCode.NoContent, string.Empty));

        var result = await wrapper.DeleteAsync<object>("/todos/1");

        Assert.True(result.IsSuccess);
        Assert.Equal(204, result.StatusCode);
    }

    [Fact]
    public async Task DeleteAsync_NotFound_ReturnsFailure()
    {
        var wrapper = CreateWrapper(new StubHandler(HttpStatusCode.NotFound, "Not Found"));

        var result = await wrapper.DeleteAsync<object>("/todos/999");

        Assert.False(result.IsSuccess);
        Assert.Equal(404, result.StatusCode);
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Stub HTTP handler
    // ──────────────────────────────────────────────────────────────────────────

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _statusCode;
        private readonly string _content;

        public StubHandler(HttpStatusCode statusCode, string content)
        {
            _statusCode = statusCode;
            _content = content;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(_statusCode)
            {
                Content = new StringContent(_content, System.Text.Encoding.UTF8, "application/json")
            };
            return Task.FromResult(response);
        }
    }
}
