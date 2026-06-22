using Dominio;

namespace Infraestructura.Data.Repository;

public class DepartamentoRepository : IDepartamentoRepositorio
{
    public async Task<List<Departamento>> ObtenerTodosAsync()
    {
        return await Task.FromResult(
            new List<Departamento>
            {
                new() { Id = 1, Nombre = "Departamento 1" },
                new() { Id = 2, Nombre = "Departamento 2" },
                new() { Id = 3, Nombre = "Departamento 3" },
            }
        );
    }

    public Task<Departamento?> ObtenerPorIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task AgregarAsync(Departamento departamento)
    {
        throw new NotImplementedException();
    }

    public Task ActualizarAsync(Departamento departamento)
    {
        throw new NotImplementedException();
    }

    public Task EliminarAsync(int id)
    {
        throw new NotImplementedException();
    }
}
