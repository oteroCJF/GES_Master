using DGSG.Core.ViewModel.Plantilla;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DGSG.Infraestructure.RepositoriesPlantillaEF
{
    class PlantillaRepository
    {
        private readonly PlantillaContext context;

        public PlantillaRepository(PlantillaContext context)
        {
            this.context = context;
        }

        public List<EmpleadoPlantilla> getPlantillaEmpleado()
        {
            var query = context.Plantilla.FromSql("").ToList();

            return query;
        }
    }
}