using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class InmuebleIDTEL
    {
        public int pkInmuebleIDTEL { get; set; }
        public int fnIDTEL { get; set; }
        public int fnCircuito { get; set; }
        public int fnCiudad { get; set; }
        public string fcEdificio { get; set; }
        public string fcDomicilio { get; set; }
    }
}
