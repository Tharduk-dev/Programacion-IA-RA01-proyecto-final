using App.consola.Configuration;
using App.consola.Handlers;
using App.consola.menus;
using App.consola.Services;
using App.consola.State;
using App.Models.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;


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



Session? session = null;
CurrentUser? currentUser = null;
var authService = host.Services.GetRequiredService<AuthService>();
bool salir = false;
var sessionStore = host.Services.GetRequiredService<SessionStore>();

try
{
    //Menus
    while (!salir)
    {
        //Controlamos si estamos en sesion o no
        if (session is not null && currentUser is not null)
        {
            var apiClient = host.Services.GetRequiredService<ProtectedApiClient>();
            //Cuando estamos Logueados
            MainMenu.Authenticated(currentUser);

            switch (Console.ReadLine())
            {
                case "0":
                    sessionStore.ClearSession();
                    session = null;
                    currentUser = null;
                    break;

                case "1":
                    await NobelMenu.MenuConsultasAsync(apiClient, currentUser);
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    Console.ReadKey();
                    break;
            }

            continue;
        }

        LoginMenu.Inicio(null);

        switch (Console.ReadLine())
        {
            case "1":
                {
                    LoginMenu.Login(currentUser);

                    var username = Console.ReadLine() ?? string.Empty;

                    Console.Write("Contraseña: ");
                    var password = Console.ReadLine() ?? string.Empty;

                    Console.WriteLine("Autenticando...");

                    session = await authService.LoginAsync(username, password);

                    if (session is not { IsAuthenticated: true })
                    {
                        Console.WriteLine("Usuario o contraseña incorrectos.");
                        Console.ReadKey();
                        break;
                    }

                    Console.WriteLine("Sesión iniciada, expira: " +
                        session.Expires.ToLocalTime());

                    host.Services.GetRequiredService<SessionStore>()
                        .SetSession(session);

                    var protectedApiClient =
                        host.Services.GetRequiredService<ProtectedApiClient>();

                    // Comprobar si la base de datos contiene registros
                    using var statusResponse =
                        await protectedApiClient.GetDatabaseStatusAsync();

                    if (!statusResponse.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Error al consultar el estado de la base de datos.");
                    }
                    else
                    {
                        var status = await statusResponse.Content
                            .ReadFromJsonAsync<DatabaseStatusResponse>();

                        if (status is null)
                        {
                            Console.WriteLine("No se ha podido leer el estado de la base de datos.");
                        }
                        else if (status.HasData)
                        {
                            Console.WriteLine(
                                $"La base de datos contiene {status.TotalRecords} registros.");
                        }
                        else
                        {
                            Console.WriteLine("La base de datos está vacía.");

                            string defaultPath = Path.Combine(
                                AppContext.BaseDirectory,
                                "nobels.csv");

                            Console.WriteLine($"Ruta predeterminada: {defaultPath}");
                            Console.Write("Pulsa ENTER para utilizarla o introduce otra ruta: ");

                            var inputPath = Console.ReadLine()?.Trim().Trim('"');

                            string csvPath = string.IsNullOrWhiteSpace(inputPath)
                                ? defaultPath
                                : inputPath;

                            if (!File.Exists(csvPath))
                            {
                                Console.WriteLine("La ruta del archivo no es válida.");
                            }
                            else
                            {
                                using var importResponse =
                                    await protectedApiClient.ImportCsvAsync(csvPath);

                                var result = await importResponse.Content.ReadAsStringAsync();

                                Console.WriteLine(importResponse.IsSuccessStatusCode
                                    ? $"Importación completada: {result}"
                                    : $"Error al importar el CSV: {result}");
                            }
                        }
                    }

                    // Obtener información del usuario autenticado
                    currentUser = await authService.GetCurrentUserAsync(session);

                    if (currentUser != null)
                    {
                        Console.WriteLine($"Usuario: {currentUser.Name}");
                        Console.WriteLine($"Tipo de almacenamiento: {currentUser.StorageType}");
                    }
                    else
                    {
                        Console.WriteLine("No se ha podido recuperar la información del usuario.");
                    }

                    Console.WriteLine("\nProceso finalizado.");

                    break;
                }

            case "2":
                {
                    UserMenu.Reg(currentUser);

                    var username = Console.ReadLine() ?? string.Empty;

                    Console.Write("Contraseña: ");
                    var password = Console.ReadLine() ?? string.Empty;

                    var result = await authService.RegisterAsync(username, password);

                    Console.WriteLine(result.Message);
                    Console.WriteLine("\nPulsa una tecla para continuar...");
                    Console.ReadKey();

                    // Volvemos al menú inicial
                    break;
                }

            case "0":
                salir = true;
                break;

            default:
                Console.WriteLine("Opción no válida. Pulsa una tecla para continuar");
                Console.ReadKey();
                break;
        }
    }
}
catch (HttpRequestException e)
{
    Console.WriteLine("Error de comunicación con la API: " + e.Message);
}
catch (Exception e)
{
    Console.WriteLine(e);
}
finally
{
    await host.StopAsync();
}


public sealed record DatabaseStatusResponse(bool HasData, int TotalRecords);
