
using CuentasService.Application.DTOs;
using CuentasService.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CuentasService.Presentation.Controllers;
[ApiController]
[Route("api/[controller]")]
public class MovimientosController(MovimientoAppService app, CuentasService.Interfaces.IMessageBus bus) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] MovimientoCreateRequest req)
    {
        try
        {
            var mov = await app.RegistrarAsync(req);
            await bus.PublishAsync("movimientos.registrados", System.Text.Json.JsonSerializer.Serialize(mov));
            return Created($"/api/movimientos/{mov.Id}", mov);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
