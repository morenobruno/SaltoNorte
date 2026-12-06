using Microsoft.EntityFrameworkCore;
using SaltoNorte.Infrastructure.BaseDeDatos;
using SaltoNorte.Domain.Repositories;
using SaltoNorte.Infrastructure.Repositorios;

var builder = WebApplication.CreateBuilder(args);

var cadenaConexion = builder.Configuration.GetConnectionString("SaltoNorte")
    ?? throw new InvalidOperationException(
        "Falta la cadena de conexión 'SaltoNorte'.");

builder.Services.AddDbContext<AppDbContext>(opciones =>
    opciones.UseSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioReservas, RepositorioReservas>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
