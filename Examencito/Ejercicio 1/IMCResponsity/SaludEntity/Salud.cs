using Microsoft.AspNetCore.Mvc;
using Examencito.IMCControler;

namespace TuProyecto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SaludController : ControllerBase
    {
        [HttpGet("imc")]
        public IActionResult CalcularImc([FromQuery] double peso, [FromQuery] double altura)
        {
            if (altura <= 0) return BadRequest("La altura debe ser mayor a 0.");
            double imc = peso / (altura * altura);
            imc = Math.Round(imc, 2);
            string clasificacion = "";

            if (imc < 15.5) 
            {
                clasificacion = "Bajo peso, Hay que comer mas";
            }
            else if (imc >= 15.5 && imc <= 25.0) 
            {
                clasificacion = "Normal,chele";
            }
            else if (imc >= 26.0 && imc <= 30.0) 
            {
                clasificacion = "Sobrepeso, Coma menos";
            }
            else 
            {
                clasificacion = "Tinaco,Haga ejercicio";
            }
            var resultado = new ImcResult
            {
                Peso = peso,
                Altura = altura,
                Imc = imc,
                Clasificacion = clasificacion
            };

            return Ok(resultado);
        }
    }
}