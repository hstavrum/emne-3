using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Chuck;

public static class ChuckNorrisApi
{
    private static readonly HttpClient Client = new()
    {
        BaseAddress = new Uri("https://api.chucknorris.io/"),
        Timeout = TimeSpan.FromSeconds(10)
    };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static Task<ApiResponse<List<string>>> GetCategoriesAsync() =>
        SendGetAsync<List<string>>("jokes/categories");

    public static Task<ApiResponse<JokeResponse>> GetRandomJokeAsync(string? category = null)
    {
        string endpoint = string.IsNullOrWhiteSpace(category)
            ? "jokes/random"
            : $"jokes/random?category={Uri.EscapeDataString(category)}";

        return SendGetAsync<JokeResponse>(endpoint);
    }

    private static async Task<ApiResponse<T>> SendGetAsync<T>(string relativeUri)
    {
        string fullUrl = new Uri(Client.BaseAddress!, relativeUri).ToString();
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using HttpResponseMessage response = await Client.GetAsync(relativeUri);
            string rawBody = await response.Content.ReadAsStringAsync();
            stopwatch.Stop();

            int statusCode = (int)response.StatusCode;
            string reasonPhrase = response.ReasonPhrase ?? response.StatusCode.ToString();
            string? contentType = response.Content.Headers.ContentType?.ToString();

            if (!response.IsSuccessStatusCode)
            {
                return new ApiResponse<T>(
                    Data: default,
                    IsSuccess: false,
                    RequestUrl: fullUrl,
                    StatusCode: statusCode,
                    ReasonPhrase: reasonPhrase,
                    ContentType: contentType,
                    ElapsedMs: stopwatch.ElapsedMilliseconds,
                    RawBody: rawBody,
                    ErrorMessage: $"HTTP {statusCode} {reasonPhrase}");
            }

            T? data = JsonSerializer.Deserialize<T>(rawBody, JsonOptions);
            return new ApiResponse<T>(
                Data: data,
                IsSuccess: data is not null,
                RequestUrl: fullUrl,
                StatusCode: statusCode,
                ReasonPhrase: reasonPhrase,
                ContentType: contentType,
                ElapsedMs: stopwatch.ElapsedMilliseconds,
                RawBody: rawBody,
                ErrorMessage: data is null ? "Response body deserialized to null." : null);
        }
        catch (HttpRequestException ex)
        {
            stopwatch.Stop();
            return ApiResponse<T>.Failure(fullUrl, stopwatch.ElapsedMilliseconds, $"Request error: {ex.Message}");
        }
        catch (JsonException ex)
        {
            stopwatch.Stop();
            return ApiResponse<T>.Failure(fullUrl, stopwatch.ElapsedMilliseconds, $"JSON parsing error: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            stopwatch.Stop();
            return ApiResponse<T>.Failure(fullUrl, stopwatch.ElapsedMilliseconds, "Request timed out.");
        }
    }
}

public sealed record ApiResponse<T>(
    T? Data,
    bool IsSuccess,
    string RequestUrl,
    int? StatusCode,
    string? ReasonPhrase,
    string? ContentType,
    long ElapsedMs,
    string? RawBody,
    string? ErrorMessage)
{
    public static ApiResponse<T> Failure(string requestUrl, long elapsedMs, string errorMessage) =>
        new(default, false, requestUrl, null, null, null, elapsedMs, null, errorMessage);
}

public sealed class JokeResponse
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("categories")]
    public List<string>? Categories { get; set; }

    [JsonPropertyName("value")]
    public string? Value { get; set; }
}
