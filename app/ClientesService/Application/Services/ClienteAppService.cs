
using ClientesService.Application.DTOs;
using ClientesService.Domain.Entities;
using ClientesService.Interfaces;

namespace ClientesService.Application.Services;
public class ClienteAppService(IClienteRepository clientes, IPersonaRepository personas, IUnitOfWork uow)
{
    public async Task<IEnumerable<ClienteResponse>> ListarAsync()
        => (await clientes.GetAllWithPersonaAsync()).Select(x => new ClienteResponse(x.cliente.ClienteId, x.cliente.PersonaId, x.persona.Nombre, x.cliente.Estado));

    public async Task<ClienteResponse?> ObtenerAsync(long clienteId)
    {
        var c = await clientes.GetByIdAsync(clienteId);
        if (c is null) return null;
        var p = await personas.GetByIdAsync(c.PersonaId);
        return p is null ? null : new ClienteResponse(c.ClienteId, c.PersonaId, p!.Nombre, c.Estado);
    }

    public async Task<ClienteResponse> CrearAsync(ClienteCreateRequest req)
    {
        var p = new Persona(req.Nombre, req.Genero, req.Edad, req.Identificacion, req.Direccion, req.Telefono);
        p = await personas.AddAsync(p);
        var c = new Cliente(p.Id, req.Contrasena, req.Estado);
        c = await clientes.AddAsync(c);
        await uow.SaveChangesAsync();
        return new ClienteResponse(c.ClienteId, c.PersonaId, p.Nombre, c.Estado);
    }

    public async Task ActualizarAsync(long clienteId, ClienteCreateRequest req)
    {
        var c = await clientes.GetByIdAsync(clienteId) ?? throw new KeyNotFoundException("Cliente no encontrado");
        var p = await personas.GetByIdAsync(c.PersonaId) ?? throw new KeyNotFoundException("Persona no encontrada");
        p.Update(req.Nombre, req.Genero, req.Edad, req.Identificacion, req.Direccion, req.Telefono);
        c.CambiarContrasena(req.Contrasena);
        if (req.Estado) c.Activar(); else c.Desactivar();
        await personas.UpdateAsync(p); await clientes.UpdateAsync(c);
        await uow.SaveChangesAsync();
    }

    public async Task EliminarAsync(long clienteId)
    {
        var c = await clientes.GetByIdAsync(clienteId) ?? throw new KeyNotFoundException("Cliente no encontrado");
        var p = await personas.GetByIdAsync(c.PersonaId) ?? throw new KeyNotFoundException("Persona no encontrada");
        await clientes.DeleteAsync(c); await personas.DeleteAsync(p);
        await uow.SaveChangesAsync();
    }
}
