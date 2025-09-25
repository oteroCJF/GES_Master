using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class PuestoCJF
    {
        public int Id { get; set; }
        public string Puesto { get; set; }
        public DateTime FechaInicioVigencia { get; set; }
        public DateTime FechaFinVigencia { get; set; }
    }
}
