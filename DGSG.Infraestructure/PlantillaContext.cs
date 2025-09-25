using Microsoft.EntityFrameworkCore;
using DGSG.Core.ViewModel.Plantilla;

namespace DGSG.Infraestructure
{
    public class PlantillaContext : DbContext
    {
        public PlantillaContext(DbContextOptions<PlantillaContext> options) : base(options)
        {
        }

        public DbSet<EmpleadoPlantilla> Plantilla { get; set; }
    }
}