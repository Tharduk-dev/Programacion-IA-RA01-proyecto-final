using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var jwtConfig = builder.Configuration.GetSection("Jwt");

 // TODO: ¿Añadir toda la validación JWT a una función?
var issuer = jwtConfig["Issuer"];
if (string.IsNullOrWhiteSpace(issuer))
{
    throw new InvalidOperationException("Issuer must be set");
}

var audience = jwtConfig["Audience"];
if (string.IsNullOrWhiteSpace(audience))
{
    throw new InvalidOperationException("Audience must be set");
}

var expirationMinutes = jwtConfig.GetValue<int>("ExpirationMinutes");
if (expirationMinutes <= 0)
{
    throw new InvalidOperationException("Expires must be greater than 0");
}

var signingKey = jwtConfig.GetValue<string>("SigningKey");
if (string.IsNullOrEmpty(signingKey))
{
    throw new InvalidOperationException("SigningKey must be set");
}

byte[] signingKeyBytes;
try
{
    signingKeyBytes = Convert.FromBase64String(signingKey);
    if (signingKeyBytes.Length < 32)
    {
        throw new InvalidOperationException("SigningKey must be at least 32 bytes");
    }
}
catch (FormatException e)
{
    throw new InvalidOperationException("Invalid signing key", e);
}

var securityKey = new SymmetricSecurityKey(signingKeyBytes);
var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);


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
