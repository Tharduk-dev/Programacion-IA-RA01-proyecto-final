using Microsoft.AspNetCore.Mvc;
using App.Contracts.Endpoints;

namespace App.api.Controllers;

[ApiController]
[Route(ApiRoutes.HealthStatus.Health)]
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