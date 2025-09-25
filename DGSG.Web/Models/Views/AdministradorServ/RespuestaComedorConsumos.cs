using DGSG.Web.Models.Graficas;
using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGSG.Web.Models.Views.AdministradorServ
{
    public class RespuestaComedorConsumos
    {
        public ChartPie chartPieServicios { get; set; }
        public List<PieTotalesFacturas> TablaPieServicios { get; set; }
        public ChartBar ChartBarComedores { get; set; }
        public ChartBar ChartBarC { get; set; }
    }
}
