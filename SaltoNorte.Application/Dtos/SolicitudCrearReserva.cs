namespace SaltoNorte.Application
{
    public record SolicitudCrearReserva(
        int EspacioId,
        DateTimeOffset Inicio,
        DateTimeOffset Fin);
}
