using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.ModelEF
{
    public class ResguardoTelefoniaEF
    {
        public int Id { get; set; }
        public string Perfil { get; set; }
        public string Clave { get; set; }
        public string NombreInmueble { get; set; }
        public string DireccionInmueble { get; set; }
        public string Puesto { get; set; }
        public string NumeroExpediente { get; set; }
        public string NombreCompleto { get; set; }
        public string Adscripcion { get; set; }
        public bool? MDM { get; set; }
        public string IMEI { get; set; }
        public string NumeroLinea { get; set; }
        public bool? Implementacion { get; set; }
        public DateTime? FechaResguardo { get; set; }
        public DateTime? FechaBaja { get; set; }
        public DateTime? FechaCarga { get; set; }
        public bool? CambioSIM { get; set; }
        public string GuidArchivo { get; set; }
        public string SIM { get; set; }
        public string docAlta { get; set; }
        public string docBaja { get; set; }
        public ICollection<InventarioTelefoniaEF> Inventario { get; set; }
    }
}