using System.Net;
using System.Net.Http.Json;
namespace OttoOdder.Web.ApiClients;

public class AuthApiClient
{
    private readonly HttpClient _http;

    public AuthApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<string?> LoginAsync(
        string username,
        string password
    )
    {
        using var response = await _http.PostAsJsonAsync("api/auth/login", new { username, password});

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<LoginTokenResponse>();

        if (string.IsNullOrWhiteSpace(result?.AccessToken))
        {
            throw new HttpRequestException("AuthService returnerede ikke et token");
        }

        return result?.AccessToken;
    }

    public class LoginTokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;
    }
}
