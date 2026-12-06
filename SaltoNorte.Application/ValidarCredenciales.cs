using Microsoft.AspNetCore.Identity;
using SaltoNorte.Domain;
using SaltoNorte.Domain.Repositories;

namespace SaltoNorte.Application
{
    public record UsuarioAutenticado(
        int CuentaId,
        string NombreUsuario,
        RolUsuario Rol,
        int? SocioId);

    public class ValidarCredenciales
    {
        private readonly IRepositorioCuentasUsuario _repositorio;
        private readonly IPasswordHasher<CuentaUsuario> _verificador;

        public ValidarCredenciales(
            IRepositorioCuentasUsuario repositorio,
            IPasswordHasher<CuentaUsuario> verificador)
        {
            _repositorio = repositorio;
            _verificador = verificador;
        }

        public UsuarioAutenticado? Ejecutar(string nombreUsuario, string password)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                string.IsNullOrEmpty(password))
            {
                return null;
            }

            var cuenta = _repositorio.ObtenerPorNombreUsuario(nombreUsuario);

            if (cuenta is null)
            {
                return null;
            }

            var resultado = _verificador.VerifyHashedPassword(
                cuenta, cuenta.PasswordHash, password);

            if (resultado == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return new UsuarioAutenticado(
                cuenta.Id, cuenta.NombreUsuario, cuenta.Rol, cuenta.SocioId);
        }
    }
}
