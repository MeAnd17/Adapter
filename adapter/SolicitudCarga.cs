using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adapter
{
    public class SolicitudCarga
    {
        public string IdSolicitud { get; set; } = "";
        public string NombreRemitente { get; set; } = "";
        public string DireccionRemitente { get; set; } = "";
        public string NombreDestinatario { get; set; } = "";
        public string DireccionDestinatario { get; set; } = "";
        public decimal PesoKg { get; set; }
        public decimal MontoAsegurado { get; set; }
    }
}
