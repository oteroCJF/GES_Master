using System;

namespace DGSG.Infraestructure.ModelEF
{
    public class ConsultaInventarioCelulares
    {
        public int Id { get; set; }
        public string Perfil { get; set; }
        public string Clave { get; set; }
        public string NombreInmueble { get; set; }
        public string DireccionInmueble { get; set; }
        public string Puesto { get; set; }
        public string NumeroExpediente { get; set; }
        public string NumeroLinea { get; set; }
        public string NombreCompleto { get; set; }
        public string Adscripcion { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string IMEI { get; set; }
        public string SIM { get; set; }
        public string MDM { get; set; }
        public string Implementacion { get; set; }
        public string FechaResguardo { get; set; }
        public string CambioSIM { get; set; }
        public string GuidArchivo { get; set; }
        public string FechaBaja { get; set; }
        public string FechaCarga { get; set; }
        public string MotivoBaja { get; set; }
        public string FechaCargaArchivopdf { get; set; }
        public string Reporte { get; set; }
        public int? ProyectoA { get; set; }
        public string InicioPago { get; set; }
        public string ContactoAlterno { get; set; }
    }
}