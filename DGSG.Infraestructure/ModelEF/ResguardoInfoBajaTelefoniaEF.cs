using System;

namespace DGSG.Infraestructure.ModelEF
{
    public class ResguardoInfoBajaTelefoniaEF
    {
        public int Id { get; set; }
        public string Perfil { get; set; }
        public string NombreInmueble { get; set; }
        public string Puesto { get; set; }
        public string NumeroExpediente { get; set; }
        public string NombreCompleto { get; set; }
        public string IMEI { get; set; }
        public string NumeroLinea { get; set; }
        public DateTime? FechaResguardo { get; set; }
        public DateTime? FechaBaja { get; set; }
    }
}