using Microsoft.EntityFrameworkCore;
using SaltoNorte.Domain;
using SaltoNorte.Infrastructure.BaseDeDatos;
using SaltoNorte.Infrastructure.Repositorios;
using Xunit;

namespace SaltoNorte.Infrastructure.Tests
{
    public class AltaReservaConcurrenteTests
    {
        [Fact]
        public async Task Crear_DosSociosEnLaMismaFranja_PersisteUnaSolaReserva()
        {
            string nombreBase = $"SaltoNorte_Concurrencia_{Guid.NewGuid():N}";
            string conexion = $"Server=localhost;Database={nombreBase};" +
                "Trusted_Connection=True;TrustServerCertificate=True";

            var opciones = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(conexion)
                .Options;

            var ahora = new DateTimeOffset(
                2026, 12, 7, 9, 0, 0, TimeSpan.FromHours(-3));

            var inicio = ahora.AddDays(1);
            var fin = inicio.AddHours(1);

            try
            {
                int socioAnaId;
                int socioBrunoId;
                int espacioId;

                using (var preparacion = new AppDbContext(opciones))
                {
                    await preparacion.Database.MigrateAsync();

                    var ana = new Socio(
                        "Ana", "ana@example.com", CategoriaSocio.Regular);
                    var bruno = new Socio(
                        "Bruno", "bruno@example.com", CategoriaSocio.Regular);
                    var cancha = new Espacio(
                        "Cancha de concurrencia", 10, new TipoEspacio("Fútbol", 1000m));

                    preparacion.Socios.AddRange(ana, bruno);
                    preparacion.Espacios.Add(cancha);
                    await preparacion.SaveChangesAsync();

                    socioAnaId = ana.Id;
                    socioBrunoId = bruno.Id;
                    espacioId = cancha.Id;
                }

                using var salida = new Barrier(2);

                int? IntentarReservar(int socioId)
                {
                    using var contexto = new AppDbContext(opciones);
                    var disponibilidad = new RepositorioDisponibilidad(contexto);
                    var alta = new AltaReservaSql(contexto, disponibilidad);
                    var servicio = new ServicioDeReservas(
                        new CalculadorPrecio(Array.Empty<ReglaPrecio>()));

                    // Ambos intentos quedan listos antes de empezar el alta.
                    if (!salida.SignalAndWait(TimeSpan.FromSeconds(15)))
                    {
                        throw new TimeoutException(
                            "Los dos intentos no llegaron al punto de partida.");
                    }

                    try
                    {
                        var reserva = alta.Crear(
                            socioId,
                            espacioId,
                            inicio,
                            fin,
                            (socio, espacio, candidatas) => servicio.Reservar(
                                socio, espacio, inicio, fin, candidatas, ahora));

                        return reserva.Id;
                    }
                    catch (InvalidOperationException error) when (
                        error.Message.StartsWith("Otra operación coincidió") ||
                        error.Message == "El espacio no se puede reservar en la franja solicitada.")
                    {
                        // El otro intento ganó la franja.
                        return null;
                    }
                }

                var intentoAna = Task.Run(() => IntentarReservar(socioAnaId));
                var intentoBruno = Task.Run(() => IntentarReservar(socioBrunoId));

                int?[] resultados = await Task.WhenAll(intentoAna, intentoBruno);

                Assert.Single(resultados.Where(id => id.HasValue));
                Assert.Single(resultados.Where(id => !id.HasValue));

                using var lectura = new AppDbContext(opciones);
                var guardada = Assert.Single(await lectura.Reservas
                    .Include(r => r.Socio)
                    .Include(r => r.Espacio)
                    .ToListAsync());

                int ganador = resultados[0].HasValue ? socioAnaId : socioBrunoId;

                Assert.Equal(ganador, guardada.Socio.Id);
                Assert.Equal(resultados[0] ?? resultados[1], (int?)guardada.Id);
                Assert.Equal(espacioId, guardada.Espacio.Id);
                Assert.Equal(inicio, guardada.InicioUtc);
                Assert.Equal(fin, guardada.FinUtc);
                Assert.Equal(EstadoReserva.PendienteDePago, guardada.Estado);
            }
            finally
            {
                using var limpieza = new AppDbContext(opciones);
                await limpieza.Database.EnsureDeletedAsync();
            }
        }
    }
}