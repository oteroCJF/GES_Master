using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class ResguardoTelefoniaBaja
    {
        public int pkResguardoTelefoniaBaja { get; set; }
        public int? fkResgTelefonia { get; set; }
        public DateTime? fdResguardo { get; set; }
        public string fcGuidValidacion { get; set; }
        public string fcReporte { get; set; }
    }
}
