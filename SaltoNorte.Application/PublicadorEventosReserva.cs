using System.Diagnostics;
using SaltoNorte.Domain;

namespace SaltoNorte.Application
{
    public class PublicadorEventosReserva
    {
        private readonly List<ObservadorReserva> _observadores = new();

        public void Suscribir(ObservadorReserva observador)
        {
            ArgumentNullException.ThrowIfNull(observador);

            if (!_observadores.Contains(observador))
            {
                _observadores.Add(observador);
            }
        }

        public void Publicar(EventoReserva evento)
        {
            ArgumentNullException.ThrowIfNull(evento);

            foreach (ObservadorReserva observador in _observadores)
            {
                try
                {
                    observador.AlOcurrir(evento);
                }
                catch (Exception error)
                {
                    Trace.TraceError(
                        $"Falló el observador {observador.GetType().Name} " +
                        $"al procesar {evento.GetType().Name} " +
                        $"para la reserva {evento.ReservaId}: {error}");
                }
            }
        }
    }
}
