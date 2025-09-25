using DGSG.Web.Models.Graficas;

namespace DGSG.Web.Models.GraficaTableroRetiro
{
    public class TableroRetiro
    {
        public int Total { get; set; }
        public int PendientesLiberar { get; set; }
        public int PendientesBajaOperativa { get; set; }
        public int PendientesDocumentancion { get; set; }
        public ChartPie chartTotal { get; set; }
        public dynamic Modelos { get; set; }
        public dynamic EstadosRep { get; set; }
        public ChartBar barEstados { get; set; }
        public ChartLine lineDias { get; set; }
    }
}