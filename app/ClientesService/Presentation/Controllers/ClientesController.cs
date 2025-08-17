
using ClientesService.Application.DTOs;
using ClientesService.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientesService.Presentation.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ClientesController(ClienteAppService app, ClientesService.Interfaces.IMessageBus bus) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> Get() => Ok(await app.ListarAsync());
    
    [HttpGet("{id:long}")] public async Task<IActionResult> GetById(long id) => (await app.ObtenerAsync(id)) is { } r ? Ok(r) : NotFound();
    
    [HttpPost] public async Task<IActionResult> Post([FromBody] ClienteCreateRequest req)
    {
        var created = await app.CrearAsync(req);
        await bus.PublishAsync("clientes.creados", System.Text.Json.JsonSerializer.Serialize(created));
        return CreatedAtAction(nameof(GetById), new { id = created.ClienteId }, created);
    }
    
    [HttpPut("{id:long}")] public async Task<IActionResult> Put(long id, [FromBody] ClienteCreateRequest req) { 
        await app.ActualizarAsync(id, req); return NoContent(); 
    }
    
    [HttpDelete("{id:long}")] public async Task<IActionResult> Delete(long id) { 
        await app.EliminarAsync(id); return NoContent(); 
    }
}
