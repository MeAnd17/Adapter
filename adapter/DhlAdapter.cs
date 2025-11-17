using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adapter
{
    public class DhlAdapter : IProveedorEnvio
    {
        private readonly DhlApi _api;

        public DhlAdapter(DhlApi api)
        {
            _api = api;
        }

        public void EnviarSolicitud(SolicitudCarga solicitud)
        {
            _api.SendShipment(
                solicitud.NombreRemitente,
                solicitud.NombreDestinatario,
                (double)solicitud.PesoKg
            );
        }
    }
}
