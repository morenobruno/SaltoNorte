namespace SaltoNorte.Application
{
    public class ResumenOcupacion
    {
        public string Nombre { get; }
        public decimal HorasReservadas { get; }
        public decimal HorasDisponibles { get; }
        public decimal Recaudacion { get; }

        public decimal? PorcentajeOcupacion
        {
            get
            {
                if (HorasDisponibles == 0m)
                {
                    return null;
                }

                return decimal.Round(
                    HorasReservadas * 100m / HorasDisponibles, 2);
            }
        }

        public ResumenOcupacion(string nombre, decimal horasReservadas,
            decimal horasDisponibles, decimal recaudacion)
        {
            Nombre = nombre;
            HorasReservadas = horasReservadas;
            HorasDisponibles = horasDisponibles;
            Recaudacion = recaudacion;
        }
    }
}
