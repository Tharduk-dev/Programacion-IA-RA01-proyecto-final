using App.consola.Models;
using System.Net.Http.Json;
using static System.Collections.Specialized.BitVector32;

namespace App.consola.Services;

public class AuthService(string userName, string password)
{
    private static readonly HttpClient client = new HttpClient();
    private LoginResponse _loginResponse;
    private string? _username = userName ?? string.Empty;
    private string? _password = password ?? string.Empty;

    private const string UrlApi = "https://localhost:7018/";
    private const string AuthEndpoint = "auth";

    public async Task<Session?> LoginAsync(String username, String password)
    {
        var jResponse = new
        {
            username = username,
            password = password
        };

        var response = await client.PostAsJsonAsync(UrlApi + AuthEndpoint, jResponse);
        
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("Autenticación correcta");
            var json = await response.Content.ReadFromJsonAsync<LoginResponse>();
            return json != null && new Session(json.Token, json.Expires) is { IsAuthenticated: true } session
            ? session
            : null;
        }
    }
    
}