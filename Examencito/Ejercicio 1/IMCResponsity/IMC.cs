using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Examencito.IMCControler
{
    public class ImcResult
    {
        public double Peso { get; set; }
        public double Altura { get; set; }
        public double Imc { get; set; }
        public string Clasificacion { get; set; } = string.Empty;
        //http://localhost:5025/api/salud/imc?peso=90&altura=1.75 (Para testeo)

    }
}