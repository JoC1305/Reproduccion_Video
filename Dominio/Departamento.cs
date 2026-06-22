namespace Dominio;

public class Departamento
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public interface IDepartamentoRepositorio
{
    Task<List<Departamento>> ObtenerTodosAsync();
    Task<Departamento?> ObtenerPorIdAsync(int id);
    Task AgregarAsync(Departamento departamento);
    Task ActualizarAsync(Departamento departamento);
    Task EliminarAsync(int id);
}
