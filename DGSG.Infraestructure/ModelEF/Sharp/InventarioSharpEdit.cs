using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DGSG.Infraestructure.ModelEF.Sharp
{
    public class InventarioSharpEdit
    {
        public InventarioSharpEdit()
        {
            ListaEstados = new List<string>();
        }
        public int pkImpresora { get; set; }
        [Display(Name = "Id inmueble (# de red)")]
        public string fcIDInmueble { get; set; }
        [Display(Name = "Ubicación detalle")]
        public string fcUbicacionDetalle { get; set; }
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
        public List<string> ListaEstados { get; set; }
        public List<string> ListaIdInmueble { get; set; }
    }
}