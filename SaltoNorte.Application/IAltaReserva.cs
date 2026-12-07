using SaltoNorte.Domain;

namespace SaltoNorte.Application
{
    public interface IAltaReserva
    {
        Reserva Crear(
            int socioId,
            int espacioId,
            DateTimeOffset inicio,
            DateTimeOffset fin,
            Func<Socio, Espacio, IReadOnlyList<Reserva>, Reserva> preparar);
    }
}
