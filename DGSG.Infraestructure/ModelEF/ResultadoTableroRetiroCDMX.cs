using System;

namespace DGSG.Infraestructure.ModelEF
{
    class ResultadoTableroRetiroCDMX
    {
        public string fcTipo { get; set; }
        public string fcModelo { get; set; }
        public string fcEdificio { get; set; }
        public DateTime? fdLiberacionEquipo { get; set; }
        public DateTime? fdResguardo { get; set; }
        public DateTime? fechaDocBajaOp { get; set; }
    }
}
