namespace SaltoNorte.Domain
{
    public class ReglaCategoriaSocio : ReglaPrecio
    {
        private readonly CategoriaSocio _categoria;
        private readonly decimal _porcentajeDescuento;

        public ReglaCategoriaSocio(CategoriaSocio categoria, decimal porcentajeDescuento)
        {
            if (porcentajeDescuento < 0m || porcentajeDescuento > 100m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(porcentajeDescuento),
                    "El porcentaje de descuento debe estar entre 0 y 100.");
            }

            _categoria = categoria;
            _porcentajeDescuento = porcentajeDescuento;
        }

        public decimal Aplicar(decimal importeActual, Socio socio, Espacio espacio,
            DateTimeOffset inicioUtc, DateTimeOffset finUtc)
        {
            if (socio.Categoria == _categoria)
            {
                decimal descuento = importeActual * (_porcentajeDescuento / 100m);
                return importeActual - descuento;
            }

            return importeActual;
        }
    }
}
