using System.Collections.Generic;
using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF;

namespace DGSG.Infraestructure.RepositoriesEF
{
    public interface IPivotRepository
    {
        List<Contrato> GetContrato();
        List<EmpleadoDireccionGeneralEF> GetEmpleadoDireccion();
    }
}