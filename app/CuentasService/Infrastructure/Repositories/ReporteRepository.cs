using CuentasService.Application.DTOs; 
using CuentasService.Infrastructure.Persistence; 
using CuentasService.Interfaces; 
using Microsoft.EntityFrameworkCore; 
namespace CuentasService.Infrastructure.Repositories; 
public class ReporteRepository(CuentasDbContext db):IReporteRepository{ 
    public async Task<IEnumerable<ReporteLinea>> ObtenerAsync(long clienteId, DateOnly desde, DateOnly hasta)
    { 
        var q= from c in db.Cuentas join m in db.Movimientos on c.Id equals m.CuentaId 
               where c.ClienteId==clienteId && m.Fecha>=desde && m.Fecha<=hasta 
               orderby m.Fecha 
               select new ReporteLinea(m.Fecha, c.ClienteNombre ?? clienteId.ToString(), c.NumeroCuenta, c.TipoCuenta, m.Saldo - m.Valor, c.Estado, m.Valor, m.Saldo); 
        return await q.ToListAsync(); 
    } 
}