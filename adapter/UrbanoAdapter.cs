using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adapter
{
    public class UrbanoAdapter : IProveedorEnvio
    {
        private readonly UrbanoApi _api;
        public UrbanoAdapter(UrbanoApi api)
        {
            _api = api;
        }
        public void EnviarSolicitud(SolicitudCarga solicitud)
        {
            string datos =
                $"{solicitud.NombreRemitente} -> {solicitud.NombreDestinatario} | Peso: {solicitud.PesoKg}kg";
            _api.GenerarGuiaUrbano(datos);
        }
    }
}
