using System;

namespace DGSG.Infraestructure.ModelEF
{
    public class ResultadoTableroRetiro
    {
        public string fcTipo { get; set; }
        public string fcModelo { get; set; }
        public string fcEstado { get; set; }
        public DateTime? fdLiberacionEquipo { get; set; }
        public DateTime? fdResguardo { get; set; }
        public DateTime? fechaDocBajaOp { get; set; }
    }
}
