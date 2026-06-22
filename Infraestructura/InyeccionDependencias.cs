using Dominio;
using Infraestructura.Data;
using Infraestructura.Data.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infraestructura;

public static class InyeccionDependencias
{
    public static void AgregarInfraestructura(this IServiceCollection services)
    {
        var connectionString = services
            .BuildServiceProvider()
            .GetRequiredService<IConfiguration>()
            .GetConnectionString("AbnbDb");
        services.AddDbContext<ContextoAplicacion>(options =>
        {
            options.UseNpgsql(connectionString);
        });
        services.AddScoped<IDepartamentoRepositorio, DepartamentoRepository>();
    }
}
