using Microsoft.AspNetCore.Mvc;
using SaltoNorte.Application;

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
