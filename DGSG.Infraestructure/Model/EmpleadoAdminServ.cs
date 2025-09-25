using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class EmpleadoAdminServ
    {
        public int pkEmpleadoAdminServ { get; set; }
        public int fnNumExpediente { get; set; }
        public string fcDominio { get; set; }
        public DateTime fdRegistro { get; set; }
    }
}
