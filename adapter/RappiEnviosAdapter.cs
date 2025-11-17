using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adapter
{
    public class RappiEnviosAdapter : IProveedorEnvio
    {
        private readonly RappiEnviosApi _api;

        public RappiEnviosAdapter(RappiEnviosApi api)
        {
            _api = api;
        }

        public void EnviarSolicitud(SolicitudCarga solicitud)
        {
            _api.CrearOrdenRappi(
                solicitud.NombreRemitente,
                solicitud.DireccionRemitente,
                solicitud.NombreDestinatario,
                solicitud.DireccionDestinatario,
                (double)solicitud.PesoKg
            );
        }
    }
}
