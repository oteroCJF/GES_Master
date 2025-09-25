using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class InventarioSHARPReubicacion
    {
        public int pkInventarioReubicacion { get; set; }
        public int fkInventarioSharp { get; set; }
        public DateTime fdRegistroGuardado { get; set; }
        public string fcUsuarioRegistroGuardado { get; set; }
        public string fcArchivoGuidReubicacion { get; set; }
        public string fcArchivoNombreOrigReubicacion { get; set; }
        public DateTime? fdReubicacion { get; set; }
        public string fcReubicacionUsuario { get; set; }
        public string fcArchivoGuidResguardo { get; set; }
        public string fcArchivoNombreOrigResguardo { get; set; }
        public DateTime? fdResguardo { get; set; }
        public string fcResguardoUsuario { get; set; }
        public string fcIDInmueble { get; set; }
        public string fcEstado { get; set; }
        public string fcCiudad { get; set; }
        public string fcOrgano { get; set; }
        public string fcReporte { get; set; }
    }
}
