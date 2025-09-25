using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class DireccionArea
    {
        public int pkDireccionArea { get; set; }
        public string fcNombre { get; set; }
        public string fcNombreSigla { get; set; }
        public DateTime fdInicioVigencia { get; set; }
        public DateTime fdFinVigencia { get; set; }
    }
}
