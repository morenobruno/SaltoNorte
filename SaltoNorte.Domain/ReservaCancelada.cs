namespace SaltoNorte.Domain
{
    public class ReservaCancelada : EventoReserva
    {
        public ReservaCancelada(int reservaId, int socioId)
            : base(reservaId, socioId)
        {
        }
    }
}
