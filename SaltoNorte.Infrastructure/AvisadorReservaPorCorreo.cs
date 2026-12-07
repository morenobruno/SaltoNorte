using System.Net.Mail;
using System.Text;
using SaltoNorte.Application;
using SaltoNorte.Domain;
using SaltoNorte.Domain.Repositories;

namespace SaltoNorte.Infrastructure
{
    public class AvisadorReservaPorCorreo : ObservadorReserva
    {
        private readonly IRepositorioSocios _socios;
        private readonly Func<SmtpClient> _obtenerCliente;
        private readonly string _remitente;

        public AvisadorReservaPorCorreo(
            IRepositorioSocios socios,
            Func<SmtpClient> obtenerCliente,
            string remitente)
        {
            _socios = socios;
            _obtenerCliente = obtenerCliente;
            _remitente = remitente;
        }

        public void AlOcurrir(EventoReserva evento)
        {
            string estado;

            switch (evento)
            {
                case ReservaConfirmada:
                    estado = "confirmada";
                    break;

                case ReservaCancelada:
                    estado = "cancelada";
                    break;

                default:
                    return;
            }

            var socio = _socios.ObtenerPorId(evento.SocioId)
                ?? throw new InvalidOperationException(
                    $"No se encontró al socio {evento.SocioId} para enviarle el aviso.");

            using var correo = new MailMessage(_remitente, socio.Correo)
            {
                Subject = $"Salto Norte | Reserva {evento.ReservaId} {estado}",
                SubjectEncoding = Encoding.UTF8,
                BodyEncoding = Encoding.UTF8,
                Body = $"Hola, {socio.Nombre}.\n\n" +
                       $"Tu reserva número {evento.ReservaId} quedó {estado}.\n\n" +
                       "Complejo Deportivo Salto Norte"
            };

            _obtenerCliente().Send(correo);
        }
    }
}