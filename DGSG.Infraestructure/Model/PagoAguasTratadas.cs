using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class PagoAguasTratadas
    {
        public int pkClave { get; set; }
        public string fcInmueble { get; set; }
        public DateTime fdFecha { get; set; }
        public string fcMonto { get; set; }
    }
}
