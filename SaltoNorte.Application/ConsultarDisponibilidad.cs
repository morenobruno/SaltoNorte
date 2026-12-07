using SaltoNorte.Domain.Repositories;

namespace SaltoNorte.Application
{
    public record FranjaDisponibleDto(
        DateTimeOffset Desde,
        DateTimeOffset Hasta);

    public class ConsultarDisponibilidad
    {
        private static readonly TimeZoneInfo ZonaDelComplejo =
            TimeZoneInfo.FindSystemTimeZoneById("America/Montevideo");

        private readonly IRepositorioEspacios _espacios;
        private readonly IRepositorioDisponibilidad _disponibilidad;

        public ConsultarDisponibilidad(
            IRepositorioEspacios espacios,
            IRepositorioDisponibilidad disponibilidad)
        {
            _espacios = espacios;
            _disponibilidad = disponibilidad;
        }

        public IReadOnlyList<FranjaDisponibleDto> Ejecutar(
            int espacioId,
            DateOnly fecha,
            DateTimeOffset ahoraUtc)
        {
            if (fecha == DateOnly.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(fecha), "La fecha excede el rango de consulta.");
            }

            var espacio = _espacios.ObtenerPorId(espacioId)
                ?? throw new KeyNotFoundException("El espacio no existe.");

            var hoyLocal = DateOnly.FromDateTime(
                TimeZoneInfo.ConvertTime(ahoraUtc, ZonaDelComplejo).DateTime);

            if (espacio.FueraDeServicio || fecha < hoyLocal)
            {
                return Array.Empty<FranjaDisponibleDto>();
            }

            DateTimeOffset inicioDiaUtc = InicioDelDiaUtc(fecha);
            DateTimeOffset finDiaUtc = InicioDelDiaUtc(fecha.AddDays(1));

            // Se puede comenzar una reserva con al menos dos horas de anticipación.
            DateTimeOffset primerInicioPermitido = ahoraUtc.AddHours(2);

            DateTimeOffset cursor = primerInicioPermitido > inicioDiaUtc
                ? primerInicioPermitido
                : inicioDiaUtc;

            if (finDiaUtc - cursor < TimeSpan.FromHours(1))
            {
                return Array.Empty<FranjaDisponibleDto>();
            }

            var reservas = _disponibilidad.ListarReservasRelacionadas(
                espacio, cursor, finDiaUtc);

            var franjas = new List<FranjaDisponibleDto>();

            foreach (var reserva in reservas)
            {
                // El dominio también verifica si venció el plazo de pago.
                if (!reserva.BloqueaFranja(cursor, finDiaUtc, ahoraUtc))
                {
                    continue;
                }

                AgregarFranjaSiAlcanza(franjas, cursor, reserva.InicioUtc);

                if (reserva.FinUtc > cursor)
                {
                    cursor = reserva.FinUtc;
                }

                if (cursor >= finDiaUtc)
                {
                    break;
                }
            }

            AgregarFranjaSiAlcanza(franjas, cursor, finDiaUtc);
            return franjas;
        }

        private static DateTimeOffset InicioDelDiaUtc(DateOnly fecha)
        {
            var medianocheLocal = fecha.ToDateTime(
                TimeOnly.MinValue, DateTimeKind.Unspecified);

            return new DateTimeOffset(
                TimeZoneInfo.ConvertTimeToUtc(medianocheLocal, ZonaDelComplejo));
        }

        private static void AgregarFranjaSiAlcanza(
            List<FranjaDisponibleDto> franjas,
            DateTimeOffset desdeUtc,
            DateTimeOffset hastaUtc)
        {
            if (hastaUtc - desdeUtc < TimeSpan.FromHours(1))
            {
                return;
            }

            franjas.Add(new FranjaDisponibleDto(
                TimeZoneInfo.ConvertTime(desdeUtc, ZonaDelComplejo),
                TimeZoneInfo.ConvertTime(hastaUtc, ZonaDelComplejo)));
        }
    }
} 
