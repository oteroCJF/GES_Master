using DGSG.Web.Models.Graficas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGSG.Web.Models
{
    public class TableroAgua
    {
        public ChartPie chartMes15 { get; set; }
        public ChartPie chartMes16 { get; set; }
        public ChartPie chartMes17 { get; set; }
        public ChartPie chartMes18 { get; set; }
        public ChartPie chartMes19 { get; set; }
        public ChartPie chartMes20 { get; set; }
        public ChartLine linea { get; set; }
        public string TotalPagado { get; set; }
        public string pagado15 { get; set; }
        public string pagado16 { get; set; }
        public string pagado17 { get; set; }
        public string pagado18 { get; set; }
        public string pagado19 { get; set; }
        public string pagado20 { get; set; }
        public List<int> primavera { get; set; }
        public List<string> periodo { get; set; }
        public List<string> inmuebles { get; set; }
    }
}
