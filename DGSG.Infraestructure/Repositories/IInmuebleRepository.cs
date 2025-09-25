using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF;
using System.Linq;

namespace DGSG.Infraestructure.Repositories
{
    public interface IInmuebleRepository
    {
        IQueryable<InmuebleInfoEstado> GetInmuebleInfoEstado(int circuito);
        Inmueble GetInfoInmueble(int id);
        IQueryable<MapPoints> getPoints();
    }
}