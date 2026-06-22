using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Data;

public class ContextoAplicacion : DbContext
{
    public ContextoAplicacion(DbContextOptions<ContextoAplicacion> options) 
    :base(options){}

    public DbSet<Departamento> Departamentos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContextoAplicacion).Assembly);
    }
}