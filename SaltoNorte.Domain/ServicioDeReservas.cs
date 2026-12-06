namespace SaltoNorte.Domain
{
    public class ServicioDeReservas
    {
        private readonly CalculadorPrecio _calculadorPrecio;

        public ServicioDeReservas(CalculadorPrecio calculadorPrecio)
        {
            ArgumentNullException.ThrowIfNull(calculadorPrecio);
            _calculadorPrecio = calculadorPrecio;
        }

        public bool PuedeReservarse(Espacio espacio, DateTimeOffset inicioUtc,
            DateTimeOffset finUtc, IEnumerable<Reserva> reservasCandidatas,
            DateTimeOffset ahoraUtc)
        {
            ArgumentNullException.ThrowIfNull(espacio);
            ArgumentNullException.ThrowIfNull(reservasCandidatas);

            if (espacio.FueraDeServicio ||
                !Reserva.EsFranjaValida(inicioUtc, finUtc, ahoraUtc))
            {
                return false;
            }

            foreach (Reserva reserva in reservasCandidatas)
            {
                if (espacio.ComparteEspacioCon(reserva.Espacio) &&
                    reserva.BloqueaFranja(inicioUtc, finUtc, ahoraUtc))
                {
                    return false;
                }
            }

            return true;
        }

        public Reserva Reservar(Socio socio, Espacio espacio, DateTimeOffset inicioUtc,
            DateTimeOffset finUtc, IEnumerable<Reserva> reservasCandidatas,
            DateTimeOffset ahoraUtc)
        {
            ArgumentNullException.ThrowIfNull(socio);

            if (!PuedeReservarse(espacio, inicioUtc, finUtc, reservasCandidatas, ahoraUtc))
            {
                throw new InvalidOperationException(
                    "El espacio no se puede reservar en la franja solicitada.");
            }

            decimal importe = _calculadorPrecio.Calcular(socio, espacio, inicioUtc, finUtc);

            return Reserva.Crear(socio, espacio, inicioUtc, finUtc, ahoraUtc, importe);
        }
    }
}
