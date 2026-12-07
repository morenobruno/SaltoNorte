using SaltoNorte.Domain;

namespace SaltoNorte.WebApi
{
    public class PromocionConfigurada
    {
        public string Nombre { get; set; } = string.Empty;
        public decimal? PorcentajeDescuento { get; set; }
        public DateOnly? VigenteDesde { get; set; }
        public DateOnly? VigenteHasta { get; set; }
        public bool Activa { get; set; } = true;
        public DayOfWeek[] DiasAplicables { get; set; } = [];
        public TimeOnly? HoraDesde { get; set; }
        public TimeOnly? HoraHasta { get; set; }
        public int? MinimoFranjasConsecutivas { get; set; }

        public ReglaPromocion CrearRegla()
        {
            if (PorcentajeDescuento is null ||
                VigenteDesde is null ||
                VigenteHasta is null)
            {
                throw new InvalidOperationException(
                    $"Revisá la promoción '{Nombre}': requiere porcentaje " +
                    "de descuento y fechas de inicio y fin.");
            }

            return new ReglaPromocion(
                Nombre,
                PorcentajeDescuento.Value,
                VigenteDesde.Value,
                VigenteHasta.Value,
                Activa,
                DiasAplicables,
                HoraDesde,
                HoraHasta,
                MinimoFranjasConsecutivas);
        }
    }
}
