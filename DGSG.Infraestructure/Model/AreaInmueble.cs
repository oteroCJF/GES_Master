using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class AreaInmueble
    {
        public int pkClave { get; set; }
        public int fcClaveInmueble { get; set; }
        public string fcClaveAdscripcion { get; set; }
        public int fiClaveArea { get; set; }
        public string fcNombreArea { get; set; }
        public string fcEstatusArea { get; set; }
        public string fcTipoAreaInmueble { get; set; }
        public string fcTipoMobiliaro { get; set; }
        public int fiServidoresPublicos { get; set; }
        public int fiAreaSuperficieUtil { get; set; }
        public string fcTipoArea { get; set; }
        public string fcUbicacionArea { get; set; }
    }
}
