using Microsoft.IdentityModel.Tokens;

namespace App.api.Models
{
    // Asignacion de la configuración de JWT a una clase fuertemente tipada para facilitar el acceso a los valores de configuración en otras partes de la aplicación
    public class JwtConfiguration
    {
        public const string SectionName = "Jwt";
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int ExpirationMinutes { get; set; }
        public string SigningKey { get; set; }


        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Issuer))
                throw new InvalidOperationException("Issuer must be set");

            if (string.IsNullOrWhiteSpace(Audience))
                throw new InvalidOperationException("Audience must be set");

            if (ExpirationMinutes <= 0)
                throw new InvalidOperationException("Expires must be greater than 0");

            if (string.IsNullOrEmpty(SigningKey))
                throw new InvalidOperationException("SigningKey must be set");

            try
            {
                var signingKeyBytes = Convert.FromBase64String(SigningKey);
                if (signingKeyBytes.Length < 32)
                {
                    throw new InvalidOperationException("SigningKey must be at least 32 bytes");
                }
            }
            catch (FormatException e)
            {
                throw new InvalidOperationException("Invalid signing key", e);
            }
        }

        // Varsecurity Variable
        public SymmetricSecurityKey GetSymmetricSecurityKey()
        {
            var keyBytes = Convert.FromBase64String(SigningKey);
            return new SymmetricSecurityKey(keyBytes);
        }

        //Signing credentials
        public SigningCredentials GetSigningCredentials()
        {
            return new SigningCredentials(GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256);
        }
    }
}
