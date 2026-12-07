using SaltoNorte.Domain;

namespace SaltoNorte.Application
{
    public record SolicitudCrearReserva(
        int EspacioId,
        DateTimeOffset Inicio,
        DateTimeOffset Fin);

    public record ReservaCreadaDto(
        int Id,
        int EspacioId,
        DateTimeOffset InicioUtc,
        DateTimeOffset FinUtc,
        string Estado,
        decimal ImporteAcordado);

    public class CrearReserva
    {
        private readonly IAltaReserva _alta;
        private readonly ServicioDeReservas _servicio;
        private readonly TimeProvider _reloj;

        public CrearReserva(
            IAltaReserva alta,
            ServicioDeReservas servicio,
            TimeProvider reloj)
        {
            _alta = alta;
            _servicio = servicio;
            _reloj = reloj;
        }

        public ReservaCreadaDto Ejecutar(int socioId, SolicitudCrearReserva solicitud)
        {
            if (solicitud.EspacioId <= 0)
            {
                throw new ArgumentException("El ID del espacio debe ser positivo.");
            }

            TimeSpan duracion = solicitud.Fin - solicitud.Inicio;

            if (duracion < TimeSpan.FromHours(1) ||
                duracion > TimeSpan.FromHours(3))
            {
                throw new ArgumentException(
                    "La reserva debe durar entre una y tres horas.");
            }

            var reserva = _alta.Crear(
                socioId,
                solicitud.EspacioId,
                solicitud.Inicio,
                solicitud.Fin,
                (socio, espacio, candidatas) =>
                {
                    var ahora = _reloj.GetUtcNow();

                    if (solicitud.Inicio - ahora < TimeSpan.FromHours(2))
                    {
                        throw new ArgumentException(
                            "La reserva requiere al menos dos horas de anticipación.");
                    }

                    return _servicio.Reservar(
                        socio,
                        espacio,
                        solicitud.Inicio,
                        solicitud.Fin,
                        candidatas,
                        ahora);
                });

            return new ReservaCreadaDto(
                reserva.Id,
                solicitud.EspacioId,
                reserva.InicioUtc,
                reserva.FinUtc,
                reserva.Estado.ToString(),
                reserva.ImporteAcordado);
        }
    }
}
