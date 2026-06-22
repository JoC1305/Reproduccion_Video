namespace Dominio;

public class Departamento
{
    public int Id { get; set; }
    public Nombre Nombre { get; set; } = new Nombre(string.Empty);
    //public Dinero Precio { get; set; } = new Dinero(0, Moneda.USD);
}

public record Nombre(string Valor);
public record Dinero(decimal Valor, Moneda Moneda);
public record Moneda
{
    public static Moneda USD => new Moneda("USD");
    public static Moneda EUR => new Moneda("EUR");
    public string Codigo { get; private init; }
    private Moneda(string codigo)
    {
        Codigo = codigo;
    }
}

public interface IDepartamentoRepositorio
{
    Task<List<Departamento>> ObtenerTodosAsync();
    Task<Departamento?> ObtenerPorIdAsync(int id);
    Task AgregarAsync(Departamento departamento);
    Task ActualizarAsync(Departamento departamento);
    Task EliminarAsync(int id);
}
