using Microsoft.AspNetCore.Mvc;
using Moq;
using Obligatorio2.Controllers;
using Obligatorio2.Models;
using Obligatorio2.Services;
using Xunit;

namespace Obligatorio2.Tests.Controllers
{
    public class MinijuegosControllerTests
    {
        

        [Fact]
        public void GetPregunta_SinTipo_RetornaBadRequest()
        {
            // Arrange
            Mock<IMinijuegoService> mockService = new Mock<IMinijuegoService>();
            MinijuegosController controller = new MinijuegosController(mockService.Object);

            // Act
            ActionResult<PreguntaResponse> result = controller.GetPregunta(null);

            // Assert
            BadRequestObjectResult badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Contains("tipo", badRequest.Value.ToString());
        }

        [Fact]
        public void GetPregunta_TipoInvalido_RetornaBadRequest()
        {
            // Arrange
            Mock<IMinijuegoService> mockService = new Mock<IMinijuegoService>();
            mockService
                .Setup(service => service.GenerarPregunta("invalido"))
                .Throws(new ArgumentException("Tipo de minijuego inválido."));

            MinijuegosController controller = new MinijuegosController(mockService.Object);

            // Act
            ActionResult<PreguntaResponse> result = controller.GetPregunta("invalido");

            // Assert
            BadRequestObjectResult badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Contains("inválido", badRequest.Value.ToString().ToLower());
        }

        [Fact]
        public void GetPregunta_TipoValido_RetornaOk()
        {
            // Arrange
            PreguntaResponse response = new PreguntaResponse
            {
                Id = "123",
                Tipo = "matematicas",
                Numeros = new int[] { 1, 2, 3 }
            };

            Mock<IMinijuegoService> mockService = new Mock<IMinijuegoService>();
            mockService
                .Setup(service => service.GenerarPregunta("matematicas"))
                .Returns(response);

            MinijuegosController controller = new MinijuegosController(mockService.Object);

            // Act
            ActionResult<PreguntaResponse> result = controller.GetPregunta("matematicas");

            // Assert
            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            PreguntaResponse data = Assert.IsType<PreguntaResponse>(ok.Value);

            Assert.Equal("123", data.Id);
            Assert.Equal("matematicas", data.Tipo);
            Assert.Equal(3, data.Numeros.Length);
        }



        [Fact]
        public void Validar_ModeloInvalido_RetornaBadRequest()
        {
            // Arrange
            Mock<IMinijuegoService> mockService = new Mock<IMinijuegoService>();
            MinijuegosController controller = new MinijuegosController(mockService.Object);

            controller.ModelState.AddModelError("PreguntaId", "Requerido");

            ValidarRequest request = new ValidarRequest
            {
                PreguntaId = "",
                Respuesta = "123"
            };

            // Act
            IActionResult result = controller.Validar(request);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void Validar_RequestValido_RetornaOk()
        {
            // Arrange
            Mock<IMinijuegoService> mockService = new Mock<IMinijuegoService>();

            object fakeResult = new
            {
                esCorrecta = true,
                mensaje = "¡Respuesta correcta!",
                respuestaCorrecta = "10",
                tipoMinijuego = "matematicas"
            };

            mockService
                .Setup(service => service.ValidarRespuesta(It.IsAny<ValidarRequest>()))
                .Returns(fakeResult);

            MinijuegosController controller = new MinijuegosController(mockService.Object);

            ValidarRequest request = new ValidarRequest
            {
                PreguntaId = "abc",
                Respuesta = "10"
            };

            // Act
            IActionResult result = controller.Validar(request);

            // Assert
            OkObjectResult ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(fakeResult, ok.Value);
        }
    }
}
