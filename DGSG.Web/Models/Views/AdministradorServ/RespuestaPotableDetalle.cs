using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGSG.Web.Models.Views.AdministradorServ
{
    public class RespuestaPotableDetalle
    {
        public List<PagoAguaPotableEF> tabla { get; set; }
        public int total { get; set; }
    }
}
