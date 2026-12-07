using SaltoNorte.Domain;
using Xunit;

namespace SaltoNorte.Domain.Tests
{
    public class MejorPromocionTests
    {
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Calcular_ConDosPromocionesAplicables_UsaElMayorDescuento(
            bool invertirOrden)
        {
            var desde = new DateOnly(2026, 12, 1);
            var hasta = new DateOnly(2027, 2, 28);

            var promocionTarde = new ReglaPromocion(
                "Tardes de jueves",
                10m,
                desde,
                hasta,
                diasAplicables: new[] { DayOfWeek.Thursday },
                horaDesde: new TimeOnly(14, 0),
                horaHasta: new TimeOnly(18, 0));

            var promocionDuracion = new ReglaPromocion(
                "Dos horas o más",
                15m,
                desde,
                hasta,
                minimoFranjasConsecutivas: 2);

            var promociones = invertirOrden
                ? new[] { promocionDuracion, promocionTarde }
                : new[] { promocionTarde, promocionDuracion };

            var calculador = new CalculadorPrecio(
                new ReglaPrecio[] { new MejorPromocion(promociones) });

            var socio = new Socio("Ana", "ana@example.com", CategoriaSocio.Regular);
            var tipo = new TipoEspacio("Fútbol 5", 1000m);
            var espacio = new Espacio("Cancha de prueba", 10, tipo);

            // Jueves a las 14:00 de Montevideo. Ambas promociones aplican.
            var inicio = new DateTimeOffset(
                2026, 12, 10, 14, 0, 0, TimeSpan.FromHours(-3));

            decimal importe = calculador.Calcular(
                socio, espacio, inicio, inicio.AddHours(2));

            Assert.Equal(1700m, importe);
        }
    }
}
