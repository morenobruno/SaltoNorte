namespace SaltoNorte.Domain
{
    public class ReglaAltaDemanda : ReglaPrecio
    {
        private static readonly TimeZoneInfo ZonaMontevideo =
            TimeZoneInfo.FindSystemTimeZoneById("America/Montevideo");

        private readonly decimal _porcentajeRecargo;

        public ReglaAltaDemanda(decimal porcentajeRecargo)
        {
            if (porcentajeRecargo < 0m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(porcentajeRecargo),
                    "El porcentaje de recargo debe ser mayor o igual a cero.");
            }

            _porcentajeRecargo = porcentajeRecargo;
        }

        public decimal Aplicar(decimal importeActual, Socio socio, Espacio espacio,
            DateTimeOffset inicioUtc, DateTimeOffset finUtc)
        {
            DateTimeOffset inicioLocal = TimeZoneInfo.ConvertTime(inicioUtc, ZonaMontevideo);

            bool esFinDeSemana = inicioLocal.DayOfWeek == DayOfWeek.Saturday ||
                                 inicioLocal.DayOfWeek == DayOfWeek.Sunday;

            bool esAltaDemanda = esFinDeSemana ||
                                 inicioLocal.TimeOfDay > TimeSpan.FromHours(18);

            if (esAltaDemanda)
            {
                decimal recargo = importeActual * (_porcentajeRecargo / 100m);
                return importeActual + recargo;
            }

            return importeActual;
        }
    }
}
