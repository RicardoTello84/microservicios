
using CuentasService.Application.DTOs;
using CuentasService.Domain.Entities;
using CuentasService.Interfaces;

namespace CuentasService.Application.Services;
public class CuentaAppService(ICuentaRepository cuentas, IUnitOfWork uow)
{
    public async Task<IEnumerable<CuentaResponse>> ListarAsync()
        => (await cuentas.ListAsync()).Select(c => new CuentaResponse(c.Id, c.NumeroCuenta, c.TipoCuenta, c.Saldo, c.Estado, c.ClienteId, c.ClienteNombre));
    public async Task<CuentaResponse?> ObtenerAsync(long id)
    { var c = await cuentas.GetByIdAsync(id); return c is null ? null : new CuentaResponse(c.Id,c.NumeroCuenta,c.TipoCuenta,c.Saldo,c.Estado,c.ClienteId,c.ClienteNombre); }
    public async Task<CuentaResponse> CrearAsync(CuentaCreateRequest req)
    { var c = await cuentas.AddAsync(new Cuenta(req.NumeroCuenta, req.TipoCuenta, req.SaldoInicial, req.Estado, req.ClienteId, req.ClienteNombre)); await uow.SaveChangesAsync(); return new CuentaResponse(c.Id,c.NumeroCuenta,c.TipoCuenta,c.Saldo,c.Estado,c.ClienteId,c.ClienteNombre); }
    public async Task ActualizarAsync(long id, CuentaCreateRequest req)
    { var c = await cuentas.GetByIdAsync(id) ?? throw new KeyNotFoundException("Cuenta no encontrada"); c.Actualizar(req.NumeroCuenta, req.TipoCuenta, req.Estado, req.ClienteNombre); await cuentas.UpdateAsync(c); await uow.SaveChangesAsync(); }
    public async Task EliminarAsync(long id)
    { var c = await cuentas.GetByIdAsync(id) ?? throw new KeyNotFoundException("Cuenta no encontrada"); await cuentas.DeleteAsync(c); await uow.SaveChangesAsync(); }
}
