using DGSG.Core.ViewModel.Plantilla;

namespace DGSG.Core.Interfaces.Repositories
{
    public interface IPlantillaRepository
    {
        EmpleadoPlantilla EmpleadoPorNumExpediente(string numExpediente);
        bool ExisteEmpleado(string numExpediente);
    }
}