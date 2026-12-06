using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaltoNorte.Application;

namespace SaltoNorte.WebApi.Controllers
{
    public record SolicitudLogin(string NombreUsuario, string Password);
    public record RespuestaLogin(string AccessToken, string TokenType);

    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly ValidarCredenciales _validarCredenciales;
        private readonly EmisorJwt _emisorJwt;

        public AuthController(
            ValidarCredenciales validarCredenciales,
            EmisorJwt emisorJwt)
        {
            _validarCredenciales = validarCredenciales;
            _emisorJwt = emisorJwt;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType(typeof(RespuestaLogin), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<RespuestaLogin> Login(SolicitudLogin solicitud)
        {
            var usuario = _validarCredenciales.Ejecutar(
                solicitud.NombreUsuario, solicitud.Password);

            if (usuario is null)
            {
                return Unauthorized();
            }

            string token = _emisorJwt.Emitir(usuario);
            return Ok(new RespuestaLogin(token, "Bearer"));
        }
    }
}