namespace CuentasService.Interfaces; 
public interface IUnitOfWork{
    Task<int> SaveChangesAsync(System.Threading.CancellationToken ct=default);
}