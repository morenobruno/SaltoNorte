using SaltoNorte.Domain;
using Xunit;

namespace SaltoNorte.Domain.Tests
{
    public class ReservaTests
    {
        private static readonly DateTimeOffset Ahora =
            new DateTimeOffset(2026, 12, 6, 9, 0, 0, TimeSpan.FromHours(-3));

        private static Reserva CrearReservaPendiente(int horasDeAnticipacion = 3)
        {
            var socio = new Socio("Ana", "ana@example.com", CategoriaSocio.Regular);
            var tipo = new TipoEspacio("Fútbol", 500m);
            var cancha = new Espacio("Cancha principal", 10, tipo);

            DateTimeOffset inicio = Ahora.AddHours(horasDeAnticipacion);

            return Reserva.Crear(
                socio, cancha, inicio, inicio.AddHours(2), Ahora, 1000m);
        }

        [Fact]
        public void ConfirmarPago_AntesDeLos30Minutos_ConfirmaYCobra()
        {
            Reserva reserva = CrearReservaPendiente();

            reserva.ConfirmarPago(Ahora.AddMinutes(30).AddSeconds(-1));

            Assert.Equal(EstadoReserva.Confirmada, reserva.Estado);
            Assert.Equal(1000m, reserva.ImporteCobrado);
        }

        [Fact]
        public void ConfirmarPago_AlCumplirse30Minutos_VenceLaReservaSinCobrar()
        {
            Reserva reserva = CrearReservaPendiente();

            Assert.Throws<InvalidOperationException>(
                () => reserva.ConfirmarPago(Ahora.AddMinutes(30)));

            Assert.Equal(EstadoReserva.Vencida, reserva.Estado);
            Assert.Equal(0m, reserva.ImporteCobrado);
        }

        [Theory]
        [InlineData(0, 1000, 0)]
        [InlineData(1, 600, 400)]
        public void Cancelar_ReservaConfirmada_ReintegraSegunLaAnticipacion(
            int segundosDespuesDelLimite, int reintegroEsperado, int netoEsperado)
        {
            Reserva reserva = CrearReservaPendiente(horasDeAnticipacion: 48);
            reserva.ConfirmarPago(Ahora.AddMinutes(5));

            DateTimeOffset momentoDeCancelacion = reserva.InicioUtc
                .AddHours(-24)
                .AddSeconds(segundosDespuesDelLimite);

            reserva.Cancelar(momentoDeCancelacion, porcentajeReintegroTardio: 60m);

            Assert.Equal(EstadoReserva.Cancelada, reserva.Estado);
            Assert.Equal(1000m, reserva.ImporteCobrado);
            Assert.Equal((decimal)reintegroEsperado, reserva.ImporteReintegrado);
            Assert.Equal((decimal)netoEsperado, reserva.ImporteNeto);
        }

        [Fact]
        public void Cancelar_ReservaPendiente_CancelaSinCobroNiReintegro()
        {
            Reserva reserva = CrearReservaPendiente();

            reserva.Cancelar(Ahora.AddMinutes(10), porcentajeReintegroTardio: 60m);

            Assert.Equal(EstadoReserva.Cancelada, reserva.Estado);
            Assert.Equal(0m, reserva.ImporteCobrado);
            Assert.Equal(0m, reserva.ImporteReintegrado);
            Assert.Equal(0m, reserva.ImporteNeto);
        }
    }
}