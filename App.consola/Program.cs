using App.consola.Services;
using App.consola.Configuration;
using App.consola.Handlers;
using App.consola.State;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Http;


var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddOptions<ApiConfiguration>()
    .Bind(builder.Configuration.GetSection(ApiConfiguration.SectionName))
    .ValidateOnStart();

// Registramos la url de la api en el HttpClient usando el proveedor de servicios (DI)
builder.Services.AddHttpClient<AuthService>((serviceProvider, client) =>
{
    var config = serviceProvider.GetRequiredService<IOptions<ApiConfiguration>>().Value;
    client.BaseAddress = new Uri(config.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(config.TimeoutSeconds);
});

builder.Services.AddSingleton<SessionStore>();
builder.Services.AddTransient<JwtAuthHandler>();


builder.Services.AddHttpClient<ProtectedApiClient>((serviceProvider, client) =>
{
    var config = serviceProvider.GetRequiredService<IOptions<ApiConfiguration>>().Value;
    client.BaseAddress = new Uri(config.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(config.TimeoutSeconds);
}).AddHttpMessageHandler<JwtAuthHandler>();


using var host = builder.Build();
await host.StartAsync();

Console.WriteLine("Iniciando aplicación de consola...");
Console.WriteLine("================================");
Console.WriteLine("        INICIO DE SESIÓN");
Console.WriteLine("================================");
Console.Write("Usuario: ");

Session? session = null;

try
{
    var username = Console.ReadLine() ?? string.Empty;
    Console.Write("Password: ");
    var password = Console.ReadLine() ?? string.Empty;
    Console.WriteLine("Autenticando...");

    var authService = host.Services.GetRequiredService<AuthService>();
    session = await authService.LoginAsync(username, password);

    if (session is { IsAuthenticated: true })
    {
        Console.WriteLine("Sesión iniciada, expira: " + session.Expires.ToLocalTime());
        host.Services.GetRequiredService<SessionStore>().SetSession(session);

        var protectedApiClient = host.Services.GetRequiredService<ProtectedApiClient>();
        var response = await protectedApiClient.GetCurrentUserAsync();
        
        if (response.IsSuccessStatusCode)
        {
            var userInfo = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Información del usuario actual: " + userInfo);
        }
        else
        {
            Console.WriteLine("Error al obtener información del usuario: " + response.StatusCode);
        }
    }
    else
    {
        Console.WriteLine("No se ha podido autenticar correctamente");
    }

    Console.WriteLine("Proceso finalizado.");
    Console.ReadKey();

}
catch (HttpRequestException e)
{
    Console.Write(e.Message);
}
catch (Exception e)
{
    Console.WriteLine(e);
}
finally
{
    await host.StopAsync();
}
