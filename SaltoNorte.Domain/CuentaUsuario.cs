namespace SaltoNorte.Domain
{
    public class CuentaUsuario
    {
        public int Id { get; private set; }
        public string NombreUsuario { get; private set; }
        public string PasswordHash { get; private set; }
        public RolUsuario Rol { get; private set; }
        public int? SocioId { get; private set; }

        private CuentaUsuario(
            string nombreUsuario,
            string passwordHash,
            RolUsuario rol,
            int? socioId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(nombreUsuario);
            ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

            NombreUsuario = nombreUsuario.Trim();
            PasswordHash = passwordHash;
            Rol = rol;
            SocioId = socioId;
        }

        public static CuentaUsuario CrearParaSocio(
            string nombreUsuario,
            string passwordHash,
            int socioId)
        {
            if (socioId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(socioId),
                    "La cuenta debe estar vinculada a un socio existente.");
            }

            return new CuentaUsuario(
                nombreUsuario, passwordHash, RolUsuario.Socio, socioId);
        }

        public static CuentaUsuario CrearParaAdministrador(
            string nombreUsuario,
            string passwordHash)
        {
            return new CuentaUsuario(
                nombreUsuario, passwordHash, RolUsuario.Administrador, null);
        }
    }
}
