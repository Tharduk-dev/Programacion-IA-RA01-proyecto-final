using App.consola.Configuration;
using Microsoft.Extensions.Options;

namespace App.consola.Validators;

public class ApiConfigurationValidator : IValidateOptions<ApiConfiguration>
{
    public ValidateOptionsResult Validate(string? name, ApiConfiguration options)
    {
        var errors = new List<string>();
        if (string.IsNullOrEmpty(options.BaseUrl))
            errors.Add($"{nameof(options.BaseUrl)} is required");
        if (!(Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out var baseUri) && baseUri.Scheme == Uri.UriSchemeHttp))
            errors.Add($"{nameof(options.BaseUrl)} must be a valid HTTPS URL");
        if (options.TimeoutSeconds < 0)
            errors.Add($"{nameof(options.TimeoutSeconds)} cannot be negative");
        
        if (errors.Any())
            return ValidateOptionsResult.Fail(errors);
        return ValidateOptionsResult.Success;
    }
}