using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class PagoLuz
    {
        public int pkClave { get; set; }
        public string fcDireccion { get; set; }
        public string fcPoblado { get; set; }
        public string fcMes { get; set; }
        public string fcAnio { get; set; }
        public double? fiCantidad { get; set; }
        public string fcEstatus { get; set; }
        public DateTime? fdFechaAlta { get; set; }
        public DateTime? fdFechaBaja { get; set; }
        public DateTime? fdFechaAtencionCFE { get; set; }
        public string fcObservaciones { get; set; }
    }
}
