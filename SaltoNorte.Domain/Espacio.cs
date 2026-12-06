namespace SaltoNorte.Domain
{
    public class Espacio
    {
        private readonly List<Espacio> _partes = new();

        public int Id { get; private set; }
        public string Nombre { get; private set; }
        public int Capacidad { get; private set; }
        public bool FueraDeServicio { get; private set; }
        public TipoEspacio Tipo { get; private set; }
        public Espacio? Padre { get; private set; }
        public IReadOnlyCollection<Espacio> Partes => _partes.AsReadOnly();


        private Espacio()
        {
            Nombre = string.Empty;
            Tipo = null!;
        }

        public Espacio(string nombre, int capacidad, TipoEspacio tipo,
            Espacio? padre = null)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException(
                    "El espacio debe tener un nombre.", nameof(nombre));
            }

            if (capacidad <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(capacidad), "La capacidad debe ser mayor que cero.");
            }

            ArgumentNullException.ThrowIfNull(tipo);

            Nombre = nombre;
            Capacidad = capacidad;
            Tipo = tipo;
            Padre = padre;
            padre?._partes.Add(this);
        }

        public void PonerFueraDeServicio()
        {
            FueraDeServicio = true;
        }

        public void Habilitar()
        {
            FueraDeServicio = false;
        }

        public bool ComparteEspacioCon(Espacio otro)
        {
            ArgumentNullException.ThrowIfNull(otro);

            return EsElMismoOAntecesorDe(otro) || otro.EsElMismoOAntecesorDe(this);
        }

        private bool EsElMismoOAntecesorDe(Espacio espacio)
        {
            for (Espacio? actual = espacio; actual != null; actual = actual.Padre)
            {
                if (ReferenceEquals(this, actual) || (Id != 0 && Id == actual.Id))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
