using ClientesService.Domain.Entities; 
namespace ClientesService.Interfaces; 
public interface IPersonaRepository{
    Task<Persona?> GetByIdAsync(long id);
    Task<Persona> AddAsync(Persona persona);
    Task UpdateAsync(Persona persona);
    Task DeleteAsync(Persona persona);
}