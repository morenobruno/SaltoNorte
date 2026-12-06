using SaltoNorte.Domain;

namespace SaltoNorte.Application
{
    public interface ObservadorReserva
    {
        void AlOcurrir(EventoReserva evento);
    }
}
