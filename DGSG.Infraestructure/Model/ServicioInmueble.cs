using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class ServicioInmueble
    {
        public int fiClave { get; set; }
        public decimal fcImporte { get; set; }
        public int fiClaveInmueble { get; set; }
        public string fcEmpresa { get; set; }
        public string fcFechaFinServicio { get; set; }
        public string fcFechaInicioServicio { get; set; }
        public string fcCalificacion { get; set; }
        public string fcContrato { get; set; }
        public string fcNombreServicio { get; set; }
        public string fcObservaciones { get; set; }
        public string fcRecurso { get; set; }
        public string fcServicio { get; set; }
    }
}
