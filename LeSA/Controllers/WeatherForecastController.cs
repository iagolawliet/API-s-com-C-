using LeSA;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlTypes;

namespace Recitsd.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class APENAS : ControllerBase
    {
        private static List<Receitas> receitas = new List<Receitas>
        {
            new Receitas {Receita = 1, NomeReceita = "Carne", Ingredientes = "Boi", Tipo = "Normal"},
            new Receitas {Receita = 2, NomeReceita = "Carne Veagana", Ingredientes = "Uma pá de putaria", Tipo = "Fit"},
            new Receitas {Receita = 3, NomeReceita = "Caviar", Ingredientes = "Peixe", Tipo = "Fit"},
            new Receitas {Receita = 4, NomeReceita = "Gustavo", Ingredientes = "Gustavo", Tipo = "Normal"}


        };


        private readonly ILogger<APENAS> _logger;

        public APENAS(ILogger<APENAS> logger)
        {
            _logger = logger;
        }

        [HttpGet("Sugerir/{imc}", Name = "GetWeatherForecast")]




        public IActionResult Get(double imc)
        {

            Random rand = new Random();
            if (imc < 25)
            {
                var receitasNormal = receitas.Where(w => w.Tipo == "Normal").ToList();
                Receitas receitaAleatorio = receitasNormal[rand.Next(receitasNormal.Count)];
                return new JsonResult(receitaAleatorio);


            }
            else
            {
                var receitasFit = receitas.Where(w => w.Tipo == "Fit").ToList();
                Receitas receitaAleatorio = receitasFit[rand.Next(receitasFit.Count)];
                return new JsonResult(receitaAleatorio);

            }

        }

        [HttpGet("Listar/")]

        public IActionResult ListarTodoa()
        {
            return Ok(receitas);
        }
        [HttpPost("Adicionar/")]

        public IActionResult Post([FromBody] Receitas novaReceita)
        {
            if (novaReceita == null)
            {
                return BadRequest("Dados Invalidos");

            }

            int novoId = receitas.Max(r => r.Receita) + 1;

            novaReceita.Receita = novoId;

            receitas.Add(novaReceita);
            return Ok(novaReceita);


        }
        [HttpPut("Modificar/{id}")]

        public IActionResult Put(int id, [FromBody] Receitas novaReceita)
        {
            if (novaReceita == null)
            {
                return BadRequest("Não deu");
            }
            var receitaExistente = receitas.FirstOrDefault(r => r.Receita == id);

            if (receitaExistente == null)
            {
                return NotFound("Jamais");
            }

            receitaExistente.NomeReceita = novaReceita.NomeReceita;
            receitaExistente.Tipo = novaReceita.Tipo;
            receitaExistente.Ingredientes = novaReceita.Ingredientes;

            return Ok(receitaExistente);

        }

        [HttpDelete("Excluir/{id}")]

        public IActionResult Delete(int id)
        {
            var receita = receitas.FirstOrDefault(r => r.Receita == id);

            if (receita == null)
            {
                return NotFound("Para pai, está doendo");
            }

            receitas.Remove(receita);

            return NoContent();

        }



    }
}
