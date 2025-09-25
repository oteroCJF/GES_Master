using System;
using System.Collections.Generic;
using System.Text;

namespace DGSG.Infraestructure.ModelEF
{
    public partial class PagoAguaPotableEF
    {
        public int pkClave { get; set; }
        public string fcInmueble { get; set; }
        public string fcPeriodo { get; set; }
        public int fiAnio { get; set; }
        public double? fiMonto { get; set; }
        public string fcObservaciones { get; set; }
        public string montoString { get; set; }
    }
}
