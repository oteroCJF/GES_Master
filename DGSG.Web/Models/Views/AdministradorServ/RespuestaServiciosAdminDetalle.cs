using DGSG.Web.Models.Graficas;
using System.Collections.Generic;

namespace DGSG.Web.Models.Views.AdministradorServ
{
    public class RespuestaServiciosAdminDetalle
    {
        public RespuestaServiciosAdminDetalle()
        {
            SumaColumnas = new List<int>();
        }
        public int total { get; set; }
        public ChartBar barInmuebles { get; set; }
        public ChartPie chartPieFacturas { get; set; }
        public ChartPie chartPieNC { get; set; }
        public ChartPie chartPieSAT { get; set; }
        public ChartPie chartPieDG { get; set; }
        public ChartLine chartLineFechas { get; set; }
        //public List<ChartBar> ListChartServicios { get; set; }
        public ChartBar ChartServicios { get; set; }
        public List<ServicioPorMesValidacion> ServiciosMes { get; set; }
        public List<int> SumaColumnas { get; set; }

        //public List<row> tabla { get; set; }
    }
}