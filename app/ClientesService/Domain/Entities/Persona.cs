namespace ClientesService.Domain.Entities; 
public class Persona{
    public long Id{get;private set;} 
    public string Nombre{get;private set;}=default!; 
    public string? Genero{get;private set;} 
    public int? Edad{get;private set;} 
    public string? Identificacion{get;private set;} 
    public string? Direccion{get;private set;} 
    public string? Telefono{get;private set;} 
    private Persona(){} 
    public Persona(string n,string? g,int? e,string? i,string? d,string? t){
        Nombre=n;Genero=g;Edad=e;Identificacion=i;Direccion=d;Telefono=t;
    } 
    public void Update(string n,string? g,int? e,string? i,string? d,string? t){
        Nombre=n;Genero=g;Edad=e;Identificacion=i;Direccion=d;Telefono=t;
    }
}