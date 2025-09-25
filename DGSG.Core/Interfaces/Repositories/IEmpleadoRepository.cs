using DGSG.Core.ViewModel;
using System.Collections.Generic;

namespace DGSG.Core.Interfaces.Repositories
{
    public interface IEmpleadoRepository
    {
        IEnumerable<Empleado> GetAll();
    }
}