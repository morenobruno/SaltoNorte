namespace SaltoNorte.Domain.Repositories
{
    public interface IRepositorioCuentasUsuario
    {
        CuentaUsuario? ObtenerPorNombreUsuario(string nombreUsuario);
    }
}
