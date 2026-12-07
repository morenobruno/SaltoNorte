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

        [HttpGet("mias")]
        [Authorize(Roles = nameof(RolUsuario.Socio))]
        [ProducesResponseType(typeof(IReadOnlyList<ReservaListadoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult<IReadOnlyList<ReservaListadoDto>> ListarMias(
            [FromServices] ConsultarReservasDeSocio consulta,
            [FromQuery] int pagina = 1,
            [FromQuery] int cantidad = 10)
        {
            string? socioIdDelToken = User.FindFirst("socioId")?.Value;

            if (!int.TryParse(socioIdDelToken, out int socioId) || socioId <= 0)
            {
                return Forbid();
            }

            return ListarReservas(consulta, socioId, pagina, cantidad);
        }

        [HttpGet("socio/{socioId:int:min(1)}")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        [ProducesResponseType(typeof(IReadOnlyList<ReservaListadoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult<IReadOnlyList<ReservaListadoDto>> ListarPorSocio(
            int socioId,
            [FromServices] ConsultarReservasDeSocio consulta,
            [FromQuery] int pagina = 1,
            [FromQuery] int cantidad = 10)
        {
            return ListarReservas(consulta, socioId, pagina, cantidad);
        }

        [HttpPost("{reservaId:int}/cancelar")]
        [Authorize(Roles = nameof(RolUsuario.Socio))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public IActionResult Cancelar(
            int reservaId,
            [FromServices] CancelarReservaPropia cancelarReserva,
            [FromServices] IConfiguration configuracion)
        {
            string? socioIdDelToken = User.FindFirst("socioId")?.Value;

            if (!int.TryParse(socioIdDelToken, out int socioId) || socioId <= 0)
            {
                return Forbid();
            }

            decimal? porcentaje = configuracion.GetValue<decimal?>(
                "Reservas:PorcentajeReintegroTardio");

            if (porcentaje is null or < 0m or > 100m)
            {
                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "La configuración del reintegro es inválida.");
            }

            try
            {
                cancelarReserva.Ejecutar(
                    reservaId, socioId, DateTimeOffset.UtcNow, porcentaje.Value);

                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Reserva no encontrada");
            }
            catch (InvalidOperationException error)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "No se pudo cancelar la reserva",
                    detail: error.Message);
            }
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

        private ActionResult<IReadOnlyList<ReservaListadoDto>> ListarReservas(
            ConsultarReservasDeSocio consulta,
            int socioId,
            int pagina,
            int cantidad)
        {
            try
            {
                var reservas = consulta.Ejecutar(
                    socioId, pagina, cantidad, DateTimeOffset.UtcNow);

                return Ok(reservas);
            }
            catch (ArgumentOutOfRangeException error)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Parámetros de paginación inválidos",
                    detail: error.Message);
            }
        }
    }
}
