using Microsoft.AspNetCore.Mvc;

namespace App.api.Controllers;

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var res = new
        {
            status = "ok",
            message = "API funcionando"
        };
        
        return Ok(res);
    }
}