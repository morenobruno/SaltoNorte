using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaltoNorte.Application;
using SaltoNorte.Domain;

namespace SaltoNorte.WebApi.Controllers
{
    [ApiController]
    [Route("api/socios")]
    public class SociosController : ControllerBase
    {
        private readonly ActualizarMorosidadSocio _actualizarMorosidad;

        public SociosController(ActualizarMorosidadSocio actualizarMorosidad)
        {
            _actualizarMorosidad = actualizarMorosidad;
        }

        [HttpPut("{socioId:int:min(1)}/morosidad")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        [ProducesResponseType(typeof(MorosidadSocioDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<MorosidadSocioDto> ActualizarMorosidad(
            int socioId,
            [FromBody] bool moroso)
        {
            try
            {
                return Ok(_actualizarMorosidad.Ejecutar(socioId, moroso));
            }
            catch (KeyNotFoundException error)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Socio no encontrado",
                    detail: error.Message);
            }
        }
    }
}
