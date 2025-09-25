using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class Contrato
    {
        public int pkContrato { get; set; }
        public string fcConcepto { get; set; }
        public string fcCobertura { get; set; }
        public string fcNumContrato { get; set; }
        public string fcPrestadorServicio { get; set; }
        public string fcEstatus { get; set; }
        public string fcInstrumento { get; set; }
        public string fcProcedimientoAdjudicacion { get; set; }
        public DateTime? fdFechaInicio { get; set; }
        public DateTime? fdFechaTermino { get; set; }
        public decimal? fnMinimo { get; set; }
        public decimal? fnMaximo { get; set; }
    }
}
