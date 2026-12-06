namespace SaltoNorte.Domain
{
    public interface ReglaPrecio
    {
        decimal Aplicar(decimal importeActual, Socio socio, Espacio espacio,
            DateTimeOffset inicioUtc, DateTimeOffset finUtc);
    }
}
