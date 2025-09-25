using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class PerfilCJF
    {
        public int Id { get; set; }
        public int FkContrato { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaInicioVigencia { get; set; }
        public DateTime FechaFinVigencia { get; set; }
    }
}
