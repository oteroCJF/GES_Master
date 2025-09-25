using DGSG.Web.Models.Graficas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGSG.Web.Models
{
    public class TableroLuz
    {
        public ChartBar barrasLuz;
        public string totalPagado { get; set; }
        public List<string> direccion { get; set; }
        public List<string> poblado { get; set; }
        public List<string> mes { get; set; }
    }
}
