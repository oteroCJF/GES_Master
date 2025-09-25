using DGSG.Web.Models.Graficas;

namespace DGSG.Web.Models.GraficasSharp
{
    public class GraficaTableroSharp
    {
        public int total { get; set; }
        public int pendientesSubir { get; set; }
        public dynamic modelos { get; set; }
        public dynamic estadosRep { get; set; }
        public dynamic fabricante { get; set; }
        public ChartPie chartTotal { get; set; }
        public ChartBar barEstados { get; set; }
        public ChartLine lineDias { get; set; }
    }
}
