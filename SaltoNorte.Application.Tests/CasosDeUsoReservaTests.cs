using SaltoNorte.Application;
using SaltoNorte.Domain;
using SaltoNorte.Domain.Repositories;
using Xunit;

namespace SaltoNorte.Application.Tests
{
    public class CasosDeUsoReservaTests
    {
        private readonly DateTimeOffset _ahora =
            new DateTimeOffset(2026, 12, 6, 9, 0, 0, TimeSpan.FromHours(-3));

        private readonly List<string> _pasos = new();
        private readonly Reserva _reserva;
        private readonly RepositorioDePrueba _repositorio;
        private readonly ConfirmarPagoReserva _confirmarPago;
        private readonly CancelarReservaPropia _cancelar;

        public CasosDeUsoReservaTests()
        {
            var socio = new Socio("Ana", "ana@example.com", CategoriaSocio.Regular);
            var tipo = new TipoEspacio("Fútbol", 500m);
            var cancha = new Espacio("Principal", 10, tipo);

            _reserva = Reserva.Crear(
                socio, cancha, _ahora.AddHours(3), _ahora.AddHours(5), _ahora, 1000m);

            _repositorio = new RepositorioDePrueba(_reserva, _pasos);

            var publicador = new PublicadorEventosReserva();
            publicador.Suscribir(new ObservadorDePrueba(_pasos));

            _confirmarPago = new ConfirmarPagoReserva(_repositorio, publicador);
            _cancelar = new CancelarReservaPropia(_repositorio, publicador);
        }

        [Fact]
        public void ConfirmarPago_GuardaLaReservaAntesDePublicarLaConfirmacion()
        {
            _confirmarPago.Ejecutar(_reserva.Id, _ahora.AddMinutes(5));

            Assert.Equal(EstadoReserva.Confirmada, _reserva.Estado);
            Assert.Equal(new[] { "Guardar", "ReservaConfirmada" }, _pasos);
        }

        [Fact]
        public void ConfirmarPago_SiFallaElGuardado_NoPublicaElEvento()
        {
            _repositorio.FallarAlGuardar = true;

            Assert.Throws<InvalidOperationException>(
                () => _confirmarPago.Ejecutar(_reserva.Id, _ahora.AddMinutes(5)));

            Assert.Equal(new[] { "Guardar" }, _pasos);
        }

        [Fact]
        public void Cancelar_CuandoEsElTitular_GuardaYPublicaLaCancelacion()
        {
            _cancelar.Ejecutar(
                _reserva.Id, _reserva.Socio.Id, _ahora.AddMinutes(5), 60m);

            Assert.Equal(EstadoReserva.Cancelada, _reserva.Estado);
            Assert.Equal(new[] { "Guardar", "ReservaCancelada" }, _pasos);
        }

        [Fact]
        public void Cancelar_CuandoEsOtroSocio_ConservaLaReservaSinGuardarNiAvisar()
        {
            int otroSocioId = _reserva.Socio.Id + 1;

            Assert.Throws<KeyNotFoundException>(() =>
                _cancelar.Ejecutar(_reserva.Id, otroSocioId, _ahora.AddMinutes(5), 60m));

            Assert.Equal(EstadoReserva.PendienteDePago, _reserva.Estado);
            Assert.Empty(_pasos);
        }

        private class RepositorioDePrueba : IRepositorioReservas
        {
            private readonly Reserva _reserva;
            private readonly List<string> _pasos;

            public bool FallarAlGuardar { get; set; }

            public RepositorioDePrueba(Reserva reserva, List<string> pasos)
            {
                _reserva = reserva;
                _pasos = pasos;
            }

            public Reserva? ObtenerPorId(int reservaId)
            {
                return reservaId == _reserva.Id ? _reserva : null;
            }

            public IReadOnlyList<Reserva> ListarPorSocio(int socioId, int pagina, int cantidad)
            {
                if (_reserva.Socio.Id == socioId && pagina == 1 && cantidad > 0)
                {
                    return new[] { _reserva };
                }

                return Array.Empty<Reserva>();
            }
            public void GuardarCambios(Reserva reserva)
            {
                _pasos.Add("Guardar");

                if (FallarAlGuardar)
                {
                    throw new InvalidOperationException("Falló el guardado de prueba.");
                }
            }
        }

        private class ObservadorDePrueba : ObservadorReserva
        {
            private readonly List<string> _pasos;

            public ObservadorDePrueba(List<string> pasos)
            {
                _pasos = pasos;
            }

            public void AlOcurrir(EventoReserva evento)
            {
                _pasos.Add(evento.GetType().Name);
            }
        }
    }
}
