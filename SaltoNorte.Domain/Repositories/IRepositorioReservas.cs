namespace SaltoNorte.Domain.Repositories
{
    public interface IRepositorioReservas
    {
        Reserva? ObtenerPorId(int reservaId);
        void GuardarCambios(Reserva reserva);
    }
}
