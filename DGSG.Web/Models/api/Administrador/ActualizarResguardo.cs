using DGSG.Core.ViewModel.Plantilla;
using DGSG.Infraestructure.ModelEF;

namespace DGSG.Web.Models.api.Administrador
{
    public class ActualizarResguardo
    {
        public bool cambioPerfil { get; set; }
        public bool cambioEmpleado { get; set; }
        public bool cambioInmueble { get; set; }
        public ResguardoInfoCambioTelefoniaEF resguardo { get; set; }
        public InmuebleEF inmueble { get; set; }
        public EmpleadoPlantilla empleado { get; set; }
        public int? selectPerfil { get; set; }
    }
}
