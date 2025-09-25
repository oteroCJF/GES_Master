using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class ConsumoComedor
    {
        public int pkConsumo { get; set; }
        public string fcAdministracion { get; set; }
        public string fcComedor { get; set; }
        public string fcServicio { get; set; }
        public string fcMes { get; set; }
        public DateTime fdFechaConsumo { get; set; }
        public int fnConsumo { get; set; }
    }
}
