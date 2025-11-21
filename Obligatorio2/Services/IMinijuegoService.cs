using Obligatorio2.Models;

namespace Obligatorio2.Services
{
    public interface IMinijuegoService
    {
        /// <summary>
        /// Genera una pregunta para un tipo de minijuego.
        /// Tipos válidos: matematicas, memoria, logica.
        /// </summary>
        /// <param name="tipo">Tipo de minijuego solicitado</param>
        /// <returns>DTO con datos de la pregunta generada</returns>
        PreguntaResponse GenerarPregunta(string tipo);

        /// <summary>
        /// Valida la respuesta enviada por el usuario.
        /// </summary>
        /// <param name="request">PreguntaId + respuesta del usuario</param>
        /// <returns>Resultado de validación, mensaje y respuesta correcta</returns>
        object ValidarRespuesta(ValidarRequest request);
    }
}
