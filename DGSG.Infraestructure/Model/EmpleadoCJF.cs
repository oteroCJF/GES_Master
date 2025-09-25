using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class EmpleadoCJF
    {
        public int Id { get; set; }
        public string NumeroExpendiente { get; set; }
        public int FkPuesto { get; set; }
        public string NombreCompleto { get; set; }
        public string Adscripcion { get; set; }
        public string NumeroPlaza { get; set; }
        public DateTime NombramientoInicio { get; set; }
        public DateTime? NombramientoFin { get; set; }
        public DateTime FechaInicioVigencia { get; set; }
        public DateTime FechaFinVigencia { get; set; }
    }
}
