namespace SaltoNorte.Application
{
    public record EspacioListadoDto(
        int Id,
        string Nombre,
        string Tipo,
        int Capacidad,
        bool FueraDeServicio);
}
