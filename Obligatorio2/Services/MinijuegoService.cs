using Obligatorio2.Data;
using Obligatorio2.Models;

namespace Obligatorio2.Services
{
    public class MinijuegoService : IMinijuegoService
    {
        private readonly ApplicationDbContext _db;
        private readonly Random _rnd = new Random();

        public MinijuegoService(ApplicationDbContext db)
        {
            _db = db;
        }

        public PreguntaResponse GenerarPregunta(string tipo)
        {
            tipo = tipo.ToLower();

            return tipo switch
            {
                "matematicas" => GenerarMatematicas(),
                "memoria" => GenerarMemoria(),
                "logica" => GenerarLogica(),
                _ => throw new ArgumentException("Tipo de minijuego inválido.")
            };
        }
        private PreguntaResponse GenerarMatematicas()
        {
            int a = _rnd.Next(1, 101);
            int b = _rnd.Next(1, 101);
            int c = _rnd.Next(1, 101);
            int resultado = a + b + c;

            Pregunta pregunta = new Pregunta
            {
                Tipo = "matematicas",
                Numeros = new int[] { a, b, c },
                RespuestaCorrecta = resultado.ToString()
            };

            _db.Preguntas.Add(pregunta);
            _db.SaveChanges();

            PreguntaResponse response = new PreguntaResponse
            {
                Id = pregunta.Id,
                Tipo = pregunta.Tipo,
                Numeros = pregunta.Numeros,
                FechaCreacion = pregunta.FechaCreacion
            };

            return response;
        }

        private PreguntaResponse GenerarMemoria()
        {
            int[] seq = Enumerable.Range(0, 5)
                                  .Select(i => _rnd.Next(1, 21))
                                  .ToArray();

            List<Func<int[], (string, string, bool)>> preguntas =
                new List<Func<int[], (string, string, bool)>>()
                {
                    s => ("¿Había exactamente 2 números pares?", "2PARES", s.Count(x => x % 2 == 0) == 2),
                    s => ("¿Había exactamente 2 números impares?", "2IMPARES", s.Count(x => x % 2 == 1) == 2),
                    s => ("¿La suma de todos los números superaba 50?", "SUMATODOMAYOR50", s.Sum() > 50),
                    s => ("¿Había 2 números iguales?", "2IGUALES", s.GroupBy(x => x).Any(g => g.Count() >= 2)),
                    s => ("¿Había algún número menor a 10?", "ALGUNO_MENOR10", s.Any(x => x < 10))
                };

            Func<int[], (string, string, bool)> seleccionada =
                preguntas[_rnd.Next(preguntas.Count)];

            (string texto, string codigo, bool resultado) =
                seleccionada(seq);

            Pregunta pregunta = new Pregunta
            {
                Tipo = "memoria",
                Secuencia = seq,
                PreguntaTexto = texto,
                CodigoPregunta = codigo,
                RespuestaCorrecta = resultado.ToString()
            };

            _db.Preguntas.Add(pregunta);
            _db.SaveChanges();

            PreguntaResponse response = new PreguntaResponse
            {
                Id = pregunta.Id,
                Tipo = pregunta.Tipo,
                Secuencia = pregunta.Secuencia,
                Pregunta = pregunta.PreguntaTexto,
                CodigoPregunta = pregunta.CodigoPregunta,
                FechaCreacion = pregunta.FechaCreacion
            };

            return response;
        }


        private PreguntaResponse GenerarLogica()
        {
            int[] nums = Enumerable.Range(0, 3)
                                   .Select(i => _rnd.Next(1, 101))
                                   .ToArray();

            List<Func<int[], (string, string, bool)>> proposiciones =
                new List<Func<int[], (string, string, bool)>>()
                {
                    n => ("Exactamente 2 números son pares", "2PARES", n.Count(x => x % 2 == 0) == 2),
                    n => ("La suma de los 3 números es par", "SUMA_PAR", n.Sum() % 2 == 0),
                    n => ("El mayor es mayor que la suma de los otros dos", "MAYOR_SUMA_OTROS", n.Max() > n.Sum() - n.Max()),
                    n => ("Hay al menos un número mayor que 50", "ALGUNO_MAYOR50", n.Any(x => x > 50)),
                    n => ("Todos los números son diferentes", "TODOS_DIFERENTES", n.Distinct().Count() == 3)
                };

            Func<int[], (string, string, bool)> seleccion =
                proposiciones[_rnd.Next(proposiciones.Count)];

            (string texto, string codigo, bool resultado) =
                seleccion(nums);

            Pregunta pregunta = new Pregunta
            {
                Tipo = "logica",
                Numeros = nums,
                Proposicion = texto,
                CodigoProposicion = codigo,
                RespuestaCorrecta = resultado.ToString()
            };

            _db.Preguntas.Add(pregunta);
            _db.SaveChanges();

            PreguntaResponse response = new PreguntaResponse
            {
                Id = pregunta.Id,
                Tipo = pregunta.Tipo,
                Numeros = pregunta.Numeros,
                Proposicion = pregunta.Proposicion,
                CodigoProposicion = pregunta.CodigoProposicion,
                FechaCreacion = pregunta.FechaCreacion
            };

            return response;
        }

        public object ValidarRespuesta(ValidarRequest request)
        {
            Pregunta? pregunta = _db.Preguntas.Find(request.PreguntaId);

            if (pregunta == null)
            {
                return new
                {
                    esCorrecta = false,
                    mensaje = "Pregunta no encontrada"
                };
            }

            bool correcta = string.Equals(
                pregunta.RespuestaCorrecta.Trim(),
                request.Respuesta.Trim(),
                StringComparison.OrdinalIgnoreCase
            );

            object resultado = new
            {
                esCorrecta = correcta,
                mensaje = correcta ? "¡Respuesta correcta!" : "Respuesta incorrecta.",
                respuestaCorrecta = pregunta.RespuestaCorrecta,
                tipoMinijuego = pregunta.Tipo
            };

            return resultado;
        }
    }
}
