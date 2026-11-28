using App.Models.Models;
using App.Models.Endpoints;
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

    //Registro de usuario
    public async Task<(bool Success, string Message)> RegisterAsync(string username, string password)
    {
        var request = new
        {
            name = username,
            password
        };

        //Envio de datos
        using var response = await client.PostAsJsonAsync(ApiRoutes.Auth.Register, request);

        if (response.StatusCode == HttpStatusCode.Conflict)
            return (false, "El nombre de usuario ya está registrado.");

        if (response.StatusCode == HttpStatusCode.BadRequest)
            return (false, "Los datos introducidos no son válidos.");

        if (!response.IsSuccessStatusCode)
            return (false, "No se ha podido completar el registro.");

        return (true, "Usuario registrado correctamente.");
    }

    //Obtener los datos del usuario autenticado
    public async Task<CurrentUser?> GetCurrentUserAsync(Session session)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, ApiRoutes.Auth.Me);

        request.Headers.Authorization =new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", session.Token);

        using var response = await client.SendAsync(request);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<CurrentUser>();
    }
}