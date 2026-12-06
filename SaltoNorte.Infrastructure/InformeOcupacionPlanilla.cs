using System.Globalization;
using System.Text;
using SaltoNorte.Application;
using SaltoNorte.Domain;

namespace SaltoNorte.Infrastructure
{
    public class InformeOcupacionPlanilla : InformeOcupacion
    {
        private static readonly CultureInfo Cultura =
            CultureInfo.GetCultureInfo("es-UY");

        public InformeOcupacionPlanilla(
            IEnumerable<Espacio> espacios,
            IEnumerable<Reserva> reservas,
            Func<Espacio, DateTimeOffset, DateTimeOffset, decimal> horasDisponibles)
            : base(espacios, reservas, horasDisponibles)
        {
        }

        protected override string Presentar()
        {
            var csv = new StringBuilder();

            csv.AppendLine(
                "Grupo;Nombre;Horas reservadas;Horas disponibles;Ocupación (%);Recaudación");

            EscribirFilas(csv, "Espacio", PorEspacio);
            EscribirFilas(csv, "Tipo", PorTipo);

            csv.AppendLine("Total;;;;;" + RecaudacionTotal.ToString("F2", Cultura));
            return csv.ToString();
        }

        private static void EscribirFilas(StringBuilder csv, string grupo,
            IEnumerable<ResumenOcupacion> filas)
        {
            foreach (var fila in filas)
            {
                csv.AppendLine(string.Join(";",
                    grupo,
                    TextoParaCelda(fila.Nombre),
                    fila.HorasReservadas.ToString("0.####", Cultura),
                    fila.HorasDisponibles.ToString("0.####", Cultura),
                    fila.PorcentajeOcupacion?.ToString("0.##", Cultura) ?? "",
                    fila.Recaudacion.ToString("F2", Cultura)));
            }
        }

        private static string TextoParaCelda(string texto)
        {
            string inicio = texto.TrimStart();

            if (inicio.Length > 0 && "=+-@".Contains(inicio[0]))
            {
                texto = "'" + texto;
            }

            return "\"" + texto.Replace("\"", "\"\"") + "\"";
        }
    }
}
