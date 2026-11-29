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
using App.Repositorio.Handlers;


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

//Servicio de cambios de almacenamiento ==========
//Permanecera en memoria durante la ejecución
//AddHostedService ya registra StorageChangeHandler como servicio alojado
builder.Services.AddHostedService<StorageChangeHandler>();
//SEGURAMENTE NUNCA SE USE PERO DEFINIREMOS UN CONTROL DE EJECUCIONES PARA EL ACCESO A DATOS NOBELS
//Medida de sguridad para no permitir acciones sobre los datos mientras se cambia de almacenamiento
builder.Services.AddSingleton<StorageTransitionLock>();
//lock es una instrucción de C# que permite que solo un hilo de ejecución a la vez entre en un bloque de código protegido por el mismo objeto.
//lock garantiza exclusión mutua, pero no garantiza un orden FIFO
//lock libera el bloqueo incluso si se produce una excepción
//lock es reentrante en C# el mismo hilo puede adquirir varias veces el mismo bloqueo sin quedarse esperando a sí mismo
//===============================================

var app = builder.Build();

//Inicializar el repositorio en memoria si es el almacenamiento activo
if (app.Configuration["DataUseConfig:StorageType"] == "Memory")
{
    using var scope = app.Services.CreateScope();
    var dataController = scope.ServiceProvider.GetRequiredService<DataController>();
    dataController.DatabaseToMemory();
}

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
