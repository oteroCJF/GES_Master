using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class ResguardoTelefoniaCJF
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
        public int FkInventario { get; set; }
        public int FkMarca { get; set; }
        public string Marca { get; set; }
        public int FkModelo { get; set; }
        public string Modelo { get; set; }
        public string IMEI { get; set; }
        public string SIM { get; set; }
        public string NumeroDeLinea { get; set; }
        public bool? MDM { get; set; }
        public bool? Implementacion { get; set; }
        public bool? CambioSIM { get; set; }
        public DateTime? FechaResguardo { get; set; }
        public string GuidValidacion { get; set; }
        public DateTime? FechaBaja { get; set; }
        public DateTime? FechaCarga { get; set; }
        public int? pkCTMotivoBaja { get; set; }
        public string fcReporte { get; set; }
        public int? FkProyecto { get; set; }
        public DateTime? fdInicioPago { get; set; }
        public string fcContactoAlterno { get; set; }
    }
}
