using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ExamenU1.Controllers
{
    [ApiController]
    [Route("api/matematicas")]
    public class MatematicasController : ControllerBase
    {
        [HttpGet("tabla/{numero}")]
        public IActionResult GenerarTabla(int numero, [FromQuery] int hasta = 10)
        {
            var tablaResult = new List<string>();

            //Ciclo for para generar lineas
            for (int i = 1; i <= hasta; i++)
            {
                tablaResult.Add($"{numero} x {i} = {numero * i}");
            }

            return Ok(new
            {
                numero = numero,
                hasta = hasta,
                tabla = tablaResult
            });
        }
    }
}