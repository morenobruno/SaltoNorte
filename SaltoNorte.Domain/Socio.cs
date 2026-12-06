namespace SaltoNorte.Domain
{
    public class Socio
    {
        public int Id { get; private set; }
        public string Nombre { get; private set; }
        public string Correo { get; private set; }
        public CategoriaSocio Categoria { get; private set; }
        public bool Moroso { get; private set; }

        public Socio(string nombre, string correo, CategoriaSocio categoria)
        {
            Nombre = nombre;
            Correo = correo;
            Categoria = categoria;
        }

        public void VerificarQuePuedeReservar()
        {
            if (Moroso)
            {
                throw new InvalidOperationException(
                    "El socio está marcado como moroso y no puede reservar.");
            }
        }

        public void MarcarMoroso()
        {
            Moroso = true;
        }

        public void Regularizar()
        {
            Moroso = false;
        }
    }
}
