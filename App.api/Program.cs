using App.api.Configuration;
using App.api.Services;
using App.api.Validators;
using App.Models.Models;
using App.Repositorio.Configuration;
using App.Repositorio.Controllers;
using App.Repositorio.Infrastructure;
using App.Repositorio.Repositories;
using App.Repositorio.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Net.Http.Json;



var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false);

//------ CARGA DE SERVICIOS AL CONTENEDOR DE DEPENDENCIAS

// JwtTokenService
builder.Services.AddSingleton<IValidateOptions<JwtConfiguration>, JwtConfigurationValidator>();
builder.Services.AddOptions<JwtConfiguration>()
    .Bind(builder.Configuration.GetSection(JwtConfiguration.SectionName))
    .ValidateOnStart();
builder.Services.AddScoped<JwtTokenService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtConfiguration>>((bearerOptions, jwtOptions) =>
        {
            var config = jwtOptions.Value;
            bearerOptions.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = config.Issuer,
                ValidateAudience = true,
                ValidAudience = config.Audience,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(config.SigningKey)),
                ClockSkew = TimeSpan.Zero
            };
        }
    );
builder.Services.AddAuthorization();
builder.Services.AddOpenApi();
builder.Services.AddControllers();


//MCPClient ===================================
builder.Services.AddSingleton<MCPClientService>();
builder.Services.AddHttpClient();
//=============================================


// Repositorio ================================
// Configuración
builder.Services.Configure<DataUseConfig>(builder.Configuration.GetSection(DataUseConfig.SectionName));

// Servicio para cambiar almacenamiento
builder.Services.AddSingleton<IConfigurationRoot>(builder.Configuration);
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
//===============================================

//Usuarios por BBDD =============================
builder.Services.AddScoped<UsuariosDataBaseRepository>();
//Hash para generar y verificar hashes de las pass
builder.Services.AddScoped<IPasswordHasher<Usuarios>, PasswordHasher<Usuarios>>();
//===============================================


var app = builder.Build();

//----- CARGA DE MIDDLEWARE

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers(); // incorpora al sistema de enrutamiento los endpoints definidos mediante atributos en los controllers
app.Run();
