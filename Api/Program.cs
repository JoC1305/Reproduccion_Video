using Aplicacion.Departamento.Queries;
using Dominio;
using Infraestructura;
using Infraestructura.Data;
using Infraestructura.Data.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.AddServiceDefaults();
builder.Services.AddOpenApi();

builder.Services.AgregarInfraestructura();

builder.Services.AddScoped<IDepartamentoGetAll, DepartamentoGetAll>();
builder.Services.AddScoped<IDepartamentoGetById, DepartamentoGetById>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ContextoAplicacion>();
    dbContext.Database.EnsureDeleted();
    dbContext.Database.EnsureCreated();
    if (!dbContext.Departamentos.Any())
    {
        dbContext.Departamentos.AddRange(
            new Dominio.Departamento { Nombre = new Nombre("Departamento 1") },
            new Dominio.Departamento { Nombre = new Nombre("Departamento 2") },
            new Dominio.Departamento { Nombre = new Nombre("Departamento 3") }
        );
        dbContext.SaveChanges();
    }
}
app.MapGet(
    "/departamentos/{id}",
    async (int id, IDepartamentoGetById departamentoGetById) =>
    {
        var departamento = await departamentoGetById.Ejecutar(id);
        if (departamento == null)
        {
            return Results.NotFound();
        }
        return Results.Ok(departamento);
    }
);

app.MapGet(
    "/departamentos",
    async (IDepartamentoGetAll departamentoGetAll) =>
    {
        var departamentos = await departamentoGetAll.Ejecutar();
        return Results.Ok(departamentos);
    }
);

app.UseHttpsRedirection();

app.Run();
