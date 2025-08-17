namespace CuentasService.Domain.Entities; 
public class Movimiento{
    public long Id{get;private set;} 
    public long CuentaId{get;private set;} 
    public DateOnly Fecha{get;private set;} 
    public string TipoMovimiento{get;private set;}=default!; 
    public decimal Valor{get;private set;} 
    public decimal Saldo{get;private set;} 
    private Movimiento(){} 
    public Movimiento(long c,DateOnly f,string t,decimal v,decimal s){
        CuentaId=c;Fecha=f;TipoMovimiento=t;Valor=v;Saldo=s;
    }
}