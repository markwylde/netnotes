using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using NetNotes.Blazor.Models;

namespace NetNotes.Blazor.Services;

public class ApiClient
{
    private readonly HttpClient _httpClient;

    public ApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        ApiErrorResponse? error = null;
        try
        {
            error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
        }
        catch
        {
            // ignore parsing errors
        }

        var message = error?.Message ?? $"Request failed ({(int)response.StatusCode}).";
        throw new ApiException(message, response.StatusCode);
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string path, string? token = null)
    {
        var request = new HttpRequestMessage(method, path);
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        return request;
    }

    public async Task<AuthResponse> RegisterAsync(AuthRequest payload)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/auth/register", payload);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<AuthResponse>())!;
    }

    public async Task<AuthResponse> LoginAsync(AuthRequest payload)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/auth/login", payload);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<AuthResponse>())!;
    }

    public async Task<IReadOnlyList<FolderResponse>> GetFoldersAsync(string token)
    {
        var request = CreateRequest(HttpMethod.Get, "/api/folders", token);
        var response = await _httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<IReadOnlyList<FolderResponse>>())!;
    }

    public async Task<FolderResponse> CreateFolderAsync(string token, FolderUpdateRequest payload)
    {
        var request = CreateRequest(HttpMethod.Post, "/api/folders", token);
        request.Content = JsonContent.Create(payload);
        var response = await _httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<FolderResponse>())!;
    }

    public async Task DeleteFolderAsync(string token, Guid id)
    {
        var request = CreateRequest(HttpMethod.Delete, $"/api/folders/{id}", token);
        var response = await _httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);
    }

    public async Task<IReadOnlyList<TagResponse>> GetTagsAsync(string token)
    {
        var request = CreateRequest(HttpMethod.Get, "/api/tags", token);
        var response = await _httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<IReadOnlyList<TagResponse>>())!;
    }

    public async Task<TagResponse> CreateTagAsync(string token, TagCreateRequest payload)
    {
        var request = CreateRequest(HttpMethod.Post, "/api/tags", token);
        request.Content = JsonContent.Create(payload);
        var response = await _httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<TagResponse>())!;
    }

    public async Task DeleteTagAsync(string token, Guid id)
    {
        var request = CreateRequest(HttpMethod.Delete, $"/api/tags/{id}", token);
        var response = await _httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);
    }

    public async Task<IReadOnlyList<NoteResponse>> GetNotesAsync(string token)
    {
        var request = CreateRequest(HttpMethod.Get, "/api/notes", token);
        var response = await _httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<IReadOnlyList<NoteResponse>>())!;
    }

    public async Task<NoteResponse> CreateNoteAsync(string token, NoteCreateRequest payload)
    {
        var request = CreateRequest(HttpMethod.Post, "/api/notes", token);
        request.Content = JsonContent.Create(payload);
        var response = await _httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<NoteResponse>())!;
    }

    public async Task<NoteResponse> UpdateNoteAsync(string token, Guid id, NoteUpdateRequest payload)
    {
        var request = CreateRequest(HttpMethod.Put, $"/api/notes/{id}", token);
        request.Content = JsonContent.Create(payload);
        var response = await _httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<NoteResponse>())!;
    }

    public async Task DeleteNoteAsync(string token, Guid id)
    {
        var request = CreateRequest(HttpMethod.Delete, $"/api/notes/{id}", token);
        var response = await _httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);
    }
}

public class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }

    public ApiException(string message, HttpStatusCode statusCode) : base(message)
    {
        StatusCode = statusCode;
    }
}
