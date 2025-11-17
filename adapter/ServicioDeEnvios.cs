using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adapter
{
    public class ServicioDeEnvios
    {
        private readonly IProveedorEnvio _proveedorEnvio;

        public ServicioDeEnvios(IProveedorEnvio proveedorEnvio)
        {
            _proveedorEnvio = proveedorEnvio;
        }

        public void ProcesarEnvio(SolicitudCarga solicitud)
        {
            _proveedorEnvio.EnviarSolicitud(solicitud);
        }
    }
}
