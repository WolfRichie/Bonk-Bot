namespace BonkClient.Web;

using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

public class BaseBonkWebClient
{
    public const string BaseUrl = "https://bonk2.io/scripts/";
    private readonly HttpClient _httpClient = new();

    public static T? DeserializeObjectSafe<T>(string result)
    {
        if (string.IsNullOrEmpty(result))
        {
            return default;
        }

        try
        {
            // Attempt to deserialize the JSON string into an object of type T.
            return JsonSerializer.Deserialize<T>(result);
        }
        catch
        {
            return default;
        }
    }

    public static async Task<T?> DeserializeResponseAsync<T>(
        HttpResponseMessage result,
        CancellationToken? cancellationToken = null
    ) =>
        DeserializeObjectSafe<T>(result: await result.Content.ReadAsStringAsync());

    public async Task<HttpResponseMessage> InvokeAsync(
        HttpMethod method,
        string path,
        object? data = null
    )
    {
        string address = $"{BaseUrl}{path}";

        HttpContent? content = null;
        // Check if there is any data to be included in the request data body
        if (data != null)
        {
            string jsonContent = JsonSerializer.Serialize(data);
            content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        }

        HttpResponseMessage response = method.Method.ToUpper() switch
        {
            "DELETE" => await _httpClient.DeleteAsync(address),
            "GET" => await _httpClient.GetAsync(address),
            "HEAD" => await _httpClient.SendAsync(request: new(method, address)),
            "POST" => await _httpClient.PostAsync(address, content),
            var _ => throw new ArgumentException(message: $"Unsupported HTTP method: {method.Method}", paramName: nameof(method))
        };

        return response;
    }

    public async Task<T?> InvokeAsync<T>(
        HttpMethod method,
        string path,
        object? data = null,
        bool ensureSuccessStatusCode = true,
        CancellationToken? cancellationToken = null
    )
    {
        HttpResponseMessage? response = await InvokeAsync(method, path, data);
        if (!ensureSuccessStatusCode)
        {
            return await DeserializeResponseAsync<T>(response);
        }

        response.EnsureSuccessStatusCode();
        return await DeserializeResponseAsync<T>(response);
    }
}