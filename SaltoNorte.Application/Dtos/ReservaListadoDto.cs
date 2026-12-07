namespace SaltoNorte.Application
{
    public record ReservaListadoDto(
        int Id,
        string Espacio,
        DateTimeOffset InicioUtc,
        DateTimeOffset FinUtc,
        string Estado,
        decimal ImporteAcordado,
        decimal ImporteReintegrado);
}
