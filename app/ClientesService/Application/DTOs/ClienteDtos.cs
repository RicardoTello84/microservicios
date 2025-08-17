namespace ClientesService.Application.DTOs; 
public record ClienteCreateRequest(string Nombre,string? Genero,int? Edad,string? Identificacion,string? Direccion,string? Telefono,string Contrasena,bool Estado); 
public record ClienteResponse(long ClienteId,long PersonaId,string Nombre,bool Estado);