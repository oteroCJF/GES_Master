using DGSG.Web.Models.Graficas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGSG.Web.Models.Views.Director
{
    public class RespuestaFacturasDetalle
    {
        public int total { get; set; }
        public ChartBar barInmuebles { get; set; }
        public List<ResultadoSharePoint> tabla { get; set; }
    }
}
