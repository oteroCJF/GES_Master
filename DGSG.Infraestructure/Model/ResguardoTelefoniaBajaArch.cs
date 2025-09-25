using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class ResguardoTelefoniaBajaArch
    {
        public int pkResgTelBajaArch { get; set; }
        public int fkResgTelBaja { get; set; }
        public string fcGuidValidacion { get; set; }
        public string fcNombreOriginal { get; set; }
        public DateTime fdCarga { get; set; }
    }
}
