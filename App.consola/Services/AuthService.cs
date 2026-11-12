using App.Contracts.DTOs;
using App.Contracts.Endpoints;
using System.Net.Http.Json;
using System.Net;

namespace App.consola.Services;

public class AuthService (HttpClient client)
{
    public async Task<Session?> LoginAsync(String username, String password)
    {
        var jResponse = new
        {
            username = username,
            password = password
        };

        LoginResponse? json;
        
        //Implementa IDisposable: aplicamos patron using para liberar al terminar
        using var response = await client.PostAsJsonAsync(ApiRoutes.Auth.Login, jResponse) ;
            // Gestionamos StatusCode
            
        if (response.StatusCode == HttpStatusCode.Unauthorized) return null;
        response.EnsureSuccessStatusCode();
            
        // Usamos pattern matching con un patron de propiedades para compactar la respuesta
        json = await response.Content.ReadFromJsonAsync<LoginResponse>();
        
        return json != null && new Session(json.Token, json.Expires) is { IsAuthenticated: true } session
            ? session
            : null;
    }
}