using System;
using System.ComponentModel.DataAnnotations;

namespace Obligatorio2.Models
{
    public class Pregunta
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string Tipo { get; set; } = null!;

        // Matemáticas y lógica
        public int[] Numeros { get; set; } = Array.Empty<int>();

        // Memoria
        public int[] Secuencia { get; set; } = Array.Empty<int>();
        public string? PreguntaTexto { get; set; }
        public string? CodigoPregunta { get; set; }

        // Lógica
        public string? Proposicion { get; set; }
        public string? CodigoProposicion { get; set; }

        // Validación
        public string RespuestaCorrecta { get; set; } = null!;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
