namespace SaltoNorte.Domain
{
    public class TipoEspacio
    {
        public string Nombre { get; private set; }
        public decimal TarifaPorHora { get; private set; }

        public TipoEspacio(string nombre, decimal tarifaPorHora)
        {
            Nombre = nombre;
            CambiarTarifa(tarifaPorHora);
        }

        public void CambiarTarifa(decimal nuevaTarifa)
        {
            if (nuevaTarifa < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(nuevaTarifa),
                    "La tarifa por hora debe ser mayor o igual a cero.");
            }

            TarifaPorHora = nuevaTarifa;
        }
    }
}