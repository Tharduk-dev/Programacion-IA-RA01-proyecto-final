using App.consola.Models;

namespace App.consola.Services;

public class AuthService(string userName, string password)
{
    private string? _username = userName ?? string.Empty;
    private string? _password = password ?? string.Empty;

    private const string UrlApi = "https://localhost:7018/";
    private const string AuthEndpoint = "auth";
    
}