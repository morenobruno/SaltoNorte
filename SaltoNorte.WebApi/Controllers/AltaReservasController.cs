using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaltoNorte.Application;
using SaltoNorte.Domain;

namespace SaltoNorte.WebApi.Controllers
{
    [ApiController]
    [Route("api/reservas")]
    public class AltaReservasController : ControllerBase
    {
        [HttpPost]
        [Authorize(Roles = nameof(RolUsuario.Socio))]
        [ProducesResponseType(typeof(ReservaCreadaDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public ActionResult<ReservaCreadaDto> Crear(
            [FromBody] SolicitudCrearReserva solicitud,
            [FromServices] CrearReserva crearReserva)
        {
            string? valorSocioId = User.FindFirst("socioId")?.Value;

            if (!int.TryParse(valorSocioId, out int socioId) || socioId <= 0)
            {
                return Forbid();
            }

            try
            {
                var reserva = crearReserva.Ejecutar(socioId, solicitud);
                return StatusCode(StatusCodes.Status201Created, reserva);
            }
            catch (ArgumentException error)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Datos de reserva inválidos",
                    detail: error.Message);
            }
            catch (KeyNotFoundException error)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Recurso no encontrado",
                    detail: error.Message);
            }
            catch (InvalidOperationException error)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "No se pudo crear la reserva",
                    detail: error.Message);
            }
        }
    }
}
