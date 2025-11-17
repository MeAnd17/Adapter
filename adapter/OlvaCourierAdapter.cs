using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adapter
{
    public class OlvaCourierAdapter : IProveedorEnvio
    {
        private readonly OlvaCourierApi _api;

        public OlvaCourierAdapter(OlvaCourierApi api)
        {
            _api = api;
        }

        public void EnviarSolicitud(SolicitudCarga solicitud)
        {
            _api.RegistrarEnvioOlva(
                solicitud.NombreRemitente,
                solicitud.NombreDestinatario,
                solicitud.PesoKg
            );
        }
    }
}
