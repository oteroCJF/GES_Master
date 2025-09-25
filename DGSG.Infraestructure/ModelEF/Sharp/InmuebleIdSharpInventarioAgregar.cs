using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGSG.Infraestructure.ModelEF.Sharp
{
    public class InmuebleIdSharpInventarioAgregar
    {
        public int fnIDTEL { get; set; }
        public string fcEdificio { get; set; }
        public string fcDomicilio { get; set; }
        public string Estado { get; set; }
        public int circuito { get; set; }
        public List<SelectListItem> ListaCiudades { get; set; }
    }
}
