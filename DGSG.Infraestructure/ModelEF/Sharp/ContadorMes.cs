using System;

namespace DGSG.Infraestructure.ModelEF.Sharp
{
    public class ContadorMes
    {
        public ContadorMes()
        {

        }
        public ContadorMes(DateTime f, int id)
        {
            fdContador = f;
            fkImpresora = id;
            fdDocumentoCargado = null;
            flMicas = false;
        }
        public int fkImpresora { get; set; }
        public int fnContador { get; set; }
        public int? fnContadorMono { get; set; }
        public int? fnContadorColor { get; set; }
        public int? fnContadorDuplex { get; set; }
        public DateTime fdContador { get; set; }
        public string fcGuid { get; set; }
        public string fcNombreOriginal { get; set; }
        public int fnTamano { get; set; }
        public DateTime? fdDocumentoCargado { get; set; }
        public bool? flMicas { get; set; }
    }
}