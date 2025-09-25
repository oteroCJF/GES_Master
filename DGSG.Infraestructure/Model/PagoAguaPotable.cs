using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class PagoAguaPotable
    {
        public int pkClave { get; set; }
        public string fcInmueble { get; set; }
        public string fcPeriodo { get; set; }
        public int fiAnio { get; set; }
        public double? fiMonto { get; set; }
        public string fcObservaciones { get; set; }
    }
}
