using Dominio;

namespace Aplicacion.Departamento.Queries;

public interface IDepartamentoGetById
{
    Task<DepartamentoGetByIdDto?> Ejecutar(int id);
}

public class DepartamentoGetById : IDepartamentoGetById
{
    private readonly IDepartamentoRepositorio _departamentoRepositorio;

    public DepartamentoGetById(IDepartamentoRepositorio departamentoRepositorio)
    {
        _departamentoRepositorio = departamentoRepositorio;
    }

    public async Task<DepartamentoGetByIdDto?> Ejecutar(int id)
    {
        var departamentos = await _departamentoRepositorio.ObtenerPorIdAsync(id);
        if (departamentos == null)
        {
            return null;
        }
        return new DepartamentoGetByIdDto(departamentos.Id, departamentos.Nombre.Valor);
    }
}

public record DepartamentoGetByIdDto(int Id, string Nombre);
