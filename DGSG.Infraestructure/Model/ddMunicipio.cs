using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class ddMunicipio
    {
        public int Id { get; set; }
        public int FkEntidadFed { get; set; }
        public int FkRegion { get; set; }
        public string Descripcion { get; set; }
        public string Usuario { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }
}
