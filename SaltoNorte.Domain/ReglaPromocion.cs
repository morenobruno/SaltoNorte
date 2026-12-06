namespace SaltoNorte.Domain
{
    public class ReglaPromocion : ReglaPrecio
    {
        private static readonly TimeZoneInfo ZonaMontevideo =
            TimeZoneInfo.FindSystemTimeZoneById("America/Montevideo");

        private readonly HashSet<DayOfWeek> _diasAplicables;

        public string Nombre { get; }
        public decimal PorcentajeDescuento { get; }
        public DateOnly VigenteDesde { get; }
        public DateOnly VigenteHasta { get; }
        public bool Activa { get; }
        public TimeOnly? HoraDesde { get; }
        public TimeOnly? HoraHasta { get; }
        public int? MinimoFranjasConsecutivas { get; }

        public ReglaPromocion(string nombre, decimal porcentajeDescuento,
            DateOnly vigenteDesde, DateOnly vigenteHasta, bool activa = true,
            IEnumerable<DayOfWeek>? diasAplicables = null, TimeOnly? horaDesde = null,
            TimeOnly? horaHasta = null, int? minimoFranjasConsecutivas = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(nombre);

            if (porcentajeDescuento < 0m || porcentajeDescuento > 100m)
                throw new ArgumentOutOfRangeException(nameof(porcentajeDescuento));

            if (vigenteHasta < vigenteDesde)
                throw new ArgumentException("La vigencia debe terminar el mismo día o después.");

            if (horaDesde.HasValue && horaHasta.HasValue && horaHasta <= horaDesde)
                throw new ArgumentException("La hora final debe ser posterior a la inicial.");

            if (minimoFranjasConsecutivas is <= 0)
                throw new ArgumentOutOfRangeException(nameof(minimoFranjasConsecutivas));

            Nombre = nombre;
            PorcentajeDescuento = porcentajeDescuento;
            VigenteDesde = vigenteDesde;
            VigenteHasta = vigenteHasta;
            Activa = activa;
            _diasAplicables = diasAplicables?.ToHashSet() ?? new HashSet<DayOfWeek>();
            HoraDesde = horaDesde;
            HoraHasta = horaHasta;
            MinimoFranjasConsecutivas = minimoFranjasConsecutivas;
        }

        public decimal Aplicar(decimal importeActual, Socio socio, Espacio espacio,
            DateTimeOffset inicioUtc, DateTimeOffset finUtc)
        {
            DateTimeOffset inicioLocal = TimeZoneInfo.ConvertTime(inicioUtc, ZonaMontevideo);
            DateOnly fecha = DateOnly.FromDateTime(inicioLocal.DateTime);
            TimeOnly hora = TimeOnly.FromDateTime(inicioLocal.DateTime);

            if (!Activa || fecha < VigenteDesde || fecha > VigenteHasta)
                return importeActual;

            if (_diasAplicables.Count > 0 && !_diasAplicables.Contains(inicioLocal.DayOfWeek))
                return importeActual;

            if (hora < HoraDesde || hora >= HoraHasta)
                return importeActual;

            if (MinimoFranjasConsecutivas is int minimo &&
                (finUtc - inicioUtc).TotalHours < minimo)
                return importeActual;

            return importeActual * (1m - PorcentajeDescuento / 100m);
        }
    }
}
