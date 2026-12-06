namespace SaltoNorte.Domain
{
    public class ServicioDeReservas
    {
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
    }
}
