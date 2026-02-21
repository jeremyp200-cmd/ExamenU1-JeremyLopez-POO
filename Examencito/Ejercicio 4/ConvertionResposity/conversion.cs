using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Collections.Generic;

namespace Examencito.Controllers
{
    
    public class TemperaturaResponse
    {
        public double valorOriginal { get; set; }
        public string escalaOriginal { get; set; } = string.Empty;
        public double valorConvertido { get; set; }
        public string escalaDestino { get; set; } = string.Empty;
    }

    [ApiController]
    [Route("api/conversiones")]
    public class ConversionesController : ControllerBase
    {
        [HttpGet("temperatura")]
        public IActionResult ConvertirTemperatura([FromQuery] double valor, [FromQuery] string de, [FromQuery] string a)
        {
            
            if (string.IsNullOrEmpty(de) || string.IsNullOrEmpty(a))
                return BadRequest("Debe especificar las escalas de origen (de) y destino (a).");

            string origen = de.ToUpper();
            string destino = a.ToUpper();
            double resultado = valor;

            string[] escalasValidas = { "C", "F", "K" };
            if (!escalasValidas.Contains(origen) || !escalasValidas.Contains(destino))
            {
                return BadRequest("Escalas no válidas. Use C, F o K.");
            }

            if (origen == "C") {
                if (destino == "F") resultado = (valor * 9 / 5) + 32;
                else if (destino == "K") resultado = valor + 273.15;
            }
            else if (origen == "F") {
                if (destino == "C") resultado = (valor - 32) * 5 / 9;
                else if (destino == "K") resultado = (valor - 32) * 5 / 9 + 273.15;
            }
            else if (origen == "K") {
                if (destino == "C") resultado = valor - 273.15;
                else if (destino == "F") resultado = (valor - 273.15) * 9 / 5 + 32;
            }

            var nombres = new Dictionary<string, string> { 
                {"C", "Celsius"}, {"F", "Fahrenheit"}, {"K", "Kelvin"} 
            };

            return Ok(new TemperaturaResponse
            {
                valorOriginal = valor,
                escalaOriginal = nombres[origen],
                valorConvertido = Math.Round(resultado, 2),
                escalaDestino = nombres[destino]
            });
        }
    }
}