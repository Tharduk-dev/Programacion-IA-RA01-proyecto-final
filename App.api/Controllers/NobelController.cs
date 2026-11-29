using System.Text.Json;
using App.api.Mappers;
using App.Models.Models;
using App.Models.Endpoints;
using App.Repositorio.Controllers;
using App.Repositorio;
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

    [HttpGet(ApiRoutes.Nobel.GetPagedEndpoint)]
    public ActionResult<NobelsPagedResult> GetPaged([FromQuery] NobelsFilter? filters, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = _dataController.GetPaged(filters, page, pageSize);

        return Ok(result);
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
    public ActionResult<Nobels> Insert([FromBody] Nobels request)
    {
        request.Id = 0;

        _dataController.Insert(request);

        return Ok(request);
    }
    
    [HttpPatch(ApiRoutes.Nobel.UpdateEndpoint)]
    public ActionResult<Nobels> Update([FromRoute] int id, [FromBody] JsonElement request)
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

        return Ok(nobel);
    }
    
    [HttpDelete(ApiRoutes.Nobel.DeleteEndpoint)]
    public IActionResult Delete([FromRoute] int id)
    {
        _dataController.Delete(id);
        return Ok();
    }

    [HttpGet(ApiRoutes.Nobel.SearchEndpoint)]
    public ActionResult<Nobels> Search([FromQuery] NobelsFilter request)
    {
        var nobels = _dataController.Search(request);
        // ASP.NET Serializa a JSON por defecto los objetos devueltos.
        return Ok(nobels);
    }

    //Comprobación inicial de la BBDD
    [HttpGet(ApiRoutes.Nobel.DatabaseStatusEndpoint)]
    public IActionResult GetDatabaseStatus()
    {
        var total = _dataController.GetDatabaseRecordCount();

        return Ok(new
        {
            HasData = total > 0,
            TotalRecords = total
        });
    }

    //Carga inicial de la BBDD
    [HttpPost(ApiRoutes.Nobel.ImportCsvEndpoint)]
    //Consumes: especifica el tipo de contenido que acepta el endpoint
    //multipart/form-data: permite enviar archivos
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> ImportCsv([FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Debes seleccionar un archivo CSV.");

        if (!Path.GetExtension(file.FileName)
            .Equals(".csv", StringComparison.OrdinalIgnoreCase))
            return BadRequest("El archivo debe tener extensión CSV.");

        // Evitamos importar datos duplicados.
        if (_dataController.GetDatabaseRecordCount() > 0)
            return Conflict("La base de datos ya contiene registros.");

        try
        {
            //Abrimos el archivo csv
            await using var stream = file.OpenReadStream();
            //Lo cargamos en el cargador
            var nobels = NobelsCsvLoader.LoadNovelsFromCsv(stream);

            if (nobels.Count == 0)
                return BadRequest("El CSV no contiene registros.");
            //Si tenemos registros los insertamos
            _dataController.InsertManyToDatabase(nobels);

            return Ok(new
            {
                ImportedRecords = nobels.Count,
                Message = "Importación completada correctamente."
            });
        }
        catch (FormatException e)
        {
            return BadRequest($"Error en el formato del CSV: {e.Message}");
        }
        catch (Microsoft.VisualBasic.FileIO.MalformedLineException e)
        {
            return BadRequest($"Error en una línea del CSV: {e.Message}");
        }
    }

}