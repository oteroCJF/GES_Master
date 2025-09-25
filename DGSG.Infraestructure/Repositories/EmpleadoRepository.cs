using DGSG.Core.Interfaces.Repositories;
using DGSG.Core.ViewModel;
using System.Collections.Generic;
using System.Linq;

namespace DGSG.Infraestructure.Repositories
{
    class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly HerramientasContext context;

        public EmpleadoRepository(HerramientasContext context)
        {
            this.context = context;
        }

        public IEnumerable<Empleado> GetAll()
        {
            return context.Empleados.ToList();
        }
    }
}
