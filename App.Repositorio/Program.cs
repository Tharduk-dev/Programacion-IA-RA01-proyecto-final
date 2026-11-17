//Archivo para pruebas, eliminar una vez termiado
using App.Repositorio.Configuration;
using App.Repositorio.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;


// Cargar configuración
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

// Obtener cadena de conexión
var connectionString =
    configuration.GetConnectionString("MySql")
    ?? throw new InvalidOperationException(
        "No se ha encontrado la cadena de conexión MySql.");

// Crear contenedor de dependencias
var services = new ServiceCollection();

// Registrar acceso a MySQL
services.AddNobelsDatabase(connectionString);

// Construir proveedor
using var serviceProvider = services.BuildServiceProvider();

// Crear ámbito de trabajo
using var scope = serviceProvider.CreateScope();

// Obtener DbContext
var context = scope.ServiceProvider
    .GetRequiredService<NobelsDbContext>();

// Comprobar conexión
bool connected = await context.Database.CanConnectAsync();

Console.WriteLine(
    connected
        ? "Conexión con MySQL correcta."
        : "No se ha podido conectar con MySQL.");


