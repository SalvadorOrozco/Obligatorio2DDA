using System;

namespace Obligatorio2.Models
{
    public class PreguntaResponse
    {
        public string Id { get; set; } = null!;
        public string Tipo { get; set; } = null!;

        public int[]? Numeros { get; set; }
        public int[]? Secuencia { get; set; }

        // Memoria
        public string? Pregunta { get; set; }
        public string? CodigoPregunta { get; set; }

        // Lógica
        public string? Proposicion { get; set; }
        public string? CodigoProposicion { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}
