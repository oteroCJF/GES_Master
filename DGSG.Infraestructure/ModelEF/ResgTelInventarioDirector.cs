using System;

namespace DGSG.Infraestructure.ModelEF
{
    public class ResgTelInventarioDirector
    {
        public int Id { get; set; }
        public string Puesto { get; set; }
        public string NumeroExpediente { get; set; }
        public string NombreCompleto { get; set; }
        public DateTime? FechaResguardo { get; set; }
        public string Guid { get; set; }
    }
}
