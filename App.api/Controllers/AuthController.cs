using App.api.Services;
using App.Contracts.DTOs;
using App.Contracts.Endpoints;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace App.api.Controllers;

[ApiController]
public class AuthController : ControllerBase
{
    private readonly JwtTokenService _jwtTokenService;
    private readonly string testUsername = "admin";
    private readonly string testPassword = "123456qwerty";

    public AuthController(JwtTokenService jwtTokenService)
    {
        _jwtTokenService = jwtTokenService;
    }

    //[Route(ApiRoutes.Auth.Login)]
    [HttpPost(ApiRoutes.Auth.Login)]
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

    //[Route(ApiRoutes.Auth.Me)]
    [HttpGet(ApiRoutes.Auth.Me)]
    [Authorize]
    public IActionResult Me()
    {
        return Ok("Aqui la información del usuario: admin");
    }
}
