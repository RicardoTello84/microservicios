
using CuentasService.Application.DTOs;
using CuentasService.Domain.Entities;
using CuentasService.Interfaces;

namespace CuentasService.Application.Services;
public class MovimientoAppService(ICuentaRepository cuentas, IMovimientoRepository movimientos, IUnitOfWork uow)
{
    public async Task<MovimientoResponse> RegistrarAsync(MovimientoCreateRequest req)
    {
        var c = await cuentas.GetByIdAsync(req.CuentaId) ?? throw new KeyNotFoundException("Cuenta no encontrada");
        var nuevoSaldo = c.AplicarMovimiento(req.Valor);
        var mov = await movimientos.AddAsync(new Movimiento(c.Id, DateOnly.FromDateTime(DateTime.UtcNow), req.TipoMovimiento, req.Valor, nuevoSaldo));
        await cuentas.UpdateAsync(c); await uow.SaveChangesAsync();
        return new MovimientoResponse(mov.Id, mov.Fecha, mov.TipoMovimiento, mov.Valor, mov.Saldo, mov.CuentaId);
    }
}
