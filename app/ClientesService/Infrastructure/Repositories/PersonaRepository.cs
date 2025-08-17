using ClientesService.Domain.Entities; 
using ClientesService.Infrastructure.Persistence; 
using ClientesService.Interfaces; 
using Microsoft.EntityFrameworkCore; 
namespace ClientesService.Infrastructure.Repositories; 
public class PersonaRepository(ClientesDbContext db):IPersonaRepository{
    public async Task<Persona?> GetByIdAsync(long id)=>await db.Personas.FindAsync(id); 
    public async Task<Persona> AddAsync(Persona p){
        db.Personas.Add(p); await db.SaveChangesAsync(); return p;
    } 
    public async Task UpdateAsync(Persona p){
        db.Personas.Update(p); await db.SaveChangesAsync();
    } 
    public async Task DeleteAsync(Persona p){
        db.Personas.Remove(p); await db.SaveChangesAsync();
    }
}