using SaltoNorte.Domain;

namespace SaltoNorte.Application
{
    public record UsuarioAutenticado(
        int CuentaId,
        string NombreUsuario,
        RolUsuario Rol,
        int? SocioId);
}
