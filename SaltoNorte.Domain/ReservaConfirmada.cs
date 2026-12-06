namespace SaltoNorte.Domain
{
    public class ReservaConfirmada : EventoReserva
    {
        public ReservaConfirmada(int reservaId, int socioId)
            : base(reservaId, socioId)
        {
        }
    }
}
