using System.Globalization;
using System.Text;
using SaltoNorte.Application;
using SaltoNorte.Domain;

namespace SaltoNorte.Infrastructure
{
    public class InformeOcupacionTexto : InformeOcupacion
    {
        private static readonly CultureInfo Cultura =
            CultureInfo.GetCultureInfo("es-UY");

        public InformeOcupacionTexto(
            IEnumerable<Espacio> espacios,
            IEnumerable<Reserva> reservas,
            Func<Espacio, DateTimeOffset, DateTimeOffset, decimal> horasDisponibles)
            : base(espacios, reservas, horasDisponibles)
        {
        }

        protected override string Presentar()
        {
            var texto = new StringBuilder();

            EscribirSeccion(texto, "Por espacio", PorEspacio);
            EscribirSeccion(texto, "Por tipo de espacio", PorTipo);

            texto.AppendLine(
                $"Recaudación total: {RecaudacionTotal.ToString("N2", Cultura)}");

            return texto.ToString();
        }

        private static void EscribirSeccion(
            StringBuilder texto, string titulo, IEnumerable<ResumenOcupacion> filas)
        {
            texto.AppendLine(titulo);
            texto.AppendLine(
                "Nombre | Horas reservadas | Horas disponibles | Ocupación | Recaudación");

            foreach (var fila in filas)
            {
                string porcentaje = fila.PorcentajeOcupacion is decimal valor
                    ? valor.ToString("0.##", Cultura) + " %"
                    : "Sin disponibilidad";

                texto.AppendLine(string.Join(" | ",
                    fila.Nombre,
                    fila.HorasReservadas.ToString("0.##", Cultura),
                    fila.HorasDisponibles.ToString("0.##", Cultura),
                    porcentaje,
                    fila.Recaudacion.ToString("N2", Cultura)));
            }

            texto.AppendLine();
        }
    }
}
