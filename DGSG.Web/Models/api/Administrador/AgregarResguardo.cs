using DGSG.Core.ViewModel.Plantilla;
using DGSG.Infraestructure.ModelEF;
using System;

namespace DGSG.Web.Models.api.Administrador
{
    public class AgregarResguardo
    {
        public EmpleadoPlantilla empleado { get; set; }
        public InventarioTelefoniaEF imei { get; set; }
        public InmuebleEF inmueble { get; set; }
        public int perfilSeleccionado { get; set; }
        public string reporte { get; set; }
        public DateTime fechaInicioPago { get; set; }
        public string contactoAlt { get; set; }
        public int proyectoSeleccionado { get; set; }
    }
}