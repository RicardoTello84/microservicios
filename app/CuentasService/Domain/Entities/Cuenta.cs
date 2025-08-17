namespace CuentasService.Domain.Entities; 
public class Cuenta{
    public long Id{get;private set;} 
    public string NumeroCuenta{get;private set;}=default!; 
    public string TipoCuenta{get;private set;}=default!; 
    public decimal Saldo{get;private set;} 
    public bool Estado{get;private set;}=true; 
    public long ClienteId{get;private set;} 
    public string? ClienteNombre{get;private set;} 
    private Cuenta(){} 
    public Cuenta(string n,string t,decimal s,bool e,long cid,string? cn){
        NumeroCuenta=n;TipoCuenta=t;Saldo=s;Estado=e;ClienteId=cid;ClienteNombre=cn;
    } 
    public void Actualizar(string n,string t,bool e,string? cn){
        NumeroCuenta=n;TipoCuenta=t;Estado=e;ClienteNombre=cn;
    } 
    public decimal AplicarMovimiento(decimal v){
        var nuevo=Saldo+v; 
        if(nuevo<0) throw new InvalidOperationException("Saldo no disponible"); 
        Saldo=nuevo; 
        return Saldo;
    }
}