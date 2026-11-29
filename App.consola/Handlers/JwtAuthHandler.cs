using System.Net.Http.Headers;
using App.consola.State;

namespace App.consola.Handlers;

//Gestiona la autenticación en las peticiones HTTP
public class JwtAuthHandler(SessionStore sessionStore) : DelegatingHandler
{
    
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        // Usamos pattern matching: is { } comprueba que no sea null
        // además si ya existe algún tipo de autorización no la machacamos
        if (sessionStore.GetSession() is { } currentSession &&
            request.Headers.Authorization is null)
        {
            request.Headers.Authorization = 
                new AuthenticationHeaderValue("Bearer", currentSession.Token);
        }
        return base.SendAsync(request, cancellationToken);
    }
}