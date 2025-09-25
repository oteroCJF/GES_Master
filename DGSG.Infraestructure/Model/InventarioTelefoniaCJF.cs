using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class InventarioTelefoniaCJF
    {
        public int Id { get; set; }
        public int FkMarca { get; set; }
        public int FkModelo { get; set; }
        public int Tipo { get; set; }
        public string TipoNombre { get; set; }
        public string IMEI { get; set; }
        public string SIM { get; set; }
        public string NumeroDeLinea { get; set; }
        public DateTime FechaInicioVigencia { get; set; }
        public DateTime FechaFinVigencia { get; set; }
    }
}
