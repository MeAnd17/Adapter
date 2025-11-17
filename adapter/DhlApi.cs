using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adapter
{
    public class DhlApi
    {
        public void SendShipment(string from, string to, double weight)
        {
            Console.WriteLine($"[DHL] Envío creado de {from} hacia {to}. Peso: {weight}kg");
        }
    }
}
