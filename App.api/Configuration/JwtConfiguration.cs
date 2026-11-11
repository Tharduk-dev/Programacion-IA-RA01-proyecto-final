namespace App.api.Configuration;

// Asignacion de la configuración de JWT a una clase fuertemente tipada para facilitar el acceso a los valores de configuración en otras partes de la aplicación
public class JwtConfiguration
{
    public const string SectionName = "Jwt";
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; }
    public string SigningKey { get; set; }  = string.Empty;

   
}

