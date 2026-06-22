using Aplicacion.Departamento.Queries;
using Dominio;
using Infraestructura.Data.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IDepartamentoGetAll, DepartamentoGetAll>();

builder.Services.AddScoped<IDepartamentoRepositorio, DepartamentoRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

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
