namespace SaltoNorte.Domain
{
    public class CalculadorPrecio
    {
        private readonly List<ReglaPrecio> _reglas;

        public CalculadorPrecio(IEnumerable<ReglaPrecio> reglas)
        {
            ArgumentNullException.ThrowIfNull(reglas);
            _reglas = reglas.ToList();
        }

        public decimal Calcular(Socio socio, Espacio espacio,
            DateTimeOffset inicioUtc, DateTimeOffset finUtc)
        {
            ArgumentNullException.ThrowIfNull(socio);
            ArgumentNullException.ThrowIfNull(espacio);

            if (finUtc <= inicioUtc)
            {
                throw new ArgumentException(
                    "El fin de la reserva debe ser posterior al inicio.", nameof(finUtc));
            }

            TimeSpan duracion = finUtc - inicioUtc;
            decimal horas = (decimal)duracion.Ticks / TimeSpan.TicksPerHour;
            decimal importe = espacio.Tipo.TarifaPorHora * horas;

            foreach (ReglaPrecio regla in _reglas)
            {
                importe = regla.Aplicar(importe, socio, espacio, inicioUtc, finUtc);
            }

            return importe;
        }
    }
}
