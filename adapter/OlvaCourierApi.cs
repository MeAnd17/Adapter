using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adapter
{
    public class OlvaCourierApi
    {
        public void RegistrarEnvioOlva(string remitente,
                                  string destinatario,
                                  decimal peso)
        {
            Console.WriteLine($"[OLVA] Envío registrado para {destinatario} - Peso: {peso}kg");
        }
    }
}
