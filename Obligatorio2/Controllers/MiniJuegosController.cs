using Microsoft.AspNetCore.Mvc;
using Obligatorio2.Models;
using Obligatorio2.Services;

namespace Obligatorio2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MinijuegosController : ControllerBase
    {
        private readonly IMinijuegoService _minijuegoService;

        public MinijuegosController(IMinijuegoService minijuegoService)
        {
            _minijuegoService = minijuegoService;
        }

        /// <param name="tipo">Tipo de minijuego</param>
        [HttpGet("pregunta")]
        public ActionResult<PreguntaResponse> GetPregunta([FromQuery] string? tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo))
            {
                return BadRequest(new { mensaje = "El parámetro 'tipo' es requerido" });
            }

            try
            {
                PreguntaResponse pregunta = _minijuegoService.GenerarPregunta(tipo);
                return Ok(pregunta);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPost("validar")]
        public IActionResult Validar([FromBody] ValidarRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            object resultado = _minijuegoService.ValidarRespuesta(request);

            return Ok(resultado);
        }
    }
}
