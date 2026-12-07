namespace SaltoNorte.Domain
{
    public class MejorPromocion : ReglaPrecio
    {
        private readonly List<ReglaPromocion> _promociones;

        public MejorPromocion(IEnumerable<ReglaPromocion> promociones)
        {
            _promociones = promociones.ToList();
        }

        public decimal Aplicar(
            decimal importeActual,
            Socio socio,
            Espacio espacio,
            DateTimeOffset inicioUtc,
            DateTimeOffset finUtc)
        {
            decimal mejorImporte = importeActual;

            foreach (var promocion in _promociones)
            {
                decimal importeConPromocion = promocion.Aplicar(
                    importeActual, socio, espacio, inicioUtc, finUtc);

                mejorImporte = Math.Min(mejorImporte, importeConPromocion);
            }

            return mejorImporte;
        }
    }
}
