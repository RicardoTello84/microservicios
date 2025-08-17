
using CuentasService.Application.Services;
using CuentasService.Infrastructure.Persistence;
using CuentasService.Infrastructure.Repositories;
using CuentasService.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var cs = builder.Configuration.GetConnectionString("SqlServer") ?? "Server=.,1433;Database=dbCuentas;User Id=sa;Password=Mvr$080230;Trusted_Connection=False;MultipleActiveResultSets=true;Encrypt=False";
builder.Services.AddDbContext<CuentasDbContext>(o => o.UseSqlServer(cs));
builder.Services.AddScoped<CuentaAppService>();
builder.Services.AddScoped<MovimientoAppService>();
builder.Services.AddScoped<ReporteAppService>();
builder.Services.AddScoped<ICuentaRepository, CuentaRepository>();
builder.Services.AddScoped<IMovimientoRepository, MovimientoRepository>();
builder.Services.AddScoped<IReporteRepository, ReporteRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Messaging (RabbitMQ)
builder.Services.AddSingleton<CuentasService.Interfaces.IMessageBus>(sp =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    var host = cfg["RabbitMQ:Host"] ?? "localhost";
    var port = int.TryParse(cfg["RabbitMQ:Port"], out var p) ? p : 5672;
    var user = cfg["RabbitMQ:User"] ?? "guest";
    var pass = cfg["RabbitMQ:Pass"] ?? "guest";
    return new CuentasService.Infrastructure.Messaging.RabbitMqMessageBus(host, port, user, pass);
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
//app.UseSwaggerUI();
app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "Cuentas API v1"); });
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger", permanent: false));
app.MapGet("/health", () => Results.Ok("OK"));
app.Run();
