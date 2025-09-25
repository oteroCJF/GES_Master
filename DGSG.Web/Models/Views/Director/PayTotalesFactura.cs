using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGSG.Web.Models.Views.Director
{
    public class PayTotalesFactura
    {
        public string Opcion { get; set; }
        public int Total { get; set; }
        public string servicio { get; set; }
        public string mes { get; set; }
        public string fecha { get; set; }
        public string statusFactura { get; set; }
        public string statusNotaCredito { get; set; }
        public string Observaciones { get; set; }
    }
}
