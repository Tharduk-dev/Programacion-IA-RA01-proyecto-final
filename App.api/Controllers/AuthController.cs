using Microsoft.AspNetCore.Mvc;
using App.api.Models;

namespace App.api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    [HttpPost]
    public IActionResult Login([FromBody] LoginRequest loginRequest)
    {
        var res = new
        {
            message = "Credenciales recibidas",
            username = loginRequest.Username,
        };
        return Ok(res);
    }
}