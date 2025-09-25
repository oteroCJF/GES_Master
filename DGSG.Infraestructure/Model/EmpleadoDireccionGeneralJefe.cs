using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class EmpleadoDireccionGeneralJefe
    {
        public int pkEmpleadoDireccionGeneralJefe { get; set; }
        public int fiEmpleado { get; set; }
        public int fkEmpleadoDireccionGeneral { get; set; }
    }
}
