
using CuentasService.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CuentasService.Presentation.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ReportesController(ReporteAppService app) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> Get([FromQuery] long clienteId, [FromQuery] DateOnly desde, [FromQuery] DateOnly hasta)
        => Ok(await app.ObtenerAsync(clienteId, desde, hasta));

    [HttpGet("export")] 
    public async Task<IActionResult> Export([FromQuery] long clienteId, [FromQuery] DateOnly desde, [FromQuery] DateOnly hasta, [FromQuery] string format = "json")
    { 
        var (filename, contentType, data) = await app.ExportarAsync(clienteId, desde, hasta, format); 
        return File(data, contentType, filename); 
    }
}
