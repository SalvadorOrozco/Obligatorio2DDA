using System.ComponentModel.DataAnnotations;

namespace Obligatorio2.Models
{
    public class ValidarRequest
    {
        [Required]
        public string PreguntaId { get; set; } = null!;

        [Required]
        public string Respuesta { get; set; } = null!;
    }
}
