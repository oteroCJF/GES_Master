using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class MarcaCJF
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int? Servicio { get; set; }
        public DateTime FechaInicioVigencia { get; set; }
        public DateTime FechaFinVigencia { get; set; }
    }
}
