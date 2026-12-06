using SaltoNorte.Domain;
using SaltoNorte.Domain.Repositories;

namespace SaltoNorte.Application
{
    public class CancelarReservaPropia
    {
        private readonly IRepositorioReservas _repositorio;
        private readonly PublicadorEventosReserva _publicador;

        public CancelarReservaPropia(
            IRepositorioReservas repositorio,
            PublicadorEventosReserva publicador)
        {
            ArgumentNullException.ThrowIfNull(repositorio);
            ArgumentNullException.ThrowIfNull(publicador);

            _repositorio = repositorio;
            _publicador = publicador;
        }

        public void Ejecutar(
            int reservaId,
            int socioAutenticadoId,
            DateTimeOffset ahora,
            decimal porcentajeReintegroTardio)
        {
            Reserva? reserva = _repositorio.ObtenerPorId(reservaId);

            if (reserva is null || reserva.Socio.Id != socioAutenticadoId)
            {
                throw new KeyNotFoundException("No se encontró la reserva.");
            }

            reserva.Cancelar(ahora, porcentajeReintegroTardio);
            _repositorio.GuardarCambios(reserva);

            var evento = new ReservaCancelada(reserva.Id, reserva.Socio.Id);
            _publicador.Publicar(evento);
        }
    }
}
