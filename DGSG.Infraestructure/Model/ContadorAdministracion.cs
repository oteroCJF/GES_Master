using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class ContadorAdministracion
    {
        public int pkContadorAdmin { get; set; }
        public int fkImpresora { get; set; }
        public int fnContador { get; set; }
        public DateTime fdContador { get; set; }
        public string fcGuid { get; set; }
        public string fcNombreOriginal { get; set; }
        public int fnTamano { get; set; }
        public DateTime fdDocumentoCargado { get; set; }
        public DateTime fdRegistro { get; set; }
        public bool? flMicas { get; set; }
        public int? fnContadorMono { get; set; }
        public int? fnContadorColor { get; set; }
        public int? fnContadorDuplex { get; set; }
        public string fcUsuarioRegistro { get; set; }
    }
}
