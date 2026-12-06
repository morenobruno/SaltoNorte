namespace SaltoNorte.Domain
{
    public abstract class EventoReserva
    {
        public int ReservaId { get; }
        public int SocioId { get; }

        protected EventoReserva(int reservaId, int socioId)
        {
            ReservaId = reservaId;
            SocioId = socioId;
        }
    }
}
