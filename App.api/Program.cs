using App.api.Models;
using Microsoft.IdentityModel.Tokens;



var builder = WebApplication.CreateBuilder(args);
//Asignaciones de configuraciones del archivo appsettings.json
// Carga de la configuración de JWT desde el archivo appsettings.json y la asigna a la clase JwtConfiguration
builder.Services.Configure<JwtConfiguration>(builder.Configuration.GetSection(JwtConfiguration.SectionName));

//Patrón Option: Carga de la configuración de JWT desde el archivo appsettings.json Esto facilita el uso de JWT en otras partes de la aplicación.
var jwtConfig = builder.Configuration.GetSection(JwtConfiguration.SectionName).Get<JwtConfiguration>()
                ?? throw new InvalidOperationException("Error: JWT no está configurada.");
// Validación de la configuración de JWT
jwtConfig.Validate();
//Credenciales
var sinGetSigningCredentials = jwtConfig.GetSigningCredentials();


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers(); // registra los servicios necesarios para trabajar con controladores

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers(); // incorpora al sistema de enrutamiento los endpoints definidos mediante atributos en los controllers
app.Run();
