using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adapter
{
    public class UrbanoApi
    {
        public void GenerarGuiaUrbano(string info)
        {
            Console.WriteLine($"[URBANO] Guía generada: {info}");
        }
    }
}
