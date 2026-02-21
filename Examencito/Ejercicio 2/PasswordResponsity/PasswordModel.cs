using Microsoft.AspNetCore.Mvc;
using System.Linq; 

namespace ExamenU1.security
{
    [ApiController]
    [Route("api/seguridad")] 
    public class SecurityController : ControllerBase 
    {
        [HttpPost("validar-password")]
        public IActionResult ValidarPassword([FromBody] PasswordRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.password))
            {
                return BadRequest("contraseña no puede estar vacia.");
            }

            var psw = request.password;
            var req = new PasswordRequirements
            {
                longitudMinima = psw.Length >= 8,
                tieneMayuscula = psw.Any(char.IsUpper),
                tieneMinuscula = psw.Any(char.IsLower),
                tieneNumero = psw.Any(char.IsDigit),
                tieneEspecial = psw.Any(c => "@#$%.&*".Contains(c))
            };

            bool esValida = req.longitudMinima && req.tieneMayuscula && 
                            req.tieneMinuscula && req.tieneNumero && req.tieneEspecial;

            var respuesta = new PasswordResponse
            {
                esValida = esValida,
                mensaje = esValida ? "Contraseña segura chico, no le hackearan" : "Contraseña insegura, le van a hackear",
                requisitos = req
            };

            return Ok(respuesta);
        }
    }
    //en una sola clase
    public class PasswordRequest
    {
        public string password { get; set; } = string.Empty;
    }

    public class PasswordRequirements
    {
        public bool longitudMinima { get; set; }
        public bool tieneMayuscula { get; set; }
        public bool tieneMinuscula { get; set; }
        public bool tieneNumero { get; set; }
        public bool tieneEspecial { get; set; }
    }

    public class PasswordResponse
    {
        public bool esValida { get; set; }
        public string mensaje { get; set; } = string.Empty;
        public PasswordRequirements requisitos { get; set; } = new();
    }
}