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

    public async Task<Departamento?> ObtenerPorIdAsync(int id)
    {
        return await _contexto.Departamentos.FindAsync(id);
    }

    public async Task AgregarAsync(Departamento departamento)
    {
        await _contexto.Departamentos.AddAsync(departamento);
        await _contexto.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Departamento departamento)
    {
        _contexto.Departamentos.Update(departamento);
        await _contexto.SaveChangesAsync();
    }

    public async Task EliminarAsync(int id)
    {
        var departamento = await _contexto.Departamentos.FindAsync(id);
        if (departamento != null)
        {
            _contexto.Departamentos.Remove(departamento);
            await _contexto.SaveChangesAsync();
        }
    }
}
