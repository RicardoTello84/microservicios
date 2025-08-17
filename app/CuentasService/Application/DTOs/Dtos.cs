namespace CuentasService.Application.DTOs; 
public record CuentaCreateRequest(string NumeroCuenta,string TipoCuenta,decimal SaldoInicial,bool Estado,long ClienteId,string? ClienteNombre); 
public record CuentaResponse(long Id,string NumeroCuenta,string TipoCuenta,decimal Saldo,bool Estado,long ClienteId,string? ClienteNombre); 
public record MovimientoCreateRequest(long CuentaId,string TipoMovimiento,decimal Valor); 
public record MovimientoResponse(long Id,DateOnly Fecha,string TipoMovimiento,decimal Valor,decimal Saldo,long CuentaId); 
public record ReporteLinea(DateOnly Fecha,string Cliente,string NumeroCuenta,string Tipo,decimal SaldoInicial,bool Estado,decimal Movimiento,decimal SaldoDisponible);