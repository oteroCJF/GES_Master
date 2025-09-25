using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DGSG.Infraestructure.ModelEF.Sharp
{
    public class InventarioAgregarSharp
    {
        [Required(ErrorMessage = "Marca - Valor requerido")]
        [DisplayName("Marca")]
        public string fcMcanufacturer { get; set; }
        [Required(ErrorMessage = "Modelo - Valor requerido")]
        [DisplayName("Modelo")]
        public string fcModeloImpresora { get; set; }
        [Required(ErrorMessage = "Serie - Valor requerido")]
        [DisplayName("Serie")]
        public string fcSerieImpresora { get; set; }
        [Required(ErrorMessage = "Id Inmueble - Valor requerido")]
        [DisplayName("ID inmueble")]
        public int fcIDInmueble { get; set; }
        [Required(ErrorMessage = "Organo - Valor requerido")]
        [DisplayName("Organo")]
        public string fcOrgano { get; set; }
        [Required(ErrorMessage = "Inmueble - Valor requerido")]
        [DisplayName("Inmueble")]
        public string fcInmueble { get; set; }
        [Required(ErrorMessage = "Domicilio - Valor requerido")]
        [DisplayName("Domicilio")]
        public string fcDomicilio { get; set; }
        [Required(ErrorMessage = "Ciudad - Valor requerido")]
        [DisplayName("Ciudad")]
        public string fcCiudad { get; set; }
        [Required(ErrorMessage = "Estado - Valor requerido")]
        [DisplayName("Estado")]
        public string fcEstado { get; set; }
        [DisplayName("Reporte")]
        public string fcReporte { get; set; }
        public List<SelectListItem> listMarcas { get; set; }
        public List<SelectListItem> listModelos { get; set; }
    }
}
