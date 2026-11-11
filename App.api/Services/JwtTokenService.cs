using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;
using App.api.Configuration;
using App.api.Models;

namespace App.api.Services;


public class JwtTokenService
{
    private readonly IOptions<JwtConfiguration> _options;
    public JwtTokenService(IOptions<JwtConfiguration> options)
    {
        _options = options;
    }
    
    private List<Claim> BuildClaims(string username)
    {
        return
        [
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        ];
    }
    
    // Varsecurity Variable
    private SymmetricSecurityKey GetSymmetricSecurityKey()
    {
        var keyBytes = Convert.FromBase64String(_options.Value.SigningKey);
        return new SymmetricSecurityKey(keyBytes);
    }

    //Signing credentials
    private SigningCredentials GetSigningCredentials()
    {
        return new SigningCredentials(GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256);
    }

    public JwtTokenResult GenerateToken(string username)
    {
        var date = DateTime.UtcNow;
        var expires = date.AddMinutes(_options.Value.ExpirationMinutes);

        var securityToken =  new JwtSecurityToken(
            _options.Value.Issuer,
            _options.Value.Audience,
            BuildClaims(username),
            date,
            expires,
            GetSigningCredentials()
            );

        return new JwtTokenResult(
            Expires: expires,
            SecurityToken: new JwtSecurityTokenHandler().WriteToken(securityToken)
        );
    }
}