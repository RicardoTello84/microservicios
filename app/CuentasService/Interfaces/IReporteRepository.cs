using CuentasService.Application.DTOs; 
namespace CuentasService.Interfaces; 
public interface IReporteRepository{
    Task<IEnumerable<CuentasService.Application.DTOs.ReporteLinea>> ObtenerAsync(long clienteId, DateOnly desde, DateOnly hasta);
}