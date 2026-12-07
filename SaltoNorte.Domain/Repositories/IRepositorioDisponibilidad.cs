namespace SaltoNorte.Domain.Repositories
{
    public interface IRepositorioDisponibilidad
    {
        IReadOnlyList<Reserva> ListarReservasRelacionadas(
            Espacio espacio,
            DateTimeOffset desdeUtc,
            DateTimeOffset hastaUtc);
    }
}
