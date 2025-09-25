using DGSG.Web.Models.Graficas;

namespace DGSG.Web.Models.Views.AdministradorServ
{
    public class RespuestaComedorConsumosWS
    {
        public object ListaComedores { get; set; }
        public ChartPie chartPieComedores { get; set; }
        public ChartBar chartBarComedores { get; set; }
        public ChartLine chartLineConsumos { get; set; }
        public int TotalRegistros { get; set; }
    }
}