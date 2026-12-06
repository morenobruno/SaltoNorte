using Microsoft.EntityFrameworkCore;
using SaltoNorte.Application;
using SaltoNorte.Domain.Repositories;
using SaltoNorte.Infrastructure.BaseDeDatos;
using SaltoNorte.Infrastructure.Repositorios;

var builder = WebApplication.CreateBuilder(args);

var cadenaConexion = builder.Configuration.GetConnectionString("SaltoNorte")
    ?? throw new InvalidOperationException(
        "Falta la cadena de conexión 'SaltoNorte'.");

builder.Services.AddDbContext<AppDbContext>(opciones =>
    opciones.UseSqlServer(cadenaConexion));

builder.Services.AddScoped<IRepositorioReservas, RepositorioReservas>();

builder.Services.AddScoped<IRepositorioEspacios, RepositorioEspacios>();
builder.Services.AddScoped<ConsultarEspacios>();

builder.Services.AddScoped<PublicadorEventosReserva>(servicios =>
{
    var publicador = new PublicadorEventosReserva();

    foreach (var observador in servicios.GetServices<ObservadorReserva>())
    {
        publicador.Suscribir(observador);
    }

    return publicador;
});

builder.Services.AddScoped<ConfirmarPagoReserva>();
builder.Services.AddScoped<CancelarReservaPropia>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(opciones =>
    {
        opciones.SwaggerEndpoint("/openapi/v1.json", "SaltoNorte API");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
