using ClientesService.Domain.Entities; 
using Microsoft.EntityFrameworkCore; 
namespace ClientesService.Infrastructure.Persistence; 
public class ClientesDbContext(DbContextOptions<ClientesDbContext> options):DbContext(options){ 
    public DbSet<Persona> Personas=>Set<Persona>(); 
    public DbSet<Cliente> Clientes=>Set<Cliente>(); 
    protected override void OnModelCreating(ModelBuilder b){ 
        b.Entity<Persona>(cfg=>{cfg.ToTable("Personas"); 
            cfg.HasKey(x=>x.Id); 
            cfg.Property(x=>x.Nombre).IsRequired().HasMaxLength(120);}); 
        b.Entity<Cliente>(cfg=>{cfg.ToTable("Clientes"); 
            cfg.HasKey(x=>x.ClienteId); cfg.Property<long>(nameof(Cliente.ClienteId)).ValueGeneratedOnAdd(); 
            cfg.Property(x=>x.Contrasena).IsRequired(); cfg.Property(x=>x.Estado).HasDefaultValue(true); 
            cfg.HasOne<Persona>().WithMany().HasForeignKey(x=>x.PersonaId).OnDelete(DeleteBehavior.Cascade);}); 
    }
}