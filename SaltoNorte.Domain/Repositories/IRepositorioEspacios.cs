namespace SaltoNorte.Domain.Repositories
{
    public interface IRepositorioEspacios
    {
        IReadOnlyList<Espacio> Listar(string? nombre, int pagina, int cantidad);
        Espacio? ObtenerPorId(int espacioId);
        TipoEspacio? ObtenerTipoPorNombre(string nombre);
        void Agregar(Espacio espacio);
        void GuardarCambios();
    }
}
