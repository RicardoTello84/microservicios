using ClientesService.Domain.Entities; 
using ClientesService.Infrastructure.Persistence; 
using ClientesService.Interfaces; 
using Microsoft.EntityFrameworkCore; 
namespace ClientesService.Infrastructure.Repositories;
public class ClienteRepository(ClientesDbContext db):IClienteRepository{
    public async Task<Cliente?> GetByIdAsync(long id)=>await db.Clientes.FindAsync(id); 
    public async Task<IEnumerable<(Cliente cliente, Persona persona)>> GetAllWithPersonaAsync(){
        var q=from c in db.Clientes join p in db.Personas on c.PersonaId equals p.Id select new{c,p}; 
        var l=await q.ToListAsync(); 
        return l.Select(x=>(x.c,x.p));
    } 
    public async Task<Cliente> AddAsync(Cliente c){
        db.Clientes.Add(c); 
        await db.SaveChangesAsync(); 
        return c;
    } 
    public async Task UpdateAsync(Cliente c){
        db.Clientes.Update(c); 
        await db.SaveChangesAsync();
    } 
    public async Task DeleteAsync(Cliente c){
        db.Clientes.Remove(c);
        await db.SaveChangesAsync();
    }
}