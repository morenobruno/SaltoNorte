using Microsoft.AspNetCore.Mvc;
using SaltoNorte.Application;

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
    }
}
