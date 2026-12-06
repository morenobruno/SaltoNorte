namespace SaltoNorte.Application
{
    public abstract class Informe
    {
        protected DateTimeOffset Desde { get; private set; }
        protected DateTimeOffset Hasta { get; private set; }

        public string Generar(DateTimeOffset desde, DateTimeOffset hasta)
        {
            if (hasta <= desde)
            {
                throw new ArgumentException(
                    "El fin del período debe ser posterior al inicio.", nameof(hasta));
            }

            Desde = desde;
            Hasta = hasta;

            ReunirDatos();
            AgruparDatos();
            CalcularTotales();
            return Presentar();
        }

        protected abstract void ReunirDatos();
        protected abstract void AgruparDatos();
        protected abstract void CalcularTotales();
        protected abstract string Presentar();
    }
}
