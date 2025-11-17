using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adapter
{
    public class RappiEnviosApi
    {
        public void CrearOrdenRappi(string nomR, string dirR,
                                    string nomD, string dirD,
                                    double peso)
        {
            // Aquí solo simulamos
            Console.WriteLine($"[RAPPI] Envío generado para {nomD} con peso {peso}kg");
        }
    }
}
