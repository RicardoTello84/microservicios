namespace ClientesService.Domain.Entities; 
public class Cliente{    
    public long ClienteId{get;private set;} 
    public long PersonaId{get;private set;} 
    public string Contrasena{get;private set;}=default!; 
    public bool Estado{get;private set;}=true;
    private Cliente() { }
    public Cliente(long personaId, string contrasena, bool estado)
    {
        PersonaId = personaId;
        Contrasena = contrasena;
        Estado = estado;
    }
    public void Activar()=>Estado=true; 
    public void Desactivar()=>Estado=false; 
    public void CambiarContrasena(string n)=>Contrasena=n;
}