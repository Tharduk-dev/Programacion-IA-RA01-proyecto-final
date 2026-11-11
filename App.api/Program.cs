using App.api.Configuration;
using App.api.Services;
using App.api.Validators;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;



var builder = WebApplication.CreateBuilder(args);
//Asignaciones de configuraciones del archivo appsettings.json
// Carga de la configuración de JWT desde el archivo appsettings.json y la asigna a la clase JwtConfiguration

// Patrón Option
// 1. Registramos nuestro validador en el contenedor de dependencias para poder utilizarlas
builder.Services.AddSingleton<IValidateOptions<JwtConfiguration>, JwtConfigurationValidator>();

// 2. Registramos las options pasando la validación de arranque
builder.Services.AddOptions<JwtConfiguration>()
    .Bind(builder.Configuration.GetSection(JwtConfiguration.SectionName))
    .ValidateOnStart();

// 3. Registramos el servicio generador del Token
builder.Services.AddScoped<JwtTokenService>();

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
