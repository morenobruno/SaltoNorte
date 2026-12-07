namespace SaltoNorte.Application
{
    public record ReservaCreadaDto(
        int Id,
        int EspacioId,
        DateTimeOffset InicioUtc,
        DateTimeOffset FinUtc,
        string Estado,
        decimal ImporteAcordado);
}
