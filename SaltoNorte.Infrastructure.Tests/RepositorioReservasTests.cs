using Microsoft.EntityFrameworkCore;
using SaltoNorte.Domain;
using SaltoNorte.Infrastructure.BaseDeDatos;
using SaltoNorte.Infrastructure.Repositorios;
using Xunit;

namespace SaltoNorte.Infrastructure.Tests
{
    public class RepositorioReservasTests
    {
        [Fact]
        public void GuardarCambios_PersisteLaConfirmacionYElImporteCobrado()
        {
            string nombreBase = $"SaltoNorte_Pruebas_{Guid.NewGuid():N}";
            string conexion = $"Server=localhost;Database={nombreBase};" +
                "Trusted_Connection=True;TrustServerCertificate=True";

            var opciones = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(conexion)
                .Options;

            var ahora = new DateTimeOffset(2026, 12, 6, 9, 0, 0, TimeSpan.FromHours(-3));

            try
            {
                int reservaId;
                int socioId;

                using (var preparacion = new AppDbContext(opciones))
                {
                    preparacion.Database.Migrate();

                    var socio = new Socio("Ana", "ana@example.com", CategoriaSocio.Regular);
                    var tipo = new TipoEspacio("Fútbol", 500m);
                    var cancha = new Espacio("Cancha principal", 10, tipo);
                    var reserva = Reserva.Crear(
                        socio, cancha, ahora.AddHours(3), ahora.AddHours(5), ahora, 1000m);

                    preparacion.Reservas.Add(reserva);
                    preparacion.SaveChanges();

                    reservaId = reserva.Id;
                    socioId = socio.Id;
                }

                using (var escritura = new AppDbContext(opciones))
                {
                    var repositorio = new RepositorioReservas(escritura);
                    var reserva = repositorio.ObtenerPorId(reservaId);

                    Assert.NotNull(reserva);
                    reserva.ConfirmarPago(ahora.AddMinutes(5));
                    repositorio.GuardarCambios(reserva);
                }

                using (var lectura = new AppDbContext(opciones))
                {
                    var repositorio = new RepositorioReservas(lectura);
                    var guardada = repositorio.ObtenerPorId(reservaId);

                    Assert.NotNull(guardada);
                    Assert.Equal(EstadoReserva.Confirmada, guardada.Estado);
                    Assert.Equal(1000m, guardada.ImporteCobrado);
                    Assert.Equal(socioId, guardada.Socio.Id);
                    Assert.Equal("Fútbol", guardada.Espacio.Tipo.Nombre);
                }
            }
            finally
            {
                using var limpieza = new AppDbContext(opciones);
                limpieza.Database.EnsureDeleted();
            }
        }
    }
}
