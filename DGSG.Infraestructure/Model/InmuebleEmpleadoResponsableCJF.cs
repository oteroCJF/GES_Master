using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class InmuebleEmpleadoResponsableCJF
    {
        public int Id { get; set; }
        public int FkEmpleado { get; set; }
        public int FkInmueble { get; set; }
        public DateTime FechaInicioVigencia { get; set; }
        public DateTime FechaFinVigencia { get; set; }
    }
}
