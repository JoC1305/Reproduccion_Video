using Dominio;

namespace Aplicacion.Departamento.Queries;

public interface IDepartamentoGetAll
{
    Task<IList<DepartamentoGetAllDto>> Ejecutar();
}

public class DepartamentoGetAll : IDepartamentoGetAll
{
    private readonly IDepartamentoRepositorio _departamentoRepositorio;

    public DepartamentoGetAll(IDepartamentoRepositorio departamentoRepositorio)
    {
        _departamentoRepositorio = departamentoRepositorio;
    }

    public async Task<IList<DepartamentoGetAllDto>> Ejecutar()
    {
        var departamentos = await _departamentoRepositorio.ObtenerTodosAsync();
        return departamentos.Select(d => new DepartamentoGetAllDto(d.Id, d.Nombre.Valor)).ToList();
    }
}

public record DepartamentoGetAllDto(int Id, string Nombre);
