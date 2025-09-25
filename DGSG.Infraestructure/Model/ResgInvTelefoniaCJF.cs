using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class ResgInvTelefoniaCJF
    {
        public int Id { get; set; }
        public int FkResguardo { get; set; }
        public int FkInventario { get; set; }
        public DateTime FechaInicioVigencia { get; set; }
        public DateTime FechaFinVigencia { get; set; }
    }
}
