using MedidaUnica.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace MedidaUnica.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Medida> Medidas => Set<Medida>();
    public DbSet<CodigoAcesso> CodigosAcesso => Set<CodigoAcesso>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
