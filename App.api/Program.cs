using App.api.Configuration;
using App.api.Services;
using App.api.Validators;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;


var builder = WebApplication.CreateBuilder(args);

//------ CARGA DE SERVICIOS AL CONTENEDOR DE DEPENDENCIAS

// Registro JwtTokenService y dependencias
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
builder.Services.AddControllers(); // registra los servicios necesarios para trabajar con controladores

//// Repositorio
/* *
// ConnectionString
builder.AddOptions<ConnectionConfig>(builder.Configuration.GetSection(ConnectionConfig.SectionName));
// DataUseConfig
builder.AddOptions<DataUseConfig>(builder.Configuration.GetSection(DataUseConfig.SectionName));

//Configuramos
builder.Configuration.GetConnectionString(ConnectionConfig.SectionName);
builder.Configuration.GetStorageType(DataUseConfig.SectionName);

builder.Services.AddNobelsDatabase(connectionString);
/* */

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

