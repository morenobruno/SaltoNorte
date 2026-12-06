namespace SaltoNorte.Domain.Repositories
{
    public interface IRepositorioEspacios
    {
        IReadOnlyList<Espacio> Listar(string? nombre, int pagina, int cantidad);
    }
}
