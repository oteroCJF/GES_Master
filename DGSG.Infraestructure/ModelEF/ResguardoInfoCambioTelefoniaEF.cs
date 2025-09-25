using System;

namespace DGSG.Infraestructure.ModelEF
{
    public class ResguardoInfoCambioTelefoniaEF
    {
        public int Id { get; set; }
        public int FkPerfil { get; set; }
        public string Perfil { get; set; }
        public int FkInmueble { get; set; }
        public string Clave { get; set; }
        public string NombreInmueble { get; set; }
        public string DireccionInmueble { get; set; }
        public int FkPuesto { get; set; }
        public string Puesto { get; set; }
        public string NumeroExpediente { get; set; }
        public string NombreCompleto { get; set; }
        public string Adscripcion { get; set; }

        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Imei { get; set; }
        public string Sim { get; set; }
        public string NumeroDeLinea { get; set; }
        public string fcReporte { get; set; }
        public DateTime? FechaCarga { get; set; }
        public DateTime? FechaResguardo { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
}
