using Obligatorio2.Data;
using Obligatorio2.Models;
using Obligatorio2.Services;
using Obligatorio2.Tests.Utils;
using Xunit;

namespace Obligatorio2.Tests.Services
{
    public class MinijuegoServiceTests
    {
        [Fact]
        public void GenerarPregunta_Matematicas_GeneraTresNumeros()
        {
            // Arrange
            ApplicationDbContext context = InMemoryDb.CreateContext();
            MinijuegoService service = new MinijuegoService(context);

            // Act
            PreguntaResponse result = service.GenerarPregunta("matematicas");

            // Assert
            Assert.Equal("matematicas", result.Tipo);
            Assert.NotNull(result.Numeros);
            Assert.Equal(3, result.Numeros.Length);
        }

        [Fact]
        public void GenerarPregunta_Memoria_GeneraSecuenciaDe5()
        {
            ApplicationDbContext context = InMemoryDb.CreateContext();
            MinijuegoService service = new MinijuegoService(context);

            PreguntaResponse result = service.GenerarPregunta("memoria");

            Assert.Equal("memoria", result.Tipo);
            Assert.NotNull(result.Secuencia);
            Assert.Equal(5, result.Secuencia.Length);
            Assert.NotNull(result.Pregunta);
            Assert.NotNull(result.CodigoPregunta);
        }

        [Fact]
        public void GenerarPregunta_Logica_GeneraProposicion()
        {
            ApplicationDbContext context = InMemoryDb.CreateContext();
            MinijuegoService service = new MinijuegoService(context);

            PreguntaResponse result = service.GenerarPregunta("logica");

            Assert.Equal("logica", result.Tipo);
            Assert.NotNull(result.Numeros);
            Assert.NotNull(result.Proposicion);
            Assert.NotNull(result.CodigoProposicion);
        }

        [Fact]
        public void ValidarRespuesta_Correcta()
        {
            ApplicationDbContext context = InMemoryDb.CreateContext();
            MinijuegoService service = new MinijuegoService(context);

            Pregunta pregunta = new Pregunta
            {
                Tipo = "matematicas",
                RespuestaCorrecta = "10"
            };
            context.Preguntas.Add(pregunta);
            context.SaveChanges();

            ValidarRequest request = new ValidarRequest
            {
                PreguntaId = pregunta.Id,
                Respuesta = "10"
            };

            object result = service.ValidarRespuesta(request);

            bool esCorrecta = (bool)result
                .GetType()
                .GetProperty("esCorrecta")!
                .GetValue(result)!;

            Assert.True(esCorrecta);
        }

        [Fact]
        public void ValidarRespuesta_PreguntaNoExiste()
        {
            ApplicationDbContext context = InMemoryDb.CreateContext();
            MinijuegoService service = new MinijuegoService(context);

            ValidarRequest request = new ValidarRequest
            {
                PreguntaId = "fake-id",
                Respuesta = "100"
            };

            object result = service.ValidarRespuesta(request);

            bool esCorrecta = (bool)result
                .GetType()
                .GetProperty("esCorrecta")!
                .GetValue(result)!;

            Assert.False(esCorrecta);
        }
    }
}
