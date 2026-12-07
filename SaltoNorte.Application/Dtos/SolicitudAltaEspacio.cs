namespace SaltoNorte.Application
{
    public record SolicitudAltaEspacio(
        string Nombre,
        int Capacidad,
        string Tipo,
        int? PadreId);
}
