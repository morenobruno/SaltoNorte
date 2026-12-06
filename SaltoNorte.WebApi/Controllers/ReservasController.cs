using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaltoNorte.Application;
using SaltoNorte.Domain;

namespace SaltoNorte.WebApi.Controllers
{
    [ApiController]
    [Route("api/reservas")]
    public class ReservasController : ControllerBase
    {
        private readonly ConfirmarPagoReserva _confirmarPago;

        public ReservasController(ConfirmarPagoReserva confirmarPago)
        {
            _confirmarPago = confirmarPago;
        }

        [HttpPost("{reservaId:int}/confirmar-pago")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public IActionResult ConfirmarPago(int reservaId)
        {
            try
            {
                _confirmarPago.Ejecutar(reservaId, DateTimeOffset.UtcNow);
                return NoContent();
            }
            catch (KeyNotFoundException error)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Reserva no encontrada",
                    detail: error.Message);
            }
            catch (InvalidOperationException error)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "No se pudo confirmar el pago",
                    detail: error.Message);
            }
        }
    }
}
