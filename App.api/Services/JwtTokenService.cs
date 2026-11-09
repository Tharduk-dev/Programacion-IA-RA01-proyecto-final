using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace App.api.Services;

public class JwtTokenService
{
    public List<Claim> BuildClaims(string username)
    {
        return
        [
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        ];
    }
    
    
    
}