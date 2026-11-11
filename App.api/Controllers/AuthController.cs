using Microsoft.AspNetCore.Mvc;
using App.api.Models;
using App.api.Services;
using Microsoft.AspNetCore.Authorization;

namespace App.api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly JwtTokenService _jwtTokenService;
    private readonly string testUsername = "admin";
    private readonly string testPassword = "123456qwerty";

    public AuthController(JwtTokenService jwtTokenService)
    {
        _jwtTokenService = jwtTokenService;
    }
    
    [HttpPost]
    public IActionResult Login([FromBody] LoginRequest loginRequest)
    {
        if (loginRequest.Username != testUsername || loginRequest.Password != testPassword) 
            return Unauthorized();

        var userTokenResult = _jwtTokenService.GenerateToken(loginRequest.Username);
        
        var res = new
        {
            token = userTokenResult.SecurityToken,
            expires = userTokenResult.Expires
        };
        
        return Ok(res);
    }

    [HttpGet]
    [Authorize]
    public IActionResult Me()
    {
        return Ok();
    }
}
