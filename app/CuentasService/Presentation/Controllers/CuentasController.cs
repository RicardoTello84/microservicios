
using CuentasService.Application.DTOs;
using CuentasService.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CuentasService.Presentation.Controllers;
[ApiController]
[Route("api/[controller]")]
public class CuentasController(CuentaAppService app, CuentasService.Interfaces.IMessageBus bus) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> Get() => Ok(await app.ListarAsync());
    [HttpGet("{id:long}")] public async Task<IActionResult> GetById(long id) => (await app.ObtenerAsync(id)) is { } c ? Ok(c) : NotFound();
    [HttpPost] public async Task<IActionResult> Post([FromBody] CuentaCreateRequest req)
    {
        var created = await app.CrearAsync(req);
        await bus.PublishAsync("cuentas.creadas", System.Text.Json.JsonSerializer.Serialize(created));
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
    [HttpPut("{id:long}")] public async Task<IActionResult> Put(long id, [FromBody] CuentaCreateRequest req) { await app.ActualizarAsync(id, req); return NoContent(); }
    [HttpDelete("{id:long}")] public async Task<IActionResult> Delete(long id) { await app.EliminarAsync(id); return NoContent(); }
}
