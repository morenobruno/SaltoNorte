namespace SaltoNorte.Domain.Repositories
{
    public interface IRepositorioSocios
    {
        Socio? ObtenerPorId(int socioId);
        void GuardarCambios();
    }
}
