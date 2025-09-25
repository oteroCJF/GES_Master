using System.Collections.Generic;

namespace DGSG.Web.Models.Graficas
{
    public class ResultadoGraficaTotalDirector
    {
        public ResultadoGraficaTotalDirector()
        {
            inmuebles = new List<Inmueble>();
        }
        public int Total { get; set; }
        public int TotalPendiente { get; set; }
        public List<Inmueble> inmuebles { get; set; }
        public ChartPie pieTotales { get; set; }
        public ChartBar barTotales { get; set; }
    }
}
