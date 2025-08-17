using ClientesService.Domain.Entities; 
namespace ClientesService.Interfaces; 
public interface IClienteRepository{
    Task<Cliente?> GetByIdAsync(long id);
    Task<IEnumerable<(Cliente cliente, Persona persona)>> GetAllWithPersonaAsync();
    Task<Cliente> AddAsync(Cliente cliente);
    Task UpdateAsync(Cliente cliente);
    Task DeleteAsync(Cliente cliente);
}