using ClientesService.Interfaces; 
namespace ClientesService.Infrastructure.Persistence; 
public class UnitOfWork:IUnitOfWork{
    public Task<int> SaveChangesAsync(System.Threading.CancellationToken ct=default)=>Task.FromResult(0);
}