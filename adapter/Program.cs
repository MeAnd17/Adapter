using System;
using adapter;
class Program
{
    static void Main(string[] args)
    {
        SolicitudCarga solicitud = new SolicitudCarga
        {
            IdSolicitud = "SOL-001",
            NombreRemitente = "Tienda X",
            DireccionRemitente = "Av. Callao 123",
            NombreDestinatario = "Carlitos Sanchez",
            DireccionDestinatario = "Calle Falsa 456",
            PesoKg = 2.5m,
            MontoAsegurado = 150.00m
        };

        Console.WriteLine("=== ENVÍO CON RappiEnvios ===");
        IProveedorEnvio proveedorRappi =
            new RappiEnviosAdapter(new RappiEnviosApi());
        ServicioDeEnvios servicioRappi =
            new ServicioDeEnvios(proveedorRappi);
        servicioRappi.ProcesarEnvio(solicitud);

        Console.WriteLine();

        Console.WriteLine("=== ENVÍO CON DHL ===");
        IProveedorEnvio proveedorDhl =
            new DhlAdapter(new DhlApi());
        ServicioDeEnvios servicioDhl =
            new ServicioDeEnvios(proveedorDhl);
        servicioDhl.ProcesarEnvio(solicitud);


        Console.WriteLine("\n=== ENVÍO CON Olva Courier ===");
        IProveedorEnvio proveedorOlva =
            new OlvaCourierAdapter(new OlvaCourierApi());
        ServicioDeEnvios servicioOlva =
            new ServicioDeEnvios(proveedorOlva);
        servicioOlva.ProcesarEnvio(solicitud);

        Console.WriteLine("");

        Console.WriteLine("\n=== ENVÍO CON Urbano ===");
        IProveedorEnvio proveedorUrbano =
            new UrbanoAdapter(new UrbanoApi());
        ServicioDeEnvios servicioUrbano =
            new ServicioDeEnvios(proveedorUrbano);
        servicioUrbano.ProcesarEnvio(solicitud);

        Console.WriteLine("\nProcesos completados correctamente.");
        Console.ReadLine();
    }
}
