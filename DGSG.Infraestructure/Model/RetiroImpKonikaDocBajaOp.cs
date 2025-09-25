using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class RetiroImpKonikaDocBajaOp
    {
        public int pkRetiroImpKonikaDocBajaOp { get; set; }
        public int fkRetiroImpKonika { get; set; }
        public string fcGuid { get; set; }
        public string fcNombreOriginal { get; set; }
        public DateTime fdCarga { get; set; }
        public string fcUsuario { get; set; }
        public string fcGuidContadores { get; set; }
        public string fcNombreOriginalCont { get; set; }
        public DateTime? fdContadores { get; set; }
        public string fcUsuarioContadores { get; set; }
    }
}
