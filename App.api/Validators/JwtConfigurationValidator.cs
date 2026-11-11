using App.api.Configuration;
using Microsoft.Extensions.Options;

namespace App.api.Validators;

public class JwtConfigurationValidator : IValidateOptions<JwtConfiguration>
{
    public ValidateOptionsResult Validate(string? name, JwtConfiguration options)
    {
        var errors = new List<string>();
        if(string.IsNullOrWhiteSpace(options.Issuer))
            errors.Add("Issuer no puede estar vacío");
        if (string.IsNullOrWhiteSpace(options.Audience))
            errors.Add("Audience no puede estar vacío");
        if (options.ExpirationMinutes <= 0)
            errors.Add("ExpirationMinutes debe ser mayor a cero");
        if (string.IsNullOrEmpty(options.SigningKey))
            errors.Add("SigningKey es requerida");
        
        try
        {
            var signingKeyBytes = Convert.FromBase64String(options.SigningKey);
            if (signingKeyBytes.Length < 32)
            {
                errors.Add("SigningKey debe ser al menos de 32 bytes");
            }
        }
        catch (FormatException e)
        {
            errors.Add("Formato de SigningKey invalido " + e.Message);
        }
        
        if (errors.Any())
            return ValidateOptionsResult.Fail(errors);
        return ValidateOptionsResult.Success;
    }
}