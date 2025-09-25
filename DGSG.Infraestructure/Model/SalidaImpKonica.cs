using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class SalidaImpKonica
    {
        public int pkSalidaImpKonica { get; set; }
        public int fkRetiroImpKonica { get; set; }
        public int fiRetiro { get; set; }
        public DateTime fdRetiro { get; set; }
        public string fcUsuario { get; set; }
        public DateTime? fdRegistroInsert { get; set; }
    }
}
