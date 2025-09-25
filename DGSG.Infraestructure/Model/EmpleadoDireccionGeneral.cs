using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class EmpleadoDireccionGeneral
    {
        public int pkEmpleadoDireccionGen { get; set; }
        public int fkTipoSangreEmpleadoDireccionGen { get; set; }
        public int fkDireccionAreaEmpleadoDireccionGen { get; set; }
        public int fkPuestoCJFEmpleadoDireccionGen { get; set; }
        public int fiExpediente { get; set; }
        public string fcNombre { get; set; }
        public string fcPaterno { get; set; }
        public string fcMaterno { get; set; }
        public string fcRFC { get; set; }
        public string fcExtension { get; set; }
        public string fcTelefonoCelular { get; set; }
        public string fcFoto { get; set; }
        public bool flGenero { get; set; }
        public string fcNombramiento { get; set; }
        public DateTime fdIngresoCJF { get; set; }
        public DateTime fdIngresoDireccionArea { get; set; }
        public string fcDominioCambio { get; set; }
        public DateTime? fdCambio { get; set; }
        public DateTime fdInicioVigencia { get; set; }
        public DateTime fdFinVigencia { get; set; }
    }
}
