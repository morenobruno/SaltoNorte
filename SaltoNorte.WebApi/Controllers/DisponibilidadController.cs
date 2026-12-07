using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaltoNorte.Application;
using SaltoNorte.Domain;

namespace SaltoNorte.WebApi.Controllers
{
    [ApiController]
    [Route("api/espacios")]
    public class DisponibilidadController : ControllerBase
    {
        private readonly ConsultarDisponibilidad _consultarDisponibilidad;

        public DisponibilidadController(
            ConsultarDisponibilidad consultarDisponibilidad)
        {
            _consultarDisponibilidad = consultarDisponibilidad;
        }

        [HttpGet("{espacioId:int:min(1)}/disponibilidad")]
        [Authorize(Roles = nameof(RolUsuario.Socio) + "," +
                           nameof(RolUsuario.Administrador))]
        [ProducesResponseType(
            typeof(IReadOnlyList<FranjaDisponibleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<IReadOnlyList<FranjaDisponibleDto>> Consultar(
            int espacioId,
            [FromQuery] DateOnly? fecha)
        {
            if (fecha is null)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Indicá la fecha de la consulta.",
                    detail: "Usá el formato AAAA-MM-DD.");
            }

            try
            {
                var franjas = _consultarDisponibilidad.Ejecutar(
                    espacioId, fecha.Value, DateTimeOffset.UtcNow);

                return Ok(franjas);
            }
            catch (KeyNotFoundException error)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Espacio no encontrado",
                    detail: error.Message);
            }
            catch (ArgumentOutOfRangeException error)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Fecha de consulta inválida",
                    detail: error.Message);
            }
        }
    }
}
