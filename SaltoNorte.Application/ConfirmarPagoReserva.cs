using SaltoNorte.Domain;
using SaltoNorte.Domain.Repositories;

namespace SaltoNorte.Application
{
    public class ConfirmarPagoReserva
    {
        private readonly IRepositorioReservas _repositorio;
        private readonly PublicadorEventosReserva _publicador;

        public ConfirmarPagoReserva(
            IRepositorioReservas repositorio,
            PublicadorEventosReserva publicador)
        {
            ArgumentNullException.ThrowIfNull(repositorio);
            ArgumentNullException.ThrowIfNull(publicador);

            _repositorio = repositorio;
            _publicador = publicador;
        }

        public void Ejecutar(int reservaId, DateTimeOffset ahora)
        {
            Reserva? reserva = _repositorio.ObtenerPorId(reservaId);

            if (reserva is null)
            {
                throw new KeyNotFoundException(
                    $"No se encontró la reserva con el identificador {reservaId}.");
            }

            reserva.ConfirmarPago(ahora);
            _repositorio.GuardarCambios(reserva);

            var evento = new ReservaConfirmada(reserva.Id, reserva.Socio.Id);
            _publicador.Publicar(evento);
        }
    }
}
