using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using SaltoNorte.Application;

namespace SaltoNorte.WebApi
{
    public class EmisorJwt
    {
        public const string Emisor = "SaltoNorte";
        public const string Audiencia = "SaltoNorte.WebApi";

        private readonly SigningCredentials _firma;

        public EmisorJwt(SymmetricSecurityKey clave)
        {
            _firma = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256);
        }

        public string Emitir(UsuarioAutenticado usuario)
        {
            var datos = new List<Claim>
            {
                new Claim("sub", usuario.CuentaId.ToString()),
                new Claim("name", usuario.NombreUsuario),
                new Claim("role", usuario.Rol.ToString())
            };

            if (usuario.SocioId is int socioId)
            {
                datos.Add(new Claim("socioId", socioId.ToString()));
            }

            var ahora = DateTime.UtcNow;
            var token = new JwtSecurityToken(
                issuer: Emisor,
                audience: Audiencia,
                claims: datos,
                notBefore: ahora,
                expires: ahora.AddHours(1),
                signingCredentials: _firma);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
