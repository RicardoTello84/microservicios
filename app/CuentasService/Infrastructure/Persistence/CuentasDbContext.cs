using CuentasService.Domain.Entities; 
using Microsoft.EntityFrameworkCore; 
namespace CuentasService.Infrastructure.Persistence; 
public class CuentasDbContext(DbContextOptions<CuentasDbContext> options):DbContext(options){ 
    public DbSet<Cuenta> Cuentas=>Set<Cuenta>(); 
    public DbSet<Movimiento> Movimientos=>Set<Movimiento>(); 
    protected override void OnModelCreating(ModelBuilder b)
    { 
        b.Entity<Cuenta>(cfg=>{cfg.ToTable("Cuentas"); 
            cfg.HasKey(x=>x.Id); 
            cfg.Property(x=>x.Id).ValueGeneratedOnAdd(); 
            cfg.HasIndex(x=>x.NumeroCuenta).IsUnique();}); 
        
        b.Entity<Movimiento>(cfg=>{cfg.ToTable("Movimientos"); 
            cfg.HasKey(x=>x.Id); 
            cfg.Property(x=>x.Id).ValueGeneratedOnAdd(); 
            cfg.HasOne<Cuenta>().WithMany().HasForeignKey(x=>x.CuentaId).OnDelete(DeleteBehavior.Cascade);}); 
    }
}