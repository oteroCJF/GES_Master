using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class TipoSangre
    {
        public int pkTipoSangre { get; set; }
        public string fcNombre { get; set; }
        public DateTime fdInicioVigencia { get; set; }
        public DateTime fdFinVigencia { get; set; }
    }
}
