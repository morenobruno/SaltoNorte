using SaltoNorte.Domain;
using Xunit;

namespace SaltoNorte.Domain.Tests
{
    public class DisponibilidadTests
    {
        private readonly DateTimeOffset _ahora =
            new DateTimeOffset(2026, 12, 6, 9, 0, 0, TimeSpan.FromHours(-3));

        private readonly ServicioDeReservas _servicio =
            new ServicioDeReservas(new CalculadorPrecio(Array.Empty<ReglaPrecio>()));

        private readonly Socio _socio =
            new Socio("Ana", "ana@example.com", CategoriaSocio.Regular);

        private readonly Espacio _cancha;
        private readonly Espacio _mitadA;
        private readonly Espacio _mitadB;

        public DisponibilidadTests()
        {
            var tipo = new TipoEspacio("Fútbol", 500m);

            _cancha = new Espacio("Cancha completa", 22, tipo);
            _mitadA = new Espacio("Mitad A", 10, tipo, _cancha);
            _mitadB = new Espacio("Mitad B", 10, tipo, _cancha);
        }

        private Reserva ReservarDosHoras(Espacio espacio)
        {
            return _servicio.Reservar(
                _socio, espacio, _ahora.AddHours(3), _ahora.AddHours(5),
                Array.Empty<Reserva>(), _ahora);
        }

        private bool EstaDisponible(Espacio espacio, Reserva existente, int horasHastaInicio)
        {
            DateTimeOffset inicio = _ahora.AddHours(horasHastaInicio);

            return _servicio.PuedeReservarse(
                espacio, inicio, inicio.AddHours(1), new[] { existente }, _ahora);
        }

        [Fact]
        public void ReservarCanchaCompleta_BloqueaAmbasMitades()
        {
            Reserva reserva = ReservarDosHoras(_cancha);

            Assert.False(EstaDisponible(_mitadA, reserva, 4));
            Assert.False(EstaDisponible(_mitadB, reserva, 4));
        }

        [Fact]
        public void ReservarUnaMitad_BloqueaLaCanchaCompletaYDejaLibreLaOtraMitad()
        {
            Reserva reserva = ReservarDosHoras(_mitadA);

            Assert.False(EstaDisponible(_cancha, reserva, 4));
            Assert.True(EstaDisponible(_mitadB, reserva, 4));
        }

        [Fact]
        public void ConsultarAlFinalDelTurno_DejaReservarElTurnoSiguiente()
        {
            Reserva reserva = ReservarDosHoras(_cancha);

            Assert.True(EstaDisponible(_cancha, reserva, 5));
        }
    }
}
