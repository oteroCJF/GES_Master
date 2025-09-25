using DGSG.Infraestructure.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DGSG.Infraestructure.ModelEF.Sharp
{
    public class InventarioSHARPEF
    {
        public InventarioSHARPEF()
        {
            ContadorXmes = new List<ContadorMes>();
            ListaReubicaciones = new List<InventarioSHARPReubicacion>();
        }
        public int pkImpresora { get; set; }
        [Display(Name ="Marca")]
        public string fcMcanufacturer { get; set; }
        [Display(Name = "IP")]
        public string fcIPAddress { get; set; }
        [Display(Name = "Contador inicial")]
        public int? fiContador { get; set; }
        [Display(Name = "Detalle")]
        public string fcDetalle { get; set; }
        [Display(Name = "Modelo")]
        public string fcModeloImpresora { get; set; }
        [Display(Name = "Serie")]
        public string fcSerieImpresora { get; set; }
        [Display(Name = "Ubicación")]
        public string fcUbicacionDetalle { get; set; }
        [Display(Name = "Fecha de asignación")]
        public DateTime? dtFechaAsignacion { get; set; }
        [Display(Name = "Id inmueble")]
        public string fcIDInmueble { get; set; }
        [Display(Name = "Organo")]
        public string fcOrgano { get; set; }
        [Display(Name = "Inmueble")]
        public string fcInmueble { get; set; }
        [Display(Name = "Domicilio")]
        public string fcDomicilio { get; set; }
        [Display(Name = "Ciudad")]
        public string fcCiudad { get; set; }
        [Display(Name = "Estado")]
        public string fcEstado { get; set; }
        public bool? fiResguardoSharpCorrecto { get; set; }
        public DateTime? fdRegistroResguardo { get; set; }
        public string fcUsuarioRegistroResguardo { get; set; }
        public string fcObservaciones { get; set; }
        public string fcArchivoGuid { get; set; }
        public int? fnContadorInicial { get; set; }
        public DateTime? fdAltaEquipo { get; set; }
        public List<ContadorMes> ContadorXmes { get; set; }
        public List<InventarioSHARPReubicacion> ListaReubicaciones { get; set; }
    }
}
