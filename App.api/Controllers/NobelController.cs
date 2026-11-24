using App.api.Services;
using App.Contracts.DTOs;
using App.Contracts.Endpoints;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace App.api.Controllers;

[ApiController]
[Route("auth")]
public class NobelController : ControllerBase
{

    [Authorize]
    [HttpGet(ApiRoutes.Nobel.GetAll)]
    public IActionResult GetAll()
    {
        //TODO
        return Ok();
    }
    
    [Authorize]
    [HttpGet(ApiRoutes.Nobel.GetById)]
    public IActionResult GetById()
    {
        //TODO
        return Ok();
    }
    
    [Authorize]
    [HttpPut(ApiRoutes.Nobel.Insert)]
    public IActionResult Insert()
    {
        //TODO
        return Ok();
    }
    
    [Authorize]
    [HttpPost(ApiRoutes.Nobel.Update)]
    public IActionResult Update()
    {
        //TODO
        return Ok();
    }
    
    [Authorize]
    [HttpDelete(ApiRoutes.Nobel.Delete)]
    public IActionResult Delete()
    {
        //TODO
        return Ok();
    }
    
    [Authorize]
    [HttpGet(ApiRoutes.Nobel.Search)]
    public IActionResult Search()
    {
        //TODO
        return Ok();
    }


}