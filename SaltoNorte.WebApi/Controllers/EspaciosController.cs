using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaltoNorte.Application;
using SaltoNorte.Domain;

namespace SaltoNorte.WebApi.Controllers
{
    [ApiController]
    [Route("api/espacios")]
    public class EspaciosController : ControllerBase
    {
        private readonly ConsultarEspacios _consultarEspacios;

        public EspaciosController(ConsultarEspacios consultarEspacios)
        {
            _consultarEspacios = consultarEspacios;
        }

        [HttpPost]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        [ProducesResponseType(typeof(EspacioListadoDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<EspacioListadoDto> Crear(
            [FromBody] SolicitudAltaEspacio solicitud,
            [FromServices] CrearEspacio crearEspacio)
        {
            try
            {
                var creado = crearEspacio.Ejecutar(solicitud);
                return StatusCode(StatusCodes.Status201Created, creado);
            }
            catch (ArgumentException error)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Datos del espacio inválidos",
                    detail: error.Message);
            }
            catch (KeyNotFoundException error)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Referencia no encontrada",
                    detail: error.Message);
            }
        }

        [HttpGet]
        public ActionResult<IReadOnlyList<EspacioListadoDto>> Listar(
            [FromQuery] string? nombre = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int cantidad = 10)
        {
            try
            {
                return Ok(_consultarEspacios.Ejecutar(nombre, pagina, cantidad));
            }
            catch (ArgumentOutOfRangeException error)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Parámetros de paginación inválidos",
                    detail: error.Message);
            }
        }

        [HttpPut("{espacioId:int:min(1)}/fuera-de-servicio")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        [ProducesResponseType(typeof(EstadoEspacioDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<EstadoEspacioDto> ActualizarEstado(
            int espacioId,
            [FromBody] bool fueraDeServicio,
            [FromServices] ActualizarEstadoEspacio actualizarEstado)
        {
            try
            {
                return Ok(actualizarEstado.Ejecutar(espacioId, fueraDeServicio));
            }
            catch (KeyNotFoundException error)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Espacio no encontrado",
                    detail: error.Message);
            }
        }
    }
}