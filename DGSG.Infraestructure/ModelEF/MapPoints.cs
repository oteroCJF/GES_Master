using System;
using System.Collections.Generic;
using System.Text;

namespace DGSG.Infraestructure.ModelEF
{
    public class MapPoints
    {
        public int pkInmueble { get; set; }
        public string Name { get; set; }
        public decimal? Lat { get; set; }
        public decimal? Lon { get; set; }
    }
}