using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Data.Repository;

public class DepartamentoRepository : IDepartamentoRepositorio
{
    private readonly ContextoAplicacion _contexto;

    public DepartamentoRepository(ContextoAplicacion contexto)
    {
        _contexto = contexto;
    }
    public async Task<List<Departamento>> ObtenerTodosAsync()
    {
        return await _contexto.Departamentos.ToListAsync();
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
