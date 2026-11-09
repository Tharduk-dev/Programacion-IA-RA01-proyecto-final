using Microsoft.AspNetCore.Mvc;
using App.api.Models;

namespace App.api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly string testUsername = "admin";
    private readonly string testPassword = "123456qwerty";
    
    [HttpPost]
    public IActionResult Login([FromBody] LoginRequest loginRequest)
    {
        if (loginRequest.Username != testUsername || loginRequest.Password != testPassword) 
            return Unauthorized();
        
        var res = new
        {
            message = "Credenciales recibidas",
            username = loginRequest.Username,
        };
        
        return Ok(res);
    }
}
