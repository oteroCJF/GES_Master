using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class ModeloCJF
    {
        public int Id { get; set; }
        public int FkMarca { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaInicioVigencia { get; set; }
        public DateTime FechaFinVigencia { get; set; }
    }
}
