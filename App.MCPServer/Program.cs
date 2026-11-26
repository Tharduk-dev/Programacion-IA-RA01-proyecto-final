
using App.Repositorio.Configuration;
using App.Repositorio.Controllers;
using App.Repositorio.Repositories;
using App.Repositorio.Services;
using App.Repositorio.Infrastructure;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;


var builder = Host.CreateApplicationBuilder(args);

// stdout se reserva para los mensajes MCP.
builder.Logging.AddConsole(options =>
    options.LogToStandardErrorThreshold = LogLevel.Trace);

builder.Services
    .AddMcpServer()                 // registra el servidor MCP.
    .WithStdioServerTransport()     // establece la comunicación mediante STDIO.
    .WithToolsFromAssembly();       // registra tools de este assembly

//WithToolsFromAssembly() descubre las clases marcadas con [McpServerToolType]
//y registra sus métodos marcados con [McpServerTool]

// Repositorio ============================================================
// Configuración

builder.Services.Configure<DataUseConfig>(builder.Configuration.GetSection(DataUseConfig.SectionName));

// Servicio para cambiar almacenamiento
builder.Services.AddSingleton<DataUseService>();

// Repositorios
builder.Services.AddSingleton<NobelsMemoryRepository>();
builder.Services.AddScoped<NobelsDataBaseRepository>();

// Controlador de datos
builder.Services.AddScoped<DataController>();

// Base de datos
var connectionString = builder.Configuration.GetConnectionString("MySql");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("No se ha configurado la conexión MySql.");
builder.Services.AddNobelsDatabase(connectionString);
==========================================================================

await builder.Build().RunAsync();