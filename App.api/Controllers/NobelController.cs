using System.Text.Json;
using App.api.Mappers;
using App.api.Services;
using App.Contracts.DTOs;
using App.Contracts.Endpoints;
using App.Repositorio.Controllers;
using App.Repositorio.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace App.api.Controllers;

[ApiController]
[Authorize]
[Route(ApiRoutes.Nobel.Prefix)]
public class NobelController(DataController dataController) : ControllerBase
{
    private readonly DataController _dataController = dataController;
    
    [HttpGet(ApiRoutes.Nobel.GetAllEndpoint)]
    public IActionResult GetAll()
    {
        var nobels = _dataController.GetAll();
        return Ok(nobels);
    }
    
    [HttpGet(ApiRoutes.Nobel.GetByIdEndpoint)]
    public IActionResult GetById([FromRoute] int id)
    {
        var nobel = _dataController.GetById(id);
        
        if (nobel is null)
            return NotFound();
        
        return Ok(nobel);
    }
    
    [HttpPost(ApiRoutes.Nobel.InsertEndpoint)]
    public ActionResult<NobelResponse> Insert([FromBody] CreateNobelRequest request)
    {
        var nobel = ObjectMapper.Mapear<CreateNobelRequest, Nobels>( request, nameof(Nobels.Id));
        _dataController.Insert(nobel);
        var response = ObjectMapper.Mapear<Nobels, NobelResponse>(nobel);

        return Ok(response);
    }
    
    [HttpPatch(ApiRoutes.Nobel.UpdateEndpoint)]
    public ActionResult<NobelResponse> Update([FromRoute] int id, [FromBody] JsonElement request)
    {
        var nobel = _dataController.GetById(id);
        if (nobel is null)
            return NotFound();

        try
        {
            nobel = ObjectMapper.ActualizarNobel(request, nobel);
        }
        catch (JsonException e)
        {
            return BadRequest(e.Message);
        }
        _dataController.Update(nobel);
        
        var response = ObjectMapper.Mapear<Nobels, NobelResponse>(nobel);
        return Ok(response);
    }
    
    [HttpDelete(ApiRoutes.Nobel.DeleteEndpoint)]
    public IActionResult Delete([FromRoute] int id)
    {
        _dataController.Delete(id);
        return Ok();
    }
    
    [HttpGet(ApiRoutes.Nobel.SearchEndpoint)]
    public ActionResult<NobelResponse> Search([FromQuery] NobelFilterRequest request)
    {
        var filter = ObjectMapper.Mapear<NobelFilterRequest, NobelsFilter>(request);
        var nobels = _dataController.Search(filter);
        
        var response = nobels.Select(n => ObjectMapper.Mapear<Nobels, NobelResponse>(n)).ToList();
        return Ok(response);
    }


}